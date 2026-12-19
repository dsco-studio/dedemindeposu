using System;
using UnityEngine;
using UnityEngine.UI;

namespace PirilHali
{
    // v1.2: Cay Defteri. Her 10 bolumde bir yeni sayfa acilir (10, 20, ... 150): cay kulturunden kisa, dogru bilgiler.
    // Metinler PHLoc'ta "book.<n>.t" (baslik) ve "book.<n>.b" (metin), n = 1..15.
    public static class PHTeaBook
    {
        public const int Count = 15;
        public static int UnlockLevel(int i) => (i + 1) * 10;              // i = 0..14
        static int Completed => Mathf.Min(PHSave.level - 1, PHLevels.Count);
        public static bool Unlocked(int i) => Completed >= UnlockLevel(i);
        public static bool Seen(int i) => (PHSave.bookSeen & (1 << i)) != 0;
        public static string Title(int i) => PHLoc.T("book." + (i + 1) + ".t");
        public static string Text(int i) => PHLoc.T("book." + (i + 1) + ".b");

        public static int UnlockedCount()
        {
            int n = 0;
            for (int i = 0; i < Count; i++) if (Unlocked(i)) n++;
            return n;
        }

        public static int UnseenCount()
        {
            int n = 0;
            for (int i = 0; i < Count; i++) if (Unlocked(i) && !Seen(i)) n++;
            return n;
        }

        public static void MarkSeen(int i)
        {
            if (Seen(i)) return;
            PHSave.bookSeen |= 1 << i;
            PHSave.Save();
            PHApp.I?.RefreshHome();
        }

        // bitirilen bolum yeni bir sayfa actiysa onun indeksini dondurur, yoksa -1
        public static int PageForLevel(int level)
        {
            if (level % 10 != 0) return -1;
            int i = level / 10 - 1;
            return i >= 0 && i < Count ? i : -1;
        }
    }

    // Tek sayfa: yeni acilinca ve defterden secilince gosterilir
    public class PHBookCard : PHModal
    {
        public static void Show(int i, Action onDone = null)
        {
            var m = Spawn<PHBookCard>("DefterSayfasi");
            m.Build(i, onDone);
        }

        void Build(int i, Action onDone)
        {
            bool fresh = !PHTeaBook.Seen(i);
            PHTeaBook.MarkSeen(i);
            BuildBase(new Vector2(860, 880), onDone == null);
            // Caycı Usta anlatir
            var usta = PHUsta.Portrait(cardBg.transform, fresh ? PHUsta.Mood.Proud : PHUsta.Mood.Talk, 250);
            PHUI.Place(usta, new Vector2(0.5f, 1), new Vector2(0, 30), new Vector2(250, 250));
            if (!PHSave.reduceMotion) StartCoroutine(PHAnim.Pop(usta, 0.45f, 0.6f));

            var head = Body(fresh ? PHLoc.T("book.new") : PHLoc.F("book.page", i + 1, PHTeaBook.Count), -150, 44, 30);
            head.alignment = TextAnchor.MiddleCenter;
            head.color = PHColors.TeaDark;
            var t = Title(PHTeaBook.Title(i), -232, 56);
            t.color = PHColors.Ink;
            var body = Body(PHTeaBook.Text(i), -290, 330, 34);
            body.alignment = TextAnchor.UpperCenter;
            body.lineSpacing = 1.1f;
            body.resizeTextForBestFit = true; body.resizeTextMinSize = 24; body.resizeTextMaxSize = 34;

            if (fresh) { PHAudio.Play("sfx_reveal", 0.6f, 0f, 1f); PHHaptics.Play(PHHaptics.Kind.Light); }
            MainButton(PHLoc.T(onDone != null ? "win.continue" : "set.close"), PHColors.Green, PHColors.Cream, 80, 520, () => Close(onDone));
        }
    }

