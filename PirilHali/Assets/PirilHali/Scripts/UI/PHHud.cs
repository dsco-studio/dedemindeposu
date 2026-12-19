using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace PirilHali
{
    // Oyun ici arayuz: ust cubuk (ayarlar, bolum, seker), alt cubuk (geri al, bastan, +bardak),
    // takildin uyarisi.
    public class PHHud : MonoBehaviour
    {
        // v1.2 ekonomi: seker birikiyordu, yardimlar neredeyse bedavaydi -> fiyatlar artirildi
        public const int UndoPackPrice = 240;          // v2.0: 3 geri alma
        public const int GlassPrice = 400;             // v2.0 olcum: +1 bardak kazanma sansini 18-29 puan artirir (en guclu yardim)
        public const int HintPrice = 100;
        public const int StrainerPrice = 200;          // v2.0: Suzgec (bugulu katmanlari acar)

        PHBoard board;
        RectTransform root;
        Text levelText, coinText, undoCount, glassPriceText, stuckTitle, stuckBody;
        Text undoLabel, restartLabel, glassLabel;
        Image hardBadge, undoBadge, glassBadge;
        Text hardText;
        Button undoBtn, restartBtn, glassBtn, hintBtn;
        Text hintPriceText, hintLabel;
        Button strainBtn; Image strainBadge; Text strainPriceText;     // v2.0
        RectTransform startBar; Button startMoves, startGlass; Text startMovesN, startGlassN; int startLevelKey = -1; bool startGlassUsedNow;
        Image hintBadge;
        RectTransform coinPill, stuckCard;
        CanvasGroup group, stuckGroup;
        Coroutine stuckCo, pulseCo;
        int shownCoins;
        Coroutine coinCo;

        public RectTransform CoinTarget => coinPill;

        RectTransform moveRow;
        readonly Image[] moveStars = new Image[3];
        Text moveText;
        int lastMoves = -1, lastPar = -1, lastLimit = -1, lastLeftPunch = -1; bool lastAssisted;

        // hamle / hedef: 3 yildiz icin <= ceil(par*1.2)+2, 2 yildiz icin <= ceil(par*1.6)
        void RefreshMoves()
        {
            var d = board.Def;
            if (d == null || moveText == null) return;
            int par = d.par, m = board.Moves, lim = board.MoveLimit;
            bool asst = board.Assisted;
            if (m == lastMoves && par == lastPar && asst == lastAssisted && lim == lastLimit) return;
            lastMoves = m; lastPar = par; lastAssisted = asst; lastLimit = lim;
            moveRow.gameObject.SetActive(par > 0 || lim > 0);
            if (par <= 0 && lim <= 0) return;
            int stars = par > 0 ? PHLevels.StarsFor(par, m, asst) : 0;
            for (int i = 0; i < 3; i++)
                moveStars[i].color = i < stars ? Color.white : PHColors.A(PHColors.Cream, 0.25f);
            if (lim > 0)
            {
                // v2.0: kalan hamle (5 ve alti kirmizi)
                int left = board.MovesLeft;
                moveText.text = left.ToString();
                moveText.color = left <= 5 ? new Color(1f, 0.55f, 0.45f) : PHColors.Cream;
                if (left <= 5 && left != lastLeftPunch && left < 999) { lastLeftPunch = left; StartCoroutine(PHAnim.Punch(moveText.transform, 0.18f, 0.25f)); }
            }
            else
            {
                int t3 = Mathf.CeilToInt(par * 1.2f) + 2, t2 = Mathf.CeilToInt(par * 1.6f);
                int target = m <= t3 && !asst ? t3 : m <= t2 ? t2 : 0;
                moveText.text = target > 0 ? m + " / " + target : m.ToString();
                moveText.color = PHColors.Cream;
            }
        }

        void Update() => RefreshMoves();

        public static PHHud Create(RectTransform safe, PHBoard board)
        {
            var rt = PHUI.Rect(safe, "Hud");
            PHUI.Stretch(rt);
            var h = rt.gameObject.AddComponent<PHHud>();
            h.root = rt;
            h.board = board;
            h.Build();
            return h;
        }

        void Build()
        {
            group = PHUI.Group(gameObject);

            // ---- ust cubuk ----
            PHUI.RoundButton(root, "Ayarlar", "settings", 116, PHColors.Cream, PHColors.Ink, () => PHApp.I.OpenSettings(true))
                .transform.SetAsLastSibling();
            PHUI.Place((RectTransform)root.Find("Ayarlar"), new Vector2(0, 1), new Vector2(96, -92), new Vector2(116, 116));

            var plate = PHUI.Img(root, "BolumPlakasi", PHArt.Pill, PHColors.A(PHColors.Cream, 0.96f));
            PHUI.Place(plate.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -92), new Vector2(380, 104));
            var plateSh = PHUI.Img(plate.transform, "Golge", PHArt.Pill, new Color(0, 0, 0, 0.18f));
            PHUI.Stretch(plateSh.rectTransform, 0, -8, 0, 8);
            plateSh.transform.SetAsFirstSibling();
            var pb = PHUI.Img(plate.transform, "Cerceve", PHArt.PillBorder, PHColors.A(PHColors.Gold, 0.7f));
            PHUI.Stretch(pb.rectTransform);
            levelText = PHUI.Txt(plate.transform, "", 46, PHColors.Ink, true);
            PHUI.Stretch(levelText.rectTransform, 10, 2, 10, 0);

            // v1.2: hamle sayaci + yildiz hedefi (bolum plakasinin altinda)
            var mv = PHUI.Img(root, "Hamle", PHArt.Pill, PHColors.A(PHColors.Night, 0.72f));
            moveRow = mv.rectTransform;
            PHUI.Place(moveRow, new Vector2(0.5f, 1), new Vector2(0, -172), new Vector2(330, 66));
            // v2.0: kum saati + kalan hamle (solda), yildiz hedefi (sagda)
            var hg = PHUI.Icon(moveRow, "moves", new Vector2(52, 52), Color.white);
            PHUI.Place(hg.rectTransform, new Vector2(0, 0.5f), new Vector2(38, 2), new Vector2(52, 52));
            moveText = PHUI.Txt(moveRow, "", 38, PHColors.Cream, true, TextAnchor.MiddleLeft);
            PHUI.Place(moveText.rectTransform, new Vector2(0, 0.5f), new Vector2(70, 2), new Vector2(120, 56), new Vector2(0, 0.5f));
            for (int i = 0; i < 3; i++)
            {
                var st = PHUI.Icon(moveRow, "star", new Vector2(40, 40), Color.white);
                PHUI.Place(st.rectTransform, new Vector2(0, 0.5f), new Vector2(214 + i * 38, 2), new Vector2(40, 40));
                moveStars[i] = st;
            }

            hardBadge = PHUI.Img(root, "ZorRozeti", PHArt.Pill, PHColors.Tea);
            PHUI.Place(hardBadge.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -232), new Vector2(150, 54));
            hardText = PHUI.Txt(hardBadge.transform, PHLoc.T("hud.hard"), 30, PHColors.Cream, true);
            PHUI.Stretch(hardText.rectTransform, 0, 1, 0, 0);
            hardText.horizontalOverflow = HorizontalWrapMode.Overflow;

            var coin = PHUI.Img(root, "Seker", PHArt.Pill, PHColors.A(PHColors.Cream, 0.96f));
            coinPill = coin.rectTransform;
            PHUI.Place(coinPill, new Vector2(1, 1), new Vector2(-150, -92), new Vector2(230, 96));
            var cb = PHUI.Img(coin.transform, "Cerceve", PHArt.PillBorder, PHColors.A(PHColors.Gold, 0.7f));
            PHUI.Stretch(cb.rectTransform);
            var coinIcon = PHUI.Icon(coin.transform, "sugar", new Vector2(76, 76), Color.white);
            PHUI.Place(coinIcon.rectTransform, new Vector2(0, 0.5f), new Vector2(46, 2), new Vector2(76, 76));
            coinText = PHUI.Txt(coin.transform, "0", 44, PHColors.Ink, true, TextAnchor.MiddleCenter);
            PHUI.Stretch(coinText.rectTransform, 80, 2, 14, 0);

            // ---- alt cubuk ----
            float y = 150, d = 146, gap = 222;
            undoBtn = PHUI.RoundButton(root, "GeriAl", "undo", d, PHColors.Cream, PHColors.TeaDark, OnUndo);
            PHUI.Place((RectTransform)undoBtn.transform, new Vector2(0.5f, 0), new Vector2(-gap * 1.5f, y), new Vector2(d, d));
            undoCount = PHUI.Badge(undoBtn.transform.Find("Yuz"), PHColors.Tea, PHColors.Cream, out undoBadge);

            // v2.0: Bastan ust cubukta (ayarlarin yaninda); alt cubukta Suzgec
            restartBtn = PHUI.RoundButton(root, "Bastan", "restart", 100, PHColors.Cream, PHColors.TeaDark, OnRestart);
            PHUI.Place((RectTransform)restartBtn.transform, new Vector2(0, 1), new Vector2(222, -92), new Vector2(100, 100));
            strainBtn = PHUI.RoundButton(root, "Suzgec", "strainer", d, PHColors.Cream, PHColors.TeaDark, OnStrainer);
            PHUI.Place((RectTransform)strainBtn.transform, new Vector2(0.5f, 0), new Vector2(-gap * 0.5f, y), new Vector2(d, d));
            strainPriceText = PHUI.Badge(strainBtn.transform.Find("Yuz"), PHColors.Gold, PHColors.Ink, out strainBadge);
            strainBadge.rectTransform.sizeDelta = new Vector2(96, 58);

            hintBtn = PHUI.RoundButton(root, "Ipucu", "hint", d, PHColors.Cream, PHColors.TeaDark, OnHint);
            PHUI.Place((RectTransform)hintBtn.transform, new Vector2(0.5f, 0), new Vector2(gap * 0.5f, y), new Vector2(d, d));
            hintPriceText = PHUI.Badge(hintBtn.transform.Find("Yuz"), PHColors.Gold, PHColors.Ink, out hintBadge);
            hintBadge.rectTransform.sizeDelta = new Vector2(96, 58);

            glassBtn = PHUI.RoundButton(root, "Bardak", "addglass", d, PHColors.Cream, PHColors.TeaDark, OnGlass);
            PHUI.Place((RectTransform)glassBtn.transform, new Vector2(0.5f, 0), new Vector2(gap * 1.5f, y), new Vector2(d, d));
            glassPriceText = PHUI.Badge(glassBtn.transform.Find("Yuz"), PHColors.Gold, PHColors.Ink, out glassBadge);
            glassBadge.rectTransform.sizeDelta = new Vector2(96, 58);

            undoLabel = SmallLabel(undoBtn.transform, PHLoc.T("hud.undo"));
            restartLabel = SmallLabel(strainBtn.transform, PHLoc2.T("hud.strainer"));
            glassLabel = SmallLabel(glassBtn.transform, PHLoc.T("hud.glass"));
            hintLabel = SmallLabel(hintBtn.transform, PHLoc.T("hud.hint"));

            // ---- v2.0: bolum oncesi guclendiriciler (ilk dokmeye kadar gorunur) ----
            startBar = PHUI.Rect(root, "BaslangicGuclendirici");
            // bardaklarin ustune binmesin: ust cubugun altinda (zor rozetinin altinda) dursun
            PHUI.Place(startBar, new Vector2(0.5f, 1), new Vector2(0, -366), new Vector2(640, 170));
            startMoves = StartChip("moves", PHLoc2.T("b.moves3"), -130, out startMovesN, () =>
            {
                if (PHSave.bMoves3 <= 0 || board.Moves > 0) return;
                PHSave.bMoves3--; PHSave.Save();
                board.AddMovesFree(3);
                PHFx.I.Sparkles(Camera.main.ScreenToWorldPoint(startMoves.transform.position) + Vector3.forward * 10, PHColors.Gold, 8, 0.6f);
                Refresh();
            });
            startGlass = StartChip("emptyglass", PHLoc2.T("b.startglass.s"), 130, out startGlassN, () =>
            {
                if (PHSave.bStartGlass <= 0 || board.Moves > 0 || startGlassUsedNow) return;
                if (!board.AddStartGlass()) return;
                startGlassUsedNow = true;
                PHSave.bStartGlass--; PHSave.Save();
                Refresh();
            });

            // ---- takildin karti ----
            var sc = PHUI.Card(root, "TakildinKarti", new Vector2(860, 200), PHColors.A(PHColors.Cream, 0.98f), 0.3f);
            stuckCard = (RectTransform)sc.transform.parent;
            PHUI.Place(stuckCard, new Vector2(0.5f, 0), new Vector2(0, 390), new Vector2(860, 196));
            stuckTitle = PHUI.Txt(sc.transform, "", 44, PHColors.TeaDark, true);
            PHUI.Place(stuckTitle.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -52), new Vector2(800, 60));
            stuckBody = PHUI.Txt(sc.transform, "", 32, PHColors.InkSoft);
            PHUI.Place(stuckBody.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 62), new Vector2(790, 90));
            stuckGroup = PHUI.Group(stuckCard.gameObject);
            stuckGroup.alpha = 0;
            stuckGroup.blocksRaycasts = false;
            stuckCard.gameObject.SetActive(false);

            board.Changed += Refresh;
            board.LoopDetected += OnLoop;
            board.StuckChanged += OnStuckChanged;
            Refresh();
        }

        // bolum oncesi guclendirici: parlayan yuvarlak dugme + sayi rozeti + alt yazi (ust cubugun altinda)
        Button StartChip(string icon, string label, float x, out Text count, System.Action a)
        {
            var glow = PHUI.Img(startBar, "Isik", PHArt.Get("fx_glow"), new Color(1f, 0.82f, 0.4f, 0.55f));
            PHUI.Place(glow.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(x, 10), new Vector2(240, 240));
            var b = PHUI.RoundButton(startBar, "Cip", icon, 136, PHColors.Cream, PHColors.TeaDark, a);
            PHUI.Place((RectTransform)b.transform, new Vector2(0.5f, 0.5f), new Vector2(x, 10), new Vector2(136, 136));
            glow.transform.SetParent(b.transform, true);
            glow.transform.SetAsFirstSibling();
            b.gameObject.AddComponent<PHMapPulse>();
            var face = b.transform.Find("Yuz");
            var badge = PHUI.Img(face, "Sayi", PHArt.Pill, PHColors.Green);
            badge.rectTransform.anchorMin = badge.rectTransform.anchorMax = new Vector2(0.86f, 0.86f);
            badge.rectTransform.sizeDelta = new Vector2(60, 54);
            count = PHUI.Txt(badge.transform, "0", 30, PHColors.Cream, true);
            PHUI.Stretch(count.rectTransform, 0, 2, 0, 0);
            var t = PHUI.Txt(b.transform, label, 28, PHColors.Cream, true);
            t.name = "Yazi";
            PHUI.Place(t.rectTransform, new Vector2(0.5f, 0), new Vector2(0, -30), new Vector2(250, 40));
            PHUI.Fit(t, 16);
            var o = t.gameObject.AddComponent<Outline>();
            o.effectColor = new Color(0.12f, 0.06f, 0.03f, 0.85f);
            o.effectDistance = new Vector2(2, -2);
            return b;
        }

        Text SmallLabel(Transform parent, string s)
        {
            var t = PHUI.Txt(parent, s, 30, PHColors.Cream, true);
            PHUI.Place(t.rectTransform, new Vector2(0.5f, 0), new Vector2(0, -34), new Vector2(240, 44));
            var o = t.gameObject.AddComponent<Outline>();
            o.effectColor = new Color(0.12f, 0.06f, 0.03f, 0.75f);
            o.effectDistance = new Vector2(2, -2);
            var s2 = t.gameObject.AddComponent<Shadow>();
            s2.effectColor = new Color(0, 0, 0, 0.45f);
            s2.effectDistance = new Vector2(0, -4);
            return t;
        }

        void OnDestroy()
        {
            if (board != null)
            {
                board.Changed -= Refresh;
                board.LoopDetected -= OnLoop;
                board.StuckChanged -= OnStuckChanged;
            }
        }

        public void RefreshTexts()
        {
            hardText.text = PHLoc.T("hud.hard");
            undoLabel.text = PHLoc.T("hud.undo");
            restartLabel.text = PHLoc2.T("hud.strainer");
            glassLabel.text = PHLoc.T("hud.glass");
            hintLabel.text = PHLoc.T("hud.hint");
            // v2.0: bolum oncesi cipler de dil degisince yenilensin
            var ml = startMoves != null ? startMoves.transform.Find("Yazi") : null;
            if (ml) ml.GetComponent<Text>().text = PHLoc2.T("b.moves3");
            var gl = startGlass != null ? startGlass.transform.Find("Yazi") : null;
            if (gl) gl.GetComponent<Text>().text = PHLoc2.T("b.startglass.s");
            Refresh();
        }

        public void Refresh()
        {
            if (board.Def == null) return;
            levelText.text = PHLevels.Title(board.Def, board.LevelNumber);
            hardBadge.gameObject.SetActive(PHLevels.IsHard(board.Def));
            hardText.text = PHLevels.IsVeryHard(board.Def) ? PHLoc2.T("hud.vhard") : PHLoc.T("hud.hard");
            hardBadge.color = PHLevels.IsVeryHard(board.Def) ? PHColors.TeaDark : PHColors.Tea;
            hardBadge.rectTransform.sizeDelta = new Vector2(Mathf.Max(150, hardText.preferredWidth + 44), 54);
            lastMoves = -1; RefreshMoves();
            // v2.0: ucretsiz hak + stok sayisi (yesil), yoksa fiyat (altin)
            int undoN = board.UndosLeft + PHSave.bUndo;
            undoCount.text = undoN > 0 ? undoN.ToString() : "+";
            undoBadge.color = undoN > 0 ? PHColors.Green : PHColors.Gold;
            undoCount.color = undoN > 0 ? PHColors.Cream : PHColors.Ink;
            glassBadge.gameObject.SetActive(!board.ExtraGlassUsed);
            StockBadge(glassBadge, glassPriceText, PHSave.bGlass, GlassPrice);
            StockBadge(hintBadge, hintPriceText, PHSave.bHint, HintPrice);
            StockBadge(strainBadge, strainPriceText, PHSave.bStrainer, StrainerPrice);
            SetDim(strainBtn, !board.HasHidden);
            // bolum oncesi guclendiriciler: yalniz hamle sinirli bolumde, ilk dokmeden once ve stok varsa
            int key = board.LevelNumber * 1000 + board.GlassCount;
            if (board.Moves == 0 && startLevelKey != board.LevelNumber) { startLevelKey = board.LevelNumber; startGlassUsedNow = false; }
            bool showStart = board.Moves == 0 && board.MoveLimit > 0 && !board.Won && board.TapFilter == null && (PHSave.bMoves3 > 0 || (PHSave.bStartGlass > 0 && !startGlassUsedNow));
            startBar.gameObject.SetActive(showStart);
            if (showStart)
            {
                startMoves.gameObject.SetActive(PHSave.bMoves3 > 0);
                startGlass.gameObject.SetActive(PHSave.bStartGlass > 0 && !startGlassUsedNow);
                startMovesN.text = PHSave.bMoves3.ToString();
                startGlassN.text = PHSave.bStartGlass.ToString();
                // tek guclendirici varsa ortada dursun
                bool both = startMoves.gameObject.activeSelf && startGlass.gameObject.activeSelf;
                ((RectTransform)startMoves.transform).anchoredPosition = new Vector2(both ? -130 : 0, 10);
                ((RectTransform)startGlass.transform).anchoredPosition = new Vector2(both ? 130 : 0, 10);
            }
            SetDim(glassBtn, board.ExtraGlassUsed);
            SetDim(undoBtn, !board.CanUndo);
            if (coinCo == null) { shownCoins = PHSave.coins; coinText.text = shownCoins.ToString(); }
        }

        static void StockBadge(Image badge, Text t, int stock, int price)
        {
            t.text = stock > 0 ? stock.ToString() : price.ToString();
            badge.color = stock > 0 ? PHColors.Green : PHColors.Gold;
            t.color = stock > 0 ? PHColors.Cream : PHColors.Ink;
            badge.rectTransform.sizeDelta = stock > 0 ? new Vector2(66, 58) : new Vector2(96, 58);
        }

        static void SetDim(Button b, bool dim)
        {
            var g = PHUI.Group(b.gameObject);
            g.alpha = dim ? 0.55f : 1f;
        }

        // ---- butonlar ----

        void OnUndo()
        {
            if (board.Won) return;
            if (!board.CanUndo) { PHToast.Show(PHLoc.T("undo.nothing")); return; }
            if (board.UndosLeft <= 0 && PHSave.bUndo > 0)
            {
                PHSave.bUndo--; PHSave.Save();
                board.AddUndos(1);
            }
            if (board.UndosLeft <= 0)
            {
                PHConfirm.Show(PHLoc.T("undo.buy"), PHLoc2.T("undo.none3"), "undo", UndoPackPrice, () =>
                {
                    if (PHApp.I.Spend(UndoPackPrice)) { board.AddUndos(3); board.Undo(); }
                });
                return;
            }
            board.Undo();
        }

        void OnRestart()
        {
            if (board.Won) return;
            StartCoroutine(PHAnim.Punch(restartBtn.transform, 0.1f, 0.25f));
            PHApp.I.RestartLevel();
        }

        void OnHint()
        {
            if (board.Won || board.TapFilter != null) return;   // ogretici sirasinda kapali
            if (board.HintPending) return;
            if (PHSave.bHint > 0)
            {
                board.RequestHint(ok =>
                {
                    if (ok) { PHSave.bHint--; PHSave.Save(); Refresh(); }
                    else if (!board.Won) PHToast.Show(PHLoc.T("hint.none"), 2f);
                });
                return;
            }
            if (PHSave.coins < HintPrice)
            {
                // v1.3: seker yetmiyorsa kisa bir odullu reklamla ucretsiz ipucu
                if (!PHAds.RewardedReady) { PHApp.I.Spend(HintPrice); return; }   // yetmez: uyari + Carsi
                PHAsk.Show(PHLoc.T("buy.short"), PHLoc.T("ad.hintB"), PHLoc.T("ad.watch"), () =>
                    PHAds.ShowRewarded(ok =>
                    {
                        if (!ok || board.Won) return;
                        board.RequestHint(found => { if (!found && !board.Won) PHToast.Show(PHLoc.T("hint.none"), 2f); });
                    }));
                return;
            }
            board.RequestHint(ok =>
            {
                if (ok) PHApp.I.Spend(HintPrice);
                else if (!board.Won) PHToast.Show(PHLoc.T("hint.none"), 2f);
            });
        }

        void OnGlass()
        {
            if (board.Won) return;
            if (board.ExtraGlassUsed) { PHToast.Show(PHLoc.T("glass.used")); return; }
            if (PHSave.bGlass > 0)
            {
                if (board.AddEmptyGlass()) { PHSave.bGlass--; PHSave.Save(); Refresh(); }
                return;
            }
            PHConfirm.Show(PHLoc.T("glass.buy"), "", "addglass", GlassPrice, () =>
            {
                if (PHApp.I.Spend(GlassPrice)) board.AddEmptyGlass();
            },
            // v1.3: ya da odullu reklam izleyerek ucretsiz
            PHAds.RewardedReady ? (System.Action)(() => PHAds.ShowRewarded(ok => { if (ok && !board.Won) board.AddEmptyGlass(); })) : null);
        }

        void OnStrainer()
        {
            if (board.Won || board.TapFilter != null) return;
            if (!board.HasHidden) { PHToast.Show(PHLoc2.T("strainer.none"), 1.8f); return; }
            if (PHSave.bStrainer > 0)
            {
                if (board.RevealHidden()) { PHSave.bStrainer--; PHSave.Save(); Refresh(); }
                return;
            }
            PHConfirm.Show(PHLoc2.T("strainer.buy"), PHLoc2.T("strainer.body"), "strainer", StrainerPrice, () =>
            {
                if (PHApp.I.Spend(StrainerPrice)) board.RevealHidden();
            },
            PHAds.RewardedReady ? (System.Action)(() => PHAds.ShowRewarded(ok => { if (ok && !board.Won) board.RevealHidden(); })) : null);
        }

        // ---- seker sayaci ----

        public void AnimateCoinsTo(int target, float delay = 0f)
        {
            if (coinCo != null) StopCoroutine(coinCo);
            coinCo = StartCoroutine(CoinRoutine(target, delay));
        }

        IEnumerator CoinRoutine(int target, float delay)
        {
            if (delay > 0) yield return new WaitForSecondsRealtime(delay);
            int from = shownCoins;
            float dur = Mathf.Clamp(Mathf.Abs(target - from) * 0.04f, 0.25f, 0.9f);
            int last = from;
            yield return PHAnim.Run(dur, t =>
            {
                int v = Mathf.RoundToInt(Mathf.Lerp(from, target, PHAnim.OutCubic(t)));
                if (v != last && target > from && (v % 2 == 0)) PHAudio.Coin();
                last = v;
                coinText.text = v.ToString();
            });
            shownCoins = target;
            coinText.text = target.ToString();
            StartCoroutine(PHAnim.Punch(coinPill, 0.15f, 0.3f));
            coinCo = null;
        }

        public void PunchCoins()
        {
            StartCoroutine(PHAnim.Punch(coinPill, 0.2f, 0.35f));
        }

        // ---- donguye girdi: ipucu butonu nabiz atar ----
        void OnLoop()
        {
            PHToast.Show(PHLoc.T("loop.nudge"), 2.6f);
            StartCoroutine(HintPulse());
        }

        IEnumerator HintPulse()
        {
            for (int i = 0; i < 4; i++)
            {
                yield return PHAnim.Punch(hintBtn.transform, 0.14f, 0.45f);
                yield return new WaitForSecondsRealtime(0.25f);
            }
        }

        // ---- takildin ----

        void OnStuckChanged()
        {
            if (stuckCo != null) StopCoroutine(stuckCo);
            if (pulseCo != null) { StopCoroutine(pulseCo); pulseCo = null; }
            stuckCo = StartCoroutine(StuckRoutine(board.IsStuck && !board.Won));
        }

        IEnumerator StuckRoutine(bool show)
        {
            if (show)
            {
                yield return new WaitForSecondsRealtime(0.7f);   // dokme animasyonu bitsin
                if (!board.IsStuck) yield break;
                stuckTitle.text = PHLoc.T("stuck.title");
                stuckBody.text = PHLoc.T("stuck.body");
                stuckCard.gameObject.SetActive(true);
                PHAudio.Play("sfx_error", 0.4f, 0f, 0.8f);
                yield return PHAnim.Run(0.35f, t =>
                {
                    stuckGroup.alpha = t;
                    stuckCard.anchoredPosition = new Vector2(0, Mathf.LerpUnclamped(330, 390, PHAnim.OutBack(t)));
                });
                pulseCo = StartCoroutine(Pulse());
            }
            else if (stuckCard.gameObject.activeSelf)
            {
                yield return PHAnim.Run(0.2f, t => stuckGroup.alpha = 1f - t);
                stuckCard.gameObject.SetActive(false);
            }
            stuckCo = null;
        }

        IEnumerator Pulse()
        {
            while (true)
            {
                yield return PHAnim.Punch(undoBtn.transform, 0.08f, 0.4f);
                if (!board.ExtraGlassUsed) yield return PHAnim.Punch(glassBtn.transform, 0.08f, 0.4f);
                yield return new WaitForSecondsRealtime(1.2f);
            }
        }

        public void SetVisible(bool v, bool animate = true)
        {
            StopCoroutine(nameof(FadeTo));
            if (!animate) { group.alpha = v ? 1 : 0; group.blocksRaycasts = v; return; }
            StartCoroutine(FadeTo(v ? 1f : 0f));
        }

        IEnumerator FadeTo(float a)
        {
            group.blocksRaycasts = a > 0.5f;
            float from = group.alpha;
            yield return PHAnim.Run(0.25f, t => group.alpha = Mathf.Lerp(from, a, t));
        }
    }
}
