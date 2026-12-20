using UnityEngine;
using UnityEngine.UI;

namespace PirilHali
{
    // v2.0: Pamuk — Piril Hali'nin maskotu, kilim fularli beyaz Ankara kedisi (6 ruh hali, Resources/Art/pamuk_*.png).
    // Sinif adi eski arayuz koduyla uyum icin PHUsta olarak kaldi.
    public static class PHUsta
    {
        public enum Mood { Smile, Talk, Wink, Proud, Think, Cheer, Sleep }

        static string Key(Mood m)
        {
            switch (m)
            {
                case Mood.Talk: return "pamuk_surprise";
                case Mood.Wink: return "pamuk_wink";
                case Mood.Proud: return "pamuk_proud";
                case Mood.Think: return "pamuk_think";
                case Mood.Cheer: return "pamuk_cheer";
                case Mood.Sleep: return "pamuk_sleep";
                default: return "pamuk_cheer";
            }
        }

        public static Sprite Sprite(Mood m) => PHArt.Get(Key(m)) ?? PHArt.Get("pamuk_cheer");

        // yuvarlak cerceve icinde portre: koyu yesil zemin (daire maske) + yapay zeka altin halka.
        // Ustanin basi halkanin icinde kalsin diye gorsel ust/yan paylariyla yerlesir, govde alttan kesilir.
        public static RectTransform Portrait(Transform parent, Mood m, float size, bool frame = true)
        {
            var root = PHUI.Rect(parent, "Pamuk");
            root.sizeDelta = new Vector2(size, size);
            if (!frame)
            {
                var plain = PHUI.Img(root, "Usta", Sprite(m), Color.white);
                plain.preserveAspect = true;
                PHUI.Stretch(plain.rectTransform);
                return root;
            }
            // golge
            var sh = PHUI.Img(root, "Golge", PHArt.Circle, new Color(0.08f, 0.03f, 0.01f, 0.35f));
            PHUI.Place(sh.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -size * 0.05f), new Vector2(size * 1.02f, size * 1.02f));
            // ic daire (maske)
            float d = size * 0.80f;
            var inner = PHUI.Img(root, "Ic", PHArt.Circle, PHColors.Night);
            PHUI.Place(inner.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(d, d));
            inner.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            // hafif ic isik: zemini duzluktan kurtarir
            var glow = PHUI.Img(inner.transform, "Isik", PHArt.Circle, new Color(0.30f, 0.55f, 0.40f, 0.45f));
            PHUI.Place(glow.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, d * 0.12f), new Vector2(d * 0.85f, d * 0.85f));
            var img = PHUI.Img(inner.transform, "Usta", Sprite(m), Color.white);
            img.preserveAspect = true;
            // gorsel: genislik ~ic dairenin %96'si, alt kenara oturur, bas ustte payli
            var irt = img.rectTransform;
            irt.anchorMin = irt.anchorMax = new Vector2(0.5f, 0f);
            irt.pivot = new Vector2(0.5f, 0f);
            irt.sizeDelta = new Vector2(d * 0.9f, d * 0.9f);
            irt.anchoredPosition = new Vector2(0, -d * 0.02f);
            var ring = PHUI.Img(root, "Halka", PHArt.Get("portrait_ring"), Color.white);
            ring.preserveAspect = true;
            PHUI.Place(ring.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(size * 1.31f, size * 1.31f));
            return root;
        }

        public static void Set(RectTransform portrait, Mood m)
        {
            if (portrait == null) return;
            var t = portrait.Find("Ic/Usta") ?? portrait.Find("Usta");
            if (t != null) t.GetComponent<Image>().sprite = Sprite(m);
        }
    }
}
