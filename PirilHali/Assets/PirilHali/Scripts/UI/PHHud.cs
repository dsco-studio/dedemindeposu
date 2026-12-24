using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PirilHali
{
    // v2.0 Piril Hali oyun ici arayuz.
    // Ust: ayarlar, bastan, bolum plakasi, jeton; altinda su deposu cubugu (yildiz esikleriyle) ve hedef cipleri.
    // Alt: alet cubugu (bolumde gereken aletler), en altta guclendiriciler (super firca, buhar bombasi, su +, miknatis) + Pamuk ipucu.
    public class PHHud : MonoBehaviour
    {
        // fiyatlar (jeton) — tools/sim ekonomi.py ile ayarlandi
        public const int WidePrice = 150, BombPrice = 200, WaterPrice = 180, MagnetPrice = 160;
        public const int HintCooldown = 12;

        PHBoard board;
        RectTransform root;
        Text levelText, coinText, hardText, waterText, cleanText;
        Image hardBadge, waterFill, waterBg;
        RectTransform coinPill, waterRow, goalRow, toolRow, boostRow, startBar;
        CanvasGroup group;
        int shownCoins;
        Coroutine coinCo;
        readonly List<(Tool tool, Button btn, Image ring)> toolBtns = new List<(Tool, Button, Image)>();
        readonly Dictionary<string, (Image badge, Text text)> boostBadges = new Dictionary<string, (Image, Text)>();
        readonly Dictionary<string, Button> boostBtns = new Dictionary<string, Button>();
        readonly Dictionary<ObjKind, Text> goalTexts = new Dictionary<ObjKind, Text>();
        Text tearGoal, stubGoal;
        Button hintBtn; float hintReadyAt;
        Button startWater, startWide; Text startWaterN, startWideN;
        int toolsKey = -1;
        float lastWaterShown = -1;

        public RectTransform CoinTarget => coinPill;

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
            var set = PHUI.RoundButton(root, "Ayarlar", "settings", 100, PHColors.Cream, PHColors.Ink, () => PHApp.I.OpenSettings(true));
            PHUI.Place((RectTransform)set.transform, new Vector2(1, 1), new Vector2(-440, -86), new Vector2(100, 100));
            var rs = PHUI.RoundButton(root, "Bastan", "restart", 92, PHColors.Cream, PHColors.TeaDark, OnRestart);
            PHUI.Place((RectTransform)rs.transform, new Vector2(1, 1), new Vector2(-328, -86), new Vector2(92, 92));

            var plate = PHUI.Img(root, "BolumPlakasi", PHArt.Pill, PHColors.A(PHColors.Night, 0.86f));
            PHUI.Place(plate.rectTransform, new Vector2(0, 1), new Vector2(206, -86), new Vector2(340, 96));
            var pb = PHUI.Img(plate.transform, "Cerceve", PHArt.PillBorder, PHColors.A(PHColors.Cream, 0.55f));
            PHUI.Stretch(pb.rectTransform);
            levelText = PHUI.Txt(plate.transform, "", 42, PHColors.Cream, true);
            PHUI.Stretch(levelText.rectTransform, 10, 2, 10, 0);
            PHUI.Fit(levelText, 24);

            hardBadge = PHUI.Img(root, "ZorRozeti", PHArt.Pill, PHColors.Tea);
            PHUI.Place(hardBadge.rectTransform, new Vector2(0, 1), new Vector2(206, -24), new Vector2(150, 44));
            hardText = PHUI.Txt(hardBadge.transform, "", 26, PHColors.Cream, true);
            PHUI.Stretch(hardText.rectTransform, 0, 1, 0, 0);
            hardText.horizontalOverflow = HorizontalWrapMode.Overflow;

            var coin = PHUI.Img(root, "Jeton", PHArt.Pill, PHColors.A(PHColors.Night, 0.86f));
            coinPill = coin.rectTransform;
            PHUI.Place(coinPill, new Vector2(1, 1), new Vector2(-140, -86), new Vector2(220, 92));
            PHUI.Stretch(PHUI.Img(coin.transform, "Cerceve", PHArt.PillBorder, PHColors.A(PHColors.Cream, 0.55f)).rectTransform);
            var ci = PHUI.Icon(coin.transform, "coin", new Vector2(74, 74), Color.white);
            PHUI.Place(ci.rectTransform, new Vector2(0, 0.5f), new Vector2(44, 2), new Vector2(74, 74));
            coinText = PHUI.Txt(coin.transform, "0", 42, PHColors.Cream, true);
            PHUI.Stretch(coinText.rectTransform, 78, 2, 12, 0);

            // ---- su deposu ----
            waterRow = PHUI.Rect(root, "SuDeposu");
            PHUI.Place(waterRow, new Vector2(0.5f, 1), new Vector2(0, -192), new Vector2(820, 84));
            waterBg = PHUI.Img(waterRow, "Zemin", PHArt.Pill, PHColors.A(PHColors.Night, 0.82f));
            PHUI.Place(waterBg.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(40, 0), new Vector2(720, 60));
            waterFill = PHUI.Img(waterBg.transform, "Dolu", PHArt.Pill, new Color(0.35f, 0.7f, 1f));
            var wf = waterFill.rectTransform;
            wf.anchorMin = Vector2.zero; wf.anchorMax = new Vector2(1, 1); wf.offsetMin = new Vector2(5, 5); wf.offsetMax = new Vector2(-5, -5);
            var shine = PHUI.Img(waterFill.transform, "Parlama", PHArt.Pill, new Color(1, 1, 1, 0.22f));
            var sh = shine.rectTransform; sh.anchorMin = new Vector2(0, 0.55f); sh.anchorMax = new Vector2(1, 0.95f); sh.offsetMin = new Vector2(8, 0); sh.offsetMax = new Vector2(-8, 0);
            // yildiz esikleri (soldan: 2 yildiz %14, 3 yildiz %32)
            foreach (var f in new[] { 0.14f, 0.32f })
            {
                var ln = PHUI.Img(waterBg.transform, "Cizgi", PHArt.Px, new Color(1, 1, 1, 0.5f));
                ln.rectTransform.anchorMin = new Vector2(f, 0.12f); ln.rectTransform.anchorMax = new Vector2(f, 0.88f);
                ln.rectTransform.sizeDelta = new Vector2(3, 0);
                var mk = PHUI.Icon(waterBg.transform, "star", new Vector2(38, 38), PHColors.Gold);
                mk.rectTransform.anchorMin = mk.rectTransform.anchorMax = new Vector2(f, 1f);
                mk.rectTransform.anchoredPosition = new Vector2(0, 4);
            }
            waterText = PHUI.Txt(waterBg.transform, "", 32, PHColors.Cream, true);
            PHUI.Stretch(waterText.rectTransform, 0, 2, 0, 0);
            var wo = waterText.gameObject.AddComponent<Outline>(); wo.effectColor = new Color(0.05f, 0.1f, 0.2f, 0.9f); wo.effectDistance = new Vector2(2, -2);
            var tank = PHUI.Icon(waterRow, "tank", new Vector2(96, 96), Color.white);
            PHUI.Place(tank.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-340, 4), new Vector2(96, 96));

            // ---- hedef cipleri ----
            goalRow = PHUI.Rect(root, "Hedefler");
            PHUI.Place(goalRow, new Vector2(0.5f, 1), new Vector2(0, -282), new Vector2(980, 78));

            // ---- alet cubugu ----
            toolRow = PHUI.Rect(root, "Aletler");
            PHUI.Place(toolRow, new Vector2(0.5f, 0), new Vector2(0, 330), new Vector2(1000, 150));

            // ---- guclendiriciler ----
            boostRow = PHUI.Rect(root, "Guclendiriciler");
            PHUI.Place(boostRow, new Vector2(0.5f, 0), new Vector2(0, 122), new Vector2(1000, 150));
            float gap = 188, d = 122;
            Boost("wide", "widebrush", -2 * gap, d, OnWide);
            Boost("bomb", "steambomb", -1 * gap, d, OnBomb);
            Boost("water", "waterplus", 0, d, OnWater);
            Boost("magnet", "magnet", gap, d, OnMagnet);
            hintBtn = PHUI.RoundButton(boostRow, "Ipucu", "hint", d, PHColors.Cream, PHColors.TeaDark, OnHint);
            PHUI.Place((RectTransform)hintBtn.transform, new Vector2(0.5f, 0.5f), new Vector2(2 * gap, 0), new Vector2(d, d));
            var hi = hintBtn.transform.Find("Yuz/Ikon"); if (hi) hi.gameObject.SetActive(false);
            var pam = PHUsta.Portrait(hintBtn.transform.Find("Yuz"), PHUsta.Mood.Think, d * 0.9f, false);
            PHUI.Place(pam, new Vector2(0.5f, 0.5f), new Vector2(0, 4), new Vector2(d * 0.9f, d * 0.9f));
            SmallLabel(hintBtn.transform, PHLoc2.T("hud.hint"));

            // ---- bolum oncesi guclendiriciler (ilk surtmeye kadar) ----
            startBar = PHUI.Rect(root, "BaslangicGuclendirici");
            PHUI.Place(startBar, new Vector2(0.5f, 1), new Vector2(0, -430), new Vector2(640, 170));
            startWater = StartChip("tank", "b.startWater", -130, out startWaterN, () =>
            {
                if (PHSave.bStartWater <= 0 || board.Strokes > 0) return;
                PHSave.bStartWater--; PHSave.Save();
                board.AddWater(Mathf.Ceil(board.Def.water * 0.2f / 5f) * 5f, false);
                Refresh();
            });
            startWide = StartChip("widebrush", "b.startWide", 130, out startWideN, () =>
            {
                if (PHSave.bStartWide <= 0 || board.Strokes > 0) return;
                PHSave.bStartWide--; PHSave.Save();
                board.AddSuperStrokes(3);
                Refresh();
            });

            board.Changed += Refresh;
            board.ToolSuggested += OnToolSuggested;
            board.FirstStroke += Refresh;
            Refresh();
        }

        void Boost(string key, string icon, float x, float d, System.Action a)
        {
            var b = PHUI.RoundButton(boostRow, key, icon, d, PHColors.Cream, PHColors.TeaDark, a);
            PHUI.Place((RectTransform)b.transform, new Vector2(0.5f, 0.5f), new Vector2(x, 0), new Vector2(d, d));
            var t = PHUI.Badge(b.transform.Find("Yuz"), PHColors.Gold, PHColors.Ink, out var badge);
            boostBadges[key] = (badge, t);
            boostBtns[key] = b;
            SmallLabel(b.transform, PHLoc2.T(HudAdi(key)));
        }

        Button StartChip(string icon, string labelKey, float x, out Text count, System.Action a)
        {
            var glow = PHUI.Img(startBar, "Isik", PHArt.Get("fx_glow"), new Color(1f, 0.82f, 0.4f, 0.55f));
            PHUI.Place(glow.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(x, 10), new Vector2(240, 240));
            var b = PHUI.RoundButton(startBar, "Cip", icon, 136, PHColors.Cream, PHColors.TeaDark, a);
            PHUI.Place((RectTransform)b.transform, new Vector2(0.5f, 0.5f), new Vector2(x, 10), new Vector2(136, 136));
            glow.transform.SetParent(b.transform, true);
            glow.transform.SetAsFirstSibling();
            b.gameObject.AddComponent<PHMapPulse>();
            var badge = PHUI.Img(b.transform.Find("Yuz"), "Sayi", PHArt.Pill, PHColors.Green);
            badge.rectTransform.anchorMin = badge.rectTransform.anchorMax = new Vector2(0.86f, 0.86f);
            badge.rectTransform.sizeDelta = new Vector2(60, 54);
            count = PHUI.Txt(badge.transform, "0", 30, PHColors.Cream, true);
            PHUI.Stretch(count.rectTransform, 0, 2, 0, 0);
            SmallLabel(b.transform, PHLoc2.T(labelKey), 250);
            return b;
        }

        // dugme adlari: telefonda ~11 punto. Uzun adlarin dugmede kisasi yazilir (tam adi ilk kullanim kartinda)
        static string HudAdi(string key) => key == "bomb" || key == "wide" ? "hud." + key : "b." + key;

        Text SmallLabel(Transform parent, string s, float w = 184)
        {
            var t = PHUI.Txt(parent, s, 31, PHColors.Cream, true);
            PHUI.Place(t.rectTransform, new Vector2(0.5f, 0), new Vector2(0, -28), new Vector2(w, 46));
            PHUI.Fit(t, 18);
            var o = t.gameObject.AddComponent<Outline>();
            o.effectColor = new Color(0.12f, 0.06f, 0.03f, 0.85f);
            o.effectDistance = new Vector2(2, -2);
            var s2 = t.gameObject.AddComponent<Shadow>();
            s2.effectColor = new Color(0, 0, 0, 0.45f);
            s2.effectDistance = new Vector2(0, -4);
            t.name = "Yazi"; PHUI.Zeminle(t, 24, 38, .50f);
            return t;
        }

        void OnDestroy()
        {
            if (board == null) return;
            board.Changed -= Refresh;
            board.ToolSuggested -= OnToolSuggested;
            board.FirstStroke -= Refresh;
        }

        public void RefreshTexts()
        {
            foreach (var kv in boostBtns)
            {
                var y = kv.Value.transform.Find("Yazi");
                if (y) y.GetComponent<Text>().text = PHLoc2.T(HudAdi(kv.Key));
            }
            var hy = hintBtn.transform.Find("Yazi"); if (hy) hy.GetComponent<Text>().text = PHLoc2.T("hud.hint");
            var a = startWater.transform.Find("Yazi"); if (a) a.GetComponent<Text>().text = PHLoc2.T("b.startWater");
            var b = startWide.transform.Find("Yazi"); if (b) b.GetComponent<Text>().text = PHLoc2.T("b.startWide");
            toolsKey = -1;
            Refresh();
        }

        // ---- yenileme ----
        public void Refresh()
        {
            if (board.Def == null || board.C == null) return;
            levelText.text = PHLevels.Title(board.Def, board.LevelNumber);
            bool hard = PHLevels.IsHard(board.Def);
            bool ozel = board.Def.story >= 0;
            hardBadge.gameObject.SetActive(hard || ozel);
            hardText.text = ozel ? PHLoc.T("hud.story") : PHLevels.IsVeryHard(board.Def) ? PHLoc2.T("hud.vhard") : PHLoc.T("hud.hard");
            hardBadge.color = ozel ? PHColors.Green : PHLevels.IsVeryHard(board.Def) ? PHColors.TeaDark : PHColors.Tea;
            hardBadge.rectTransform.sizeDelta = new Vector2(Mathf.Max(150, hardText.preferredWidth + 40), 44);

            int key = board.C.GetHashCode();
            if (key != toolsKey) { toolsKey = key; BuildTools(); BuildGoals(); lastCleanPct = -1; lastWaterShown = -1; }
            RefreshTools();
            RefreshGoals();
            RefreshWater();

            bool tut = board.TutorialMode;
            boostRow.gameObject.SetActive(!tut);
            StockBadge("wide", PHSave.bWide, WidePrice, board.SuperStrokes);
            StockBadge("bomb", PHSave.bBomb, BombPrice, board.BombArmed ? -1 : 0);
            StockBadge("water", PHSave.bWater, WaterPrice, 0);
            StockBadge("magnet", PHSave.bMagnet, MagnetPrice, 0);
            SetDim(boostBtns["magnet"], !board.HasMagnetTargets);

            // bolum oncesi cipler: ilk surtmeden once, stok varsa (4. bolumden sonra)
            bool showStart = !tut && board.Strokes == 0 && !board.Won && !board.IsDaily && board.LevelNumber >= 4 &&
                             (PHSave.bStartWater > 0 || (PHSave.bStartWide > 0 && board.SuperStrokes == 0));
            startBar.gameObject.SetActive(showStart);
            if (showStart)
            {
                startWater.gameObject.SetActive(PHSave.bStartWater > 0);
                startWide.gameObject.SetActive(PHSave.bStartWide > 0 && board.SuperStrokes == 0);
                startWaterN.text = PHSave.bStartWater.ToString();
                startWideN.text = PHSave.bStartWide.ToString();
                bool both = startWater.gameObject.activeSelf && startWide.gameObject.activeSelf;
                ((RectTransform)startWater.transform).anchoredPosition = new Vector2(both ? -130 : 0, 10);
                ((RectTransform)startWide.transform).anchoredPosition = new Vector2(both ? 130 : 0, 10);
            }
            if (coinCo == null) { shownCoins = PHSave.coins; coinText.text = shownCoins.ToString(); }
        }

        void StockBadge(string key, int stock, int price, int active)
        {
            var (badge, t) = boostBadges[key];
            if (active != 0)
            {
                t.text = active > 0 ? active.ToString() : "!";
                badge.color = PHColors.Tea; t.color = PHColors.Cream;
                badge.rectTransform.sizeDelta = new Vector2(66, 58);
                return;
            }
            t.text = stock > 0 ? stock.ToString() : price.ToString();
            badge.color = stock > 0 ? PHColors.Green : PHColors.Gold;
            t.color = stock > 0 ? PHColors.Cream : PHColors.Ink;
            badge.rectTransform.sizeDelta = stock > 0 ? new Vector2(66, 58) : new Vector2(96, 58);
        }

        static void SetDim(Button b, bool dim) => PHUI.Group(b.gameObject).alpha = dim ? 0.5f : 1f;

        void BuildTools()
        {
            foreach (Transform c in toolRow) Destroy(c.gameObject);
            toolBtns.Clear();
            var tools = board.Tools;
            int n = tools.Count;
            float d = n >= 6 ? 124 : 138, gap = Mathf.Min(176, 960f / Mathf.Max(1, n));
            for (int i = 0; i < n; i++)
            {
                var t = tools[i];
                float x = (i - (n - 1) * 0.5f) * gap;
                var ring = PHUI.Img(toolRow, "Secim", PHArt.Circle, PHColors.Gold);
                PHUI.Place(ring.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(x, 0), new Vector2(d + 22, d + 22));
                var b = PHUI.RoundButton(toolRow, t.ToString(), PHCarpetArt.ToolIcon(t), d, PHColors.Cream, PHColors.TeaDark, () => board.SetTool(t));
                PHUI.Place((RectTransform)b.transform, new Vector2(0.5f, 0.5f), new Vector2(x, 0), new Vector2(d, d));
                var ic = b.transform.Find("Yuz/Ikon") as RectTransform;
                if (ic) ic.sizeDelta = new Vector2(d * 0.82f, d * 0.82f);
                SmallLabel(b.transform, PHLoc2.T("tool." + (int)t), Mathf.Max(gap / 0.92f, 150) - 6);
                toolBtns.Add((t, b, ring));
            }
        }

        void RefreshTools()
        {
            foreach (var (t, b, ring) in toolBtns)
            {
                bool on = t == board.CurrentTool && !board.BombArmed;
                ring.enabled = on;
                float k = on ? 1.08f : 0.92f;
                b.transform.localScale = Vector3.one * k;
                var ad = b.transform.Find("Yazi") as RectTransform; if (ad) { float r = ((RectTransform)b.transform).sizeDelta.y * .5f; ad.localScale = Vector3.one * (1f / k); ad.anchoredPosition = new Vector2(0, r - (r + 28) * 1.03f / k); }   // yazi boyu da yeri de secime gore degismesin
                var face = b.transform.Find("Yuz").GetComponent<Image>();
                face.color = on ? new Color(1f, 0.96f, 0.82f) : PHColors.A(PHColors.Cream, 0.92f);
            }
        }

        // hedefler: temizlik yuzdesi + nesne sayaclari (ikon + kalan; bitince yesil onay)
        void BuildGoals()
        {
            foreach (Transform c in goalRow) Destroy(c.gameObject);
            goalTexts.Clear(); tearGoal = stubGoal = null; cleanText = null;
            var C = board.C;
            var items = new List<(string icon, System.Action<Text> bind)>();
            items.Add(("brush", t => cleanText = t));
            if (C.Count(ObjKind.Gum) > 0) items.Add(("Obj/ob_gum_green", t => goalTexts[ObjKind.Gum] = t));
            if (C.Count(ObjKind.Stone) > 0) items.Add(("Obj/ob_stones", t => goalTexts[ObjKind.Stone] = t));
            if (C.Count(ObjKind.Item) > 0) items.Add(("Obj/it_ring", t => goalTexts[ObjKind.Item] = t));
            if (C.Count(ObjKind.Knot) > 0) items.Add(("Obj/ob_knot", t => goalTexts[ObjKind.Knot] = t));
            if (C.StubTotal > 0) items.Add(("Obj/ob_paint_red", t => stubGoal = t));
            if (C.tears.Count > 0) items.Add(("needle", t => tearGoal = t));
            float w = items.Count <= 3 ? 230 : items.Count == 4 ? 210 : 172, gap = w + 12;
            for (int i = 0; i < items.Count; i++)
            {
                float cw = i == 0 ? w + 30 : w;
                float x = (i - (items.Count - 1) * 0.5f) * gap + (i == 0 ? -15 : 15);
                var chip = PHUI.Img(goalRow, "Hedef", PHArt.Pill, PHColors.A(PHColors.Cream, 0.95f));
                PHUI.Place(chip.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(x, 0), new Vector2(cw, 70));
                PHUI.Stretch(PHUI.Img(chip.transform, "Cerceve", PHArt.PillBorder, PHColors.A(PHColors.Gold, 0.6f)).rectTransform);
                var spr = items[i].icon.StartsWith("Obj/") ? PHArt.Get(items[i].icon) : PHArt.Icon(items[i].icon);
                var ic = PHUI.Img(chip.transform, "Ikon", spr, Color.white);
                ic.preserveAspect = true;
                PHUI.Place(ic.rectTransform, new Vector2(0, 0.5f), new Vector2(40, 2), new Vector2(58, 58));
                var t = PHUI.Txt(chip.transform, "", 30, PHColors.Ink, true);
                PHUI.Stretch(t.rectTransform, 70, 2, 8, 0);
                PHUI.Fit(t, 18);
                var ok = PHUI.Icon(chip.transform, "check", new Vector2(50, 50), Color.white);
                ok.name = "Onay";
                PHUI.Place(ok.rectTransform, new Vector2(1, 0.5f), new Vector2(-38, 2), new Vector2(50, 50));
                ok.enabled = false;
                items[i].bind(t);
            }
        }

        int lastCleanPct = -1;
        void RefreshGoals()
        {
            var C = board.C;
            if (C == null || cleanText == null) return;
            int pct = Mathf.Min(100, Mathf.FloorToInt(C.CleanFrac * 100f + 0.001f));
            bool cleanDone = pct >= C.Def.cleanPct;
            cleanText.text = cleanDone ? Pct(C.Def.cleanPct) : Pct(pct) + " / " + Pct(C.Def.cleanPct);
            cleanText.color = cleanDone ? PHColors.GreenDark : PHColors.Ink;
            Check(cleanText, cleanDone);
            if (cleanDone && lastCleanPct >= 0 && lastCleanPct < C.Def.cleanPct) StartCoroutine(PHAnim.Punch(cleanText.transform.parent, 0.2f, 0.3f));
            lastCleanPct = pct;
            foreach (var kv in goalTexts) SetCount(kv.Value, C.Done(kv.Key), C.Count(kv.Key));
            if (stubGoal != null) SetCount(stubGoal, C.StubDone, C.StubTotal);
            if (tearGoal != null) SetCount(tearGoal, C.TearsDone, C.tears.Count);
        }

        // yuzde: Turkce/Azerice "%92", digerleri "92%"
        static string Pct(int n) => PHLoc.Turkic ? "%" + n : n + "%";

        void SetCount(Text t, int done, int total)
        {
            string s = done >= total ? "" : (total - done).ToString();
            if (t.text != s && (t.text != "" || s == "") && t.gameObject.activeInHierarchy) StartCoroutine(PHAnim.Punch(t.transform.parent, 0.18f, 0.3f));
            t.text = s;
            t.color = PHColors.Ink;
            Check(t, done >= total);
        }

        static void Check(Text t, bool on)
        {
            var ok = t.transform.parent.Find("Onay");
            if (ok) ok.GetComponent<Image>().enabled = on;
            if (on && t != null && t.text == "") return;
        }

        void RefreshWater()
        {
            float f = board.WaterFrac;
            waterFill.rectTransform.anchorMax = new Vector2(Mathf.Max(0.04f, f), 1);
            waterFill.enabled = board.Water > 0.01f;
            waterFill.color = f > 0.32f ? new Color(0.35f, 0.72f, 1f) : f > 0.14f ? new Color(0.98f, 0.78f, 0.3f) : new Color(0.95f, 0.38f, 0.3f);
            waterText.text = PHLoc2.F("hud.water", Mathf.CeilToInt(board.Water));
            if (lastWaterShown >= 0 && f <= 0.14f && lastWaterShown > 0.14f) StartCoroutine(PHAnim.Punch(waterRow, 0.12f, 0.35f));
            lastWaterShown = f;
        }

        void OnToolSuggested(Tool t)
        {
            foreach (var (tool, b, _) in toolBtns)
                if (tool == t) StartCoroutine(Pulse(b.transform, 3));
            PHToast.Show(PHLoc2.F("hud.useTool", PHLoc2.T("tool." + (int)t)), 1.6f);
        }

        IEnumerator Pulse(Transform tr, int n)
        {
            for (int i = 0; i < n; i++) { yield return PHAnim.Punch(tr, 0.2f, 0.32f); yield return PHTime.Wait(0.08f); }
        }

        // ---- butonlar ----
        void OnRestart()
        {
            if (board.Won) return;
            PHApp.I.RestartLevel();
        }

        void OnHint()
        {
            if (board.Won || board.TutorialMode) return;
            if (PHTime.T < hintReadyAt) { PHToast.Show(PHLoc2.F("hint.wait", Mathf.CeilToInt(hintReadyAt - PHTime.T)), 1.2f); return; }
            if (board.ShowHint()) { hintReadyAt = PHTime.T + HintCooldown; PHAudio.Meow(); }
            else PHToast.Show(PHLoc.T("hint.none"), 1.6f);
        }

        // ortak: stok varsa kullan; yoksa jetonla al (ya da odullu reklam)
        void UseOrBuy(string titleKey, string bodyKey, string icon, int price, System.Func<int> stock, System.Action<int> setStock, System.Action use)
        {
            if (board.Won) return;
            if (stock() > 0) { setStock(stock() - 1); PHSave.Save(); use(); Refresh(); return; }
            PHConfirm.Show(PHLoc2.T(titleKey), PHLoc2.T(bodyKey), icon, price, () =>
            {
                if (PHApp.I.Spend(price, icon)) { use(); Refresh(); }
            },
            PHAds.RewardedReady ? (System.Action)(() => PHAds.ShowRewarded(ok => { if (ok && !board.Won) { use(); Refresh(); } }, icon)) : null);
        }

        void OnWide() => UseOrBuy("b.wide.t", "b.wide.b", "widebrush", WidePrice, () => PHSave.bWide, v => PHSave.bWide = v, () => board.AddSuperStrokes(3));

        void OnBomb()
        {
            if (board.BombArmed) { board.CancelBomb(); Refresh(); return; }
            UseOrBuy("b.bomb.t", "b.bomb.b", "steambomb", BombPrice, () => PHSave.bBomb, v => PHSave.bBomb = v,
                () => { board.ArmBomb(); PHToast.Show(PHLoc2.T("b.bomb.tap"), 2f); });
        }

        void OnWater() => UseOrBuy("b.water.t", "b.water.b", "waterplus", WaterPrice, () => PHSave.bWater, v => PHSave.bWater = v, () => board.AddWater(board.WaterPack, false));

        void OnMagnet()
        {
            if (!board.HasMagnetTargets) { PHToast.Show(PHLoc2.T("b.magnet.none"), 1.6f); return; }
            UseOrBuy("b.magnet.t", "b.magnet.b", "magnet", MagnetPrice, () => PHSave.bMagnet, v => PHSave.bMagnet = v, () => board.UseMagnet());
        }

        // ---- jeton sayaci ----
        public void AnimateCoinsTo(int target, float delay = 0f)
        {
            if (coinCo != null) StopCoroutine(coinCo);
            coinCo = StartCoroutine(CoinRoutine(target, delay));
        }

        IEnumerator CoinRoutine(int target, float delay)
        {
            if (delay > 0) yield return PHTime.Wait(delay);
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

        public void PunchCoins() => StartCoroutine(PHAnim.Punch(coinPill, 0.2f, 0.35f));

        // 3.0: hedef tamamlaninca jeton disindaki her sey cekilir; sahne (durulama, ipteki hali) acikta kalir
        Coroutine finalCo; bool finalde;
        public void AletGizle(bool v) { if (v || !finalde) PHUI.Group(toolRow.gameObject).alpha = v ? 0 : 1; }     // ilk bolum: tek alet var, Pamuk'un balonu onun yerinde durur
        public void Final(bool on)
        {
            if (on == finalde) return; finalde = on; if (finalCo != null) StopCoroutine(finalCo); if (gameObject.activeInHierarchy) finalCo = StartCoroutine(FinalGec(on)); else foreach (var g in FinalG()) { g.alpha = on ? 0 : 1; g.blocksRaycasts = !on; }
        }
        IEnumerable<CanvasGroup> FinalG() { foreach (Transform c in root) if (c != coinPill) yield return PHUI.Group(c.gameObject); }
        IEnumerator FinalGec(bool on)
        {
            var l = new List<CanvasGroup>(FinalG()); var a0 = new List<float>(); foreach (var g in l) { a0.Add(g.alpha); g.blocksRaycasts = !on; }
            Vector2 alt1 = new Vector2(0, 330), alt2 = new Vector2(0, 122); yield return PHAnim.Run(.28f, t => { float k = PHAnim.OutCubic(t); for (int i = 0; i < l.Count; i++) if (l[i] != null) l[i].alpha = Mathf.Lerp(a0[i], on ? 0 : 1, k); float y = (on ? k : 1 - k) * -120; toolRow.anchoredPosition = alt1 + new Vector2(0, y); boostRow.anchoredPosition = alt2 + new Vector2(0, y); });
        }

        public void SetVisible(bool v, bool animate = true)
        {
            if (v) Final(false);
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
