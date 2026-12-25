using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PirilHali
{
    // Rozetler (basarimlar): cihazda tutulur, kazanilinca seker odulu + ust bant bildirimi.
    // v1.2: Game Center'a "pirilhali.ach.<id>" kimligiyle gonderilir (PHGameCenter.Sync).
    public static class PHAchievements
    {
        public class Ach
        {
            public string id;
            public string icon;
            public int reward;
            public Func<bool> done;
            public Func<float> progress;      // 0..1 (panelde ilerleme cubugu)
            public string Title => PHLoc2.T("ach." + id + ".t");
            public string Desc => PHLoc2.T("ach." + id + ".d");
        }

        static int Completed => Mathf.Min(PHSave.level - 1, PHLevels.Count);
        static int Perfect()
        {
            int n = 0;
            foreach (var c in PHSave.stars) if (c == '3') n++;
            return n;
        }
        static int OwnedCount() => PHCollection.OwnedCount;
        static int AlbumCount() { int n = 0; for (int i = 0; i < PHCarpetArt.Count; i++) if ((PHSave.album & (1 << i)) != 0) n++; return n; }
        static float R(float v, float max) => Mathf.Clamp01(v / max);

        // v2.0 Piril Hali rozetleri (oyun ici; Game Center yok)
        public static readonly Ach[] All =
        {
            new Ach { id = "first",   icon = "brush",      reward = 20,  done = () => Completed >= 1,   progress = () => R(Completed, 1) },
            new Ach { id = "l60",     icon = "map",        reward = 60,  done = () => Completed >= 60,  progress = () => R(Completed, 60) },
            new Ach { id = "l120",    icon = "map",        reward = 80,  done = () => Completed >= 120, progress = () => R(Completed, 120) },
            new Ach { id = "l240",    icon = "map",        reward = 120, done = () => Completed >= 240, progress = () => R(Completed, 240) },
            new Ach { id = "l480",    icon = "trophy",     reward = 300, done = () => Completed >= 480, progress = () => R(Completed, 480) },
            new Ach { id = "s100",    icon = "star",       reward = 50,  done = () => PHSave.TotalStars() >= 100, progress = () => R(PHSave.TotalStars(), 100) },
            new Ach { id = "s500",    icon = "star",       reward = 120, done = () => PHSave.TotalStars() >= 500, progress = () => R(PHSave.TotalStars(), 500) },
            new Ach { id = "p25",     icon = "star",       reward = 60,  done = () => Perfect() >= 25, progress = () => R(Perfect(), 25) },
            new Ach { id = "d7",      icon = "daily",      reward = 60,  done = () => PHSave.dailyBest >= 7, progress = () => R(PHSave.dailyBest, 7) },
            new Ach { id = "clean20", icon = "check",      reward = 60,  done = () => PHSave.bestStreak >= 20, progress = () => R(PHSave.bestStreak, 20) },
            new Ach { id = "shop8",   icon = "collection", reward = 80,  done = () => OwnedCount() >= 8, progress = () => R(OwnedCount(), 8) },
            new Ach { id = "album",   icon = "book",       reward = 100, done = () => AlbumCount() >= 12, progress = () => R(AlbumCount(), 12) },
            new Ach { id = "gum",     icon = "scraper",    reward = 40,  done = () => PHSave.stGum >= 50, progress = () => R(PHSave.stGum, 50) },
            new Ach { id = "items",   icon = "magnet",     reward = 60,  done = () => PHSave.stItems >= 40, progress = () => R(PHSave.stItems, 40) },
            new Ach { id = "knots",   icon = "comb",       reward = 50,  done = () => PHSave.stKnots >= 30, progress = () => R(PHSave.stKnots, 30) },
            new Ach { id = "tears",   icon = "needle",     reward = 60,  done = () => PHSave.stTears >= 20, progress = () => R(PHSave.stTears, 20) },
            new Ach { id = "week1",   icon = "cloth",      reward = 60,  done = () => PHSave.stWeeks >= 1, progress = () => R(PHSave.stWeeks, 1) },
            new Ach { id = "week4",   icon = "cloth",      reward = 150, done = () => PHSave.stWeeks >= 4, progress = () => R(PHSave.stWeeks, 4) },
        };

        public static bool Has(string id)
        {
            foreach (var s in PHSave.ach.Split(',')) if (s == id) return true;
            return false;
        }

        public static int EarnedCount()
        {
            int n = 0;
            foreach (var a in All) if (Has(a.id)) n++;
            return n;
        }

        // olaylardan sonra cagrilir: yeni kazanilanlari isaretler, odulu verir, bildirir
        public static void Check()
        {
            bool any = false;
            foreach (var a in All)
            {
                if (Has(a.id) || !a.done()) continue;
                PHSave.ach = string.IsNullOrEmpty(PHSave.ach) ? a.id : PHSave.ach + "," + a.id;
                PHSave.coins += a.reward;
                PHAchBanner.Enqueue(a);
                any = true;
            }
            if (any)
            {
                PHSave.Save();
                PHGameCenter.Sync();
                if (PHApp.I != null) { PHApp.I.Hud.AnimateCoinsTo(PHSave.coins, 0.6f); PHApp.I.RefreshHome(); }
            }
        }
    }

    // Ustten kayan rozet bandi (sirayla, oyunu durdurmaz)
    public class PHAchBanner : MonoBehaviour
    {
        static PHAchBanner inst;
        readonly Queue<PHAchievements.Ach> queue = new Queue<PHAchievements.Ach>();
        bool running;

        public static void Create(Transform canvas)
        {
            var rt = PHUI.Rect(canvas, "RozetBandi");
            PHUI.Stretch(rt);
            inst = rt.gameObject.AddComponent<PHAchBanner>();
        }

        public static void Enqueue(PHAchievements.Ach a)
        {
            if (inst == null || PHDebugTour.VideoMode) return;      // tanitim videosunda bildirim cikmasin
            inst.queue.Enqueue(a);
            if (!inst.running) inst.StartCoroutine(inst.Run());
        }

        IEnumerator Run()
        {
            running = true;
            while (queue.Count > 0)
            {
                var a = queue.Dequeue();
                var card = PHUI.Img(transform, "Bant", PHArt.Pill, new Color(0, 0, 0, 0));
                var rt = card.rectTransform;
                PHUI.Place(rt, new Vector2(0.5f, 1f), new Vector2(0, 140), new Vector2(860, 150));
                var zemin = PHUI.Img(rt, "Zemin", PHArt.Pill, PHColors.A(PHColors.Night, 0.96f));
                PHUI.Stretch(zemin.rectTransform, 11, 11, 11, 11);               // koseler cercevenin altinda kalsin (disari tasiyordu)
                var br = PHUI.Img(rt, "Cerceve", PHArt.PillBorder, PHColors.Gold);
                PHUI.Stretch(br.rectTransform);
                var circ = PHUI.Img(rt, "Ikon", PHArt.Circle, PHColors.Gold);
                PHUI.Place(circ.rectTransform, new Vector2(0, 0.5f), new Vector2(82, 0), new Vector2(104, 104));
                var ic = PHUI.Icon(circ.transform, a.icon, new Vector2(64, 64), PHColors.Night);
                ic.rectTransform.anchoredPosition = Vector2.zero;
                // sagda odul: yazi saga dayali, para simgesi yazinin hemen solunda; ad ve aciklama kalan yere sigar
                var rw = PHUI.Txt(rt, "+" + a.reward, 36, PHColors.Gold, true, TextAnchor.MiddleRight);
                PHUI.Place(rw.rectTransform, new Vector2(1, 0.5f), new Vector2(-46, 0), new Vector2(150, 50), new Vector2(1, 0.5f));
                float odul = Mathf.Min(150, rw.preferredWidth), yer = 860 - 156 - (46 + odul + 74);
                var sg = PHUI.Icon(rt, "coin", new Vector2(52, 52), Color.white);
                PHUI.Place(sg.rectTransform, new Vector2(1, 0.5f), new Vector2(-46 - odul - 34, 0), new Vector2(52, 52));
                var t = PHUI.Txt(rt, PHLoc.F("ach.new", a.Title), 38, PHColors.Cream, true, TextAnchor.MiddleLeft);
                PHUI.Place(t.rectTransform, new Vector2(0, 0.5f), new Vector2(156, 20), new Vector2(yer, 56), new Vector2(0, 0.5f));
                t.resizeTextForBestFit = true; t.resizeTextMinSize = 20; t.resizeTextMaxSize = 38; t.verticalOverflow = VerticalWrapMode.Truncate;   // uzun rozet adi ikinci satira tasip aciklamaya binmesin
                var d = PHUI.Txt(rt, a.Desc, 28, PHColors.A(PHColors.Cream, 0.8f), false, TextAnchor.MiddleLeft);
                PHUI.Place(d.rectTransform, new Vector2(0, 0.5f), new Vector2(156, -26), new Vector2(yer, 44), new Vector2(0, 0.5f));
                d.resizeTextForBestFit = true; d.resizeTextMinSize = 17; d.resizeTextMaxSize = 28; d.verticalOverflow = VerticalWrapMode.Truncate;
                PHAudio.Play("sfx_star", 0.75f, 0f, 1.25f);
                PHHaptics.Play(PHHaptics.Kind.Success);
                // guvenli alan: centik altina insin
                float topInset = (Screen.height - PHKenar.Alan.yMax) / Mathf.Max(1f, ((RectTransform)transform).lossyScale.y);
                float down = -110 - topInset;
                yield return PHAnim.Run(0.4f, k => rt.anchoredPosition = new Vector2(0, Mathf.LerpUnclamped(140, down, PHAnim.OutBack(k, 1.6f))));
                yield return PHTime.Wait(2.4f);
                yield return PHAnim.Run(0.3f, k => rt.anchoredPosition = new Vector2(0, Mathf.Lerp(down, 160, PHAnim.InCubic(k))));
                Destroy(card.gameObject);
            }
            running = false;
        }
    }

    // Rozetler penceresi
    public class PHAchPanel : PHModal
    {
        public static void Show()
        {
            var m = Spawn<PHAchPanel>("Rozetler");
            m.Build();
        }

        void Build()
        {
            BuildBase(new Vector2(900, 1560), true);
            var badge = PHUI.Img(cardBg.transform, "Rozet", PHArt.Circle, PHColors.Night);
            PHUI.Place(badge.rectTransform, new Vector2(0.5f, 1), new Vector2(0, 10), new Vector2(240, 240));
            PHUI.GoldRing(badge.transform);
            var bi = PHUI.Icon(badge.transform, "trophy", new Vector2(120, 120), PHColors.Gold);
            bi.rectTransform.anchoredPosition = new Vector2(0, 4);
            StartCoroutine(PHAnim.Pop(badge.transform, 0.5f, 0.3f));
            var close = PHUI.RoundButton(cardBg.transform, "Kapat", "close", 92, PHColors.CreamDark, PHColors.Ink, () => Close());
            PHUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-70, -70), new Vector2(92, 92));
            Title(PHLoc.T("ach.title"), -170, 62);
            Body(PHLoc.F("ach.sub", PHAchievements.EarnedCount(), PHAchievements.All.Length), -222, 50, 32).alignment = TextAnchor.MiddleCenter;

            var view = PHUI.Img(cardBg.transform, "Gorunum", PHArt.Px, new Color(0, 0, 0, 0), true);
            var vrt = view.rectTransform;
            vrt.anchorMin = Vector2.zero; vrt.anchorMax = Vector2.one;
            vrt.offsetMin = new Vector2(30, 40); vrt.offsetMax = new Vector2(-30, -290);
            view.gameObject.AddComponent<RectMask2D>();
            var content = PHUI.Rect(vrt, "Icerik");
            content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0.5f, 1);
            var sr = view.gameObject.AddComponent<ScrollRect>();
            sr.content = content; sr.viewport = vrt; sr.horizontal = false; sr.scrollSensitivity = 30;

            // 3 sutunlu madalya izgarasi: kazanilan = parlak altin madalyon, kilitli = tas madalyon + ilerleme
            const int cols = 3;
            const float tw = 264, th = 394, gx = 276, gy = 408;      // aciklama uc satira cikarsa da basliga ve cubuga degmez
            var list = new List<PHAchievements.Ach>(PHAchievements.All);
            list.Sort((a, b) => (PHAchievements.Has(b.id) ? 1 : 0).CompareTo(PHAchievements.Has(a.id) ? 1 : 0));
            for (int i = 0; i < list.Count; i++)
            {
                var a = list[i];
                bool has = PHAchievements.Has(a.id);
                int r = i / cols, c = i % cols;
                var tile = PHUI.Img(content, a.id, PHArt.CardBg, has ? new Color(1f, 0.94f, 0.78f) : PHColors.Cream);
                PHUI.Place(tile.rectTransform, new Vector2(0.5f, 1), new Vector2((c - 1) * gx, -8 - r * gy), new Vector2(tw, th), new Vector2(0.5f, 1));
                var tb = PHUI.Img(tile.transform, "Cerceve", PHArt.CardBorder, has ? PHColors.Gold : PHColors.A(PHColors.Wood, 0.4f));
                PHUI.Stretch(tb.rectTransform);
                // madalyon
                var med = PHUI.Img(tile.transform, "Madalyon", PHArt.Node(has ? "gold" : "locked"), Color.white);
                med.preserveAspect = true;
                PHUI.Place(med.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -92), new Vector2(170, 170));
                var inner = PHUI.Img(med.transform, "Ic", PHArt.Circle, has ? PHColors.Night : PHColors.A(PHColors.Ink, 0.55f));
                PHUI.Place(inner.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, has ? 0 : 6), new Vector2(76, 76));
                var ic = PHUI.Icon(inner.transform, a.icon, new Vector2(50, 50), has ? PHColors.Gold : PHColors.A(PHColors.Cream, 0.75f));
                ic.rectTransform.anchoredPosition = new Vector2(0, 1);
                if (has) med.gameObject.AddComponent<PHBob>();
                var t = PHUI.Txt(tile.transform, a.Title, 30, PHColors.Ink, true);
                PHUI.Place(t.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -206), new Vector2(tw - 24, 40), new Vector2(0.5f, 1));
                PHUI.Fit(t, 18);
                var d = PHUI.Txt(tile.transform, a.Desc, 23, PHColors.InkSoft, false);
                PHUI.Place(d.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -250), new Vector2(tw - 26, 78), new Vector2(0.5f, 1));
                d.resizeTextForBestFit = true; d.resizeTextMinSize = 16; d.resizeTextMaxSize = 23; d.lineSpacing = 0.9f; d.verticalOverflow = VerticalWrapMode.Truncate;
                // alt: kazanildi seridi ya da ilerleme cubugu + odul
                if (has)
                {
                    var ok = PHUI.Img(tile.transform, "Tamam", PHArt.Pill, PHColors.Green);
                    PHUI.Place(ok.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 40), new Vector2(tw - 50, 50));
                    var ck = PHUI.Icon(ok.transform, "check", new Vector2(34, 34), PHColors.Cream);
                    var ot = PHUI.Txt(ok.transform, "+" + a.reward, 28, PHColors.Cream, true);
                    PHUI.CenterRow(ck, ot, 6);
                }
                else
                {
                    float p = Mathf.Clamp01(a.progress());
                    var bar = PHUI.Img(tile.transform, "Cubuk", PHArt.Pill, PHColors.A(PHColors.Ink, 0.14f));
                    PHUI.Place(bar.rectTransform, new Vector2(0.5f, 0), new Vector2(-34, 40), new Vector2(150, 34));
                    var fill = PHUI.Img(bar.transform, "Dolu", PHArt.Pill, PHColors.Tea);
                    fill.rectTransform.anchorMin = Vector2.zero; fill.rectTransform.anchorMax = new Vector2(Mathf.Max(0.18f, p), 1);
                    fill.rectTransform.offsetMin = new Vector2(3, 3); fill.rectTransform.offsetMax = new Vector2(-3, -3);
                    fill.enabled = p > 0.001f;
                    var pt = PHUI.Txt(bar.transform, Mathf.FloorToInt(p * 100) + "%", 22, PHColors.Ink, true);
                    PHUI.Stretch(pt.rectTransform, 0, 1, 0, 0);
                    var rwp = PHUI.Img(tile.transform, "Odul", PHArt.Pill, PHColors.A(PHColors.Gold, 0.35f));
                    PHUI.Place(rwp.rectTransform, new Vector2(0.5f, 0), new Vector2(82, 40), new Vector2(82, 40));
                    var rw = PHUI.Txt(rwp.transform, "+" + a.reward, 22, PHColors.Ink, true);
                    PHUI.Stretch(rw.rectTransform, 0, 1, 0, 0);
                }
            }
            float y = -(((list.Count + cols - 1) / cols) * gy + 20);
            content.sizeDelta = new Vector2(0, -y + 10);
        }
    }
}
