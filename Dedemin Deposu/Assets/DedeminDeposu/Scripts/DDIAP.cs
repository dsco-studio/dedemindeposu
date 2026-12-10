using System;
using System.Collections.Generic;
using UnityEngine;
#if DD_IAP
using System.Linq;
using UnityEngine.Purchasing;
#endif

// Uygulama ici satin alma: reklamlari kaldir, coin paketleri, usta paketi.
// DD_IAP tanimli degilse Editor'de test satin alma yapilir (para cekilmez); telefonda paketler gizlenir.
// Kurulum: Package Manager'dan "In-App Purchasing" (5.x) kur, Scripting Define Symbols'a DD_IAP ekle,
// Google Play Console ve App Store Connect'te asagidaki kimliklerle urunleri olustur.
public static class DDIAP
{
    public class Item
    {
        public string id, nameKey, descKey, icon, fallbackPrice;
        public bool consumable;
        public int coins;
        public bool removesAds;
    }

    public static readonly Item[] Items =
    {
        new Item { id = "dd_remove_ads", nameKey = "iap.noads", descKey = "iap.noads.desc", icon = "Icons/ikon_vitrin", fallbackPrice = "$2.99", removesAds = true },
        new Item { id = "dd_master_pack", nameKey = "iap.master", descKey = "iap.master.desc", icon = "Icons/ikon_anahtar", fallbackPrice = "$4.99", removesAds = true, coins = 10000 },
        new Item { id = "dd_coins_small", nameKey = "iap.coinsS", descKey = "iap.coins.desc", icon = "Icons/ikon_coin", fallbackPrice = "$0.99", consumable = true, coins = 2500 },
        new Item { id = "dd_coins_medium", nameKey = "iap.coinsM", descKey = "iap.coins.desc", icon = "Icons/ikon_coin_yigin", fallbackPrice = "$2.99", consumable = true, coins = 8000 },
        new Item { id = "dd_coins_large", nameKey = "iap.coinsL", descKey = "iap.coins.desc", icon = "Icons/ikon_coin_yigin", fallbackPrice = "$6.99", consumable = true, coins = 20000 },
    };

    public static event Action Changed;   // dukkan kendini yenilesin

    // satin almalar dukkanda gosterilsin mi
    public static bool Available
    {
        get
        {
#if DD_IAP
            return ready;
#else
            return Application.isEditor;
#endif
        }
    }

    // usta paketi alinmissa "reklamlari kaldir" artik gosterilmez
    public static bool RemoveAdsOwnedSkip(Item it) => it.id == "dd_remove_ads" && DDSave.masterPack && !DDSave.noAds;

    public static bool Owned(Item it) =>
        (it.id == "dd_remove_ads" && DDSave.noAds) || (it.id == "dd_master_pack" && DDSave.masterPack);

    public static string Price(Item it)
    {
        if (Application.isEditor) return it.fallbackPrice;   // editorde sahte magaza $0.01 gosterir; ekran goruntusu icin gercek fiyat
#if DD_IAP
        var p = controller?.GetProductById(it.id);
        if (p != null && p.metadata != null && !string.IsNullOrEmpty(p.metadata.localizedPriceString)) return p.metadata.localizedPriceString;
#endif
        return it.fallbackPrice;
    }

    public static void Buy(Item it)
    {
        if (Owned(it)) return;
#if DD_IAP
        if (!ready) { DDApp.I.Toast(DDLoc.T("iap.notReady")); return; }
        controller.PurchaseProduct(it.id);
#else
        // Editor testi: aninda verilir
        Grant(it.id);
        DDApp.I.Toast(DDLoc.T("iap.test"));
#endif
    }

    public static void Restore()
    {
#if DD_IAP
        if (!ready) { DDApp.I.Toast(DDLoc.T("iap.notReady")); return; }
        controller.RestoreTransactions((ok, msg) => DDApp.I.Toast(DDLoc.T(ok ? "iap.restored" : "iap.restoreFail")));
#else
        DDApp.I.Toast(DDLoc.T("iap.restored"));
#endif
    }

    // urunu oyuncuya ver
    static void Grant(string id)
    {
        Item it = Array.Find(Items, x => x.id == id);
        if (it == null) return;
        if (!it.consumable && Owned(it)) return;   // ayni kalici urun iki kez verilmez
        if (it.id == "dd_remove_ads") DDSave.noAds = true;
        if (it.id == "dd_master_pack") DDSave.masterPack = true;
        if (it.removesAds) DDAds.OnRemoveAdsPurchased();
        if (it.coins > 0) DDSave.coins += it.coins;
        DDSave.Save();
        DDApp.I.ShownCoins = DDSave.coins;
        DDAudio.Unlock();
        DDApp.I.Toast(DDLoc.F("iap.thanks", DDLoc.T(it.nameKey)), 3f);
        DDAnalytics.Event("purchase", "product", id);
        DDCloud.SaveSoon();
        Changed?.Invoke();
    }

#if DD_IAP
    static StoreController controller;
    static bool ready;

    public static async void Init()
    {
        try
        {
            controller = UnityIAPServices.StoreController();
            controller.OnPurchasePending += OnPurchasePending;
            controller.OnProductsFetched += products => { ready = true; controller.FetchPurchases(); Changed?.Invoke(); };
            controller.OnProductsFetchFailed += f => Debug.LogWarning("Dedemin Deposu: urunler alinamadi: " + f.FailureReason);
            controller.OnPurchasesFetched += OnPurchasesFetched;
            controller.OnPurchaseFailed += f => DDApp.I.Toast(DDLoc.T("iap.failed"));
            controller.OnStoreDisconnected += d => { ready = false; Debug.LogWarning("Dedemin Deposu: magaza baglantisi koptu"); };
            await controller.Connect();
            var defs = new List<ProductDefinition>();
            foreach (var it in Items) defs.Add(new ProductDefinition(it.id, it.consumable ? ProductType.Consumable : ProductType.NonConsumable));
            controller.FetchProducts(defs);
        }
        catch (Exception e)
        {
            Debug.LogWarning("Dedemin Deposu: satin alma baslatilamadi: " + e.Message);
        }
    }

    static void OnPurchasePending(PendingOrder order)
    {
        foreach (var info in order.Info.PurchasedProductInfo) Grant(info.productId);
        controller.ConfirmPurchase(order);
    }

    // daha once alinmis kalici urunler (yeniden kurulumda geri gelir)
    static void OnPurchasesFetched(Orders orders)
    {
        foreach (var o in orders.ConfirmedOrders)
            foreach (var info in o.Info.PurchasedProductInfo)
            {
                if (info.productId == "dd_remove_ads" && !DDSave.noAds) { DDSave.noAds = true; DDSave.Save(); Changed?.Invoke(); }
                if (info.productId == "dd_master_pack" && !DDSave.masterPack) { DDSave.masterPack = true; DDSave.Save(); Changed?.Invoke(); }
            }
    }
#else
    public static void Init() { }
#endif
}
