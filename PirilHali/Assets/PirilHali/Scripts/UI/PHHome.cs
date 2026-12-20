using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace PirilHali
{
    // Acilis ekrani: logo, duragin resmi, Pamuk, yolculuk karti, altta "Oyna".
    // Oyun tahtasi bu ekran acikken gizlidir.
    public class PHHome : MonoBehaviour
    {
        RectTransform root, inner, heroRt, titleRt, playRt, steamRoot, coinPill, dailyRt;
        Image dailyBadge, dailyGlow;
        Text dailyBadgeText, dailyLabel;
        Image dailyCheck, colBadge, bookBadge;
        Text colLabel, colBadgeText, bookBadgeText;
        Text sub, playText, levelText, coinText, starText;
        Image glow, divider;
        CanvasGroup group;
        float steamTimer;
        // v2.0: arka planda bulunulan duragin resmi + yolculuk karti
        RawImage cityBg;
        Text cityName, cityLevels;
        RectTransform cityFill;
        Text giftLabel, shopLabel; Image giftDot;
        Text stopLabel; Image cityThumb;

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

            // v2.0: duragin resmi (ekrani kaplar) + ustte/altta okunurluk icin koyu gecis
            cityBg = new GameObject("SehirResmi", typeof(RectTransform)).AddComponent<RawImage>();
            cityBg.transform.SetParent(root, false);
            PHUI.Stretch(cityBg.rectTransform);
            cityBg.raycastTarget = false;
            var shade = new GameObject("Golgelendirme", typeof(RectTransform)).AddComponent<RawImage>();
            shade.transform.SetParent(root, false);
            PHUI.Stretch(shade.rectTransform);
            shade.raycastTarget = false;
            shade.texture = ShadeTex();

            inner = PHUI.Rect(root, "Guvenli");
            PHUI.Stretch(inner);
            inner.gameObject.AddComponent<PHSafeArea>();

            // sahne: cayin arkasinda sicak isik havuzu
            glow = PHUI.Img(inner, "Isik", PHArt.Get("fx_glow"), new Color(1f, 0.77f, 0.43f, 0.30f));
            PHUI.Place(glow.rectTransform, new Vector2(0.5f, 0.18f), new Vector2(0, 470), new Vector2(1150, 1150));

            // buhar katmani (bardagin arkasinda degil onunde, ustten cikar)
            // secili koleksiyon bardagi ve tabagi ile cizilir (katmanli)
            // v2.0: Pamuk, yolculuk kartinin ustune oturur (hafif sallanir)
            var pam = PHUI.Img(inner, "Pamuk", PHArt.Get("pamuk_cheer"), Color.white);
            pam.preserveAspect = true;
            heroRt = pam.rectTransform;
            PHUI.Place(heroRt, new Vector2(0.5f, 0), new Vector2(285, 1000), new Vector2(270, 270), new Vector2(0.5f, 0));
            steamRoot = PHUI.Rect(inner, "Buhar");
            PHUI.Place(steamRoot, new Vector2(0.5f, 0.18f), new Vector2(0, 822), new Vector2(10, 10));

            // baslik + susleme + alt baslik
            var title = PHUI.Img(inner, "Baslik", PHArt.Get("logo_tr"), Color.white);
            title.preserveAspect = true;
            titleRt = title.rectTransform;
            PHUI.Place(titleRt, new Vector2(0.5f, 1), new Vector2(0, -300), new Vector2(760, 470));   // v2.0: Piril Hali logosu (dile gore)
            divider = PHUI.Img(inner, "Susleme", PHArt.Get("home_divider"), Color.white);
            divider.preserveAspect = true;
            PHUI.Place(divider.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -540), new Vector2(560, 40));
            divider.gameObject.SetActive(false);
            // alt baslik: manzara uzerinde okunur kalsin diye koyu yari saydam serit
            // alt baslik: logonun altinda kirmizi kumas serit
            var subBg = PHUI.Img(inner, "AltBaslikZemin", PHArt.RibbonRed, Color.white);
            PHUI.Place(subBg.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -612), new Vector2(640, 150));
            sub = PHUI.Txt(inner, "", 36, new Color(1f, 0.95f, 0.82f, 1f), true);
            PHUI.Place(sub.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -598), new Vector2(900, 54));
            var sh = sub.gameObject.AddComponent<Outline>();
            sh.effectColor = new Color(0.12f, 0.05f, 0.01f, 0.8f);
            sh.effectDistance = new Vector2(2, -2);

            // oyna
            // alt duzen (alttan yukari): 4 yuvarlak dugme satiri, ustunde genis Oyna, onun ustunde yolculuk karti
            var play = PHUI.Btn(inner, "Oyna", new Vector2(660, 190), PHColors.Green, () => PHApp.I.Play());
            playRt = (RectTransform)play.transform;
            PHUI.Place(playRt, new Vector2(0.5f, 0), new Vector2(0, 500), new Vector2(660, 190));
            var face = play.transform.Find("Yuz");
            playText = PHUI.Txt(face, "", 68, PHColors.Cream, true);
            PHUI.Place(playText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 28), new Vector2(520, 84));
            var s1 = playText.gameObject.AddComponent<Shadow>();
            s1.effectColor = new Color(0, 0, 0, 0.25f); s1.effectDistance = new Vector2(0, -3);
            levelText = PHUI.Txt(face, "", 32, PHColors.A(PHColors.Cream, 0.88f), true);
            PHUI.Place(levelText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -30), new Vector2(520, 46));

            // Oyna'nin solunda: Gunluk Cay
            dailyGlow = PHUI.Img(inner, "GunlukIsik", PHArt.Get("fx_glow"), new Color(1f, 0.8f, 0.4f, 0f));
            PHUI.Place(dailyGlow.rectTransform, new Vector2(0.5f, 0), new Vector2(-390, 250), new Vector2(290, 290));
            var daily = PHUI.RoundButton(inner, "GunlukCay", "daily", 140, PHColors.Cream, PHColors.TeaDark, () => PHDailyCard.Show());
            dailyRt = (RectTransform)daily.transform;
            PHUI.Place(dailyRt, new Vector2(0.5f, 0), new Vector2(-390, 250), new Vector2(140, 140));
            dailyLabel = SideLabel(daily.transform);
            dailyBadge = PHUI.Img(daily.transform.Find("Yuz"), "Durum", PHArt.Pill, PHColors.Gold);
            PHUI.Place(dailyBadge.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, 4), new Vector2(124, 50));
            dailyBadgeText = PHUI.Txt(dailyBadge.transform, "", 26, PHColors.Ink, true);
            PHUI.Stretch(dailyBadgeText.rectTransform, 0, 2, 0, 0);
            dailyCheck = PHUI.Icon(dailyBadge.transform, "check", new Vector2(34, 34), PHColors.Cream);

            // Oyna'nin saginda: Koleksiyon
            var col = PHUI.RoundButton(inner, "Koleksiyon", "collection", 140, PHColors.Cream, PHColors.TeaDark, () => PHApp.I.OpenCollection());
            PHUI.Place((RectTransform)col.transform, new Vector2(0.5f, 0), new Vector2(390, 250), new Vector2(140, 140));
            colLabel = SideLabel(col.transform);
            colBadgeText = PHUI.Badge(col.transform.Find("Yuz"), PHColors.Tea, PHColors.Cream, out colBadge);

            // ust: ayarlar ve seker
            var set = PHUI.RoundButton(inner, "Ayarlar", "settings", 116, PHColors.Cream, PHColors.TeaDark, () => PHApp.I.OpenSettings(false));
            PHUI.Place((RectTransform)set.transform, new Vector2(0, 1), new Vector2(96, -92), new Vector2(116, 116));
            // bolum haritasi ve rozetler
            var map = PHUI.RoundButton(inner, "Bolumler", "map", 116, PHColors.Cream, PHColors.TeaDark, () => PHApp.I.OpenMap());
            PHUI.Place((RectTransform)map.transform, new Vector2(0, 1), new Vector2(232, -92), new Vector2(116, 116));
            var tro = PHUI.RoundButton(inner, "Rozetler", "trophy", 116, PHColors.Cream, PHColors.TeaDark, () => PHApp.I.OpenAchievements());
            PHUI.Place((RectTransform)tro.transform, new Vector2(0, 1), new Vector2(368, -92), new Vector2(116, 116));
            // v2.0: Hali Albumu (okunmamis kart sayisi rozetle)
            var book = PHUI.RoundButton(inner, "HaliAlbumu", "book", 116, PHColors.Cream, PHColors.TeaDark, () => PHApp.I.OpenBook());
            PHUI.Place((RectTransform)book.transform, new Vector2(0, 1), new Vector2(504, -92), new Vector2(116, 116));
            bookBadgeText = PHUI.Badge(book.transform.Find("Yuz"), PHColors.Green, PHColors.Cream, out bookBadge);
            var coin = PHUI.Img(inner, "Seker", PHArt.Pill, PHColors.A(PHColors.Cream, 0.96f));
            coinPill = coin.rectTransform;
            PHUI.Place(coinPill, new Vector2(1, 1), new Vector2(-150, -92), new Vector2(230, 96));
            var cb = PHUI.Img(coin.transform, "Cerceve", PHArt.PillBorder, PHColors.A(PHColors.Gold, 0.7f));
            PHUI.Stretch(cb.rectTransform);
            var ci = PHUI.Icon(coin.transform, "coin", new Vector2(76, 76), Color.white);
            PHUI.Place(ci.rectTransform, new Vector2(0, 0.5f), new Vector2(46, 2), new Vector2(76, 76));
            coinText = PHUI.Txt(coin.transform, "0", 44, PHColors.Ink, true);
            PHUI.Stretch(coinText.rectTransform, 80, 2, 14, 0);

            // toplam yildiz (sekerin solunda)
            var star = PHUI.Img(inner, "Yildiz", PHArt.Pill, PHColors.A(PHColors.Cream, 0.96f));
            PHUI.Place(star.rectTransform, new Vector2(1, 1), new Vector2(-395, -92), new Vector2(210, 96));
            var sb = PHUI.Img(star.transform, "Cerceve", PHArt.PillBorder, PHColors.A(PHColors.Gold, 0.7f));
            PHUI.Stretch(sb.rectTransform);
            var si = PHUI.Icon(star.transform, "star", new Vector2(62, 62), PHColors.Gold);
            PHUI.Place(si.rectTransform, new Vector2(0, 0.5f), new Vector2(46, 3), new Vector2(62, 62));
            starText = PHUI.Txt(star.transform, "0", 44, PHColors.Ink, true);
            PHUI.Stretch(starText.rectTransform, 76, 2, 14, 0);

            // v2.0: hediye takvimi (sol) ve carsi (sag), alt dugmelerin ustunde
            var gift = PHUI.RoundButton(inner, "Hediye", "gift", 140, PHColors.Cream, PHColors.TeaDark, () => { if (PHApp.I.ModalCount() == 0) PHGift.Show(); });
            PHUI.Place((RectTransform)gift.transform, new Vector2(0.5f, 0), new Vector2(-130, 250), new Vector2(140, 140));
            giftLabel = SideLabel(gift.transform);
            giftDot = PHUI.Img(gift.transform.Find("Yuz"), "Nokta", PHArt.Circle, PHColors.Tea);
            PHUI.Place(giftDot.rectTransform, new Vector2(1, 1), new Vector2(-14, -14), new Vector2(40, 40));
            var shop = PHUI.RoundButton(inner, "Carsi", "shop", 140, PHColors.Cream, PHColors.TeaDark, () => { if (PHApp.I.ModalCount() == 0) PHShop.Show(); });
            PHUI.Place((RectTransform)shop.transform, new Vector2(0.5f, 0), new Vector2(130, 250), new Vector2(140, 140));
            shopLabel = SideLabel(shop.transform);

            // v2.0: sehir resmi; ortada yolculuk karti
            heroRt.gameObject.AddComponent<PHBob>().Amp = 8f;
            glow.gameObject.SetActive(false);
            steamRoot.gameObject.SetActive(false);
            // yolculuk karti: ceviz levha, solda sehir madalyonu, ortada durak + ilerleme, sagda "haritaya git"
            var jrt = PHUI.Rect(inner, "YolculukKarti");
            PHUI.Place(jrt, new Vector2(0.5f, 0), new Vector2(0, 790), new Vector2(900, 236));
            var jsh = PHUI.Img(jrt, "Golge", PHArt.Shadow, new Color(0, 0, 0, 0.45f));
            PHUI.Stretch(jsh.rectTransform, -30, -44, -30, -18);
            var jc = PHUI.Img(jrt, "Levha", PHArt.Get("ui_plaque", 56f), Color.white, true);
            PHUI.Stretch(jc.rectTransform);
            var jb = jrt.gameObject.AddComponent<Button>();
            jb.targetGraphic = jc;
            jb.transition = Selectable.Transition.None;
            jb.onClick.AddListener(() => { StartCoroutine(PHAnim.Punch(jrt, 0.06f)); PHApp.I.OpenMap(); });
            // sehir madalyonu
            var med = PHUI.Img(jc.transform, "Madalyon", PHArt.Circle, PHColors.Night);
            PHUI.Place(med.rectTransform, new Vector2(0, 0.5f), new Vector2(128, 4), new Vector2(178, 178));
            med.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            cityThumb = PHUI.Img(med.transform, "Sehir", PHArt.Px, Color.white);
            PHUI.Stretch(cityThumb.rectTransform);
            cityThumb.preserveAspect = false;
            var mring = PHUI.Img(jc.transform, "Halka", PHArt.Get("portrait_ring"), Color.white);
            mring.preserveAspect = true;
            PHUI.Place(mring.rectTransform, new Vector2(0, 0.5f), new Vector2(128, 4), new Vector2(214, 214));
            stopLabel = PHUI.Txt(jc.transform, "", 26, new Color(0.98f, 0.82f, 0.48f), true, TextAnchor.MiddleLeft);
            PHUI.Place(stopLabel.rectTransform, new Vector2(0, 1), new Vector2(248, -40), new Vector2(480, 36), new Vector2(0, 1));
            cityName = PHUI.Txt(jc.transform, "", 56, PHColors.Cream, true, TextAnchor.MiddleLeft);
            PHUI.Place(cityName.rectTransform, new Vector2(0, 1), new Vector2(248, -72), new Vector2(480, 70), new Vector2(0, 1));
            var cno = cityName.gameObject.AddComponent<Shadow>();
            cno.effectColor = new Color(0, 0, 0, 0.5f); cno.effectDistance = new Vector2(0, -3);
            var bar = PHUI.Img(jc.transform, "Cubuk", PHArt.Pill, new Color(0.10f, 0.05f, 0.03f, 0.75f));
            PHUI.Place(bar.rectTransform, new Vector2(0, 0), new Vector2(248, 38), new Vector2(470, 48), new Vector2(0, 0));
            var fill = PHUI.Img(bar.transform, "Dolu", PHArt.Pill, PHColors.Gold);
            cityFill = fill.rectTransform;
            cityFill.anchorMin = Vector2.zero; cityFill.anchorMax = new Vector2(0.1f, 1);
            cityFill.offsetMin = new Vector2(4, 4); cityFill.offsetMax = new Vector2(-4, -4);
            cityLevels = PHUI.Txt(bar.transform, "", 28, PHColors.Cream, true);
            PHUI.Stretch(cityLevels.rectTransform, 0, 2, 0, 0);
            var clo = cityLevels.gameObject.AddComponent<Outline>();
            clo.effectColor = new Color(0.1f, 0.04f, 0.01f, 0.8f); clo.effectDistance = new Vector2(2, -2);
            // sag: harita dugmesi (altin daire + ok)
            var go = PHUI.Img(jc.transform, "Git", PHArt.Circle, PHColors.Gold);
            PHUI.Place(go.rectTransform, new Vector2(1, 0.5f), new Vector2(-84, 4), new Vector2(104, 104));
            PHUI.Stretch(PHUI.Img(go.transform, "H", PHArt.Ring, PHColors.GoldDark).rectTransform);
            var gi = PHUI.Icon(go.transform, "map", new Vector2(62, 62), Color.white);
            gi.rectTransform.anchoredPosition = new Vector2(0, 2);

            Refresh();
        }

        // ust %28 ve alt %30 koyu, orta acik dikey gecis
        static Texture2D shadeTex;
        static Texture2D ShadeTex()
        {
            if (shadeTex != null) return shadeTex;
            const int H = 256;
            shadeTex = new Texture2D(1, H, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            for (int y = 0; y < H; y++)
            {
                float v = y / (H - 1f);                                   // 0 = alt, 1 = ust
                float a = Mathf.Max(Mathf.Clamp01((0.30f - v) / 0.30f) * 0.70f, Mathf.Clamp01((v - 0.72f) / 0.28f) * 0.62f);
                shadeTex.SetPixel(0, y, new Color(0.05f, 0.03f, 0.02f, a + 0.06f));
            }
            shadeTex.Apply();
            return shadeTex;
        }

        Vector2 lastRootSize;

        // sehir resmini ekrani kaplayacak sekilde kirp (ekran boyutu ilk karede henuz bilinmeyebilir: Update'te de bakilir)
        void FitCity()
        {
            var sz = root.rect.size;
            if (cityBg.texture == null || sz.x < 1f || sz.y < 1f) return;
            lastRootSize = sz;
            float a = sz.x / sz.y, ta = (float)cityBg.texture.width / cityBg.texture.height;
            cityBg.uvRect = a < ta ? new Rect(0.5f - a / ta * 0.5f, 0, a / ta, 1) : new Rect(0, 0.5f - ta / a * 0.5f, 1, ta / a);
        }

        void RefreshCity()
        {
            int stop = PHJourney.CurrentStop;
            var spr = PHArt.Get(PHJourney.Image(stop));
            if (spr != null) { cityBg.texture = spr.texture; FitCity(); }
            cityName.text = PHJourney.Name(stop);
            if (spr != null) { cityThumb.sprite = spr; cityThumb.preserveAspect = false; FitThumb(spr); }
            int a0 = PHJourney.StartOf(stop), b0 = PHJourney.EndOf(stop);
            int doneHere = Mathf.Clamp(PHJourney.CompletedLevels - a0 + 1, 0, b0 - a0 + 1);
            stopLabel.text = PHLoc2.F("home.stop", stop + 1, PHJourney.Count) + "  ·  " + PHLoc2.F("map.range", a0, b0);
            cityLevels.text = doneHere + " / " + (b0 - a0 + 1);
            cityFill.anchorMax = new Vector2(Mathf.Max(0.08f, PHJourney.Progress(stop)), 1);
        }

        // sehir resmini madalyonda kare kirp (dikey resim: ortadan kare)
        void FitThumb(Sprite spr)
        {
            var rt = cityThumb.rectTransform;
            float ar = spr.rect.width / spr.rect.height;
            float d = 178f;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = ar < 1 ? new Vector2(d, d / ar) : new Vector2(d * ar, d);
            rt.anchoredPosition = new Vector2(0, ar < 1 ? -d * 0.15f : 0);
        }

        Text SideLabel(Transform parent)
        {
            var t = PHUI.Txt(parent, "", 30, PHColors.Cream, true);
            PHUI.Place(t.rectTransform, new Vector2(0.5f, 0), new Vector2(0, -32), new Vector2(260, 44));
            var o = t.gameObject.AddComponent<Outline>();
            o.effectColor = new Color(0.12f, 0.06f, 0.03f, 0.75f);
            o.effectDistance = new Vector2(2, -2);
            var s2 = t.gameObject.AddComponent<Shadow>();
            s2.effectColor = new Color(0, 0, 0, 0.45f);
            s2.effectDistance = new Vector2(0, -4);
            return t;
        }

        public void Refresh()
        {
            ((Image)titleRt.GetComponent<Image>()).sprite = PHArt.Get(PHLoc.Idx == 0 ? "logo_tr" : "logo_en");
            RefreshCity();
            giftLabel.text = PHLoc2.T("home.gift");
            shopLabel.text = PHLoc2.T("home.shop");
            giftDot.gameObject.SetActive(PHGift.Ready);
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
            dailyBadge.rectTransform.sizeDelta = dd ? new Vector2(64, 50) : new Vector2(Mathf.Max(110, dailyBadgeText.preferredWidth + 36), 50);
            string s = PHLoc.T("app.sub");
            if (PHLoc.Turkic) s = s.Replace('i', 'İ').Replace('ı', 'I');   // Turkce/Azerice buyuk harf
            sub.text = Spaced(s.ToUpperInvariant());
            var subBg = sub.transform.parent.Find("AltBaslikZemin") as RectTransform;
            if (subBg != null)
            {
                float w = Mathf.Clamp(sub.preferredWidth + 320, 600, 960), h = Mathf.Min(150, w * 0.24f);
                subBg.sizeDelta = new Vector2(w, h);
                // kumas bandi gorselin ust kisminda: bant ortasi yazinin ortasina gelsin
                subBg.anchoredPosition = new Vector2(0, sub.rectTransform.anchoredPosition.y - h * 0.18f);
            }
            playText.text = PHLoc.T("home.play");
            int n = PHSave.level;
            levelText.text = PHLevels.IsMaster(n) ? PHLoc.F("master", n - PHLevels.Count) : PHLoc.F("level", n);
            coinText.text = PHSave.coins.ToString();
            starText.text = PHSave.TotalStars().ToString();
        }

        // harf araligi (legacy Text'te yok): harfler arasina ince bosluk
        static string Spaced(string s)
        {
            var sb = new System.Text.StringBuilder();
            foreach (var ch in s)
            {
                sb.Append(ch);
                sb.Append(ch == ' ' ? "  " : " ");
            }
            return sb.ToString().TrimEnd();
        }

        void Update()
        {
            if (group.alpha < 0.05f) return;
            if (root.rect.size != lastRootSize) FitCity();
            // nefes alan isik
            float k = 0.27f + 0.05f * Mathf.Sin(Time.unscaledTime * 1.3f);
            glow.color = new Color(1f, 0.77f, 0.43f, k);
            // gunun cayi hazirsa butonun arkasinda yumusak altin nabiz
            float dk = PHSave.DailyDoneToday ? 0f : 0.25f + 0.2f * Mathf.Sin(Time.unscaledTime * 2.4f);
            dailyGlow.color = new Color(1f, 0.8f, 0.4f, dk);
            // buhar (v2.0: cay sahnesi gizliyse yok)
            steamTimer -= Time.unscaledDeltaTime;
            if (steamTimer <= 0f && steamRoot.gameObject.activeInHierarchy)
            {
                steamTimer = Random.Range(0.45f, 0.8f);
                StartCoroutine(Wisp());
            }
        }

        IEnumerator Wisp()
        {
            var w = PHUI.Img(steamRoot, "Tutam", PHArt.Get("fx_wisp"), new Color(1, 1, 1, 0));
            var rt = w.rectTransform;
            rt.pivot = new Vector2(0.5f, 0f);
            float x0 = Random.Range(-80f, 80f);
            float sway = Random.Range(18f, 40f) * (Random.value < 0.5f ? -1 : 1);
            float s0 = Random.Range(0.55f, 0.8f), s1 = s0 * Random.Range(1.3f, 1.6f);
            // buhar alt basliga ulasmadan sonsun (genis ekranlarda alan daha az)
            float scale = Mathf.Max(0.001f, inner.lossyScale.y);
            float subBottom = sub.rectTransform.position.y / scale - 40f;
            float avail = subBottom - steamRoot.position.y / scale;
            float rise = Mathf.Clamp(Mathf.Min(Random.Range(220f, 320f), avail * 0.4f), 60f, 320f);
            s1 = Mathf.Clamp((avail + 40f - rise) / 480f, 0.3f, s1);
            s0 = Mathf.Min(s0, s1);
            float dur = Random.Range(2.6f, 3.4f);
            bool flip = Random.value < 0.5f;
            rt.sizeDelta = new Vector2(160, 480);
            yield return PHAnim.Run(dur, t =>
            {
                if (rt == null) return;
                float e = PHAnim.OutCubic(t);
                rt.anchoredPosition = new Vector2(x0 + Mathf.Sin(t * Mathf.PI * 1.4f) * sway, -40f + e * rise);
                float s = Mathf.Lerp(s0, s1, t);
                rt.localScale = new Vector3(flip ? -s : s, s, 1);
                float a = Mathf.Clamp01(t / 0.25f) * Mathf.Clamp01((1f - t) / 0.5f) * 0.55f;
                w.color = new Color(1, 1, 1, a);
            });
            if (w != null) Destroy(w.gameObject);
        }

        public bool IsOpen => gameObject.activeSelf && group.alpha > 0.01f;

        public void Show(bool animate)
        {
            Refresh();
            gameObject.SetActive(true);
            group.blocksRaycasts = true;
            StopAllCoroutines();
            foreach (Transform c in steamRoot) Destroy(c.gameObject);
            if (!animate) { group.alpha = 1; return; }
            StartCoroutine(Enter());
        }

        IEnumerator Enter()
        {
            group.alpha = 0;
            Vector2 tp = titleRt.anchoredPosition, pp = playRt.anchoredPosition;
            yield return PHAnim.Run(0.55f, t =>
            {
                float e = PHAnim.OutCubic(t);
                group.alpha = Mathf.Clamp01(t * 2.2f);
                titleRt.anchoredPosition = tp + new Vector2(0, 40f * (1 - e));
                playRt.anchoredPosition = pp + new Vector2(0, -80f * (1 - PHAnim.OutBack(t)));
            });
            titleRt.anchoredPosition = tp; playRt.anchoredPosition = pp;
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
            foreach (Transform c in steamRoot) Destroy(c.gameObject);
            gameObject.SetActive(false);
        }
    }
}
