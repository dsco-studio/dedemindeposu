using System;
using UnityEngine;
using UnityEngine.UI;

namespace PirilHali
{
    // v2.0: Carsi. Ustte gercek parayla paketler (usta paketi, reklamlari kaldir, 3 seker paketi),
    // altta sekerle guclendirici paketleri, en altta "Satin almalari geri yukle".
    public class PHShop : PHModal
    {
        // sekerle 3'lu guclendirici paketleri: ikon, ad anahtari, fiyat, verilecek stok
        static readonly (string icon, string key, int price, Action give)[] packs =
        {
            // v2.0 Piril Hali: 3'lu paketler (tek tek fiyatin ~%80'i). tools/sim/ekonomi.py
            ("widebrush", "b.wide", 360, () => PHSave.bWide += 3),
            ("steambomb", "b.bomb", 480, () => PHSave.bBomb += 3),
            ("waterplus", "b.water", 430, () => PHSave.bWater += 3),
            ("magnet", "b.magnet", 380, () => PHSave.bMagnet += 3),
            ("tank", "b.startWater", 400, () => PHSave.bStartWater += 3),
            ("widebrush", "b.startWide", 450, () => PHSave.bStartWide += 3),
        };

        Text coinText;

        public static void Show()
        {
            var m = Spawn<PHShop>("Carsi");
            m.Build();
            PHOlay.Gonder("shop_open", "level", PHSave.level, "coins", PHSave.coins);
        }

