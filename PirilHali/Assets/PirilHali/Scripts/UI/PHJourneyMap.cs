using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace PirilHali
{
    // v2.0: Hali yolculugu haritasi. 8 durak (Usak -> Kapalicarsi) alt alta kartlar halinde; ustte Istanbul, altta Rize
    // (yolculuk asagidan yukari). Acik duraga dokununca o duragin bolumleri (PHLevelMap) acilir.
    public class PHJourneyMap : PHModal
    {
        const float PanelW = 880, PanelH = 520, Gap = 70;

        public static void Show()
        {
            var m = Spawn<PHJourneyMap>("Yolculuk");
            m.Build();
        }

        void Build()
        {
            BuildBase(new Vector2(960, 1720), true);
            var close = PHUI.RoundButton(cardBg.transform, "Kapat", "close", 96, PHColors.Cream, PHColors.Ink, () => Close());
            PHUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-72, -72), new Vector2(96, 96));
            var t = Title(PHLoc2.T("map.journey"), -78, 60);
            var sub = Body(PHLoc2.F("map.journeySub", PHJourney.CompletedLevels, PHJourney.EndOf(PHJourney.Count - 1)), -132, 50, 30);
            sub.color = PHColors.InkSoft;

            var view = PHUI.Img(cardBg.transform, "Gorunum", PHArt.Px, new Color(0, 0, 0, 0), true);
            var vrt = view.rectTransform;
            vrt.anchorMin = Vector2.zero; vrt.anchorMax = Vector2.one;
            vrt.offsetMin = new Vector2(40, 40); vrt.offsetMax = new Vector2(-40, -200);
            view.gameObject.AddComponent<RectMask2D>();
            var content = PHUI.Rect(vrt, "Icerik");
            content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0.5f, 1);
            var sr = view.gameObject.AddComponent<ScrollRect>();
            sr.content = content; sr.viewport = vrt; sr.horizontal = false; sr.scrollSensitivity = 40;
            sr.movementType = ScrollRect.MovementType.Clamped;
            sr.decelerationRate = 0.12f;

            int n = PHJourney.Count, cur = PHJourney.CurrentStop;
            // ustte son durak (Kapalicarsi), altta ilk (Usak)
            for (int k = 0; k < n; k++)
            {
                int stop = n - 1 - k;
                float y = -40 - k * (PanelH + Gap);
                Panel(content, stop, y, stop == cur);
                if (k < n - 1) Dots(content, y - PanelH, PHJourney.Reached(stop - 1));
            }
            content.sizeDelta = new Vector2(0, n * (PanelH + Gap) + 40);
            StartCoroutine(ScrollTo(content, vrt, n - 1 - cur));
        }

        void Panel(RectTransform content, int stop, float y, bool current)
        {
            bool unlocked = PHJourney.Unlocked(stop), reached = PHJourney.Reached(stop);
            var frame = PHUI.Img(content, "Durak" + stop, PHArt.Round, current ? PHColors.Gold : (unlocked ? PHColors.GoldDark : PHColors.A(PHColors.InkSoft, 0.45f)), true);
            PHUI.Place(frame.rectTransform, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(PanelW, PanelH), new Vector2(0.5f, 1));
            var btn = frame.gameObject.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;
            btn.onClick.AddListener(() => Pick(stop));

            // sehir resmi (9:16 gorselin ortasi, kartin oranina kirpilir)
            var spr = PHArt.Get(PHJourney.Image(stop));
            var raw = new GameObject("Resim", typeof(RectTransform)).AddComponent<RawImage>();
            raw.transform.SetParent(frame.transform, false);
            PHUI.Stretch(raw.rectTransform, 10, 10, 10, 10);
            raw.raycastTarget = false;
            if (spr != null)
            {
                raw.texture = spr.texture;
                float aspect = (PanelW - 20) / (PanelH - 20);              // kart en/boy
                float vh = Mathf.Clamp01((1080f / aspect) / 1920f);       // dokunun gorunen yuksekligi (0..1)
                raw.uvRect = new Rect(0, 0.5f - vh * 0.5f, 1, vh);
            }
            raw.color = unlocked ? Color.white : new Color(0.35f, 0.35f, 0.38f, 1f);

            // alt bant: ad, bolum araligi, ilerleme
            var band = PHUI.Img(frame.transform, "Bant", PHArt.Px, new Color(0.06f, 0.09f, 0.08f, 0.72f));
            PHUI.Place(band.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 10), new Vector2(PanelW - 20, 132), new Vector2(0.5f, 0));
            var name = PHUI.Txt(band.transform, (stop + 1) + ". " + PHJourney.Name(stop), 46, PHColors.Cream, true, TextAnchor.MiddleLeft);
            PHUI.Place(name.rectTransform, new Vector2(0, 1), new Vector2(30, -12), new Vector2(560, 60), new Vector2(0, 1));
            var range = PHUI.Txt(band.transform, PHLoc2.F("map.range", PHJourney.StartOf(stop), PHJourney.EndOf(stop)), 28, PHColors.A(PHColors.Cream, 0.8f), true, TextAnchor.MiddleRight);
            PHUI.Place(range.rectTransform, new Vector2(1, 1), new Vector2(-30, -14), new Vector2(320, 56), new Vector2(1, 1));
            // ilerleme cubugu
            var bar = PHUI.Img(band.transform, "Cubuk", PHArt.Pill, PHColors.A(PHColors.Cream, 0.22f));
            PHUI.Place(bar.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 22), new Vector2(PanelW - 80, 30), new Vector2(0.5f, 0));
            float p = PHJourney.Progress(stop);
            if (p > 0.001f)
            {
                var fill = PHUI.Img(bar.transform, "Dolu", PHArt.Pill, reached ? PHColors.Green : PHColors.Gold);
                var frt = fill.rectTransform;
                frt.anchorMin = new Vector2(0, 0); frt.anchorMax = new Vector2(Mathf.Max(0.06f, p), 1);
                frt.offsetMin = Vector2.zero; frt.offsetMax = Vector2.zero;
            }

            if (!unlocked)
            {
                var lk = PHUI.Icon(frame.transform, "lock", new Vector2(150, 150), Color.white);
                PHUI.Place(lk.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 70), new Vector2(150, 150));
            }
            else if (reached)
            {
                var ck = PHUI.Img(frame.transform, "Tamam", PHArt.Circle, PHColors.Green);
                PHUI.Place(ck.rectTransform, new Vector2(1, 1), new Vector2(-70, -70), new Vector2(100, 100));
                var ci = PHUI.Icon(ck.transform, "check", new Vector2(70, 70), Color.white);
                ci.rectTransform.anchoredPosition = Vector2.zero;
            }
            if (current && !reached)
            {
                // "Buradasin": Usta portresi + pin
                var pin = PHUI.Icon(frame.transform, "pin", new Vector2(120, 120), Color.white);
                PHUI.Place(pin.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 110), new Vector2(120, 120));
                pin.gameObject.AddComponent<PHMapPulse>();
                var here = PHUI.Img(frame.transform, "Burada", PHArt.Pill, PHColors.Gold);
                PHUI.Place(here.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 20), new Vector2(300, 64));
                var ht = PHUI.Txt(here.transform, PHLoc2.T("map.here"), 32, PHColors.Ink, true);
                PHUI.Stretch(ht.rectTransform, 0, 2, 0, 0);
            }
        }

        void Dots(RectTransform content, float yTop, bool lit)
        {
            for (int i = 0; i < 3; i++)
            {
                var d = PHUI.Img(content, "Nokta", PHArt.Circle, lit ? PHColors.Gold : PHColors.A(PHColors.InkSoft, 0.35f));
                PHUI.Place(d.rectTransform, new Vector2(0.5f, 1), new Vector2(0, yTop - 16 - i * 20), new Vector2(14, 14));
            }
        }

        void Pick(int stop)
        {
            if (!PHJourney.Unlocked(stop)) { PHAudio.Error(); PHToast.Show(PHLoc2.F("map.locked", PHJourney.StartOf(stop))); return; }
            PHAudio.Play("sfx_tap", 0.7f);
            Close(() => PHLevelMap.Show(PHJourney.StartOf(stop), PHJourney.EndOf(stop), PHJourney.Name(stop)));
        }

        IEnumerator ScrollTo(RectTransform content, RectTransform view, int index)
        {
            yield return null;
            float target = index * (PanelH + Gap) - (view.rect.height - PanelH) * 0.5f;
            float max = Mathf.Max(0, content.sizeDelta.y - view.rect.height);
            content.anchoredPosition = new Vector2(0, Mathf.Clamp(target, 0, max));
        }
    }

    // v2.0: Durak kutlamasi: sehir resmi, "X.e vardin!", sehir bilgisi, odul.
    public class PHStopCard : PHModal
    {
        public static void Show(int stop, Action onDone)
        {
            var m = Spawn<PHStopCard>("Durak");
            m.Build(stop, onDone);
        }

        void Build(int stop, Action onDone)
        {
            BuildBase(new Vector2(900, 1500), false);
            var spr = PHArt.Get(PHJourney.Image(stop));
            var raw = new GameObject("Resim", typeof(RectTransform)).AddComponent<RawImage>();
            raw.transform.SetParent(cardBg.transform, false);
            PHUI.Place(raw.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -30), new Vector2(840, 620), new Vector2(0.5f, 1));
            raw.raycastTarget = false;
            if (spr != null) { raw.texture = spr.texture; float vh = (1080f / (840f / 620f)) / 1920f; raw.uvRect = new Rect(0, 0.55f - vh * 0.5f, 1, vh); }
            var usta = PHUsta.Portrait(cardBg.transform, PHUsta.Mood.Cheer, 240);
            PHUI.Place(usta, new Vector2(0.5f, 1), new Vector2(0, -560), new Vector2(240, 240));
            Title(PHLoc2.F("stop.title", PHJourney.NameTo(stop)), -800, 60);
            Body(PHJourney.Fact(stop), -880, 200, 32);
            // odul satiri
            var row = PHUI.Rect(cardBg.transform, "Odul");
            PHUI.Place(row, new Vector2(0.5f, 0), new Vector2(0, 330), new Vector2(760, 110));
            var sg = PHUI.Icon(row, "coin", new Vector2(96, 96), Color.white);
            PHUI.Place(sg.rectTransform, new Vector2(0, 0.5f), new Vector2(60, 0), new Vector2(96, 96));
            var amt = PHUI.Txt(row, "+" + PHJourney.StopBonus, 56, PHColors.Ink, true, TextAnchor.MiddleLeft);
            PHUI.Place(amt.rectTransform, new Vector2(0, 0.5f), new Vector2(120, 0), new Vector2(220, 90), new Vector2(0, 0.5f));
            string[] ic = { "widebrush", "steambomb", "waterplus", "magnet" };
            for (int i = 0; i < ic.Length; i++)
            {
                var b = PHUI.Icon(row, ic[i], new Vector2(84, 84), Color.white);
                PHUI.Place(b.rectTransform, new Vector2(1, 0.5f), new Vector2(-370 + i * 100, 0), new Vector2(84, 84));
                var p1 = PHUI.Txt(b.transform, "+1", 28, PHColors.TeaDark, true);
                PHUI.Place(p1.rectTransform, new Vector2(1, 0), new Vector2(-6, 10), new Vector2(60, 36));
            }
            MainButton(PHLoc2.T("btn.great"), PHColors.Green, PHColors.Cream, 150, 560, () => Close(onDone));
            PHAudio.Win();
            PHFx.I.Confetti(new Vector3(0, 6, 0), 8, 60);
        }
    }
}
