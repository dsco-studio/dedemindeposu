using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace PirilHali
{
    // Siparis defteri (20 Ara 2026, Cay'in sehir yolculugu yerine): 8 musteri, ustten asagi sirayla.
    // Her satir defter sayfasindan bir fis: portre, ad, siparis, kisa hikaye, halı sayaci ve durum damgasi.
    // Acik siparise dokununca o siparisin camasir ipi (PHLevelMap) acilir.
    public class PHJourneyMap : PHModal
    {
        const float RowW = 900, RowH = 300, Gap = 34;

        public static void Show()
        {
            var m = Spawn<PHJourneyMap>("SiparisDefteri");
            m.Build();
        }

        void Build()
        {
            BuildBase(new Vector2(980, 1740), true);
            var close = PHUI.RoundButton(cardBg.transform, "Kapat", "close", 92, PHColors.Cream, PHColors.Ink, () => Close());
            PHUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-72, -72), new Vector2(92, 92));
            var book = PHUI.Icon(cardBg.transform, "book", new Vector2(110, 110), Color.white);
            PHUI.Place(book.rectTransform, new Vector2(0, 1), new Vector2(110, -88), new Vector2(110, 110));
            var t = PHUI.Txt(cardBg.transform, PHLoc2.T("map.journey"), 56, PHColors.Ink, true, TextAnchor.MiddleLeft);
            PHUI.Place(t.rectTransform, new Vector2(0, 1), new Vector2(190, -54), new Vector2(620, 70), new Vector2(0, 1));
            var sub = PHUI.Txt(cardBg.transform, PHLoc2.F("map.journeySub", Mathf.Min(PHJourney.CompletedLevels, PHJourney.EndOf(PHJourney.Count - 1)), PHJourney.EndOf(PHJourney.Count - 1)), 30, PHColors.InkSoft, true, TextAnchor.MiddleLeft);
            PHUI.Place(sub.rectTransform, new Vector2(0, 1), new Vector2(192, -122), new Vector2(620, 44), new Vector2(0, 1));

            var view = PHUI.Img(cardBg.transform, "Gorunum", PHArt.Px, new Color(0, 0, 0, 0), true);
            var vrt = view.rectTransform;
            vrt.anchorMin = Vector2.zero; vrt.anchorMax = Vector2.one;
            vrt.offsetMin = new Vector2(30, 40); vrt.offsetMax = new Vector2(-30, -190);
            view.gameObject.AddComponent<RectMask2D>();
            var content = PHUI.Rect(vrt, "Icerik");
            content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0.5f, 1);
            var sr = view.gameObject.AddComponent<ScrollRect>();
            sr.content = content; sr.viewport = vrt; sr.horizontal = false; sr.scrollSensitivity = 40;
            sr.movementType = ScrollRect.MovementType.Clamped;
            sr.decelerationRate = 0.12f;

            int n = PHJourney.Count, cur = PHJourney.CurrentStop;
            for (int stop = 0; stop < n; stop++)
                Row(content, stop, -20 - stop * (RowH + Gap), stop == cur);
            content.sizeDelta = new Vector2(0, n * (RowH + Gap) + 30);
            StartCoroutine(ScrollTo(content, vrt, cur));
        }

        void Row(RectTransform content, int stop, float y, bool current)
        {
            bool unlocked = PHJourney.Unlocked(stop), reached = PHJourney.Reached(stop);
            var holder = PHUI.Rect(content, "Siparis" + stop);
            PHUI.Place(holder, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(RowW, RowH), new Vector2(0.5f, 1));
            holder.localRotation = Quaternion.Euler(0, 0, stop % 2 == 0 ? -0.8f : 0.8f);
            var paper = PHUI.Img(holder, "Fis", PHArt.CardBg, current ? Color.white : unlocked ? PHColors.Cream : PHColors.CreamDark, true);
            PHUI.Stretch(paper.rectTransform);
            var brd = PHUI.Img(paper.transform, "Dikis", PHArt.CardBorder, current ? PHColors.Green : PHColors.A(PHColors.Wood, unlocked ? 0.7f : 0.35f));
            PHUI.Stretch(brd.rectTransform);
            var btn = holder.gameObject.AddComponent<Button>();
            btn.targetGraphic = paper; btn.transition = Selectable.Transition.None;
            btn.onClick.AddListener(() => Pick(stop));

            // portre
            var face = PHUI.Img(paper.transform, "Portre", PHArt.Circle, unlocked ? PHColors.CreamDark : PHColors.A(PHColors.InkSoft, 0.35f));
            PHUI.Place(face.rectTransform, new Vector2(0, 0.5f), new Vector2(140, 0), new Vector2(210, 210));
            face.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            var img = PHUI.Img(face.transform, "Musteri", PHArt.Get(PHJourney.Image(stop)), unlocked ? Color.white : new Color(0.3f, 0.33f, 0.36f, 1f));
            img.preserveAspect = true;
            PHUI.Place(img.rectTransform, new Vector2(0.5f, 0), new Vector2(0, -4), new Vector2(222, 222), new Vector2(0.5f, 0));
            var ring = PHUI.Img(paper.transform, "Halka", PHArt.Ring, current ? PHColors.Green : PHColors.Tea);
            PHUI.Place(ring.rectTransform, new Vector2(0, 0.5f), new Vector2(140, 0), new Vector2(222, 222));

            var num = PHUI.Txt(paper.transform, PHLoc2.F("home.stop", stop + 1, PHJourney.Count), 24, PHColors.TeaDark, true, TextAnchor.MiddleLeft);
            PHUI.Place(num.rectTransform, new Vector2(0, 1), new Vector2(270, -26), new Vector2(560, 32), new Vector2(0, 1));
            var name = PHUI.Txt(paper.transform, unlocked ? PHJourney.Name(stop) : "? ? ?", 42, PHColors.Ink, true, TextAnchor.MiddleLeft);
            PHUI.Place(name.rectTransform, new Vector2(0, 1), new Vector2(270, -56), new Vector2(560, 54), new Vector2(0, 1));
            PHUI.Fit(name, 28);
            var ord = PHUI.Txt(paper.transform, PHJourney.Order(stop), 30, PHColors.InkSoft, true, TextAnchor.MiddleLeft);
            PHUI.Place(ord.rectTransform, new Vector2(0, 1), new Vector2(270, -110), new Vector2(560, 42), new Vector2(0, 1));
            PHUI.Fit(ord, 22);
            if (current)
            {
                var story = PHUI.Fit(PHUI.Txt(paper.transform, PHJourney.Fact(stop), 24, PHColors.InkSoft, false, TextAnchor.UpperLeft), 15);
                PHUI.Place(story.rectTransform, new Vector2(0, 1), new Vector2(270, -156), new Vector2(404, 74), new Vector2(0, 1));
                PHUI.Fit(story, 14);
            }
            // sayac
            int a0 = PHJourney.StartOf(stop), b0 = PHJourney.EndOf(stop);
            int doneHere = Mathf.Clamp(PHJourney.CompletedLevels - a0 + 1, 0, b0 - a0 + 1);
            var bar = PHUI.Img(paper.transform, "Cubuk", PHArt.Pill, PHColors.A(PHColors.InkSoft, 0.18f));
            PHUI.Place(bar.rectTransform, new Vector2(0, 0), new Vector2(270, 26), new Vector2(380, 46), new Vector2(0, 0));
            float p = PHJourney.Progress(stop);
            if (p > 0.001f)
            {
                var fill = PHUI.Img(bar.transform, "Dolu", PHArt.Pill, reached ? PHColors.Green : PHColors.Gold);
                var frt = fill.rectTransform;
                frt.anchorMin = Vector2.zero; frt.anchorMax = new Vector2(Mathf.Max(0.08f, p), 1);
                frt.offsetMin = new Vector2(3, 3); frt.offsetMax = new Vector2(-3, -3);
            }
            var cnt = PHUI.Txt(bar.transform, PHLoc2.F("order.rugs", doneHere, b0 - a0 + 1), 26, PHColors.Ink, true);
            PHUI.Stretch(cnt.rectTransform, 0, 2, 0, 0);

            // durum damgasi (sag)
            if (reached) Stamp(paper.transform, PHLoc2.T("order.done"), PHColors.Green, -14f);
            else if (current) Stamp(paper.transform, PHLoc2.T("map.here"), PHColors.Tea, 10f);
            else if (!unlocked)
            {
                var lk = PHUI.Icon(paper.transform, "lock", new Vector2(96, 96), Color.white);
                PHUI.Place(lk.rectTransform, new Vector2(1, 0.5f), new Vector2(-100, 0), new Vector2(96, 96));
            }
        }

        // Turkce/Azerice buyuk harf (i -> İ)
        public static string Upper(string s) => (PHLoc.Turkic ? s.Replace('i', 'İ').Replace('ı', 'I') : s).ToUpperInvariant();

        // yuvarlak murekkep damgasi
        static void Stamp(Transform parent, string text, Color c, float rot)
        {
            var s = PHUI.Img(parent, "Damga", PHArt.Ring, PHColors.A(c, 0.85f));
            PHUI.Place(s.rectTransform, new Vector2(1, 0), new Vector2(-104, 104), new Vector2(170, 170));
            s.rectTransform.localRotation = Quaternion.Euler(0, 0, rot);
            var t = PHUI.Txt(s.transform, Upper(text), 26, c, true);
            PHUI.Stretch(t.rectTransform, 22, 0, 22, 0);
            PHUI.Fit(t, 16);
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
        }

        void Pick(int stop)
        {
            if (!PHJourney.Unlocked(stop)) { PHAudio.Error(); PHToast.Show(PHLoc2.F("map.locked", PHJourney.StartOf(stop))); return; }
            PHAudio.Play("sfx_tap", 0.7f);
            Close(() => PHLevelMap.Show(PHJourney.StartOf(stop), PHJourney.EndOf(stop), PHJourney.Name(stop) + " · " + PHJourney.Order(stop)));
        }

        IEnumerator ScrollTo(RectTransform content, RectTransform view, int index)
        {
            yield return null;
            float target = index * (RowH + Gap) - (view.rect.height - RowH) * 0.4f;
            float max = Mathf.Max(0, content.sizeDelta.y - view.rect.height);
            content.anchoredPosition = new Vector2(0, Mathf.Clamp(target, 0, max));
        }
    }

    // Siparis teslim kutlamasi: musteri portresi, "X cok mutlu!", hikaye, odul.
    public class PHStopCard : PHModal
    {
        public static void Show(int stop, Action onDone)
        {
            var m = Spawn<PHStopCard>("Teslim");
            m.Build(stop, onDone);
        }

        void Build(int stop, Action onDone)
        {
            BuildBase(new Vector2(900, 1380), false);
            var rays = PHUI.Img(cardBg.transform, "Isinlar", PHArt.Get("fx_rays"), new Color(0.75f, 0.95f, 1f, 0.6f));
            PHUI.Place(rays.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -250), new Vector2(760, 760));
            if (!PHSave.reduceMotion) rays.gameObject.AddComponent<PHSpin>();
            var face = PHUI.Img(cardBg.transform, "Portre", PHArt.Circle, PHColors.CreamDark);
            PHUI.Place(face.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -250), new Vector2(360, 360));
            face.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            var img = PHUI.Img(face.transform, "Musteri", PHArt.Get(PHJourney.Image(stop)), Color.white);
            img.preserveAspect = true;
            PHUI.Place(img.rectTransform, new Vector2(0.5f, 0), new Vector2(0, -6), new Vector2(380, 380), new Vector2(0.5f, 0));
            var ring = PHUI.Img(cardBg.transform, "Halka", PHArt.Get("portrait_ring"), Color.white);
            ring.preserveAspect = true;
            PHUI.Place(ring.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -250), new Vector2(470, 470));
            StartCoroutine(PHAnim.Pop(face.transform, 0.5f, 0.2f));
            // damga
            var st = PHUI.Img(cardBg.transform, "Damga", PHArt.Ring, PHColors.Green);
            PHUI.Place(st.rectTransform, new Vector2(0.5f, 1), new Vector2(250, -360), new Vector2(210, 210));
            st.rectTransform.localRotation = Quaternion.Euler(0, 0, -16f);
            var stt = PHUI.Txt(st.transform, PHJourneyMap.Upper(PHLoc2.T("order.done")), 30, PHColors.Green, true);
            PHUI.Stretch(stt.rectTransform, 22, 0, 22, 0); PHUI.Fit(stt, 16);
            StartCoroutine(PHAnim.Pop(st.transform, 0.45f, 0.7f));

            Title(PHLoc2.F("stop.title", PHJourney.Name(stop)), -560, 56);
            var ord = Body(PHJourney.Order(stop), -630, 50, 34);
            ord.color = PHColors.TeaDark; ord.fontStyle = FontStyle.Bold;
            Body(PHJourney.Fact(stop), -690, 150, 30);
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
