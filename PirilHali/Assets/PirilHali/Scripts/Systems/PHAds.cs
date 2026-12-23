using System;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using GoogleMobileAds.Ump.Api;
using UnityEngine;
using UnityEngine.Purchasing;
using System.Collections.Generic;
using Unity.Services.Core;

namespace PirilHali
{
    // Reklamlar (Google AdMob): odullu reklam (oyuncu ister) + bolum arasi gecis reklami.
    // Gizlilik: Google UMP onay penceresi (AB/KVKK); iOS'ta ATT istegi UMP mesajiyla gelir (AdMob panelinde IDFA mesaji acilmali).
    // "Reklamlari kaldir" satin alinirsa gecis reklami hic cikmaz; odullu reklam istege bagli kalir.
    // KIMLIKLER: GERCEK AdMob kimlikleri (10 Ara 2026). Test icin Google test kimliklerine donmek gerekmez; editorde reklam gosterilmez
    // (uygulama kimlikleri Editor/PHAdsSetup.cs ile GoogleMobileAdsSettings'e yazilir).
    public static class PHAds
    {
        public const string AndroidAppId = "ca-app-pub-3947173934640302~9360914762";   // GERCEK (AdMob, 10 Ara)
        public const string IosAppId = "ca-app-pub-3947173934640302~4142705117";       // GERCEK (AdMob, 10 Ara)
#if UNITY_IOS
        const string InterstitialId = "ca-app-pub-3947173934640302/6862743934";        // GERCEK iOS Gecis
        const string RewardedId = "ca-app-pub-3947173934640302/3599779631";            // GERCEK iOS Odullu
#else
        const string InterstitialId = "ca-app-pub-3947173934640302/6778983450";        // GERCEK Android Gecis
        const string RewardedId = "ca-app-pub-3947173934640302/1526656771";            // GERCEK Android Odullu
#endif
        // gecis reklami kurallari
        public const int FirstLevel = 10;           // bu bolumden once hic gecis reklami yok
        public const int EveryLevels = 3;           // en az 3 bolumde bir
        public const float MinGapSeconds = 120f;    // iki tam ekran reklam arasi en az 2 dk

        static bool started, ready;
        static InterstitialAd inter;
        static RewardedAd reward;
        static float lastFullscreen = -999f;
        static int levelsSince;
        static bool loadingInter, loadingReward;

        public static bool TourFake;   // yalniz ekran turu: reklamli dugmeler gorunsun
        public static bool RewardedReady => TourFake || (ready && reward != null && reward.CanShowAd());
        public static bool PrivacyOptionsRequired =>
            started && ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;

        public static void Init()
        {
#if (UNITY_WEBGL || UNITY_STANDALONE) && !UNITY_EDITOR
            return;                                 // tarayici/masaustu onizlemesi: Google reklam SDK'si desteklemiyor
#endif
            if (started) return;
            started = true;
#if UNITY_EDITOR
            StartSdk();                             // editorde onay penceresi yok, yer tutucu reklamlar
#else
            var p = new ConsentRequestParameters();
            ConsentInformation.Update(p, (FormError err) =>
            {
                if (err != null) Debug.LogWarning("Piril Hali UMP: " + err.Message);
                ConsentForm.LoadAndShowConsentFormIfRequired((FormError e2) =>
                {
                    if (e2 != null) Debug.LogWarning("Piril Hali UMP form: " + e2.Message);
                    if (ConsentInformation.CanRequestAds()) StartSdk();
                });
            });
            if (ConsentInformation.CanRequestAds()) StartSdk();   // onceki oturumdan onay varsa hemen
#endif
        }

        static void StartSdk()
        {
            if (ready) return;
            ready = true;
            // aile dostu icerik: yalnizca "G" (herkese uygun) reklamlar
            MobileAds.SetRequestConfiguration(new RequestConfiguration { MaxAdContentRating = MaxAdContentRating.G });
            MobileAds.Initialize(status => M(() =>
            {
                if (!PHSave.noAds) LoadInterstitial();
                LoadRewarded();
            }));
        }

        // AdMob geri cagrilari Android'de Java is parcaciginda gelir; Unity API'si icin ana is parcacigina aktar
        static void M(Action a) => MobileAdsEventExecutor.ExecuteInUpdate(a);

        public static void ShowPrivacyOptions()
        {
            ConsentForm.ShowPrivacyOptionsForm((FormError e) => { if (e != null) Debug.LogWarning("Piril Hali UMP: " + e.Message); });
        }

        // ---------------- gecis reklami ----------------

