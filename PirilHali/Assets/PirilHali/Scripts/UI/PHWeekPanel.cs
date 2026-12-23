using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace PirilHali
{
    // v2.1 Haftanin Dev Halisi penceresi: camurlu dev hali, yildizlarla acilan parcalar, uc odul
    public class PHWeekPanel : PHModal
    {
        public static void Show()
        {
            var m = Spawn<PHWeekPanel>("DevHali");
            m.Build();
        }

        const float W = 520, H = 650;
        Image[] kir; RectTransform oduller, dolu; Text sayi;

        void Build()
        {
            BuildBase(new Vector2(940, 1500), true);
            var close = PHUI.RoundButton(cardBg.transform, "Kapat", "close", 92, PHColors.CreamDark, PHColors.Ink, () => Close());
            PHUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-70, -70), new Vector2(92, 92));
            var t = Title(PHLoc2.T("wr.title"), -92, 56);
            t.rectTransform.sizeDelta = new Vector2(660, 74); PHUI.Fit(t, 34);
            Body(PHLoc2.T("wr.body"), -140, 90, 32).alignment = TextAnchor.UpperCenter;
            var kalan = PHUI.Txt(cardBg.transform, PHWeekRug.DaysLeft <= 1 ? PHLoc2.T("wr.last") : PHLoc2.F("wr.left", PHWeekRug.DaysLeft), 30, PHColors.TeaDark, true);
            PHUI.Place(kalan.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -252), new Vector2(760, 44));

            // hali: golge + desen + kir parcalari
            var alan = PHUI.Rect(cardBg.transform, "Hali");
            PHUI.Place(alan, new Vector2(0.5f, 1), new Vector2(0, -290 - H / 2f), new Vector2(W, H));
            var sh = PHUI.Img(alan, "Golge", PHArt.Shadow, new Color(0, 0, 0, 0.35f));
            PHUI.Stretch(sh.rectTransform, -28, -40, -28, -18);
            var im = PHUI.Img(alan, "Desen", PHArt.Get("Carpets/" + PHCarpetArt.Name(PHWeekRug.Rug)), Color.white);
            PHUI.Stretch(im.rectTransform);
            var orta = PHUI.Rect(alan, "Kir"); PHUI.Stretch(orta, 6, 6, 6, 6);
            orta.gameObject.AddComponent<RectMask2D>();
            float cw = (W - 12) / PHWeekRug.Cols, ch = (H - 12) / PHWeekRug.Rows;
            kir = new Image[PHWeekRug.Need];
            var rng = new System.Random(PHSave.wkKey * 31 + 5);
            for (int i = 0; i < kir.Length; i++)
            {
                int c = i % PHWeekRug.Cols, r = i / PHWeekRug.Cols;
                // duz bir ortu + ustunde yumusak camur lekesi (kenarlar dogal gorunsun)
                float k = 0.85f + 0.3f * (float)rng.NextDouble();
                var zemin = PHUI.Img(orta, "K" + i, PHArt.Px, new Color(0.40f, 0.30f, 0.20f, 0.80f));
                PHUI.Place(zemin.rectTransform, new Vector2(0, 1), new Vector2((c + 0.5f) * cw, -(r + 0.5f) * ch), new Vector2(cw + 1, ch + 1));
                var leke = PHUI.Img(zemin.transform, "L", PHArt.Get("fx_soft"), new Color(0.24f * k, 0.17f * k, 0.10f * k, 0.75f));
                PHUI.Place(leke.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(((float)rng.NextDouble() - 0.5f) * 30, ((float)rng.NextDouble() - 0.5f) * 30), new Vector2(cw * 1.35f, ch * 1.35f));
                kir[i] = zemin;
            }
            var sira = PHWeekRug.Order();
            int gor = PHWeekRug.Seen, tem = PHWeekRug.Clean;
            for (int i = 0; i < gor; i++) kir[sira[i]].gameObject.SetActive(false);
            if (tem > gor) StartCoroutine(Yika(sira, gor, tem));

            // ilerleme cubugu
            var bar = PHUI.Img(cardBg.transform, "Cubuk", PHArt.Pill, PHColors.CreamDark);
            PHUI.Place(bar.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -290 - H - 56), new Vector2(760, 58));
            var f = PHUI.Img(bar.transform, "Dolu", PHArt.Pill, PHColors.Green);
            dolu = f.rectTransform; dolu.anchorMin = Vector2.zero; dolu.offsetMin = new Vector2(4, 4); dolu.offsetMax = new Vector2(-4, -4);
            sayi = PHUI.Txt(bar.transform, "", 32, PHColors.Ink, true);
            PHUI.Stretch(sayi.rectTransform, 0, 2, 0, 0);
            Cubuk(gor);

            oduller = PHUI.Rect(cardBg.transform, "Oduller");
            PHUI.Place(oduller, new Vector2(0.5f, 0), new Vector2(0, 64), new Vector2(860, 340), new Vector2(0.5f, 0));
            Oduller();
            PHWeekRug.MarkSeen();
            PHApp.I.RefreshHome();
        }

        void Cubuk(int n)
        {
            dolu.anchorMax = new Vector2(Mathf.Max(0.07f, (float)n / PHWeekRug.Need), 1);
            dolu.GetComponent<Image>().enabled = n > 0;
            sayi.text = n >= PHWeekRug.Need ? PHLoc2.T("wr.done") : n + " / " + PHWeekRug.Need;
            PHUI.Fit(sayi, 20);
        }

        IEnumerator Yika(int[] sira, int bas, int son)
        {
            yield return PHTime.Wait(0.55f);
            float ara = Mathf.Clamp(1.6f / (son - bas), 0.06f, 0.22f);
            for (int i = bas; i < son; i++)
            {
                var k = kir[sira[i]];
                if (k == null) yield break;
                StartCoroutine(Ac(k));
                Cubuk(i + 1);
                PHAudio.Play("sfx_select", 0.5f, 0f, 1f + 0.02f * (i - bas));
                yield return PHTime.Wait(ara);
            }
            if (son >= PHWeekRug.Need) PHAudio.Win();
        }

        IEnumerator Ac(Image k)
        {
            var g = PHUI.Group(k.gameObject);
            var ps = PHUI.Img(k.transform.parent, "Parilti", PHArt.Get("fx_sparkle"), new Color(1, 1, 1, 0));
            ps.rectTransform.anchorMin = ps.rectTransform.anchorMax = new Vector2(0, 1);
            ps.rectTransform.anchoredPosition = k.rectTransform.anchoredPosition; ps.rectTransform.sizeDelta = new Vector2(110, 110);
            yield return PHAnim.Run(0.4f, t => { if (g != null) g.alpha = 1f - t; if (ps != null) { ps.color = new Color(1, 1, 1, Mathf.Sin(t * Mathf.PI)); ps.transform.localScale = Vector3.one * (0.6f + 0.6f * t); } });
            if (k != null) k.gameObject.SetActive(false);
            if (ps != null) Destroy(ps.gameObject);
        }

        void Oduller()
        {
            for (int i = oduller.childCount - 1; i >= 0; i--) Destroy(oduller.GetChild(i).gameObject);
            for (int i = 0; i < PHWeekRug.Steps.Length; i++)
            {
                int k = i; bool al = PHWeekRug.Claimed(i), hazir = PHWeekRug.Ready(i), son = i == PHWeekRug.Steps.Length - 1;
                var c = PHUI.Img(oduller, "Odul" + i, PHArt.Round, hazir ? PHColors.A(PHColors.Gold, 0.55f) : PHColors.A(PHColors.CreamDark, 0.8f));
                PHUI.Place(c.rectTransform, new Vector2(0.5f, 0.5f), new Vector2((i - 1) * 288, 0), new Vector2(272, 330));
                // esik: yildiz + sayi
                var kutu = PHUI.Rect(c.transform, "Esik"); PHUI.Place(kutu, new Vector2(0.5f, 1), new Vector2(0, -44), new Vector2(240, 60));
                PHUI.IconRow(kutu, 50, PHColors.Ink, "@star", PHWeekRug.Steps[i].ToString());
                var ic = PHUI.Icon(c.transform, son ? "chest" : i == 0 ? "coin" : "purse", new Vector2(110, 110), Color.white);
                PHUI.Place(ic.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 22), new Vector2(110, 110));
                if (al)
                {
                    var ok = PHUI.Img(c.transform, "Onay", PHArt.Circle, PHColors.Green);
                    PHUI.Place(ok.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 62), new Vector2(84, 84));
                    var ck = PHUI.Icon(ok.transform, "check", new Vector2(52, 52), PHColors.Cream); ck.rectTransform.anchoredPosition = Vector2.zero;
                }
                else
                {
                    var b = PHUI.Btn(c.transform, "Al", new Vector2(236, 100), hazir ? PHColors.Green : PHColors.Cream, () => Al(k), null, hazir);
                    PHUI.Place((RectTransform)b.transform, new Vector2(0.5f, 0), new Vector2(0, 62), new Vector2(236, 100));
                    PHUI.IconRow(b.transform.Find("Yuz"), 50, hazir ? PHColors.Cream : PHColors.InkSoft, "@coin", "+" + PHWeekRug.Coins[i]);
                    b.interactable = hazir;
                    if (hazir) StartCoroutine(Nabiz(b.transform));
                }
            }
        }

        IEnumerator Nabiz(Transform t) { while (t != null) { yield return PHAnim.Punch(t, 0.05f, 0.5f); yield return PHTime.Wait(0.9f); } }

        void Al(int i)
        {
            if (PHWeekRug.Claim(i) <= 0) return;
            if (i == PHWeekRug.Steps.Length - 1) PHAudio.Win(); else PHAudio.Play("sfx_coin", 0.9f);
            PHHaptics.Play(PHHaptics.Kind.Success);
            PHApp.I.RefreshHome();
            PHAchievements.Check();
            Oduller();
        }
    }

    // v2.1 dil secimi: dilin kendi adiyla liste
    public class PHDilPanel : PHModal
    {
        public static void Show(bool fromGame)
        {
            var m = Spawn<PHDilPanel>("Diller");
            m.Build(fromGame);
        }

        void Build(bool fromGame)
        {
            int n = PHLoc.Langs.Length, satir = (n + 1) / 2;
            BuildBase(new Vector2(880, 250 + satir * 146), true);
            Title(PHLoc.T("set.lang"), -84, 60);
            var close = PHUI.RoundButton(cardBg.transform, "Kapat", "close", 92, PHColors.CreamDark, PHColors.Ink, () => Close(() => PHSettings.Show(fromGame)));
            PHUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-70, -70), new Vector2(92, 92));
            for (int i = 0; i < n; i++)
            {
                string kod = PHLoc.Langs[i]; bool secili = PHSave.lang == kod;
                var b = PHUI.Btn(cardBg.transform, "Dil_" + kod, new Vector2(372, 122), secili ? PHColors.Green : PHColors.Cream, () =>
                {
                    PHSave.lang = kod;
                    PHSave.Save();
                    PHApp.I.OnLanguageChanged();
                    Close(() => PHSettings.Show(fromGame));
                });
                PHUI.Place((RectTransform)b.transform, new Vector2(0.5f, 1), new Vector2(i % 2 == 0 ? -196 : 196, -230 - (i / 2) * 146), new Vector2(372, 122));
                PHUI.Label(b, PHLoc.LangNames[i], 38, secili ? PHColors.Cream : PHColors.Ink);
            }
        }
    }
}
