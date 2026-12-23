using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace PirilHali
{
    // Bolum haritasi (20 Ara 2026, Cay'in penceredeki dugum yolunun yerine): tam ekran, yana kayan avlu duvari ve
    // uzun bir camasir ipi. Her bolum ipe mandalla asili kucuk bir hali: yikananlar renkli (yildizlariyla),
    // siradaki kirli ve nabiz atar ("Yika!"), ilerisi soluk ve kilitli. Biten haliya dokununca tekrar oynanir.
    public class PHLevelMap : PHModal
    {
        int from = 1, to;
        string head;
        RectTransform view, content;

        const float Step = 270, PadL = 330, PadR = 380, RugW = 206, RugH = 258, PoleEvery = 5, Sag = 46;

        public static void Show() => Show(1, 0, null);

        public static void Show(int from, int to, string title)
        {
            var m = Spawn<PHLevelMap>("Bolumler");
            m.from = Mathf.Max(1, from); m.to = to; m.head = title;
            m.Build();
        }

        void Build()
        {
            BuildFull(new Color(0.55f, 0.80f, 0.95f, 1f));
            var v = PHUI.Img(cardBg.transform, "Gorunum", PHArt.Px, new Color(0, 0, 0, 0), true);
            view = v.rectTransform;
            PHUI.Stretch(view);
            v.gameObject.AddComponent<RectMask2D>();
            content = PHUI.Rect(view, "Icerik");
            content.anchorMin = new Vector2(0, 0); content.anchorMax = new Vector2(0, 1);
            content.pivot = new Vector2(0, 0.5f);
            var sr = v.gameObject.AddComponent<ScrollRect>();
            sr.content = content; sr.viewport = view; sr.vertical = false; sr.horizontal = true;
            sr.scrollSensitivity = 40; sr.movementType = ScrollRect.MovementType.Elastic; sr.decelerationRate = 0.14f;

            // ust serit: geri, baslik, yildiz
            var safe = PHUI.Rect(cardBg.transform, "Guvenli");
            PHUI.Stretch(safe);
            safe.gameObject.AddComponent<PHSafeArea>();
            var bar = PHUI.Img(safe, "UstSerit", PHArt.Pill, PHColors.A(PHColors.Night, 0.84f));
            PHUI.Place(bar.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -90), new Vector2(1010, 132));
            var back = PHUI.RoundButton(bar.transform, "Geri", "home", 104, PHColors.Cream, PHColors.Ink, () => Close());
            PHUI.Place((RectTransform)back.transform, new Vector2(0, 0.5f), new Vector2(76, 2), new Vector2(104, 104));
            var t = PHUI.Txt(bar.transform, string.IsNullOrEmpty(head) ? PHLoc.T("map.title") : head, 40, PHColors.Cream, true, TextAnchor.MiddleLeft);
            PHUI.Place(t.rectTransform, new Vector2(0, 1), new Vector2(150, -18), new Vector2(560, 56), new Vector2(0, 1));
            PHUI.Fit(t, 26);
            var sub = PHUI.Txt(bar.transform, SubLine(), 28, PHColors.A(PHColors.Cream, 0.8f), true, TextAnchor.MiddleLeft);
            PHUI.Place(sub.rectTransform, new Vector2(0, 0), new Vector2(150, 16), new Vector2(560, 44), new Vector2(0, 0));
            PHUI.Fit(sub, 20);
            var star = PHUI.Img(bar.transform, "Yildiz", PHArt.Pill, PHColors.A(PHColors.Cream, 0.95f));
            PHUI.Place(star.rectTransform, new Vector2(1, 0.5f), new Vector2(-140, 2), new Vector2(230, 84));
            var si = PHUI.Icon(star.transform, "star", new Vector2(58, 58), Color.white);
            PHUI.Place(si.rectTransform, new Vector2(0, 0.5f), new Vector2(38, 2), new Vector2(58, 58));
            var st = PHUI.Txt(star.transform, StarLine(), 30, PHColors.Ink, true);
            PHUI.Stretch(st.rectTransform, 66, 2, 10, 0);
            PHUI.Fit(st, 20);

            // alt ipucu
            var hint = PHUI.Img(safe, "Ipucu", PHArt.Pill, PHColors.A(PHColors.Night, 0.7f));
            PHUI.Place(hint.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 70), new Vector2(900, 74));
            var ht = PHUI.Txt(hint.transform, PHLoc.T("map.sub"), 28, PHColors.Cream, true);
            PHUI.Stretch(ht.rectTransform, 24, 2, 24, 0);
            PHUI.Fit(ht, 18);

            StartCoroutine(Layout());
        }

        int First => from;
        int Last => to > 0 ? Mathf.Min(to, PHLevels.Count) : PHLevels.Count;

        string SubLine()
        {
            int done = Mathf.Clamp(PHSave.level - 1 - (First - 1), 0, Last - First + 1);
            return PHLoc2.F("order.rugs", done, Last - First + 1);
        }

        string StarLine()
        {
            int s = 0;
            for (int i = First; i <= Last; i++) s += PHSave.StarsOf(i);
            return s + "/" + (Last - First + 1) * 3;
        }

        // ekran boyu belli olunca kur (arka plan karolari ekran yuksekligine gore)
        IEnumerator Layout()
        {
            yield return null;
            float H = Mathf.Max(800f, view.rect.height), W = view.rect.width;
            int n = Last, cnt = Mathf.Max(1, n - First + 1);
            float width = Mathf.Max(W, PadL + (cnt - 1) * Step + PadR);
            content.sizeDelta = new Vector2(width, 0);

            // arka plan: avlu duvari; karolar sirayla aynalanir (kenarlar birbirine oturur)
            var bgSpr = PHArt.Get("bg_ip");
            float tw = H * 1.5f;
            for (int k = 0; k * tw < width + tw; k++)
            {
                var raw = new GameObject("Duvar" + k, typeof(RectTransform)).AddComponent<RawImage>();
                raw.transform.SetParent(content, false);
                raw.raycastTarget = false;
                if (bgSpr != null) raw.texture = bgSpr.texture;
                raw.uvRect = k % 2 == 0 ? new Rect(0, 0, 1, 1) : new Rect(1, 0, -1, 1);
                var rt = raw.rectTransform;
                rt.anchorMin = new Vector2(0, 0); rt.anchorMax = new Vector2(0, 1); rt.pivot = new Vector2(0, 0.5f);
                rt.sizeDelta = new Vector2(tw + 2, 0); rt.anchoredPosition = new Vector2(k * tw - 1, 0);
            }

            float ropeTop = H * 0.30f;   // ipin direk ucu (ustten)
            int done = Mathf.Min(PHSave.level - 1, n);
            // direkler ve ip
            var ropeRoot = PHUI.Rect(content, "Ip");
            PHUI.Stretch(ropeRoot);
            int poles = Mathf.CeilToInt(cnt / PoleEvery) + 1;
            for (int p = 0; p < poles; p++)
            {
                float x = PoleX(p);
                var pole = PHUI.Img(ropeRoot, "Direk", PHArt.Round, new Color(0.47f, 0.33f, 0.22f, 1f));
                pole.pixelsPerUnitMultiplier = 4f;
                var prt = pole.rectTransform;
                prt.anchorMin = prt.anchorMax = new Vector2(0, 1); prt.pivot = new Vector2(0.5f, 1);
                prt.sizeDelta = new Vector2(30, H * 0.52f); prt.anchoredPosition = new Vector2(x, -ropeTop + 30);
                var cap = PHUI.Img(ropeRoot, "Tepe", PHArt.Circle, PHColors.Tea);
                PHUI.Place(cap.rectTransform, new Vector2(0, 1), new Vector2(x, -ropeTop + 34), new Vector2(46, 46));
                if (p < poles - 1) Rope(ropeRoot, x, PoleX(p + 1), ropeTop);
            }
            for (int i = First; i <= n; i++)
                Rug(content, i, RugX(i - First), ropeTop, i <= done, i == done + 1);

            // Pamuk siradaki halinin altinda bekler
            int cur = Mathf.Clamp(done + 1 - First, 0, cnt - 1);
            var pam = PHUI.Img(content, "Pamuk", PHArt.Get("pamuk_cheer"), Color.white);
            pam.preserveAspect = true;
            PHUI.Place(pam.rectTransform, new Vector2(0, 1), new Vector2(RugX(cur) + 40, -(H * 0.74f)), new Vector2(260, 260));
            pam.gameObject.AddComponent<PHBob>().Amp = 8f;

            // siradakine kaydir
            float target = RugX(cur) - W * 0.5f;
            content.anchoredPosition = new Vector2(-Mathf.Clamp(target, 0, Mathf.Max(0, width - W)), 0);
        }

        static float RugX(int k) => PadL + k * Step;
        static float PoleX(int p) => PadL - Step * 0.5f + p * Step * PoleEvery;

        // iki direk arasi sarkik ip (kucuk parcalarla), y ustten asagi pozitif
        static float RopeY(float x, float x0, float x1, float top)
        {
            float u = Mathf.Clamp01((x - x0) / (x1 - x0));
            return top + 4f * Sag * u * (1 - u);
        }

        float RopeAt(float x, float top)
        {
            float p = Mathf.Floor((x - PoleX(0)) / (Step * PoleEvery));
            float x0 = PoleX((int)p), x1 = PoleX((int)p + 1);
            return RopeY(x, x0, x1, top);
        }

        static void Rope(RectTransform parent, float x0, float x1, float top)
        {
            const int seg = 24;
            for (int i = 0; i < seg; i++)
            {
                float a = Mathf.Lerp(x0, x1, i / (float)seg), b = Mathf.Lerp(x0, x1, (i + 1) / (float)seg);
                float ya = RopeY(a, x0, x1, top), yb = RopeY(b, x0, x1, top);
                var piece = PHUI.Img(parent, "P", PHArt.Px, new Color(0.96f, 0.93f, 0.86f, 1f));
                var rt = piece.rectTransform;
                rt.anchorMin = rt.anchorMax = new Vector2(0, 1); rt.pivot = new Vector2(0.5f, 0.5f);
                float dx = b - a, dy = yb - ya;
                rt.sizeDelta = new Vector2(Mathf.Sqrt(dx * dx + dy * dy) + 2, 7);
                rt.anchoredPosition = new Vector2((a + b) * 0.5f, -(ya + yb) * 0.5f);
                rt.localRotation = Quaternion.Euler(0, 0, -Mathf.Atan2(dy, dx) * Mathf.Rad2Deg);
                var sh = PHUI.Img(parent, "G", PHArt.Px, new Color(0.25f, 0.18f, 0.12f, 0.35f));
                var srt = sh.rectTransform;
                srt.anchorMin = srt.anchorMax = new Vector2(0, 1);
                srt.sizeDelta = rt.sizeDelta; srt.anchoredPosition = rt.anchoredPosition + new Vector2(0, -4);
                srt.localRotation = rt.localRotation;
                sh.transform.SetSiblingIndex(piece.transform.GetSiblingIndex());
            }
        }

        void Rug(RectTransform content, int i, float x, float top, bool finished, bool isNext)
        {
            var d = PHLevels.Meta(i);
            bool hard = PHLevels.IsHard(d), vhard = PHLevels.IsVeryHard(d), locked = !finished && !isNext;
            float y = RopeAt(x, top);
            var holder = PHUI.Rect(content, "Hali" + i);
            holder.anchorMin = holder.anchorMax = new Vector2(0, 1); holder.pivot = new Vector2(0.5f, 1);
            holder.sizeDelta = new Vector2(RugW, RugH + 120); holder.anchoredPosition = new Vector2(x, -y + 6);
            // hafif egiklik (ruzgar), her hali farkli
            holder.localRotation = Quaternion.Euler(0, 0, ((i * 37) % 7 - 3) * 0.8f);
            var spr = PHArt.Get("Carpets/" + PHCarpetArt.Name(d.carpet));
            Color tint = finished ? Color.white : isNext ? new Color(0.72f, 0.66f, 0.58f, 1f) : new Color(0.55f, 0.56f, 0.6f, 0.9f);
            var shadow = PHUI.Img(holder, "Golge", PHArt.Shadow, new Color(0, 0, 0, 0.30f));
            PHUI.Place(shadow.rectTransform, new Vector2(0.5f, 1), new Vector2(10, -14), new Vector2(RugW + 40, RugH + 40), new Vector2(0.5f, 1));
            var b = PHUI.Btn(holder, "Dugme", new Vector2(RugW, RugH), tint, () => Pick(i, locked), spr, false);
            var brt = (RectTransform)b.transform;
            PHUI.Place(brt, new Vector2(0.5f, 1), new Vector2(0, -10), new Vector2(RugW, RugH), new Vector2(0.5f, 1));
            b.transform.Find("Yuz").GetComponent<Image>().preserveAspect = false;
            // mandallar
            for (int k = -1; k <= 1; k += 2)
            {
                var pin = PHUI.Img(holder, "Mandal", PHArt.Round, isNext ? PHColors.Tea : PHColors.CreamDark);
                pin.pixelsPerUnitMultiplier = 3.2f;
                PHUI.Place(pin.rectTransform, new Vector2(0.5f, 1), new Vector2(k * RugW * 0.30f, 8), new Vector2(26, 46), new Vector2(0.5f, 1));
            }
            // hikayeli hali: musterisi halinin kosesinden bakar
            if (d.story >= 0)
            {
                var face = PHUI.Img(holder, "Musteri", PHArt.Circle, PHColors.CreamDark);
                PHUI.Place(face.rectTransform, new Vector2(0.5f, 1), new Vector2(RugW * 0.5f - 14, -34), new Vector2(84, 84));
                face.gameObject.AddComponent<Mask>().showMaskGraphic = true;
                var fi = PHUI.Img(face.transform, "Yuz", PHArt.Get(PHStory.Image(d.story)), locked ? new Color(0.45f, 0.47f, 0.5f, 1f) : Color.white);
                fi.preserveAspect = true;
                PHUI.Place(fi.rectTransform, new Vector2(0.5f, 0), new Vector2(0, -2), new Vector2(90, 90), new Vector2(0.5f, 0));
                var fr = PHUI.Img(holder, "Halka", PHArt.Ring, PHColors.Gold);
                PHUI.Place(fr.rectTransform, new Vector2(0.5f, 1), new Vector2(RugW * 0.5f - 14, -34), new Vector2(94, 94));
            }
            // numara etiketi
            var tag = PHUI.Img(holder, "Etiket", PHArt.Pill, isNext ? PHColors.Green : hard ? (vhard ? PHColors.TeaDark : PHColors.Tea) : PHColors.A(PHColors.Cream, 0.96f));
            PHUI.Place(tag.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -RugH - 6), new Vector2(132, 58), new Vector2(0.5f, 1));
            bool darkTag = isNext || hard;
            var tt = PHUI.Txt(tag.transform, i.ToString() + (hard ? (vhard ? " !!" : " !") : ""), 32, darkTag ? PHColors.Cream : PHColors.Ink, true);
            PHUI.Stretch(tt.rectTransform, 0, 2, 0, 0);
            if (finished)
            {
                int s = PHSave.StarsOf(i);
                for (int k = 0; k < 3; k++)
                {
                    var si = PHUI.Icon(holder, "star", new Vector2(40, 40), k < s ? Color.white : PHColors.A(PHColors.Cream, 0.35f));
                    PHUI.Place(si.rectTransform, new Vector2(0.5f, 1), new Vector2((k - 1) * 42, -RugH - 82), new Vector2(40, 40));
                }
            }
            if (locked)
            {
                var lk = PHUI.Icon(holder, "lock", new Vector2(70, 70), Color.white);
                PHUI.Place(lk.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -RugH * 0.5f + 10), new Vector2(70, 70));
            }
            if (isNext)
            {
                // kirli: ortada kopuk kabarcigi ve "Yika!" yazisi
                var wash = PHUI.Img(holder, "Yika", PHArt.Pill, PHColors.Green);
                PHUI.Place(wash.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -RugH * 0.5f + 34), new Vector2(170, 70));
                var wt = PHUI.Txt(wash.transform, PHLoc.T("home.play") + "!", 34, PHColors.Cream, true);
                PHUI.Stretch(wt.rectTransform, 0, 2, 0, 0);
                holder.gameObject.AddComponent<PHMapPulse>();
            }
        }

        void Pick(int i, bool locked)
        {
            if (locked) { PHAudio.Error(); return; }
            Close(() => PHApp.I.PlayLevel(i));
        }
    }

    // siradaki bolum: yavas nabiz
    public class PHMapPulse : MonoBehaviour
    {
        void Update()
        {
            float s = 1f + 0.04f * Mathf.Sin(PHTime.T * 3.2f);
            transform.localScale = new Vector3(s, s, 1);
        }
    }
}
