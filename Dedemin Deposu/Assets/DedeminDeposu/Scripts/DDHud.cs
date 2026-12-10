using UnityEngine;
using UnityEngine.UI;

// Oyun ekraninin arayuzu: ustte dukkan/bolum/coin, temizlik yuzdesi ve katmanlar; altta kaydirilabilir alet cubugu.
public class DDHud : DDScreen
{
    Text title, chapterLabel, percent, rewardText, hintText, toolsHead;
    Image chapterFill, rewardCoin;
    Text coinText;
    public RectTransform CoinTarget { get; private set; }
    public RectTransform ShopButton { get; private set; }
    public RectTransform WorkshopButton { get; private set; }
    RectTransform workshopBadge;
    Text workshopBadgeText;
    DDUI.ButtonParts workshopBtn;
    RectTransform chipRow, hintBox, toolContent;
    ScrollRect toolScroll;
    readonly Chip[] chips = new Chip[DDTools.LayerCount];
    readonly Slot[] slots = new Slot[6];
    string lastKey;

    static readonly Color[] LayerDots =
    {
        new Color(0.86f, 0.84f, 0.8f),   // tuy
        new Color(0.85f, 0.78f, 0.65f),  // toz
        new Color(0.42f, 0.29f, 0.17f),  // camur
        new Color(0.55f, 0.2f, 0.25f),   // kahve/sarap
        new Color(0.36f, 0.4f, 0.28f),   // kuf
        new Color(0.49f, 0.48f, 0.33f),  // leke
    };

    class Chip
    {
        public RectTransform root;
        public Text label;
    }

    class Slot
    {
        public DDTool tool;
        public DDUI.ButtonParts b;
        public Image icon, lockIcon, ring;
        public Text name, sub;
    }

    DDWash Wash => DDApp.I.Wash;

    protected override void Build()
    {
        var safe = SafeArea();

        // ---------- Ust cubuk ----------
        var shop = DDUI.IconBtn(safe, "DukkanDugmesi", DDArt.Get("Icons/ikon_dukkan"), DDUI.Copper, DDUI.CopperDark,
                                () => DDApp.I.OpenShop(), 0.82f);
        DDUI.Place(shop.root, new Vector2(0, 1), new Vector2(32, -28), new Vector2(150, 150));
        ShopButton = shop.root;

        // atolye (cirak) ve albüm dugmeleri
        workshopBtn = DDUI.IconBtn(safe, "AtolyeDugmesi", DDArt.Get("Icons/ikon_cirak"), DDUI.WalnutPanel, DDUI.DarkPill,
                                   () => DDApp.I.OpenWorkshop(), 0.8f);
        DDUI.Place(workshopBtn.root, new Vector2(0, 1), new Vector2(42, -196), new Vector2(124, 124));
        WorkshopButton = workshopBtn.root;
        var badge = DDUI.Panel(workshopBtn.face.rectTransform, "Rozet", new Color(0.8f, 0.22f, 0.15f), 26);
        workshopBadge = badge.rectTransform;
        DDUI.Place(workshopBadge, new Vector2(1, 1), new Vector2(14, 14), new Vector2(56, 52), new Vector2(1, 1));
        workshopBadgeText = DDUI.Txt(workshopBadge, "Sayi", "", 32, Color.white, true);
        DDUI.Stretch(workshopBadgeText.rectTransform);

        var album = DDUI.IconBtn(safe, "AlbumDugmesi", DDArt.Get("Icons/ikon_not"), DDUI.WalnutPanel, DDUI.DarkPill,
                                 () => DDApp.I.OpenAlbum(), 0.78f);
        DDUI.Place(album.root, new Vector2(1, 1), new Vector2(-42, -170), new Vector2(124, 124));

        coinText = DDUI.CoinPill(safe, new Vector2(1, 1), new Vector2(-32, -52), out var coinRoot);
        CoinTarget = coinRoot;

        title = DDUI.Txt(safe, "Baslik", "", 66, DDUI.Cream, true);
        DDUI.Place(title.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -36), new Vector2(460, 84));
        DDUI.DropShadow(title, DDUI.A(Color.black, 0.5f), 4);

