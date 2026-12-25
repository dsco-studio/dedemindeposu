using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PirilHali
{
    // Kodla uGUI uretimi icin kucuk fabrika. Tasarim cozunurlugu 1080x1920.
    public static class PHUI
    {
        public static RectTransform Rect(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        public static RectTransform Stretch(RectTransform rt, float l = 0, float b = 0, float r = 0, float t = 0)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(l, b);
            rt.offsetMax = new Vector2(-r, -t);
            return rt;
        }

        // anchor: (0..1, 0..1) ekran icindeki nokta; pos: o noktaya gore piksel kayma
        public static RectTransform Place(RectTransform rt, Vector2 anchor, Vector2 pos, Vector2 size, Vector2? pivot = null)
        {
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = pivot ?? new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        public static Image Img(Transform parent, string name, Sprite s, Color c, bool raycast = false)
        {
            var rt = Rect(parent, name);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = s;
            img.color = c;
            img.raycastTarget = raycast;
            if (s != null && s.border.sqrMagnitude > 0) img.type = UnityEngine.UI.Image.Type.Sliced;
            if (s != null && (s.name == "ui_pill" || s.name == "ui_pill_border")) rt.gameObject.AddComponent<PHHap>();
            return img;
        }

        public static Text Txt(Transform parent, string str, int size, Color c, bool bold = false,
                                TextAnchor align = TextAnchor.MiddleCenter)
        {
            var rt = Rect(parent, "Yazi");
            var tx = rt.gameObject.AddComponent<Text>();
            tx.font = bold ? PHArt.BoldFont : PHArt.UIFont;
            tx.text = str;
            tx.fontSize = size;
            tx.color = c;
            tx.alignment = align;
            tx.raycastTarget = false;
            tx.horizontalOverflow = HorizontalWrapMode.Wrap;
            tx.verticalOverflow = VerticalWrapMode.Overflow;
            tx.lineSpacing = 1.05f;
            if (size >= 14 && size <= 44) { rt.gameObject.AddComponent<PHBuyuk>().taban = size; if (PHSave.big) tx.fontSize = Mathf.RoundToInt(size * 1.16f); }
            return tx;
        }

        // yumusak golgeli kart
        public static Image Card(Transform parent, string name, Vector2 size, Color c, float shadow = 0.28f)
        {
            var root = Rect(parent, name);
            root.sizeDelta = size;
            var sh = Img(root, "Golge", PHArt.Shadow, new Color(0.12f, 0.05f, 0.02f, shadow));
            Stretch(sh.rectTransform, -34, -46, -34, -22);
            var bg = Img(root, "Zemin", PHArt.CardBg, c, true);
            Stretch(bg.rectTransform);
            // ince altin cerceve
            var br = Img(bg.transform, "Cerceve", PHArt.CardBorder, PHColors.A(PHColors.Wood, 0.85f));
            Stretch(br.rectTransform);
            return bg;
        }

        // buyuk madalyonlar icin yapay zeka altin halka (ebeveyn dairenin ustune, biraz tasarak)
        public static Image GoldRing(Transform parent)
        {
            var r = Img(parent, "Halka", PHArt.Get("portrait_ring"), Color.white);
            r.preserveAspect = true;
            var rt = r.rectTransform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            float pad = ((RectTransform)parent).sizeDelta.x * 0.05f;
            rt.offsetMin = new Vector2(-pad, -pad); rt.offsetMax = new Vector2(pad, pad);
            return r;
        }

        // ikon + yazi grubunu bulundugu kutunun tam ortasina hizalar (yazi genisligi olculur)
        public static void CenterRow(Graphic icon, Text t, float gap = 10f, float maxW = 0f, float dy = 2f)
        {
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.alignment = TextAnchor.MiddleCenter;
            float tw = t.preferredWidth;
            if (maxW > 0 && tw > maxW)
            {
                t.fontSize = Mathf.Max(14, Mathf.FloorToInt(t.fontSize * maxW / tw));
                tw = t.preferredWidth;
            }
            float iw = icon.rectTransform.sizeDelta.x;
            float total = iw + gap + tw;
            var irt = icon.rectTransform;
            irt.anchorMin = irt.anchorMax = new Vector2(0.5f, 0.5f); irt.pivot = new Vector2(0.5f, 0.5f);
            irt.anchoredPosition = new Vector2(-total / 2f + iw / 2f, dy);
            var trt = t.rectTransform;
            trt.anchorMin = trt.anchorMax = new Vector2(0.5f, 0.5f); trt.pivot = new Vector2(0.5f, 0.5f);
            trt.sizeDelta = new Vector2(tw + 6, Mathf.Max(trt.sizeDelta.y, t.fontSize * 1.6f));
            trt.anchoredPosition = new Vector2(-total / 2f + iw + gap + tw / 2f, dy);
        }

        // ikon ve kisa yazilardan olusan satir (yazi yerine gorsel): "@ikon" ikon, digerleri yazi; " " bosluk.
        // Hepsi olculup kutunun tam ortasina dizilir.
        public static RectTransform IconRow(Transform parent, float h, Color textColor, params string[] parts)
        {
            var row = Rect(parent, "IkonSatiri");
            row.anchorMin = row.anchorMax = new Vector2(0.5f, 0.5f);
            row.anchoredPosition = new Vector2(0, 4);
            var items = new System.Collections.Generic.List<RectTransform>();
            var widths = new System.Collections.Generic.List<float>();
            foreach (var p in parts)
            {
                if (p == " ") { items.Add(null); widths.Add(h * 0.45f); continue; }
                if (p.StartsWith("@"))
                {
                    var ic = Icon(row, p.Substring(1), new Vector2(h, h), PHArt.IsColorIcon(p.Substring(1)) ? Color.white : textColor);
                    items.Add(ic.rectTransform); widths.Add(h);
                }
                else
                {
                    var t = Txt(row, p, Mathf.RoundToInt(h * 0.72f), textColor, true);
                    t.horizontalOverflow = HorizontalWrapMode.Overflow;
                    float w = t.preferredWidth + 4;
                    t.rectTransform.sizeDelta = new Vector2(w, h);
                    var o = t.gameObject.AddComponent<Shadow>();
                    o.effectColor = new Color(0, 0, 0, 0.25f); o.effectDistance = new Vector2(0, -2);
                    items.Add(t.rectTransform); widths.Add(w);
                }
            }
            const float gap = 6f;
            float total = 0; foreach (var w in widths) total += w; total += gap * (widths.Count - 1);
            float x = -total / 2f;
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i] != null)
                {
                    items[i].anchorMin = items[i].anchorMax = items[i].pivot = new Vector2(0.5f, 0.5f);
                    items[i].anchoredPosition = new Vector2(x + widths[i] / 2f, 0);
                }
                x += widths[i] + gap;
            }
            row.sizeDelta = new Vector2(total, h);
            return row;
        }

        // pencere zemini: ceviz cerceveli parsomen (9 dilim), altinda yumusak golge
        public static Image Panel(Transform parent, string name, Vector2 size)
        {
            var root = Rect(parent, name);
            root.sizeDelta = size;
            var sh = Img(root, "Golge", PHArt.Shadow, new Color(0.10f, 0.04f, 0.01f, 0.40f));
            Stretch(sh.rectTransform, -40, -56, -40, -26);
            var bg = Img(root, "Zemin", PHArt.Panel, Color.white, true);
            bg.pixelsPerUnitMultiplier = 1.3f;   // cerceve ~32 px: icerige yer kalsin
            Stretch(bg.rectTransform);
            return bg;
        }

        // basligin arkasina serit (kirmizi/yesil); yazinin genisligine gore uzar
        public static Image Ribbon(Transform parent, Text title, bool green = false, float enCok = 820f)
        {
            var r = Img(parent, "Serit", green ? PHArt.RibbonGreen : PHArt.RibbonRed, Color.white);
            r.preserveAspect = false;
            var trt = title.rectTransform;
            r.rectTransform.anchorMin = trt.anchorMin; r.rectTransform.anchorMax = trt.anchorMax;
            r.rectTransform.pivot = trt.pivot;
            float w = Mathf.Clamp(title.preferredWidth + 260, 520, enCok);
            r.rectTransform.sizeDelta = new Vector2(w, Mathf.Min(w * 0.27f, 150f));
            trt.sizeDelta = new Vector2(w * 0.68f, trt.sizeDelta.y); Fit(title, 28);   // yazi seridin duz bandindan tasmasin (uclar kuyruk)
            // seridin kumas bandinin merkezi gorsel merkezinin biraz ustunde (gorselden olculdu): yazi bandin ortasina gelsin
            r.rectTransform.anchoredPosition = trt.anchoredPosition + new Vector2(0, -r.rectTransform.sizeDelta.y * 0.066f);
            r.transform.SetSiblingIndex(title.transform.GetSiblingIndex());
            title.color = PHColors.Cream;
            var o = title.GetComponent<Outline>();
            if (o == null) o = title.gameObject.AddComponent<Outline>();
            o.effectColor = new Color(0.04f, 0.13f, 0.20f, 0.7f);
            o.effectDistance = new Vector2(2, -2);
            return r;
        }

        public static Button Btn(Transform parent, string name, Vector2 size, Color c, Action onClick,
                                    Sprite sprite = null, bool shadow = true)
        {
            var rt = Rect(parent, name);
            rt.sizeDelta = size;
            if (shadow)
            {
                var sh = Img(rt, "Golge", sprite ?? PHArt.Btn3D, new Color(0.10f, 0.04f, 0.01f, 0.28f));
                Stretch(sh.rectTransform, 2, -9, 2, 9);
            }
            var face = Img(rt, "Yuz", sprite ?? PHArt.Btn3D, c, true);
            Stretch(face.rectTransform);
            var b = rt.gameObject.AddComponent<Button>();
            b.targetGraphic = face;
            b.transition = Selectable.Transition.None;
            var nav = b.navigation; nav.mode = Navigation.Mode.None; b.navigation = nav;
            b.onClick.AddListener(() =>
            {
                PHAudio.Tap();
                PHHaptics.Play(PHHaptics.Kind.Light);
                onClick?.Invoke();
            });
            rt.gameObject.AddComponent<PHPress>().Target = face.rectTransform;
            return b;
        }

        // v2.0: tek/az satirlik etiket kutusuna sigmazsa yaziyi kucult (en az min punto). Kutu en az bir satir almali.
        // 3B sahnenin uzerindeki kucuk yazilarin arkasina oturan, yaziya gore genisleyen koyu serit
        public static void Zeminle(Text t, float bosluk = 26, float boy = 40, float koyu = .58f) { var z = Img(t.transform.parent, "YaziZemini", PHArt.Pill, PHColors.A(PHColors.Night, koyu)); z.raycastTarget = false; z.pixelsPerUnitMultiplier = 128f / boy; z.transform.SetSiblingIndex(t.transform.GetSiblingIndex()); var e = z.gameObject.AddComponent<PHYaziZemini>(); e.yazi = t; e.bosluk = bosluk; e.boy = boy; }

        public static Text Fit(Text t, int min)
        {
            t.resizeTextForBestFit = true;
            t.resizeTextMinSize = Mathf.Min(min, t.fontSize);
            t.resizeTextMaxSize = t.fontSize;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            return t;
        }

        public static Text Label(Button b, string str, int size, Color c, bool bold = true)
        {
            var face = b.transform.Find("Yuz");
            var t = Txt(face, str, size, c, bold);
            Stretch(t.rectTransform, 24, 12, 24, 0);       // alt 3B dudak payi
            var sh = t.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0, 0, 0, 0.22f);
            sh.effectDistance = new Vector2(0, -3);
            return t;
        }

        public static Image Icon(Transform parent, string icon, Vector2 size, Color c)
        {
            // renkli (v2.0) ikonlar boyanmaz: yalnizca saydamlik alinir; soluk istenmisse (a < 0.5) gri tonlanir
            if (PHArt.IsColorIcon(icon)) c = c.a < 0.5f ? new Color(0.75f, 0.72f, 0.68f, Mathf.Max(c.a, 0.35f)) : new Color(1f, 1f, 1f, c.a);
            var img = Img(parent, "Ikon", PHArt.Icon(icon), c);
            img.rectTransform.sizeDelta = size;
            img.preserveAspect = true;
            return img;
        }

        // ikon butonu: Piril Hali'da yuvarlak degil, yumusak koseli "sabun kalibi" (turkuaz cerceveli)
        public static Button RoundButton(Transform parent, string name, string icon, float d, Color c, Color iconColor, Action onClick)
        {
            var b = Btn(parent, name, new Vector2(d, d), c, onClick, PHArt.Round);
            var face = b.transform.Find("Yuz");
            float ppm = Mathf.Max(1f, 120f / d);
            face.GetComponent<Image>().pixelsPerUnitMultiplier = ppm;
            var shd = b.transform.Find("Golge");
            if (shd != null) shd.GetComponent<Image>().pixelsPerUnitMultiplier = ppm;
            var ring = Img(face, "Halka", PHArt.CardBorder, PHColors.A(PHColors.Wood, 0.9f));
            ring.pixelsPerUnitMultiplier = 128f / Mathf.Max(60f, d);
            Stretch(ring.rectTransform);
            var ic = Icon(face, icon, new Vector2(d * 0.62f, d * 0.62f), iconColor);
            ic.rectTransform.anchoredPosition = new Vector2(0, d * 0.02f);
            return b;
        }

        // sag ustte kucuk sayi rozeti
        public static Text Badge(Transform parent, Color bg, Color fg, out Image badge)
        {
            badge = Img(parent, "Rozet", PHArt.Pill, bg);
            badge.rectTransform.anchorMin = badge.rectTransform.anchorMax = new Vector2(0.86f, 0.86f);
            badge.rectTransform.sizeDelta = new Vector2(66, 58);
            var t = Txt(badge.transform, "0", 32, fg, true);
            Stretch(t.rectTransform, 0, 2, 0, 0);
            return t;
        }

        // Secili koleksiyonla cizilen cay: tabak + sivi + bardak (+ istege bagli buhar) katmanlari.
        // Oranlar tools/art/hero_layers.py ciktisi (x0, y0, x1, y1; sol-ust 0..1).
        public static CanvasGroup Group(GameObject go)
        {
            var g = go.GetComponent<CanvasGroup>();
            if (g == null) g = go.AddComponent<CanvasGroup>();
            return g;
        }

        // tam ekran karartma + tiklamayi yutma
        public static Image Dim(Transform parent, float alpha = 0.55f, Action onClick = null)
        {
            var d = Img(parent, "Karartma", PHArt.Px, new Color(0.06f, 0.03f, 0.02f, alpha), true);
            Stretch(d.rectTransform, -10, -10, -10, -10);
            if (onClick != null)
            {
                var b = d.gameObject.AddComponent<Button>();
                b.transition = Selectable.Transition.None;
                b.onClick.AddListener(() => onClick());
            }
            return d;
        }

        public static IEnumerator ShowModal(RectTransform card, CanvasGroup g)
        {
            g.alpha = 0f;
            // hareketi azalt: sicramasiz, yalnizca yumusak belirme
            bool calm = PHSave.reduceMotion;
            float s0 = calm ? 0.98f : 0.85f;
            card.localScale = Vector3.one * s0;
            yield return PHAnim.Run(calm ? 0.22f : 0.3f, t =>
            {
                g.alpha = PHAnim.OutCubic(t * 1.6f);
                card.localScale = Vector3.one * Mathf.LerpUnclamped(s0, 1f, calm ? PHAnim.OutCubic(t) : PHAnim.OutBack(t, 1.8f));
            });
        }

        public static IEnumerator HideModal(RectTransform card, CanvasGroup g, Action done)
        {
            g.interactable = false;
            g.blocksRaycasts = false;
            yield return PHAnim.Run(0.18f, t =>
            {
                g.alpha = 1f - t;
                card.localScale = Vector3.one * Mathf.Lerp(1f, 0.92f, t);
            });
            done?.Invoke();
        }
    }

    // Basma animasyonu: bas -> kucul, birak -> esneyerek geri gel
    public class PHPress : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public RectTransform Target;
        float cur = 1f, goal = 1f, vel;

        public void OnPointerDown(PointerEventData e) => goal = 0.92f;
        public void OnPointerUp(PointerEventData e) => goal = 1f;
        public void OnPointerExit(PointerEventData e) => goal = 1f;

        void OnDisable() { cur = goal = 1f; vel = 0; if (Target) Target.localScale = Vector3.one; }

        void Update()
        {
            if (Target == null) return;
            // yay: hizli inis, sekerek donus
            float k = 520f, d = 22f;
            float dt = Mathf.Min(PHTime.Dt, 0.033f);
            vel += ((goal - cur) * k - vel * d) * dt;
            cur += vel * dt;
            Target.localScale = new Vector3(cur, cur, 1f);
        }
    }

    // Cihazin guvenli alanina gore icerigi daraltir (centik, ev cubugu)
    public class PHSafeArea : MonoBehaviour
    {
        RectTransform rt;
        Rect last;
        Vector2Int lastScreen;

        void Awake() { rt = (RectTransform)transform; Apply(); }
        void Update()
        {
            if (PHKenar.Alan != last || lastScreen.x != Screen.width || lastScreen.y != Screen.height) Apply();
        }

        void Apply()
        {
            var sa = PHKenar.Alan;
            last = sa;
            lastScreen = new Vector2Int(Screen.width, Screen.height);
            if (Screen.width <= 0 || Screen.height <= 0) return;
            float x0 = PHSutun.X0, w = Mathf.Max(1f, PHSutun.W);                        // yatayda sutuna gore
            rt.anchorMin = new Vector2(Mathf.Clamp01((sa.xMin - x0) / w), sa.yMin / Screen.height);
            rt.anchorMax = new Vector2(Mathf.Clamp01((sa.xMax - x0) / w), sa.yMax / Screen.height);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }
    }

    // Tahtaya dokunma: tum ekrani kaplayan seffaf alan
    public class PHTapArea : Graphic, IPointerDownHandler
    {
        public Action<Vector2> OnTap;
        protected override void OnPopulateMesh(VertexHelper vh) => vh.Clear();
        public void OnPointerDown(PointerEventData e) => OnTap?.Invoke(e.position);
    }

    // Kisa bilgi mesaji (ustte belirip kaybolur)
    public class PHToast : MonoBehaviour
    {
        static PHToast inst;
        RectTransform card;
        Text text;
        CanvasGroup g;
        Coroutine co;

        public static void Create(Transform parent)
        {
            var rt = PHUI.Rect(parent, "Bildirim");
            PHUI.Place(rt, new Vector2(0.5f, 1f), new Vector2(0, -262), new Vector2(760, 110), new Vector2(0.5f, 1f));
            inst = rt.gameObject.AddComponent<PHToast>();
            inst.card = rt;
            var bg = PHUI.Img(rt, "Zemin", PHArt.Pill, PHColors.A(PHColors.Ink, 0.92f));
            PHUI.Stretch(bg.rectTransform);
            inst.text = PHUI.Txt(rt, "", 38, PHColors.Cream, true);
            PHUI.Stretch(inst.text.rectTransform, 30, 0, 30, 0);
            inst.g = PHUI.Group(rt.gameObject);
            inst.g.alpha = 0;
            inst.g.blocksRaycasts = false;
        }

        public static void Show(string msg, float seconds = 1.8f)
        {
            if (inst == null) return;
            if (inst.co != null) inst.StopCoroutine(inst.co);
            inst.co = inst.StartCoroutine(inst.Run(msg, seconds));
        }

        IEnumerator Run(string msg, float seconds)
        {
            text.text = msg;
            float w = Mathf.Clamp(text.preferredWidth + 110, 360, 980);
            card.sizeDelta = new Vector2(w, 110);
            card.sizeDelta = new Vector2(w, Mathf.Max(110, text.preferredHeight + 44));      // iki satir da kutunun icinde kalsin
            float y1 = (PHApp.I != null && !PHApp.I.HomeOpen ? -392 : -262) - ((RectTransform)transform.parent).rect.height * PHKenar.Ust;           // 3.0: oyunda hedef ciplerinin altinda, halinin ustunde
            yield return PHAnim.Run(0.25f, t =>
            {
                g.alpha = t;
                card.anchoredPosition = new Vector2(0, Mathf.Lerp(y1 + 50, y1, PHAnim.OutBack(t)));
            });
            yield return PHTime.Wait(seconds);
            yield return PHAnim.Run(0.25f, t => g.alpha = 1f - t);
            co = null;
        }
    }

    // Buyuk yazi secenegi: kucuk yazilar %16 buyur; kutusu yetmezse eski boyuna kadar kuculur (tasma olmaz).
    // Ayar degisince acik ekrandaki yazilar da hemen yenilenir (Yenile).
    public class PHBuyuk : MonoBehaviour
    {
        const float Kat = 1.16f;
        static readonly System.Collections.Generic.HashSet<PHBuyuk> hepsi = new System.Collections.Generic.HashSet<PHBuyuk>();
        public int taban; bool buyudu, sigdirdi; int asil;
        public static void Yenile() { foreach (var b in hepsi) if (b != null) b.enabled = true; }
        void Awake() { hepsi.Add(this); buyudu = PHSave.big; }
        void OnDestroy() => hepsi.Remove(this);

        void LateUpdate()
        {
            enabled = false; var t = GetComponent<Text>(); if (t == null) return;
            if (buyudu != PHSave.big)
            {
                buyudu = PHSave.big; float k = buyudu ? Kat : 1f / Kat;
                if (asil > 0) { t.fontSize = asil; asil = 0; }
                if (sigdirdi) { t.resizeTextForBestFit = false; t.verticalOverflow = VerticalWrapMode.Overflow; sigdirdi = false; }
                if (t.resizeTextForBestFit) t.resizeTextMaxSize = Mathf.RoundToInt(t.resizeTextMaxSize * k); else t.fontSize = Mathf.RoundToInt(t.fontSize * k);
            }
            if (!buyudu || t.resizeTextForBestFit) return;
            var r = t.rectTransform.rect; if (r.width < 24 || r.height < 14) return; if (t.preferredWidth <= r.width && t.preferredHeight <= r.height + 6) return;
            int en = Mathf.Max(12, taban - 6); float satir = t.font == null ? 1.2f : t.font.lineHeight / (float)Mathf.Max(1, t.font.fontSize);
            if (en * satir * t.lineSpacing > r.height)
            {
                // kutu tek satirdan alcak (yazi bilerek dikeyde tasiyor): "sigdir" yazinin tamamini gizlerdi; yalniz enine sigdir
                if (t.preferredWidth > r.width) { asil = t.fontSize; t.fontSize = Mathf.Max(en, Mathf.FloorToInt(t.fontSize * r.width / t.preferredWidth)); }
                return;
            }
            t.resizeTextForBestFit = true; t.resizeTextMaxSize = t.fontSize; t.resizeTextMinSize = en;
            if (t.verticalOverflow == VerticalWrapMode.Overflow) { t.verticalOverflow = VerticalWrapMode.Truncate; sigdirdi = true; }
        }
    }

    // Hap bicimli cubuk ve rozet: kose yaricapi her boyda yuksekligin yarisi olur.
    // (Dilimli gorselin kenari 63 px; daha alcak cubuklarda kose yalniz dikeyde ezilip elips gibi gorunuyordu.)
    public class PHHap : MonoBehaviour
    {
        void Start() => Ayarla();
        void OnRectTransformDimensionsChange() => Ayarla();
        void Ayarla()
        {
            var i = GetComponent<Image>(); if (i == null || i.sprite == null) return;
            float h = ((RectTransform)transform).rect.height, b = i.sprite.border.y + i.sprite.border.w; if (h < 4f || b <= 0f) return;
            float m = b / (h * Mathf.Max(0.01f, i.pixelsPerUnit)); if (m > 1.001f && Mathf.Abs(m - i.pixelsPerUnitMultiplier) > 0.01f) i.pixelsPerUnitMultiplier = m;
        }
    }

    public class PHYaziZemini : MonoBehaviour
    {
        public Text yazi; public float bosluk = 26, boy = 40; string son; float w; RectTransform r; Graphic g;
        void LateUpdate()
        {
            if (yazi == null) { Destroy(gameObject); return; } if (r == null) { r = (RectTransform)transform; g = GetComponent<Graphic>(); } var y = yazi.rectTransform;
            if (son != yazi.text || w != y.rect.width) { son = yazi.text; w = y.rect.width; g.enabled = !string.IsNullOrEmpty(son); float k = yazi.preferredWidth; r.anchorMin = y.anchorMin; r.anchorMax = y.anchorMax; r.pivot = y.pivot; r.sizeDelta = new Vector2(Mathf.Min(k, w) + bosluk, boy); }
            if (r.anchoredPosition != y.anchoredPosition) r.anchoredPosition = y.anchoredPosition; if (r.localScale != y.localScale) r.localScale = y.localScale;
        }
    }
}
