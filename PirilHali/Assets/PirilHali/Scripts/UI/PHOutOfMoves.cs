using System;
using UnityEngine;
using UnityEngine.UI;

namespace PirilHali
{
    // v2.0: Hamle bitti penceresi. Secenekler: odullu reklamla +5 (denemede en fazla 2), sekerle +5 (500 -> 700 -> 900),
    // tekrar dene, ana sayfa. Arka plana dokunarak kapanmaz (karar verilmeli).
    public class PHOutOfMoves : PHModal
    {
        public const int ExtraMoves = 5;
        public const int MaxAdsPerTry = 2;
        public static readonly int[] Prices = { 500, 700, 900 };

        public static int PriceFor(int bought) => Prices[Mathf.Clamp(bought, 0, Prices.Length - 1)];

        public static void Show()
        {
            var m = Spawn<PHOutOfMoves>("HamleBitti");
            m.Build();
        }

        Image buyFace; Text buyLbl, buyPrice, shortText; Button shopBtn; int price; int lastCoins = -1;

        void Build()
        {
            var board = PHApp.I.Board;
            bool adLeft = board.ExtraMovesByAd < MaxAdsPerTry;
            price = PriceFor(board.ExtraMovesBought);
            BuildBase(new Vector2(860, 1320), false);

            var usta = PHUsta.Portrait(cardBg.transform, PHUsta.Mood.Think, 230);
            PHUI.Place(usta, new Vector2(0.5f, 1), new Vector2(0, -150), new Vector2(230, 230));
            PHUI.Ribbon(cardBg.transform, Title(PHLoc2.T("oom.title"), -300, 60));
            Body(PHLoc2.T("oom.body"), -400, 110, 34);

            // 1) reklam izle: her zaman gorunur (hak bittiyse ya da reklam hazir degilse soluk, dokununca aciklar)
            float y = 690;
            var ad = MainButton("", PHColors.Gold, PHColors.Ink, y, 640, () =>
            {
                if (!adLeft) { PHToast.Show(PHLoc2.T("oom.adLimit"), 2f); return; }
                if (!PHAds.RewardedReady) { PHToast.Show(PHLoc.T("ad.fail"), 2f); return; }
                PHAds.ShowRewarded(ok =>
                {
                    if (!ok) { PHToast.Show(PHLoc.T("ad.fail")); return; }
                    Close(() => { board.AddMoves(ExtraMoves, true); PHAudio.Play("sfx_buy", 0.8f); });
                });
            });
            // gorsel: [reklam klaketi]  ⌛ +5
            PHUI.IconRow(ad.transform.Find("Yuz"), 78, PHColors.Ink, "@adfilm", " ", "@moves", "+" + ExtraMoves);
            if (!adLeft || !PHAds.RewardedReady) PHUI.Group(ad.gameObject).alpha = 0.55f;

            // 2) sekerle al: yetmiyorsa ayni dugme Carsi'ya goturur
            y -= 160;
            var buy = MainButton("", PHColors.Green, PHColors.Cream, y, 640, () =>
            {
                if (PHSave.coins < price) { PHShop.Show(); return; }
                if (!PHApp.I.Spend(price)) return;
                Close(() => { board.AddMoves(ExtraMoves, false); PHAudio.Play("sfx_buy", 0.8f); });
            });
            var face = buy.transform.Find("Yuz");
            buyFace = face.GetComponent<Image>();
            // gorsel: ⌛ +5   [seker] 500
            var row = PHUI.IconRow(face, 72, PHColors.Cream, "@moves", "+" + ExtraMoves, " ", " ", "@sugar", price.ToString());
            buyLbl = row.GetChild(1).GetComponent<Text>();
            buyPrice = row.GetChild(3).GetComponent<Text>();

            // seker yetmiyorsa: aciklama + "Carsi'dan seker al" kisayolu
            shortText = PHUI.Txt(cardBg.transform, "", 28, PHColors.TeaDark, true);
            PHUI.Place(shortText.rectTransform, new Vector2(0.5f, 0), new Vector2(0, y - 92), new Vector2(760, 40));
            shopBtn = PHUI.Btn(cardBg.transform, "CarsiKisayol", new Vector2(420, 84), PHColors.Gold, () => PHShop.Show());
            PHUI.Place((RectTransform)shopBtn.transform, new Vector2(0.5f, 0), new Vector2(0, y - 160), new Vector2(420, 84));
            var sf = shopBtn.transform.Find("Yuz");
            var si = PHUI.Icon(sf, "shop", new Vector2(56, 56), Color.white);
            var st = PHUI.Txt(sf, PHLoc2.T("oom.shop"), 32, PHColors.Ink, true);
            PHUI.CenterRow(si, st, 10, 300);

            MainButton(PHLoc2.T("oom.retry"), PHColors.Tea, PHColors.Cream, 196, 640, () => Close(() => PHApp.I.RestartLevel()));

            var home = PHUI.Btn(cardBg.transform, "AnaSayfa", new Vector2(360, 70), new Color(0, 0, 0, 0), () => Close(() => PHApp.I.ShowHome()), null, false);
            PHUI.Place((RectTransform)home.transform, new Vector2(0.5f, 0), new Vector2(0, 70), new Vector2(360, 70));
            PHUI.Label(home, PHLoc2.T("oom.home"), 34, PHColors.InkSoft, false);

            RefreshAfford();
            PHAudio.Error();
        }

        // Carsi'dan seker alip donunce dugme kendiliginden guncellensin
        void Update() { if (PHSave.coins != lastCoins) RefreshAfford(); }

        void RefreshAfford()
        {
            lastCoins = PHSave.coins;
            bool afford = PHSave.coins >= price;
            buyFace.color = afford ? PHColors.Green : PHColors.CreamDark;
            buyLbl.color = buyPrice.color = afford ? PHColors.Cream : PHColors.InkSoft;
            shortText.text = afford ? "" : PHLoc2.F("oom.short", price - PHSave.coins);
            shopBtn.gameObject.SetActive(!afford);
        }
    }
}