        var barBg = DDUI.Panel(safe, "BolumCubugu", DDUI.WalnutPanel, 12);
        DDUI.Place(barBg.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -128), new Vector2(340, 22));
        chapterFill = DDUI.Panel(barBg.rectTransform, "Dolu", DDUI.Copper, 12);
        var fr = chapterFill.rectTransform;
        fr.anchorMin = Vector2.zero; fr.anchorMax = new Vector2(0.1f, 1); fr.offsetMin = fr.offsetMax = Vector2.zero;

        chapterLabel = DDUI.Txt(safe, "BolumYazi", "", 32, DDUI.Muted);
        DDUI.Place(chapterLabel.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -158), new Vector2(500, 44));

        percent = DDUI.Txt(safe, "Yuzde", "", 96, DDUI.Gold, true);
        DDUI.Place(percent.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -212), new Vector2(400, 110));
        DDUI.DropShadow(percent, DDUI.A(Color.black, 0.55f), 5);

        chipRow = DDUI.Node(safe, "Katmanlar");
        DDUI.Place(chipRow, new Vector2(0.5f, 1), new Vector2(0, -330), new Vector2(1060, 60));
        var hl = chipRow.gameObject.AddComponent<HorizontalLayoutGroup>();
        hl.spacing = 12; hl.childAlignment = TextAnchor.MiddleCenter;
        hl.childControlWidth = hl.childControlHeight = false;
        hl.childForceExpandWidth = hl.childForceExpandHeight = false;
        for (int l = 0; l < chips.Length; l++) chips[l] = MakeChip(l);

        // ---------- Ipucu ----------
        hintBox = DDUI.Panel(Rt, "Ipucu", DDUI.A(DDUI.DarkPill, 0.88f), 40).rectTransform;
        hintBox.anchorMin = hintBox.anchorMax = new Vector2(0.5f, 0.235f);
        hintBox.pivot = new Vector2(0.5f, 0f);
        hintBox.anchoredPosition = new Vector2(0, 28);
        hintBox.sizeDelta = new Vector2(960, 92);
        hintText = DDUI.Txt(hintBox, "Yazi", "", 34, DDUI.Gold);
        DDUI.Stretch(hintText.rectTransform, 24, 0, 24, 0);
        hintBox.gameObject.SetActive(false);

        // ---------- Alt alet paneli (ekranin alt %23.5'i, dunya yerlesimiyle ayni) ----------
        var lip = DDUI.Panel(Rt, "AletPaneliKenar", DDUI.CreamShadow, 56);
        var lr = lip.rectTransform;
        lr.anchorMin = Vector2.zero; lr.anchorMax = new Vector2(1, 0.235f);
        lr.offsetMin = new Vector2(0, -60); lr.offsetMax = new Vector2(0, 10);
        var panel = DDUI.Panel(Rt, "AletPaneli", DDUI.Cream, 56, true);
        var pr = panel.rectTransform;
        pr.anchorMin = Vector2.zero; pr.anchorMax = new Vector2(1, 0.235f);
        pr.offsetMin = new Vector2(0, -60); pr.offsetMax = Vector2.zero; // alt koseler ekranin disinda kalsin
        var content = DDUI.Node(pr, "Icerik");
        content.anchorMin = Vector2.zero; content.anchorMax = Vector2.one;
        float safeBottom = Screen.width > 0 ? Screen.safeArea.yMin * 1080f / Screen.width : 0f;
        content.offsetMin = new Vector2(0, 60 + 20 + safeBottom * 0.6f); content.offsetMax = new Vector2(0, -22);

        toolsHead = DDUI.Txt(content, "Aletler", "", 38, DDUI.Ink, true, TextAnchor.MiddleLeft);
        DDUI.Band(toolsHead.rectTransform, 1, 0, 56, 0, 1);
        toolsHead.rectTransform.offsetMin = new Vector2(36, toolsHead.rectTransform.offsetMin.y);
        var rewardRow = DDUI.Node(content, "Odul");
        DDUI.Band(rewardRow, 1, 0, 56, 0, 1);
        rewardRow.offsetMax = new Vector2(-36, rewardRow.offsetMax.y);
        rewardText = DDUI.Txt(rewardRow, "Yazi", "", 36, DDUI.CopperDark, true, TextAnchor.MiddleRight);
        DDUI.Stretch(rewardText.rectTransform, 0, 0, 64, 0);
        rewardCoin = DDUI.Img(rewardRow, "Coin", DDArt.Get("Icons/ikon_coin"), Color.white);
        DDUI.Place(rewardCoin.rectTransform, new Vector2(1, 0.5f), new Vector2(0, 0), new Vector2(56, 56));

        // kaydirilabilir alet cubugu
        var view = DDUI.Node(content, "AletCubugu");
        view.anchorMin = Vector2.zero; view.anchorMax = Vector2.one;
        view.offsetMin = Vector2.zero; view.offsetMax = new Vector2(0, -66);
        view.gameObject.AddComponent<RectMask2D>();
        var viewImg = view.gameObject.AddComponent<Image>();
        viewImg.color = new Color(0, 0, 0, 0); // surukleme icin dokunma alani
        toolScroll = view.gameObject.AddComponent<ScrollRect>();
        toolScroll.horizontal = true; toolScroll.vertical = false;
        toolScroll.movementType = ScrollRect.MovementType.Elastic;
        toolScroll.inertia = true; toolScroll.decelerationRate = 0.12f;
        toolScroll.scrollSensitivity = 30;

        toolContent = DDUI.Node(view, "Yuvalar");
        toolContent.anchorMin = new Vector2(0, 0); toolContent.anchorMax = new Vector2(0, 1);
        toolContent.pivot = new Vector2(0, 0.5f);
        toolContent.offsetMin = toolContent.offsetMax = Vector2.zero;
        var h = toolContent.gameObject.AddComponent<HorizontalLayoutGroup>();
        h.spacing = 22; h.padding = new RectOffset(36, 36, 0, 14);
        h.childAlignment = TextAnchor.UpperLeft;
        h.childControlWidth = h.childControlHeight = false;
        h.childForceExpandWidth = h.childForceExpandHeight = false;
        var fit = toolContent.gameObject.AddComponent<ContentSizeFitter>();
        fit.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        toolScroll.viewport = view;
        toolScroll.content = toolContent;

        for (int i = 0; i < slots.Length; i++) slots[i] = MakeSlot(toolContent, (DDTool)i);
    }

    Chip MakeChip(int l)
    {
        var c = new Chip();
        var bg = DDUI.Panel(chipRow, "Katman" + l, DDUI.A(DDUI.DarkPill, 0.85f), 30);
        c.root = bg.rectTransform;
        c.root.sizeDelta = new Vector2(166, 60);
        var d = DDUI.Img(c.root, "Nokta", DDUI.Circle, LayerDots[l]);
        DDUI.Place(d.rectTransform, new Vector2(0, 0.5f), new Vector2(14, 0), new Vector2(24, 24), new Vector2(0, 0.5f));
        c.label = DDUI.Txt(c.root, "Yazi", "", 27, DDUI.Cream, false, TextAnchor.MiddleLeft);
        DDUI.Stretch(c.label.rectTransform, 46, 0, 8, 0);
        c.label.resizeTextForBestFit = true;
        c.label.resizeTextMinSize = 18; c.label.resizeTextMaxSize = 27;
        return c;
    }

    Slot MakeSlot(Transform parent, DDTool tool)
    {
        var def = DDTools.Get(tool);
        var s = new Slot { tool = tool };
        s.b = DDUI.Btn(parent, def.key, "", Color.white, DDUI.Copper, DDUI.Ink, 10, () => OnSlot(tool), 40, 10);
        s.b.root.sizeDelta = new Vector2(290, 236);
        var f = s.b.face.rectTransform;
        s.ring = DDUI.Img(f, "Secili", DDUI.SoftCircle, DDUI.A(DDUI.Gold, 0.35f));
        DDUI.Place(s.ring.rectTransform, new Vector2(0.5f, 1), new Vector2(0, 0), new Vector2(190, 190));
        s.icon = DDUI.Img(f, "Ikon", DDArt.Get(def.icon), Color.white);
        DDUI.Place(s.icon.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -14), new Vector2(124, 124));
        s.name = DDUI.Txt(f, "Ad", "", 30, DDUI.Ink, true);
        DDUI.Place(s.name.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 46), new Vector2(276, 44));
        s.name.resizeTextForBestFit = true; s.name.resizeTextMinSize = 20; s.name.resizeTextMaxSize = 30;
        s.sub = DDUI.Txt(f, "Alt", "", 26, DDUI.CopperDark);
        DDUI.Place(s.sub.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 10), new Vector2(276, 38));
        s.lockIcon = DDUI.Img(f, "Kilit", DDArt.Get("Icons/ikon_kilit"), Color.white);
        DDUI.Place(s.lockIcon.rectTransform, new Vector2(1, 1), new Vector2(-8, -8), new Vector2(64, 64));
        return s;
    }

    void OnSlot(DDTool t)
    {
        var def = DDTools.Get(t);
        if (DDTools.Owned(t)) { Wash.SetTool(t); lastKey = null; return; }
        string n = DDLoc.T(def.key);
        if (DDTools.Available(t)) DDApp.I.Toast(DDLoc.F("toast.toolShop", n, def.price));
        else DDApp.I.Toast(DDLoc.F("toast.toolSoon", n, def.unlockChapter));
    }

    void StyleSlot(Slot s)
    {
        var def = DDTools.Get(s.tool);
        bool owned = DDTools.Owned(s.tool);
        bool avail = DDTools.Available(s.tool);
        bool selected = owned && Wash.CurrentTool == s.tool;
        bool locked = !owned;

        s.b.face.color = locked ? DDUI.CreamDark : (selected ? DDUI.Hex("FFF8EC") : DDUI.Hex("EFE2CB"));
        s.b.shadow.color = selected ? DDUI.Copper : DDUI.Hex("D9C6A6");
        s.ring.gameObject.SetActive(selected);
        s.icon.color = locked ? new Color(1, 1, 1, avail ? 0.6f : 0.35f) : Color.white;
        s.lockIcon.gameObject.SetActive(locked);
        s.name.text = DDLoc.T(def.key);
        s.name.color = locked ? DDUI.InkSoft : DDUI.Ink;

        if (s.tool == DDTool.Brush) s.sub.text = DDLoc.F("hud.level", 1 + DDSave.brushPowerLvl + DDSave.brushWidthLvl);
        else if (owned) s.sub.text = DDLoc.F("hud.level", 1 + DDTools.Level(s.tool));
        else if (avail) s.sub.text = DDLoc.F("coins", def.price);
        else s.sub.text = DDLoc.F("hud.chapterN", def.unlockChapter);
    }

    protected override void OnShow()
    {
        lastKey = null;
        toolsHead.text = DDLoc.T("hud.tools");
        DDAudio.Music("muzik_oyun");
        DDAudio.Ambience(true);
        ScrollToSelected();
    }

    // secili alet gorunur kalsin
    void ScrollToSelected()
    {
        if (toolScroll == null || Wash == null) return;
        Canvas.ForceUpdateCanvases();
        float cw = toolContent.rect.width, vw = toolScroll.viewport.rect.width;
        if (cw <= vw) { toolScroll.horizontalNormalizedPosition = 0; return; }
        float x = 36 + (int)Wash.CurrentTool * (290 + 22) + 145;
        toolScroll.horizontalNormalizedPosition = Mathf.Clamp01((x - vw / 2f) / (cw - vw));
    }

    void Update()
    {
        if (!Visible || Wash == null || Wash.Spec == null) return;

        coinText.text = DDApp.I.ShownCoins.ToString();
        title.text = DDLoc.F("hud.carpet", Wash.CarpetNo);
        chapterLabel.text = DDRules.Endless
            ? DDLoc.F("hud.endless", DDRules.EndlessLevel + 1, DDRules.InChapter, DDRules.CarpetsPerChapter)
            : DDLoc.F("hud.chapter", DDRules.Chapter, DDRules.InChapter, DDRules.CarpetsPerChapter);

        // atolye dugmesi: cirak bolumu gelince gorunur, kuru hali sayisini gosterir
        bool wsVisible = DDTools.AvailableChapter(DDRules.ApprenticeChapter);
        workshopBtn.root.gameObject.SetActive(wsVisible);
        int dry = DDWorkshop.DryCount;
        bool badge = wsVisible && (dry > 0 || !DDSave.apprenticeOwned);
        workshopBadge.gameObject.SetActive(badge);
        if (badge)
        {
            workshopBadgeText.text = DDSave.apprenticeOwned ? dry.ToString() : "!";
            workshopBadge.localScale = Vector3.one * (1f + 0.08f * Mathf.Sin(Time.time * 5f));
        }
        chapterFill.rectTransform.anchorMax = new Vector2(Mathf.Max(0.04f, DDRules.InChapter / (float)DDRules.CarpetsPerChapter), 1);
        percent.text = DDLoc.F("hud.percent", Mathf.FloorToInt(Wash.Clean * 100f));

        string reward = Wash.Reward.ToString();
        rewardText.text = Wash.Rare || Wash.Spec.final ? DDLoc.F("hud.rareReward", reward) : DDLoc.F("hud.reward", reward);
        rewardText.color = Wash.DamagingSilk ? new Color(0.75f, 0.2f, 0.15f) : DDUI.CopperDark;

        // katmanlar: yalniz halida olan ve henuz bitmeyenler
        for (int l = 0; l < chips.Length; l++)
        {
            var layer = (DDLayer)l;
            float p = Wash.LayerP(layer);
            bool show = Wash.Has(layer) && p < 0.995f;
            chips[l].root.gameObject.SetActive(show);
            if (show) chips[l].label.text = DDLoc.F("chip.pct", DDLoc.T(DDTools.LayerKeys[l]), Mathf.FloorToInt(p * 100f));
        }

        // aletler (yalniz durum degisince yeniden boya)
        string key = (int)Wash.CurrentTool + "|" + DDSave.ownedTools + "|" + DDRules.Chapter + "|" + DDSave.brushPowerLvl + DDSave.brushWidthLvl
                     + "|" + string.Join(",", DDSave.toolLevels) + "|" + DDSave.lang;
        if (key != lastKey)
        {
            lastKey = key;
            foreach (var s in slots) StyleSlot(s);
        }

        // ipucu
        string hint = HintNow();
        if (DDApp.I.Tutorial != null && DDApp.I.Tutorial.Speaking) hint = null;
        hintBox.gameObject.SetActive(hint != null);
        if (hint != null) hintText.text = hint;
    }

    // oyuncunun takildigi katmana gore kisa yol gosterici
    string HintNow()
    {
        if (Wash.DamagingSilk) return DDLoc.T("hint.silk");
        var cur = DDTools.Get(Wash.CurrentTool);

        // ustten asagi ilk bitmemis katman
        int top = -1;
        for (int l = 0; l < DDTools.LayerCount; l++)
            if (Wash.Has((DDLayer)l) && Wash.LayerP((DDLayer)l) < 0.9f) { top = l; break; }
        if (top < 0) return null;
        var layer = (DDLayer)top;

        // toz ve camur: fircayla gider; secili alet bunlara etkisizse uyar
        if (layer == DDLayer.Dust || layer == DDLayer.Mud)
            return cur.power[top] < 0.02f ? DDLoc.T("hint.brushFirst") : null;

        var best = DDTools.BestFor(layer);
        if (Wash.CurrentTool == best) return null;
        // ust katmanlar bitmeden uyarma (oyuncu daha o katmana ulasmadi)
        if (Wash.LayerP(layer) > 0.02f || AboveDone(top))
        {
            string k = layer == DDLayer.Hair ? "hair" : layer == DDLayer.Spot ? "spot" : layer == DDLayer.Grime ? "grime" : "stain";
            if (DDTools.Owned(best)) return DDLoc.T("hint." + k + ".use");
            // kahve lekesi/tuy gibi katmanlar mevcut aletle de yavasca gider; sadece etkisizse ya da satin alinabilirse soyle
            return DDLoc.T(DDTools.Available(best) ? "hint." + k + ".buy" : "hint." + k + ".slow");
        }
        return null;
    }

    bool AboveDone(int layer)
    {
        for (int l = 0; l < layer; l++) if (Wash.Has((DDLayer)l) && Wash.LayerP((DDLayer)l) < 0.9f) return false;
        return true;
    }
}