        void Build()
        {
            BuildBase(new Vector2(960, 1760), true);
            var close = PHUI.RoundButton(cardBg.transform, "Kapat", "close", 96, PHColors.CreamDark, PHColors.Ink, () => Close());
            PHUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-72, -72), new Vector2(96, 96));
            var badge = PHUI.Icon(cardBg.transform, "shop", new Vector2(150, 150), Color.white);
            PHUI.Place(badge.rectTransform, new Vector2(0, 1), new Vector2(132, -108), new Vector2(140, 140));
            Title(PHLoc2.T("shop.title"), -70, 64);
            // seker bakiyesi
            var pill = PHUI.Img(cardBg.transform, "Seker", PHArt.Pill, PHColors.CreamDark);
            PHUI.Place(pill.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -150), new Vector2(260, 76));
            var si = PHUI.Icon(pill.transform, "coin", new Vector2(64, 64), Color.white);
            PHUI.Place(si.rectTransform, new Vector2(0, 0.5f), new Vector2(44, 2), new Vector2(64, 64));
            coinText = PHUI.Txt(pill.transform, PHSave.coins.ToString(), 38, PHColors.Ink, true);
            PHUI.Stretch(coinText.rectTransform, 76, 2, 12, 0);

            var view = PHUI.Img(cardBg.transform, "Gorunum", PHArt.Px, new Color(0, 0, 0, 0), true);
            var vrt = view.rectTransform;
            vrt.anchorMin = Vector2.zero; vrt.anchorMax = Vector2.one;
            vrt.offsetMin = new Vector2(24, 30); vrt.offsetMax = new Vector2(-24, -210);
            view.gameObject.AddComponent<RectMask2D>();
            var content = PHUI.Rect(vrt, "Icerik");
            content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0.5f, 1);
            var sr = view.gameObject.AddComponent<ScrollRect>();
            sr.content = content; sr.viewport = vrt; sr.horizontal = false; sr.scrollSensitivity = 40;
            sr.movementType = ScrollRect.MovementType.Clamped;

            float y = -20;
            // usta paketi (buyuk kart)
            if (!PHStore.MasterOwned)
            {
                var mc = PHUI.Card(content, "UstaPaketi", new Vector2(880, 300), PHColors.Night, 0.25f);
                var mrt = (RectTransform)mc.transform.parent;
                PHUI.Place(mrt, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(880, 300), new Vector2(0.5f, 1));
                var usta = PHUsta.Portrait(mc.transform, PHUsta.Mood.Proud, 230);
                PHUI.Place(usta, new Vector2(0, 0.5f), new Vector2(140, 0), new Vector2(230, 230));
                var mt = PHUI.Txt(mc.transform, PHLoc2.T("shop.master"), 44, PHColors.Gold, true, TextAnchor.MiddleLeft);
                PHUI.Place(mt.rectTransform, new Vector2(0, 1), new Vector2(270, -30), new Vector2(580, 60), new Vector2(0, 1));
                var mb = PHUI.Txt(mc.transform, PHLoc2.F("shop.masterB", PHStore.MasterCoins, PHStore.MasterBoosters), 28, PHColors.Cream, false, TextAnchor.UpperLeft);
                PHUI.Place(mb.rectTransform, new Vector2(0, 1), new Vector2(270, -92), new Vector2(580, 100), new Vector2(0, 1));
                PriceButton(mc.transform, PHStore.Price(PHStore.MasterId), new Vector2(1, 0), new Vector2(-170, 60), () => Buy(PHStore.MasterId));
                y -= 330;
            }
            // v2.1: reklamla bedava jeton (gunde 3)
            if (PHSave.FreeLeft > 0 && PHAds.RewardedReady)
            {
                var fc = PHUI.Card(content, "Bedava", new Vector2(880, 180), PHColors.A(PHColors.CreamDark, 0.9f), 0.15f);
                var frt = (RectTransform)fc.transform.parent;
                PHUI.Place(frt, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(880, 180), new Vector2(0.5f, 1));
                var fi = PHUI.Icon(fc.transform, "video", new Vector2(110, 110), Color.white);
                PHUI.Place(fi.rectTransform, new Vector2(0, 0.5f), new Vector2(90, 0), new Vector2(110, 110));
                var ft = PHUI.Txt(fc.transform, PHLoc2.T("shop.free"), 38, PHColors.Ink, true, TextAnchor.MiddleLeft);
                PHUI.Place(ft.rectTransform, new Vector2(0, 1), new Vector2(170, -52), new Vector2(420, 50), new Vector2(0, 0.5f));
                PHUI.Fit(ft, 24);
                var fb = PHUI.Txt(fc.transform, PHLoc2.F("shop.freeB", PHSave.FreeCoins, PHSave.FreeLeft), 26, PHColors.InkSoft, false, TextAnchor.UpperLeft);
                PHUI.Place(fb.rectTransform, new Vector2(0, 1), new Vector2(170, -82), new Vector2(430, 80), new Vector2(0, 1));
                PHUI.Fit(fb, 18);
                var fbtn = PHUI.Btn(fc.transform, "Izle", new Vector2(230, 100), PHColors.Gold, () => PHAds.ShowRewarded(ok =>
                {
                    if (!ok) return;
                    PHSave.TakeFree();
                    PHAudio.Play("sfx_coin", 0.9f);
                    PHApp.I.RefreshHome(); PHApp.I.Hud.Refresh();
                    Close(() => Show());
                }, "shop_free"));
                PHUI.Place((RectTransform)fbtn.transform, new Vector2(1, 0.5f), new Vector2(-140, 0), new Vector2(230, 100));
                PHUI.IconRow(fbtn.transform.Find("Yuz"), 52, PHColors.Ink, "@coin", "+" + PHSave.FreeCoins);
                y -= 210;
            }
            // reklamlari kaldir + seker paketleri (4 kucuk kart, 2 sutun)
            var list = new System.Collections.Generic.List<(string id, string icon, string title)>();
            if (!PHSave.noAds) list.Add((PHStore.NoAdsId, "video", PHLoc.T("iap.noads")));
            list.Add((PHStore.SugarS, "coin", PHLoc2.F("shop.sugar", PHStore.CoinsOf(PHStore.SugarS))));
            list.Add((PHStore.SugarM, "purse", PHLoc2.F("shop.sugar", PHStore.CoinsOf(PHStore.SugarM))));
            list.Add((PHStore.SugarL, "gift", PHLoc2.F("shop.sugar", PHStore.CoinsOf(PHStore.SugarL))));
            for (int i = 0; i < list.Count; i++)
            {
                var it = list[i];
                float x = (i % 2 == 0 ? -1 : 1) * 222;
                var c = PHUI.Card(content, "Paket", new Vector2(424, 300), PHColors.A(PHColors.CreamDark, 0.9f), 0.15f);
                var crt = (RectTransform)c.transform.parent;
                PHUI.Place(crt, new Vector2(0.5f, 1), new Vector2(x, y - (i / 2) * 320), new Vector2(424, 300), new Vector2(0.5f, 1));
                var ic = PHUI.Icon(c.transform, it.icon, new Vector2(110, 110), Color.white);
                PHUI.Place(ic.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -70), new Vector2(110, 110));
                var tt = PHUI.Txt(c.transform, it.title, 30, PHColors.Ink, true);
                PHUI.Place(tt.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -150), new Vector2(400, 50));
                string id = it.id;
                PriceButton(c.transform, PHStore.Price(id), new Vector2(0.5f, 0), new Vector2(0, 58), () => Buy(id));
            }
            y -= ((list.Count + 1) / 2) * 320 + 30;

            // sekerle guclendiriciler
            var head = PHUI.Txt(content, PHLoc2.T("shop.boosters"), 40, PHColors.Ink, true);
            PHUI.Place(head.rectTransform, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(860, 60), new Vector2(0.5f, 1));
            y -= 80;
            for (int i = 0; i < packs.Length; i++)
            {
                var pk = packs[i];
                float x = (i % 3 - 1) * 290;
                var c = PHUI.Card(content, "Guclendirici", new Vector2(270, 320), PHColors.A(PHColors.CreamDark, 0.9f), 0.15f);
                var crt = (RectTransform)c.transform.parent;
                PHUI.Place(crt, new Vector2(0.5f, 1), new Vector2(x, y - (i / 3) * 340), new Vector2(270, 320), new Vector2(0.5f, 1));
                var ic = PHUI.Icon(c.transform, pk.icon, new Vector2(100, 100), Color.white);
                PHUI.Place(ic.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -98), new Vector2(104, 104));
                // adet rozeti: ikonun sag altinda koyu kirmizi hap + krem "×3"
                var xb = PHUI.Img(ic.transform, "Adet", PHArt.Pill, PHColors.TeaDark);
                PHUI.Place(xb.rectTransform, new Vector2(1, 0), new Vector2(22, 4), new Vector2(76, 46));
                PHUI.Stretch(PHUI.Img(xb.transform, "H", PHArt.PillBorder, PHColors.A(PHColors.Gold, 0.9f)).rectTransform);
                var x3 = PHUI.Txt(xb.transform, "×3", 32, PHColors.Cream, true);
                PHUI.Stretch(x3.rectTransform, 0, 2, 0, 0);
                var tt = PHUI.Txt(c.transform, PHLoc2.T(pk.key), 28, PHColors.Ink, true);
                PHUI.Place(tt.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -184), new Vector2(250, 56));
                tt.resizeTextForBestFit = true; tt.resizeTextMinSize = 16; tt.resizeTextMaxSize = 28; tt.lineSpacing = .9f; tt.verticalOverflow = VerticalWrapMode.Truncate;
                // "?" : ne ise yaradigini kisaca gosterir (+1 bardak / baslangic bardagi farki gibi)
                string dk = pk.key + ".d";
                var qb = PHUI.RoundButton(c.transform, "Bilgi", "question", 56, PHColors.Cream, PHColors.TeaDark, () => PHToast.Show(PHLoc2.T(dk), 2.6f));
                PHUI.Place((RectTransform)qb.transform, new Vector2(1, 1), new Vector2(-34, -34), new Vector2(56, 56));
                var b = PHUI.Btn(c.transform, "Al", new Vector2(220, 92), PHColors.Green, () =>
                {
                    if (!PHApp.I.Spend(pk.price, "pack_" + pk.icon)) return;
                    pk.give(); PHSave.Save();
                    PHAudio.Play("sfx_buy", 0.8f);
                    PHToast.Show(PHLoc2.T("shop.got"), 1.6f);
                    coinText.text = PHSave.coins.ToString();
                    PHApp.I.Hud.Refresh();
                });
                PHUI.Place((RectTransform)b.transform, new Vector2(0.5f, 0), new Vector2(0, 50), new Vector2(220, 92));
                var face = b.transform.Find("Yuz");
                var sg = PHUI.Icon(face, "coin", new Vector2(50, 50), Color.white);
                PHUI.Place(sg.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-56, 4), new Vector2(50, 50));
                var pt = PHUI.Txt(face, pk.price.ToString(), 34, PHColors.Cream, true, TextAnchor.MiddleLeft);
                PHUI.Place(pt.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(40, 4), new Vector2(120, 60));
            }
            y -= 2 * 340 + 20;

            var restore = PHUI.Btn(content, "GeriYukle", new Vector2(520, 90), new Color(0, 0, 0, 0), () => PHStore.Restore(ok => { }), null, false);
            PHUI.Place((RectTransform)restore.transform, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(520, 90), new Vector2(0.5f, 1));
            PHUI.Label(restore, PHLoc.T("iap.restore"), 32, PHColors.InkSoft, false);
            content.sizeDelta = new Vector2(0, -y + 120);
        }

        static void PriceButton(Transform parent, string price, Vector2 anchor, Vector2 pos, Action a)
        {
            var b = PHUI.Btn(parent, "Fiyat", new Vector2(260, 96), PHColors.Gold, a);
            PHUI.Place((RectTransform)b.transform, anchor, pos, new Vector2(260, 96));
            PHUI.Label(b, string.IsNullOrEmpty(price) ? "—" : price, 38, PHColors.Ink);
        }

        void Buy(string id)
        {
            PHStore.Buy(id, ok =>
            {
                if (!ok) return;
                coinText.text = PHSave.coins.ToString();
                PHApp.I.Hud.Refresh();
                if (id == PHStore.MasterId || id == PHStore.NoAdsId) Close(() => Show());   // kartlar yeniden dizilsin
            });
        }
    }

    // v2.0: 30 gunluk hediye takvimi. Gunde bir kez; 7., 14., 21. ve 30. gun buyuk hediye.
    public class PHGift : PHModal
    {
        // 30 gunluk takvim: seker ve guclendiriciler karisik; 7., 14., 21. ve 30. gun buyuk sandik
        // (seker + her guclendiriciden 1). tur: s=seker u=geri al h=ipucu f=suzgec g=+1 bardak m=+3 hamle e=bos bardak
        struct Day { public char k; public int n; public Day(char k, int n) { this.k = k; this.n = n; } }
        static readonly Day[] Days =
        {
            new Day('s', 50), new Day('u', 1), new Day('s', 60), new Day('h', 1), new Day('s', 70), new Day('f', 1), new Day('s', 150),
            new Day('s', 60), new Day('m', 1), new Day('s', 70), new Day('u', 2), new Day('s', 80), new Day('h', 2), new Day('s', 200),
            new Day('s', 70), new Day('e', 1), new Day('s', 80), new Day('f', 1), new Day('s', 90), new Day('m', 1), new Day('s', 250),
            new Day('s', 80), new Day('u', 2), new Day('s', 90), new Day('h', 2), new Day('s', 100), new Day('g', 1), new Day('s', 100),
            new Day('f', 2), new Day('s', 400),
        };
        public static int Count => Days.Length;
        public static bool Ready => PHSave.giftLast != PHSave.Today;
        static bool Big(int d) => d == 6 || d == 13 || d == 20 || d == 29;

        // u=super firca h=miknatis f=buhar bombasi g=su + m=bol su (baslangic) e=super baslangic
        static string IconOf(char k) => k == 'u' ? "widebrush" : k == 'h' ? "magnet" : k == 'f' ? "steambomb" : k == 'g' ? "waterplus" : k == 'm' ? "tank" : k == 'e' ? "widebrush" : "coin";
        static string NameOf(char k) => k == 'u' ? PHLoc2.T("b.wide") : k == 'h' ? PHLoc2.T("b.magnet") : k == 'f' ? PHLoc2.T("b.bomb")
                                       : k == 'g' ? PHLoc2.T("b.water") : k == 'm' ? PHLoc2.T("b.startWater") : k == 'e' ? PHLoc2.T("b.startWide") : "";
        static string Label(Day x) => x.k == 's' ? x.n.ToString() : "×" + x.n;

        public static void Show()
        {
            var m = Spawn<PHGift>("Hediye");
            m.Build();
        }

        void Build()
        {
            BuildBase(new Vector2(940, 1520), true);
            var close = PHUI.RoundButton(cardBg.transform, "Kapat", "close", 92, PHColors.CreamDark, PHColors.Ink, () => Close());
            PHUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-70, -70), new Vector2(92, 92));
            var gi = PHUI.Icon(cardBg.transform, "gift", new Vector2(150, 150), Color.white);
            PHUI.Place(gi.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -100), new Vector2(150, 150));
            Title(PHLoc2.T("gift.title"), -200, 60);
            PHUI.Fit(Body(PHLoc2.T("gift.body"), -262, 50, 30), 20).alignment = TextAnchor.MiddleCenter;

            int today = PHSave.giftDay;
            bool ready = Ready;
            const int cols = 6; const float cw = 138, ch = 158;
            for (int d = 0; d < Days.Length; d++)
            {
                int r = d / cols, c = d % cols;
                bool done = d < today, isToday = d == today, big = Big(d);
                var x = Days[d];
                Color bg = big ? new Color(1f, 0.86f, 0.82f) : x.k == 's' ? PHColors.Cream : new Color(0.86f, 0.95f, 0.94f);
                var cell = PHUI.Img(cardBg.transform, "Gun" + d, PHArt.CardBg, bg);
                PHUI.Place(cell.rectTransform, new Vector2(0.5f, 1), new Vector2((c - (cols - 1) * 0.5f) * cw, -330 - r * ch), new Vector2(cw - 10, ch - 12), new Vector2(0.5f, 1));
                var brd = PHUI.Img(cell.transform, "Cerceve", PHArt.CardBorder,
                    isToday && ready ? PHColors.Gold : big ? PHColors.A(PHColors.TeaDark, 0.8f) : PHColors.A(PHColors.Wood, 0.45f));
                PHUI.Stretch(brd.rectTransform, isToday && ready ? -4 : 0, isToday && ready ? -4 : 0, isToday && ready ? -4 : 0, isToday && ready ? -4 : 0);
                // gun seridi
                var rib = PHUI.Img(cell.transform, "Gun", PHArt.Pill, big ? PHColors.TeaDark : isToday && ready ? PHColors.Green : PHColors.A(PHColors.InkSoft, 0.75f));
                PHUI.Place(rib.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -6), new Vector2(76, 32), new Vector2(0.5f, 1));
                var dl = PHUI.Txt(rib.transform, (d + 1).ToString(), 22, PHColors.Cream, true);
                PHUI.Stretch(dl.rectTransform, 0, 1, 0, 0);
                var ic = PHUI.Icon(cell.transform, big ? "chest" : IconOf(x.k), new Vector2(big ? 74 : 60, big ? 74 : 60), Color.white);
                PHUI.Place(ic.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -2), new Vector2(big ? 74 : 60, big ? 74 : 60));
                var am = PHUI.Txt(cell.transform, Label(x), 26, PHColors.Ink, true);
                PHUI.Place(am.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 6), new Vector2(124, 32), new Vector2(0.5f, 0));
                if (done)
                {
                    // alinmis: soluk + yesil onay
                    var veil = PHUI.Img(cell.transform, "Ortu", PHArt.CardBg, new Color(0.05f, 0.17f, 0.23f, 0.45f));
                    PHUI.Stretch(veil.rectTransform);
                    var ok = PHUI.Img(cell.transform, "Onay", PHArt.Circle, PHColors.Green);
                    PHUI.Place(ok.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -2), new Vector2(64, 64));
                    PHUI.Stretch(PHUI.Img(ok.transform, "H", PHArt.Ring, PHColors.Cream).rectTransform);
                    var ck = PHUI.Icon(ok.transform, "check", new Vector2(40, 40), PHColors.Cream);
                    ck.rectTransform.anchoredPosition = Vector2.zero;
                }
                if (isToday && ready) cell.gameObject.AddComponent<PHMapPulse>();
            }

            if (ready)
            {
                var t = Days[Mathf.Clamp(today, 0, Days.Length - 1)];
                MainButton(ClaimText(t, 1), PHColors.Green, PHColors.Cream, 230, 640, () => Claim(1));
                if (PHAds.RewardedReady)
                {
                    var ad = MainButton("", PHColors.Gold, PHColors.Ink, 90, 640, () =>
                        PHAds.ShowRewarded(ok => { if (ok) Claim(2); }, "gift_double"));
                    PHConfirm.AdLabel(ad.transform.Find("Yuz"), PHLoc2.F("gift.double2", ClaimShort(t, 2)));
                }
            }
            else Body(PHLoc2.T("gift.tomorrow"), -1180, 60, 32).alignment = TextAnchor.MiddleCenter;
        }

        static string ClaimShort(Day t, int mult) => t.k == 's' ? PHLoc2.F("gift.sugar", t.n * mult) : "+" + (t.n * mult) + " " + NameOf(t.k);
        static string ClaimText(Day t, int mult) => PHLoc2.F("gift.take", ClaimShort(t, mult));

        void Claim(int mult)
        {
            if (!Ready) return;
            int d = Mathf.Clamp(PHSave.giftDay, 0, Days.Length - 1);
            var t = Days[d];
            int n = t.n * mult;
            switch (t.k)
            {
                case 'u': PHSave.bUndo += n; break;
                case 'h': PHSave.bHint += n; break;
                case 'f': PHSave.bStrainer += n; break;
                case 'g': PHSave.bGlass += n; break;
                case 'm': PHSave.bMoves3 += n; break;
                case 'e': PHSave.bStartGlass += n; break;
                default: PHSave.coins += n; break;
            }
            if (Big(d)) { PHSave.bUndo++; PHSave.bHint++; PHSave.bGlass++; PHSave.bStrainer++; }
            PHSave.giftDay = (PHSave.giftDay + 1) % Days.Length;
            PHSave.giftLast = PHSave.Today;
            PHSave.Save();
            PHOlay.Gonder("gift_claim", "day", d + 1, "mult", mult);
            PHAudio.Play("sfx_coin", 0.9f);
            PHToast.Show(ClaimShort(t, mult) + (Big(d) ? "  ·  " + PHLoc2.T("gift.chest") : ""), 2.2f);
            PHApp.I.RefreshHome();
            Close();
        }
    }
}