        static void LoadInterstitial()
        {
            if (loadingInter || PHSave.noAds || !ready) return;
            loadingInter = true;
            InterstitialAd.Load(InterstitialId, new AdRequest(), (InterstitialAd ad, LoadAdError err) => M(() =>
            {
                loadingInter = false;
                if (err != null || ad == null) { Debug.Log("Piril Hali reklam (gecis) yuklenemedi: " + err); return; }
                inter?.Destroy();
                inter = ad;
            }));
        }

        // bolum kazanilinca (Sonraki bolum'e basinca) cagrilir. Reklam cikarsa kapaninca, cikmazsa hemen `then` calisir.
        public static void AfterLevel(int completedLevel, Action then)
        {
            levelsSince++;
            bool show = !PHSave.noAds && completedLevel >= FirstLevel && levelsSince >= EveryLevels &&
                        Time.realtimeSinceStartup - lastFullscreen >= MinGapSeconds &&
                        inter != null && inter.CanShowAd();
            if (!show) { if (inter == null) LoadInterstitial(); then?.Invoke(); return; }
            levelsSince = 0;
            var ad = inter;
            inter = null;
            bool done = false;
            Action finish = () =>
            {
                if (done) return;
                done = true;
                lastFullscreen = Time.realtimeSinceStartup;
                AudioListener.pause = false;
                ad.Destroy();
                PHSave.interCount++;
                PHSave.Save();
                LoadInterstitial();
                then?.Invoke();
                // her 4. gecis reklamindan sonra nazikce "reklamlari kaldir" oner
                if (PHSave.interCount % 4 == 0 && !PHSave.noAds) PHApp.I.OfferNoAds();
            };
            ad.OnAdFullScreenContentClosed += () => M(finish);
            ad.OnAdFullScreenContentFailed += (AdError e) => M(finish);
            AudioListener.pause = true;
            PHOlay.Gonder("inter_ad", "level", completedLevel);
            ad.Show();
        }

        // ---------------- odullu reklam ----------------

        static void LoadRewarded()
        {
            if (loadingReward || !ready) return;
            loadingReward = true;
            RewardedAd.Load(RewardedId, new AdRequest(), (RewardedAd ad, LoadAdError err) => M(() =>
            {
                loadingReward = false;
                if (err != null || ad == null) { Debug.Log("Piril Hali reklam (odullu) yuklenemedi: " + err); return; }
                reward?.Destroy();
                reward = ad;
            }));
        }

        // done(true) = oyuncu odulu hak etti
        // yer: hangi teklif izletti (olay kaydi icin)
        public static void ShowRewarded(Action<bool> done, string yer = "other")
        {
            if (!RewardedReady)
            {
                PHOlay.Gonder("reward_ad_none", "place", yer);
                PHToast.Show(PHLoc.T("ad.notReady"), 2f);
                LoadRewarded();
                done?.Invoke(false);
                return;
            }
            var ad = reward;
            reward = null;
            bool earned = false, finished = false;
            Action finish = () =>
            {
                if (finished) return;
                finished = true;
                lastFullscreen = Time.realtimeSinceStartup;
                levelsSince = 0;                       // odullu izleyene hemen gecis reklami gosterme
                AudioListener.pause = false;
                ad.Destroy();
                LoadRewarded();
                PHOlay.Gonder("reward_ad", "place", yer, "earned", earned ? 1 : 0);
                done?.Invoke(earned);
            };
            ad.OnAdFullScreenContentClosed += () => M(finish);
            ad.OnAdFullScreenContentFailed += (AdError e) => M(finish);
            AudioListener.pause = true;
            ad.Show((Reward r) => { earned = true; });
        }

        // reklamlar kaldirildi: bellekteki gecis reklamini birak
        public static void OnNoAds()
        {
            inter?.Destroy();
            inter = null;
        }
    }

