using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace PirilHali
{
    // Ana sayfa (20 Ara 2026, Cay Ocagi duzeninden ayrildi): tam ekran yikama avlusu, ortada Pamuk.
    // Sol ustte logo, sag ustte jeton/yildiz; solda dikey raf (ayarlar, rozetler, album, dukkanim),
    // sagda dikey raf (gunun halisi, hediye, carsi). Sol altta musterinin siparis karti, sag altta buyuk yuvarlak "Yika".
    public class PHHome : MonoBehaviour
    {
        RectTransform root, inner, heroRt, titleRt, playRt, coinPill, orderRt;
        Image dailyBadge, dailyGlow, colBadge, bookBadge, giftDot, washGlow;
        RectTransform weekRt; Text weekLabel, weekBadgeText; Image weekBadge;   // v2.1 dev hali
        Text dailyBadgeText, colBadgeText, bookBadgeText;
        Text dailyLabel, colLabel, giftLabel, shopLabel, setLabel, troLabel, bookLabel;
        Image dailyCheck;
        Text playText, levelText, coinText, starText;
        CanvasGroup group;
        RawImage yard;
        // siparis karti
        Image custImg;
        Text custName, orderTitle, orderCount, orderStep;
        RectTransform orderFill;

        public static PHHome Create(RectTransform canvasRoot, RectTransform safe)
        {
            var rt = PHUI.Rect(canvasRoot, "AnaSayfa");
            PHUI.Stretch(rt);
            var h = rt.gameObject.AddComponent<PHHome>();
            h.root = rt;
            h.Build();
            return h;
        }

        void Build()
        {
            group = PHUI.Group(gameObject);

            // avlu (ekrani kaplar) + ust/alt okunurluk gecisi
            yard = new GameObject("Avlu", typeof(RectTransform)).AddComponent<RawImage>();
            yard.transform.SetParent(root, false);
            PHUI.Stretch(yard.rectTransform);
            yard.raycastTarget = false;
            var spr = PHArt.Get("bg_home");
            if (spr != null) yard.texture = spr.texture;
            var shade = new GameObject("Golgelendirme", typeof(RectTransform)).AddComponent<RawImage>();
            shade.transform.SetParent(root, false);
            PHUI.Stretch(shade.rectTransform);
            shade.raycastTarget = false;
            shade.texture = ShadeTex();

            inner = PHUI.Rect(root, "Guvenli");
            PHUI.Stretch(inner);
            inner.gameObject.AddComponent<PHSafeArea>();

            // Pamuk: avlunun ortasinda, havuzun kenarinda
            var pam = PHUI.Img(inner, "Pamuk", PHArt.Get("pamuk_cheer"), Color.white);
            pam.preserveAspect = true;
            heroRt = pam.rectTransform;
            PHUI.Place(heroRt, new Vector2(0.5f, 0), new Vector2(-20, 640), new Vector2(380, 380), new Vector2(0.5f, 0));
            heroRt.gameObject.AddComponent<PHBob>().Amp = 10f;
            var pamSh = PHUI.Img(inner, "PamukGolge", PHArt.Circle, new Color(0.02f, 0.12f, 0.16f, 0.28f));
            PHUI.Place(pamSh.rectTransform, new Vector2(0.5f, 0), new Vector2(-20, 640), new Vector2(240, 46));
            pamSh.transform.SetSiblingIndex(heroRt.GetSiblingIndex());

            // logo: sol ust, hafif egik (asili tabela gibi)
            var title = PHUI.Img(inner, "Baslik", PHArt.Get("logo_tr"), Color.white);
            title.preserveAspect = true;
            titleRt = title.rectTransform;
            PHUI.Place(titleRt, new Vector2(0, 1), new Vector2(300, -210), new Vector2(540, 330));
            titleRt.localRotation = Quaternion.Euler(0, 0, 4f);

            // sag ust: jeton ve yildiz alt alta
            coinPill = Chip("Jeton", "coin", new Vector2(-150, -84), out coinText);
            Chip("Yildiz", "star", new Vector2(-150, -190), out starText);

            // sol raf
            float rx = 104, ry = -470, gap = 178, d = 124;
            var set = RailButton("Ayarlar", "settings", new Vector2(0, 1), new Vector2(rx, ry), d, () => PHApp.I.OpenSettings(false), out setLabel);
            var tro = RailButton("Rozetler", "trophy", new Vector2(0, 1), new Vector2(rx, ry - gap), d, () => PHApp.I.OpenAchievements(), out troLabel);
            var book = RailButton("HaliAlbumu", "book", new Vector2(0, 1), new Vector2(rx, ry - gap * 2), d, () => PHApp.I.OpenBook(), out bookLabel);
            bookBadgeText = PHUI.Badge(book.transform.Find("Yuz"), PHColors.Tea, PHColors.Cream, out bookBadge);
            var col = RailButton("Koleksiyon", "collection", new Vector2(0, 1), new Vector2(rx, ry - gap * 3), d, () => PHApp.I.OpenCollection(), out colLabel);
            colBadgeText = PHUI.Badge(col.transform.Find("Yuz"), PHColors.Tea, PHColors.Cream, out colBadge);

            // sag raf
            dailyGlow = PHUI.Img(inner, "GunlukIsik", PHArt.Get("fx_glow"), new Color(0.6f, 0.95f, 1f, 0f));
            PHUI.Place(dailyGlow.rectTransform, new Vector2(1, 1), new Vector2(-rx, ry), new Vector2(280, 280));
            var daily = RailButton("GunlukHali", "daily", new Vector2(1, 1), new Vector2(-rx, ry), d, () => PHDailyCard.Show(), out dailyLabel);
            dailyBadge = PHUI.Img(daily.transform.Find("Yuz"), "Durum", PHArt.Pill, PHColors.Gold);
            PHUI.Place(dailyBadge.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, 6), new Vector2(110, 44));
            dailyBadgeText = PHUI.Txt(dailyBadge.transform, "", 24, PHColors.Ink, true);
            PHUI.Stretch(dailyBadgeText.rectTransform, 0, 2, 0, 0);
            dailyCheck = PHUI.Icon(dailyBadge.transform, "check", new Vector2(32, 32), PHColors.Cream);
            var gift = RailButton("Hediye", "gift", new Vector2(1, 1), new Vector2(-rx, ry - gap), d, () => { if (PHApp.I.ModalCount() == 0) PHGift.Show(); }, out giftLabel);
            giftDot = PHUI.Img(gift.transform.Find("Yuz"), "Nokta", PHArt.Circle, PHColors.Tea);
            PHUI.Place(giftDot.rectTransform, new Vector2(1, 1), new Vector2(-10, -10), new Vector2(38, 38));
            RailButton("Carsi", "shop", new Vector2(1, 1), new Vector2(-rx, ry - gap * 2), d, () => { if (PHApp.I.ModalCount() == 0) PHShop.Show(); }, out shopLabel);
            // v2.1: Haftanin Dev Halisi (sag raf, en alt)
            var dev = RailButton("DevHali", "cloth", new Vector2(1, 1), new Vector2(-rx, ry - gap * 3), d, () => { if (PHApp.I.ModalCount() == 0) PHWeekPanel.Show(); }, out weekLabel);
            weekRt = (RectTransform)dev.transform;
            weekBadgeText = PHUI.Badge(dev.transform.Find("Yuz"), PHColors.Tea, PHColors.Cream, out weekBadge);

            BuildOrderCard();
            BuildWash();
            Refresh();
        }

        // sag ust bilgi cipi (jeton / yildiz)
        RectTransform Chip(string name, string icon, Vector2 pos, out Text label)
        {
            var c = PHUI.Img(inner, name, PHArt.Pill, PHColors.A(PHColors.Night, 0.82f));
            PHUI.Place(c.rectTransform, new Vector2(1, 1), pos, new Vector2(240, 88));
            var b = PHUI.Img(c.transform, "Cerceve", PHArt.PillBorder, PHColors.A(PHColors.Cream, 0.55f));
            PHUI.Stretch(b.rectTransform);
            var i = PHUI.Icon(c.transform, icon, new Vector2(74, 74), Color.white);
            PHUI.Place(i.rectTransform, new Vector2(0, 0.5f), new Vector2(42, 2), new Vector2(74, 74));
            label = PHUI.Txt(c.transform, "0", 42, PHColors.Cream, true);
            PHUI.Stretch(label.rectTransform, 80, 2, 16, 0);
            return c.rectTransform;
        }

        Button RailButton(string name, string icon, Vector2 anchor, Vector2 pos, float d, System.Action a, out Text label)
        {
            var b = PHUI.RoundButton(inner, name, icon, d, PHColors.Cream, PHColors.TeaDark, a);
            PHUI.Place((RectTransform)b.transform, anchor, pos, new Vector2(d, d));
            label = PHUI.Txt(b.transform, "", 30, PHColors.Cream, true);
            PHUI.Place(label.rectTransform, new Vector2(0.5f, 0), new Vector2(0, -27), new Vector2(190, 46));
            PHUI.Fit(label, 18);
            var o = label.gameObject.AddComponent<Outline>();
            o.effectColor = new Color(0.03f, 0.13f, 0.18f, 0.85f);
            o.effectDistance = new Vector2(2, -2);
            return b;
        }

        // sol alt: siradaki musterinin siparisi (dokununca siparis defteri)
        void BuildOrderCard()
        {
            orderRt = PHUI.Rect(inner, "SiparisKarti");
            PHUI.Place(orderRt, new Vector2(0, 0), new Vector2(330, 250), new Vector2(620, 300));
            var sh = PHUI.Img(orderRt, "Golge", PHArt.Shadow, new Color(0, 0, 0, 0.4f));
            PHUI.Stretch(sh.rectTransform, -26, -40, -26, -14);
            var bg = PHUI.Img(orderRt, "Kagit", PHArt.CardBg, PHColors.Cream, true);
            PHUI.Stretch(bg.rectTransform);
            var br = PHUI.Img(bg.transform, "Dikis", PHArt.CardBorder, PHColors.A(PHColors.Wood, 0.85f));
            PHUI.Stretch(br.rectTransform);
            orderRt.localRotation = Quaternion.Euler(0, 0, -2f);
            var btn = orderRt.gameObject.AddComponent<Button>();
            btn.targetGraphic = bg;
            btn.transition = Selectable.Transition.None;
            btn.onClick.AddListener(() => { PHAudio.Tap(); StartCoroutine(PHAnim.Punch(orderRt, 0.06f)); PHApp.I.OpenMap(); });
            // ustte mandal: kagit ipe asili
            var pin = PHUI.Img(orderRt, "Mandal", PHArt.Round, PHColors.Tea);
            PHUI.Place(pin.rectTransform, new Vector2(0.5f, 1), new Vector2(0, 6), new Vector2(46, 70));
            pin.pixelsPerUnitMultiplier = 3f;
            // musteri portresi (yuvarlak)
            var face = PHUI.Img(bg.transform, "Portre", PHArt.Circle, PHColors.CreamDark);
            PHUI.Place(face.rectTransform, new Vector2(0, 0.5f), new Vector2(118, 8), new Vector2(184, 184));
            face.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            custImg = PHUI.Img(face.transform, "Musteri", PHArt.Px, Color.white);
            custImg.preserveAspect = true;
            PHUI.Place(custImg.rectTransform, new Vector2(0.5f, 0), new Vector2(0, -4), new Vector2(196, 196), new Vector2(0.5f, 0));
            var ring = PHUI.Img(bg.transform, "Halka", PHArt.Ring, PHColors.Tea);
            PHUI.Place(ring.rectTransform, new Vector2(0, 0.5f), new Vector2(118, 8), new Vector2(196, 196));
            orderStep = PHUI.Txt(bg.transform, "", 24, PHColors.TeaDark, true, TextAnchor.MiddleLeft);
            PHUI.Place(orderStep.rectTransform, new Vector2(0, 1), new Vector2(232, -28), new Vector2(370, 34), new Vector2(0, 1));
            custName = PHUI.Txt(bg.transform, "", 40, PHColors.Ink, true, TextAnchor.MiddleLeft);
            PHUI.Place(custName.rectTransform, new Vector2(0, 1), new Vector2(232, -62), new Vector2(370, 52), new Vector2(0, 1));
            PHUI.Fit(custName, 26);
            orderTitle = PHUI.Txt(bg.transform, "", 28, PHColors.InkSoft, true, TextAnchor.MiddleLeft);
            PHUI.Place(orderTitle.rectTransform, new Vector2(0, 1), new Vector2(232, -116), new Vector2(370, 40), new Vector2(0, 1));
            PHUI.Fit(orderTitle, 20);
            var bar = PHUI.Img(bg.transform, "Cubuk", PHArt.Pill, PHColors.CreamDark);
            PHUI.Place(bar.rectTransform, new Vector2(0, 0), new Vector2(232, 40), new Vector2(360, 50), new Vector2(0, 0));
            var fill = PHUI.Img(bar.transform, "Dolu", PHArt.Pill, PHColors.Green);
            orderFill = fill.rectTransform;
            orderFill.anchorMin = Vector2.zero; orderFill.anchorMax = new Vector2(0.1f, 1);
            orderFill.offsetMin = new Vector2(4, 4); orderFill.offsetMax = new Vector2(-4, -4);
            orderCount = PHUI.Txt(bar.transform, "", 28, PHColors.Ink, true);
            PHUI.Stretch(orderCount.rectTransform, 0, 2, 0, 0);
        }

        // sag alt: buyuk yuvarlak "Yika"
        void BuildWash()
        {
            washGlow = PHUI.Img(inner, "YikaIsik", PHArt.Get("fx_glow"), new Color(0.6f, 0.95f, 1f, 0.5f));
            PHUI.Place(washGlow.rectTransform, new Vector2(1, 0), new Vector2(-196, 400), new Vector2(520, 520));
            var play = PHUI.Btn(inner, "Yika", new Vector2(330, 330), PHColors.Green, () => PHApp.I.Play(), PHArt.BtnCircle);
            playRt = (RectTransform)play.transform;
            PHUI.Place(playRt, new Vector2(1, 0), new Vector2(-196, 400), new Vector2(330, 330));
            var face = play.transform.Find("Yuz");
            var ring = PHUI.Img(face, "Halka", PHArt.Ring, PHColors.A(PHColors.Cream, 0.9f));
            PHUI.Stretch(ring.rectTransform, 10, 18, 10, 6);
            var ic = PHUI.Icon(face, "sponge", new Vector2(120, 120), Color.white);
            PHUI.Place(ic.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 76), new Vector2(116, 116));
            playText = PHUI.Fit(PHUI.Txt(face, "", 66, PHColors.Cream, true), 34);
            PHUI.Place(playText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -12), new Vector2(208, 80));   // kesik cizgili halkanin icinde kalsin
            var s1 = playText.gameObject.AddComponent<Shadow>();
            s1.effectColor = new Color(0, 0, 0, 0.3f); s1.effectDistance = new Vector2(0, -3);
            levelText = PHUI.Txt(face, "", 30, PHColors.A(PHColors.Cream, 0.92f), true);
            PHUI.Place(levelText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -68), new Vector2(190, 44)); PHUI.Fit(levelText, 20);
        }

        // ustte %22 ve altta %24 hafif koyu, orta acik (avlu acik renkli: daha hafif)
        static Texture2D shadeTex;
        static Texture2D ShadeTex()
        {
            if (shadeTex != null) return shadeTex;
            const int H = 256;
            shadeTex = new Texture2D(1, H, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            for (int y = 0; y < H; y++)
            {
                float v = y / (H - 1f);
                float a = Mathf.Max(Mathf.Clamp01((0.24f - v) / 0.24f) * 0.45f, Mathf.Clamp01((v - 0.78f) / 0.22f) * 0.40f);
                shadeTex.SetPixel(0, y, new Color(0.02f, 0.10f, 0.14f, a));
            }
            shadeTex.Apply();
            return shadeTex;
        }

        Vector2 lastRootSize;

        void FitYard()
        {
            var sz = root.rect.size;
            if (yard.texture == null || sz.x < 1f || sz.y < 1f) return;
            lastRootSize = sz;
            float a = sz.x / sz.y, ta = (float)yard.texture.width / yard.texture.height;
            yard.uvRect = a < ta ? new Rect(0.5f - a / ta * 0.5f, 0, a / ta, 1) : new Rect(0, 0.5f - ta / a * 0.5f, 1, ta / a);
        }

        void RefreshOrder()
        {
            int stop = PHJourney.CurrentStop;
            var spr = PHArt.Get(PHJourney.Image(stop));
            if (spr != null) custImg.sprite = spr;
            custName.text = PHJourney.Name(stop);
            orderTitle.text = PHJourney.Order(stop);
            orderStep.text = PHLoc2.F("home.stop", stop + 1, PHJourney.Count);
            int a0 = PHJourney.StartOf(stop), b0 = PHJourney.EndOf(stop);
            int doneHere = Mathf.Clamp(PHJourney.CompletedLevels - a0 + 1, 0, b0 - a0 + 1);
            orderCount.text = PHLoc2.F("order.rugs", doneHere, b0 - a0 + 1);
            orderFill.anchorMax = new Vector2(Mathf.Max(0.08f, PHJourney.Progress(stop)), 1);
        }

        public void Refresh()
        {
            ((Image)titleRt.GetComponent<Image>()).sprite = PHArt.Get(PHLoc.Idx == 0 ? "logo_tr" : "logo_en");
            RefreshOrder();
            giftLabel.text = PHLoc2.T("home.gift");
            shopLabel.text = PHLoc2.T("home.shop");
            setLabel.text = PHLoc.T("set.title");
            troLabel.text = PHLoc2.T("st.badges");
            bookLabel.text = PHLoc2.T("st.album");
            giftDot.gameObject.SetActive(PHGift.Ready);
            // ilk bolumlerde yeni oyuncunun kafasi karismasin
            weekRt.gameObject.SetActive(PHSave.level >= 5);
            weekLabel.text = PHLoc2.T("wr.btn");
            int yeniParca = PHWeekRug.Clean - PHWeekRug.Seen;
            weekBadge.gameObject.SetActive(yeniParca > 0 || PHWeekRug.AnyReady);
            weekBadgeText.text = yeniParca > 0 ? yeniParca.ToString() : "!";
            colLabel.text = PHLoc.T("col.btn");
            int nc = PHCollection.NewCount();
            colBadge.gameObject.SetActive(nc > 0);
            colBadgeText.text = nc.ToString();
            int nb = PHAlbum.UnseenCount();
            bookBadge.gameObject.SetActive(nb > 0);
            bookBadgeText.text = nb.ToString();
            bool dd = PHSave.DailyDoneToday;
            dailyLabel.text = PHLoc.T("daily.btn");
            dailyBadge.color = dd ? PHColors.Green : PHColors.Gold;
            dailyBadgeText.text = dd ? "" : PHLoc.T("daily.ready");
            dailyCheck.gameObject.SetActive(dd);
            dailyBadge.rectTransform.sizeDelta = dd ? new Vector2(60, 44) : new Vector2(Mathf.Max(100, dailyBadgeText.preferredWidth + 32), 44);
            playText.text = PHLoc.T("home.play");
            int n = PHSave.level;
            levelText.text = PHLevels.IsMaster(n) ? PHLoc.F("master", n - PHLevels.Count) : PHLoc.F("level", n);
            coinText.text = PHSave.coins.ToString();
            starText.text = PHSave.TotalStars().ToString();
        }

        void Update()
        {
            if (group.alpha < 0.05f) return;
            if (root.rect.size != lastRootSize) FitYard();
            // Yika butonunun arkasinda su isigi nabzi
            float k = 0.35f + 0.18f * Mathf.Sin(PHTime.T * 2.0f);
            washGlow.color = new Color(0.6f, 0.95f, 1f, k);
            float s = 1f + 0.025f * Mathf.Sin(PHTime.T * 2.0f);
            if (!PHSave.reduceMotion) playRt.localScale = new Vector3(s, s, 1);
            float dk = PHSave.DailyDoneToday ? 0f : 0.25f + 0.2f * Mathf.Sin(PHTime.T * 2.4f);
            dailyGlow.color = new Color(0.6f, 0.95f, 1f, dk);
        }

        public bool IsOpen => gameObject.activeSelf && group.alpha > 0.01f;

        public void Show(bool animate)
        {
            Refresh();
            gameObject.SetActive(true);
            group.blocksRaycasts = true;
            StopAllCoroutines();
            FitYard();
            if (!animate) { group.alpha = 1; return; }
            StartCoroutine(Enter());
        }

        IEnumerator Enter()
        {
            group.alpha = 0;
            Vector2 tp = titleRt.anchoredPosition, op = orderRt.anchoredPosition;
            Vector3 ps = playRt.localScale;
            yield return PHAnim.Run(0.55f, t =>
            {
                float e = PHAnim.OutCubic(t);
                group.alpha = Mathf.Clamp01(t * 2.2f);
                titleRt.anchoredPosition = tp + new Vector2(-60f * (1 - e), 0);
                orderRt.anchoredPosition = op + new Vector2(0, -60f * (1 - PHAnim.OutBack(t)));
                playRt.localScale = Vector3.one * Mathf.LerpUnclamped(0.6f, 1f, PHAnim.OutBack(t));
            });
            titleRt.anchoredPosition = tp; orderRt.anchoredPosition = op; playRt.localScale = Vector3.one;
        }

        public void Hide()
        {
            group.blocksRaycasts = false;
            if (!gameObject.activeInHierarchy) return;
            StopAllCoroutines();
            StartCoroutine(HideRoutine());
        }

        IEnumerator HideRoutine()
        {
            float a0 = group.alpha;
            yield return PHAnim.Run(0.3f, t => group.alpha = Mathf.Lerp(a0, 0f, PHAnim.OutCubic(t)));
            gameObject.SetActive(false);
        }
    }
}
