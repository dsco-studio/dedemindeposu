using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace PirilHali
{
    // Bolum haritasi: 150 bolum, 5 sutun. Bitenler yildizlariyla, siradaki yesil ve nabiz atar, ilerisi kilitli.
    // Biten bolume dokununca tekrar oynanir (ilerleme degismez; yalnizca yeni yildizlar odullendirilir).
    public class PHLevelMap : PHModal
    {
        RectTransform current;
        int from = 1, to;                 // v2.0: duragin bolum araligi
        string cityTitle;

        public static void Show() => Show(1, 0, null);

        public static void Show(int from, int to, string title)
        {
            var m = Spawn<PHLevelMap>("Bolumler");
            m.from = Mathf.Max(1, from); m.to = to; m.cityTitle = title;
            m.Build();
        }

        void Build()
        {
            BuildBase(new Vector2(900, 1560), true);
            var badge = PHUI.Img(cardBg.transform, "Rozet", PHArt.Circle, PHColors.Night);
            PHUI.Place(badge.rectTransform, new Vector2(0.5f, 1), new Vector2(0, 10), new Vector2(240, 240));
            PHUI.GoldRing(badge.transform);
            var bi = PHUI.Icon(badge.transform, "map", new Vector2(118, 118), PHColors.Gold);
            bi.rectTransform.anchoredPosition = new Vector2(0, 2);
            StartCoroutine(PHAnim.Pop(badge.transform, 0.5f, 0.3f));
            var close = PHUI.RoundButton(cardBg.transform, "Kapat", "close", 92, PHColors.CreamDark, PHColors.Ink, () => Close());
            PHUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-70, -70), new Vector2(92, 92));

            // toplam yildiz
            var pill = PHUI.Img(cardBg.transform, "Yildiz", PHArt.Pill, PHColors.CreamDark);
            PHUI.Place(pill.rectTransform, new Vector2(0, 1), new Vector2(160, -86), new Vector2(220, 80));
            var si = PHUI.Icon(pill.transform, "star", new Vector2(54, 54), PHColors.Gold);
            PHUI.Place(si.rectTransform, new Vector2(0, 0.5f), new Vector2(40, 2), new Vector2(54, 54));
            var st = PHUI.Txt(pill.transform, PHSave.TotalStars() + "/" + PHLevels.Count * 3, 30, PHColors.Ink, true);
            PHUI.Stretch(st.rectTransform, 64, 2, 8, 0);

            Title(string.IsNullOrEmpty(cityTitle) ? PHLoc.T("map.title") : cityTitle, -170, 62);
            Body(PHLoc.T("map.sub"), -222, 50, 30).alignment = TextAnchor.MiddleCenter;

            // durak gorseli (kaydirilmaz) + uzerinde kivrilan bolum yolu (asagidan yukari)
            var frame = PHUI.Img(cardBg.transform, "Cerceve", PHArt.Round, PHColors.GoldDark);
            var frt = frame.rectTransform;
            frt.anchorMin = Vector2.zero; frt.anchorMax = Vector2.one;
            frt.offsetMin = new Vector2(18, 18); frt.offsetMax = new Vector2(-18, -278);
            var view = PHUI.Img(frt, "Gorunum", PHArt.Round, Color.white, true);
            var vrt = view.rectTransform;
            PHUI.Stretch(vrt, 6, 6, 6, 6);
            view.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            int stop = PHJourney.StopOf(Mathf.Max(1, from));
            var bgSpr = PHArt.Get(PHJourney.Image(stop));
            if (bgSpr != null)
            {
                var bg = PHUI.Img(vrt, "Manzara", bgSpr, new Color(0.93f, 0.93f, 0.93f, 1));
                var bgrt = bg.rectTransform;
                bgrt.anchorMin = bgrt.anchorMax = new Vector2(0.5f, 0.5f);
                var fit = bg.gameObject.AddComponent<AspectRatioFitter>();
                fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                fit.aspectRatio = bgSpr.rect.width / bgSpr.rect.height;
            }
            // kenarlarda hafif karartma: yazilar ve dugumler resmin ustunde okunur kalsin
            var veil = PHUI.Img(vrt, "Ortu", PHArt.Px, new Color(0.08f, 0.05f, 0.03f, 0.18f));
            PHUI.Stretch(veil.rectTransform);

            var content = PHUI.Rect(vrt, "Icerik");
            content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0.5f, 1);
            var sr = view.gameObject.AddComponent<ScrollRect>();
            sr.content = content; sr.viewport = vrt; sr.horizontal = false; sr.scrollSensitivity = 40;
            sr.movementType = ScrollRect.MovementType.Clamped;
            sr.decelerationRate = 0.12f;

            int n = to > 0 ? Mathf.Min(to, PHLevels.Count) : PHLevels.Count;
            int done = Mathf.Min(PHSave.level - 1, n);
            int cnt = Mathf.Max(1, n - from + 1);
            float h = cnt * Step + PadTop + PadBottom;
            content.sizeDelta = new Vector2(0, h);

            // once yol noktalari (dugumlerin altinda kalsin)
            var dots = PHUI.Rect(content, "Yol");
            PHUI.Stretch(dots);
            for (int i = from; i < n; i++)
            {
                Vector2 p0 = NodePos(i - from, h), p1 = NodePos(i - from + 1, h);
                bool walked = i + 1 <= done + 1;
                for (int k = 1; k <= 3; k++)
                {
                    var q = Vector2.Lerp(p0, p1, k / 4f);
                    var sh = PHUI.Img(dots, "G", PHArt.Circle, new Color(0.1f, 0.05f, 0.02f, 0.45f));
                    PHUI.Place(sh.rectTransform, new Vector2(0.5f, 1), q + new Vector2(0, -3), new Vector2(26, 26));
                    var dt = PHUI.Img(dots, "N", PHArt.Circle, walked ? PHColors.Gold : PHColors.A(PHColors.Cream, 0.92f));
                    PHUI.Place(dt.rectTransform, new Vector2(0.5f, 1), q, new Vector2(20, 20));
                }
            }
            for (int i = from; i <= n; i++)
                Cell1(content, i, NodePos(i - from, h), i <= done, i == done + 1);

            var foot = PHUI.Txt(content, PHLoc2.T("map.master"), 28, PHColors.Cream);
            foot.gameObject.AddComponent<Shadow>().effectColor = new Color(0, 0, 0, 0.7f);
            PHUI.Place(foot.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -48), new Vector2(760, 70));
            StartCoroutine(ScrollToCurrent(content, vrt, Mathf.Clamp(done + 1 - from, 0, cnt - 1), h));
        }

        const float Step = 150, PadTop = 150, PadBottom = 130, Swing = 250;

        // k. dugumun konumu: alttan baslar, yukari dogru yilan gibi kivrilir
        static Vector2 NodePos(int k, float h)
        {
            float y = -(h - PadBottom - k * Step);
            float x = Mathf.Sin(k * Mathf.PI / 3f) * Swing;   // duzenli S: 0, +, +, 0, -, -
            return new Vector2(x, y);
        }

        void Cell1(RectTransform content, int i, Vector2 pos, bool finished, bool isNext)
        {
            var d = PHLevels.Get(i);
            bool hard = PHLevels.IsHard(d), vhard = PHLevels.IsVeryHard(d);
            bool locked = !finished && !isNext;
            const float S = 124;            // dairenin capi
            const float L = S * 1.3f;       // gorsel tuvali (daire tam ortada, kilit/sus payi)
            // yapay zeka madalyon dugumleri: krem (gecilmis), altin (3 yildiz), yesil (siradaki),
            // kirmizi/bordo (zor/cok zor), tas (kilitli)
            string kind = locked ? "locked" : isNext ? "green" : vhard ? "vhard" : hard ? "red" : "cream";
            if (finished && !hard && PHSave.StarsOf(i) >= 3) kind = "gold";
            var shd = PHUI.Img(content, "G" + i, PHArt.Circle, new Color(0.08f, 0.04f, 0.02f, 0.38f));
            PHUI.Place(shd.rectTransform, new Vector2(0.5f, 1), pos + new Vector2(0, -S * 0.42f), new Vector2(S * 0.95f, S * 0.32f));
            var b = PHUI.Btn(content, "B" + i, new Vector2(L, L), Color.white, () => Pick(i, locked), PHArt.Node(kind), false);
            var rt = (RectTransform)b.transform;
            PHUI.Place(rt, new Vector2(0.5f, 1), pos, new Vector2(L, L));
            var faceT = b.transform.Find("Yuz");
            faceT.GetComponent<Image>().preserveAspect = true;
            bool light = kind == "cream" || kind == "gold";
            var t = PHUI.Txt(faceT, i.ToString(), i >= 100 ? 40 : 48, light ? PHColors.Ink : PHColors.Cream, true);
            t.alignment = TextAnchor.MiddleCenter;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            PHUI.Place(t.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, kind == "locked" ? 8 : 0), new Vector2(S, S * 0.6f));
            if (!light)
            {
                var ol = t.gameObject.AddComponent<Outline>();
                ol.effectColor = new Color(0.1f, 0.03f, 0.01f, 0.75f);
                ol.effectDistance = new Vector2(2, -2);
            }
            if (kind == "locked") t.color = PHColors.A(PHColors.Cream, 0.9f);
            // zor bolum: dairenin alt kenarinda kucuk kirmizi serit
            if (hard && !locked)
            {
                var hb = PHUI.Img(faceT, "Zor", PHArt.Pill, vhard ? PHColors.TeaDark : PHColors.Tea);
                PHUI.Place(hb.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -S * 0.5f), new Vector2(78, 30));
                var ht = PHUI.Txt(hb.transform, vhard ? "!!" : "!", 24, PHColors.Cream, true);
                PHUI.Stretch(ht.rectTransform);
            }
            // yeni mekanik isareti: dairenin sag ust kenari
            string mech = d.tag == "intro_hidden" ? "question" : d.tag == "intro_mix" ? "tea" : d.tag == "intro_sugar" ? "sugar" : d.tag == "intro_lid" ? "lid" : null;
            if (mech != null)
            {
                var mb = PHUI.Img(faceT, "Mekanik", PHArt.Circle, PHColors.Night);
                PHUI.Place(mb.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(S * 0.38f, S * 0.38f), new Vector2(50, 50));
                PHUI.Stretch(PHUI.Img(mb.transform, "H", PHArt.Ring, PHColors.Gold).rectTransform);
                var mi = PHUI.Icon(mb.transform, mech, new Vector2(32, 32), mech == "sugar" ? Color.white : PHColors.Gold);
                mi.rectTransform.anchoredPosition = Vector2.zero;
            }
            // yildizlar: dugumun ustunde yay
            if (finished)
            {
                int s = PHSave.StarsOf(i);
                for (int k = 0; k < 3; k++)
                {
                    var si = PHUI.Icon(content, "star", new Vector2(40, 40), k < s ? PHColors.Gold : PHColors.A(PHColors.Cream, 0.55f));
                    PHUI.Place(si.rectTransform, new Vector2(0.5f, 1), pos + new Vector2((k - 1) * 38, 62 + (k == 1 ? 8 : 0)), new Vector2(40, 40));
                }
            }
            if (isNext)
            {
                current = rt;
                rt.gameObject.AddComponent<PHMapPulse>();
                // Usta siradaki bolumun yaninda bekler
                var u = PHUsta.Portrait(content, PHUsta.Mood.Smile, 96);
                float side = pos.x > 0 ? -1 : 1;
                PHUI.Place(u, new Vector2(0.5f, 1), pos + new Vector2(side * 140, 0), new Vector2(96, 96));
            }
        }

        void Pick(int i, bool locked)
        {
            if (locked) { PHAudio.Error(); return; }
            Close(() => PHApp.I.PlayLevel(i));
        }

        IEnumerator ScrollToCurrent(RectTransform content, RectTransform view, int k, float h)
        {
            yield return null;
            float nodeTop = -NodePos(k, h).y;
            float target = nodeTop - view.rect.height * 0.55f;
            float max = Mathf.Max(0, h - view.rect.height);
            content.anchoredPosition = new Vector2(0, Mathf.Clamp(target, 0, max));
        }
    }

    // siradaki bolum butonu: yavas nabiz
    public class PHMapPulse : MonoBehaviour
    {
        void Update()
        {
            float s = 1f + 0.06f * Mathf.Sin(Time.unscaledTime * 3.2f);
            transform.localScale = new Vector3(s, s, 1);
        }
    }
}