    // Magazalarda ayni kimlikle acilmali: com.dsco.cayocagi.noads
    // Satin alma: Unity IAP 5 (StoreController). Tek urun: "Reklamlari kaldir" (tuketilmeyen).
    public static class PHStore
    {
        public const string NoAdsId = "dd_remove_ads";
        // v2.0 urunleri (magazalarda ayni kimliklerle acilacak; fiyatlar Lokum Ustasi ile ayni)
        public const string MasterId = "dd_master_pack";        // tuketilmeyen: reklamsiz + 6000 seker + her guclendiriciden 3
        public const string SugarS = "dd_coins_small";      // tuketilen: 2000 seker
        public const string SugarM = "dd_coins_medium";     // 6500
        public const string SugarL = "dd_coins_large";      // 20000
        public const int MasterCoins = 6000, MasterBoosters = 3;
        public static int CoinsOf(string id) => id == SugarS ? 2000 : id == SugarM ? 6500 : id == SugarL ? 20000 : 0;
        // magaza fiyati yuklenemezse gosterilecek (ABD dolari; TL fiyatlari magazada elle girilir)
        public static string FallbackPrice(string id) => id == NoAdsId ? "$2.99" : id == MasterId ? "$4.99" : id == SugarS ? "$0.99" : id == SugarM ? "$2.99" : id == SugarL ? "$6.99" : "";
        static StoreController sc;
        static bool initStarted, connected;
        static Action<bool> pending;      // satin alma sonucu bekleyen
        static Action<bool> restoreCb;    // geri yukleme sonucu bekleyen

        public static bool Ready => connected;

        public static async void Init()
        {
            if (initStarted) return;
            initStarted = true;
            try
            {
                await UnityServices.InitializeAsync();
                sc = UnityIAPServices.StoreController();
                sc.OnPurchasePending += OnPending;
                sc.OnPurchaseFailed += f => { PHOlay.Gonder("iap_fail", "reason", f.FailureReason.ToString()); Failed(f.FailureReason.ToString() + " " + f.Details); };
                sc.OnPurchaseConfirmed += o => Debug.Log("Piril Hali IAP: satin alma onaylandi");
                sc.OnPurchaseDeferred += d => Debug.Log("Piril Hali IAP: odeme bekliyor (ertelendi)");
                sc.OnProductsFetched += list => sc.FetchPurchases();
                sc.OnProductsFetchFailed += f => Debug.LogWarning("Piril Hali IAP urun alinamadi: " + f.FailureReason);
                sc.OnPurchasesFetched += OnFetched;
                sc.OnPurchasesFetchFailed += f => { Debug.LogWarning("Piril Hali IAP gecmis alinamadi: " + f.Message); FinishRestore(); };
                sc.OnStoreDisconnected += d => { connected = false; Debug.LogWarning("Piril Hali IAP baglanti koptu: " + d.Message); };
                await sc.Connect();
                connected = true;
                sc.FetchProducts(new List<ProductDefinition>
                {
                    new ProductDefinition(NoAdsId, ProductType.NonConsumable),
                    new ProductDefinition(MasterId, ProductType.NonConsumable),
                    new ProductDefinition(SugarS, ProductType.Consumable),
                    new ProductDefinition(SugarM, ProductType.Consumable),
                    new ProductDefinition(SugarL, ProductType.Consumable),
                });
            }
            catch (Exception e)
            {
                connected = false;
                Debug.LogWarning("Piril Hali IAP baslatilamadi: " + e.Message);
            }
        }

        static Product NoAdsProduct => sc != null ? sc.GetProductById(NoAdsId) : null;

        // magazadaki yerel fiyat ("₺89,99" gibi); bilinmiyorsa bos
        public static string NoAdsPrice
        {
            get
            {
                var p = NoAdsProduct;
                return p != null && p.availableToPurchase ? p.metadata.localizedPriceString : "";
            }
        }

        public static string Price(string id)
        {
            var p = sc != null ? sc.GetProductById(id) : null;
            return p != null && p.availableToPurchase ? p.metadata.localizedPriceString : FallbackPrice(id);
        }

        public static bool MasterOwned => PlayerPrefs.GetInt("ph2_master", 0) == 1;

        // v2.0: genel satin alma (seker paketleri, usta paketi)
        public static void Buy(string id, Action<bool> done)
        {
            if (id == NoAdsId) { BuyNoAds(done); return; }
            if (id == MasterId && MasterOwned) { done?.Invoke(true); return; }
            var p = sc != null ? sc.GetProductById(id) : null;
            if (!connected || p == null || !p.availableToPurchase) { PHToast.Show(PHLoc.T("iap.unavailable"), 2f); done?.Invoke(false); return; }
            pending = done;
            PHOlay.Gonder("iap_start", "product", p.definition.id);
            sc.PurchaseProduct(p);
        }

        public static void BuyNoAds(Action<bool> done)
        {
            if (PHSave.noAds) { done?.Invoke(true); return; }
            var p = NoAdsProduct;
            if (!connected || p == null || !p.availableToPurchase) { PHToast.Show(PHLoc.T("iap.unavailable"), 2f); done?.Invoke(false); return; }
            pending = done;
            PHOlay.Gonder("iap_start", "product", p.definition.id);
            sc.PurchaseProduct(p);
        }