    // Defter: tum sayfalar (kilitliler hangi bolumde acilacagini soyler)
    public class PHBookPanel : PHModal
    {
        static readonly string[] Icons = { "globe", "pin", "leaf", "key", "teapot", "tea", "tea", "eye", "sugar", "samovar", "leaf", "lantern", "leaf", "tea", "gift" };

        public static void Show()
        {
            var m = Spawn<PHBookPanel>("CayDefteri");
            m.Build();
        }

        void Build()
        {
            BuildBase(new Vector2(900, 1560), true);
            var usta = PHUsta.Portrait(cardBg.transform, PHUsta.Mood.Smile, 240);
            PHUI.Place(usta, new Vector2(0.5f, 1), new Vector2(0, 26), new Vector2(240, 240));
            var close = PHUI.RoundButton(cardBg.transform, "Kapat", "close", 92, PHColors.CreamDark, PHColors.Ink, () => Close());
            PHUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-70, -70), new Vector2(92, 92));
            Title(PHLoc.T("book.title"), -236, 60);
            Body(PHLoc.F("book.sub", PHTeaBook.UnlockedCount(), PHTeaBook.Count), -284, 46, 30).alignment = TextAnchor.MiddleCenter;

            var view = PHUI.Img(cardBg.transform, "Gorunum", PHArt.Px, new Color(0, 0, 0, 0), true);
            var vrt = view.rectTransform;
            vrt.anchorMin = Vector2.zero; vrt.anchorMax = Vector2.one;
            vrt.offsetMin = new Vector2(30, 40); vrt.offsetMax = new Vector2(-30, -350);
            view.gameObject.AddComponent<RectMask2D>();
            var content = PHUI.Rect(vrt, "Icerik");
            content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0.5f, 1);
            var sr = view.gameObject.AddComponent<ScrollRect>();
            sr.content = content; sr.viewport = vrt; sr.horizontal = false; sr.scrollSensitivity = 30;

            // icindekiler listesi: her sayfa bir satir. Solda madalyon (acik: konu ikonu, yeni: yesil, kilitli: tas),
            // ortada "SAYFA n" + baslik, kilitliyse acilacagi bolume kadar ilerleme cubugu; sagda ok.
            const float rowH = 156;
            float y = -8;
            for (int i = 0; i < PHTeaBook.Count; i++)
            {
                int idx = i;
                bool open = PHTeaBook.Unlocked(i);
                bool unseen = open && !PHTeaBook.Seen(i);
                var b = PHUI.Btn(content, "Sayfa" + (i + 1), new Vector2(820, rowH - 14),
                                 open ? new Color(1f, 0.97f, 0.90f) : new Color(0.95f, 0.91f, 0.84f),
                                 open ? (Action)(() => Close(() => PHBookCard.Show(idx))) : () => PHToast.Show(PHLoc.F("book.locked", PHTeaBook.UnlockLevel(idx)), 1.6f),
                                 PHArt.CardBg, true);
                PHUI.Place((RectTransform)b.transform, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(820, rowH - 14), new Vector2(0.5f, 1));
                var face = b.transform.Find("Yuz");
                var brd = PHUI.Img(face, "Cerceve", PHArt.CardBorder, open ? PHColors.A(PHColors.Gold, unseen ? 1f : 0.7f) : PHColors.A(PHColors.GoldDark, 0.3f));
                PHUI.Stretch(brd.rectTransform);
                // sol: madalyon
                var med = PHUI.Img(face, "Madalyon", PHArt.Node(!open ? "locked" : unseen ? "green" : "cream"), Color.white);
                med.preserveAspect = true;
                PHUI.Place(med.rectTransform, new Vector2(0, 0.5f), new Vector2(86, 0), new Vector2(150, 150));
                if (open)
                {
                    var inner = PHUI.Img(med.transform, "Ic", PHArt.Circle, PHColors.Night);
                    PHUI.Place(inner.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(70, 70));
                    var ic = PHUI.Icon(inner.transform, Icons[i % Icons.Length], new Vector2(46, 46), PHColors.Gold);
                    ic.rectTransform.anchoredPosition = new Vector2(0, 1);
                }
                else
                {
                    var no = PHUI.Txt(med.transform, (i + 1).ToString(), 34, PHColors.A(PHColors.Cream, 0.9f), true);
                    PHUI.Place(no.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 8), new Vector2(80, 50));
                    no.gameObject.AddComponent<Outline>().effectColor = new Color(0.1f, 0.05f, 0.02f, 0.7f);
                }
                // orta: sayfa etiketi + baslik
                var lab = PHUI.Txt(face, PHLoc.F("book.page", i + 1, PHTeaBook.Count).ToUpperInvariant(), 22, open ? PHColors.TeaDark : PHColors.A(PHColors.InkSoft, 0.8f), true, TextAnchor.MiddleLeft);
                PHUI.Place(lab.rectTransform, new Vector2(0, 1), new Vector2(176, -22), new Vector2(520, 30), new Vector2(0, 1));
                var t = PHUI.Txt(face, open ? PHTeaBook.Title(i) : PHLoc.T("book.lockedT"), 34, open ? PHColors.Ink : PHColors.InkSoft, true, TextAnchor.MiddleLeft);
                PHUI.Place(t.rectTransform, new Vector2(0, 1), new Vector2(176, -52), new Vector2(520, 46), new Vector2(0, 1));
                PHUI.Fit(t, 22);
                if (open)
                {
                    if (unseen)
                    {
                        var nb = PHUI.Img(face, "Yeni", PHArt.Pill, PHColors.Green);
                        PHUI.Place(nb.rectTransform, new Vector2(0, 0), new Vector2(176, 22), new Vector2(200, 38), new Vector2(0, 0));
                        var nt = PHUI.Txt(nb.transform, PHLoc.T("book.unread"), 20, PHColors.Cream, true);
                        PHUI.Stretch(nt.rectTransform, 8, 1, 8, 0);
                        PHUI.Fit(nt, 14);
                        b.gameObject.AddComponent<PHMapPulse>();
                    }
                    var go = PHUI.Img(face, "Ok", PHArt.Circle, PHColors.A(PHColors.Gold, 0.9f));
                    PHUI.Place(go.rectTransform, new Vector2(1, 0.5f), new Vector2(-56, 0), new Vector2(64, 64));
                    var gi = PHUI.Icon(go.transform, "play", new Vector2(34, 34), PHColors.Cream);
                    gi.rectTransform.anchoredPosition = new Vector2(2, 0);
                }
                else
                {
                    // acilisa kadar ilerleme
                    int need = PHTeaBook.UnlockLevel(i);
                    int done = Mathf.Clamp(PHSave.level - 1, 0, need);
                    var bar = PHUI.Img(face, "Cubuk", PHArt.Pill, PHColors.A(PHColors.Ink, 0.12f));
                    PHUI.Place(bar.rectTransform, new Vector2(0, 0), new Vector2(176, 22), new Vector2(560, 36), new Vector2(0, 0));
                    var fill = PHUI.Img(bar.transform, "Dolu", PHArt.Pill, PHColors.A(PHColors.Tea, 0.8f));
                    float p = need > 0 ? (float)done / need : 0;
                    fill.rectTransform.anchorMin = Vector2.zero; fill.rectTransform.anchorMax = new Vector2(Mathf.Max(0.1f, p), 1);
                    fill.rectTransform.offsetMin = new Vector2(3, 3); fill.rectTransform.offsetMax = new Vector2(-3, -3);
                    fill.enabled = p > 0.001f;
                    var bt = PHUI.Txt(bar.transform, PHLoc.F("book.locked", need) + "  ·  " + done + "/" + need, 21, PHColors.Ink, true);
                    PHUI.Stretch(bt.rectTransform, 6, 1, 6, 0);
                    PHUI.Fit(bt, 14);
                }
                y -= rowH;
            }
            content.sizeDelta = new Vector2(0, -y + 10);
        }
    }
}