        // Apple zorunlu tutar; Android'de de calisir
        public static void Restore(Action<bool> done)
        {
            if (!connected) { PHToast.Show(PHLoc.T("iap.unavailable"), 2f); done?.Invoke(false); return; }
            restoreCb = done;
            sc.RestoreTransactions((ok, msg) =>
            {
                if (!ok) Debug.LogWarning("Piril Hali IAP geri yukleme: " + msg);
                sc.FetchPurchases();   // sonuc OnFetched'de
            });
        }

        static bool HasNoAds(Order o)
        {
            if (o?.CartOrdered == null) return false;
            foreach (var it in o.CartOrdered.Items())
                if (it?.Product?.definition?.id == NoAdsId) return true;
            return false;
        }

        static bool Has(Order o, string id)
        {
            if (o?.CartOrdered == null) return false;
            foreach (var it in o.CartOrdered.Items())
                if (it?.Product?.definition?.id == id) return true;
            return false;
        }

        static void OnPending(PendingOrder order)
        {
            // v2.0: seker paketleri (her onayda bir kez verilir) ve usta paketi
            int coins = CoinsOf(SugarS) * (Has(order, SugarS) ? 1 : 0) + CoinsOf(SugarM) * (Has(order, SugarM) ? 1 : 0) + CoinsOf(SugarL) * (Has(order, SugarL) ? 1 : 0);
            bool master = Has(order, MasterId) && !MasterOwned;
            if (coins > 0 || master)
            {
                if (coins > 0) PHSave.coins += coins;
                if (master) GrantMaster();
                PHSave.Save();
                PHSave.PushCloud();
                PHToast.Show(PHLoc.T("iap.done"), 2.4f);
                if (pending != null) { pending(true); pending = null; }
                if (PHApp.I != null) { PHApp.I.RefreshHome(); PHApp.I.Hud.AnimateCoinsTo(PHSave.coins); }
            }
            if (HasNoAds(order))
            {
                bool fresh = !PHSave.noAds;
                Grant();
                if (pending != null) { PHToast.Show(PHLoc.T("iap.done"), 2.4f); pending(true); pending = null; }
                else if (fresh) PHToast.Show(PHLoc.T("iap.done"), 2.4f);
                if (PHApp.I != null) PHApp.I.RefreshHome();
            }
            PHOlay.Gonder("iap_ok");
            sc.ConfirmPurchase(order);
        }

        // gecmis satin almalar: yeniden kurulum / baska cihaz / geri yukleme
        static void OnFetched(Orders orders)
        {
            foreach (var o in orders.ConfirmedOrders)
            {
                if (HasNoAds(o)) Grant();
                // geri yukleme: yalnizca sahiplik + reklamsiz (seker/guclendirici ilk satin almada verildi; yeniden kurulumda tekrar verilmez)
                if (Has(o, MasterId) && !MasterOwned) { GrantMaster(false); PHSave.Save(); }
            }
            FinishRestore();
        }

        static void FinishRestore()
        {
            if (restoreCb == null) return;
            bool has = PHSave.noAds || MasterOwned;
            PHToast.Show(PHLoc.T(has ? "iap.restored" : "iap.none"), 2f);
            if (PHApp.I != null) PHApp.I.RefreshHome();
            var cb = restoreCb; restoreCb = null;
            cb(has);
        }

        // usta paketi: reklamsiz + seker + guclendiriciler (bir kez; owned listesinde "iap_master")
        static void GrantMaster(bool withGoods = true)
        {
            PlayerPrefs.SetInt("ph2_master", 1);
            if (withGoods)
            {
                PHSave.coins += MasterCoins;
                PHSave.bUndo += MasterBoosters; PHSave.bStrainer += MasterBoosters; PHSave.bGlass += MasterBoosters; PHSave.bHint += MasterBoosters;
                PHSave.bMoves3 += MasterBoosters; PHSave.bStartGlass += MasterBoosters;
            }
            Grant();
        }

        static void Grant()
        {
            if (PHSave.noAds) return;
            PHSave.noAds = true;
            PHSave.Save();
            PHSave.PushCloud();
            PHAds.OnNoAds();
        }

        static void Failed(string why)
        {
            Debug.Log("Piril Hali IAP basarisiz: " + why);
            if (!why.StartsWith("UserCancelled")) PHToast.Show(PHLoc.T("iap.fail"), 2f);
            pending?.Invoke(false);
            pending = null;
        }
    }
}
