using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Dukkan: aletler ve gelistirmeler. Satin almadan sonra liste yenilenir.
public class DDShop : DDScreen
{
    RectTransform content;
    Text coinText;
    ScrollRect scroll;

    protected override void Build()
    {
        var bg = DDUI.Cover(Rt, "Arka", DDArt.Get("Backgrounds/arka_dukkan"));
        bg.raycastTarget = true;
        var dim = DDUI.Img(Rt, "Karartma", null, DDUI.A(DDUI.Walnut, 0.55f));
        DDUI.Stretch(dim.rectTransform);

        var safe = SafeArea();

        // ust kisim
        var back = DDUI.Btn(safe, "Geri", "‹", DDUI.WalnutPanel, DDUI.DarkPill, DDUI.Cream, 90, () => DDApp.I.CloseShop(), 30, 8);
        DDUI.Place(back.root, new Vector2(0, 1), new Vector2(32, -30), new Vector2(130, 130));
        back.label.rectTransform.offsetMin = new Vector2(0, 10);

        var title = DDUI.Txt(safe, "Baslik", "", 84, DDUI.Cream, true);
        titleText = title;
        DDUI.Place(title.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -38), new Vector2(520, 110));
        DDUI.DropShadow(title, DDUI.A(Color.black, 0.6f), 5);

        coinText = DDUI.CoinPill(safe, new Vector2(1, 1), new Vector2(-32, -48), out _);

        var gear = DDUI.IconBtn(safe, "Ayarlar", DDUI.Gear, DDUI.WalnutPanel, DDUI.DarkPill, () => DDApp.I.OpenSettings(true), 0.7f);
        DDUI.Place(gear.root, new Vector2(0, 1), new Vector2(176, -36), new Vector2(118, 118));
        gear.icon.color = DDUI.Cream;
        DDIAP.Changed += OnIapChanged;

        // kaydirilabilir liste
        var view = DDUI.Node(safe, "Liste");
        view.anchorMin = Vector2.zero; view.anchorMax = Vector2.one;
        view.offsetMin = new Vector2(0, 30); view.offsetMax = new Vector2(0, -200);
        view.gameObject.AddComponent<RectMask2D>();
        var hit = view.gameObject.AddComponent<Image>();
        hit.color = new Color(0, 0, 0, 0);
        scroll = view.gameObject.AddComponent<ScrollRect>();
        scroll.horizontal = false;
        scroll.movementType = ScrollRect.MovementType.Elastic;
        scroll.scrollSensitivity = 30;

        content = DDUI.Node(view, "Kartlar");
        content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1);
        content.pivot = new Vector2(0.5f, 1);
        content.offsetMin = content.offsetMax = Vector2.zero;
        var vl = content.gameObject.AddComponent<VerticalLayoutGroup>();
        vl.spacing = 28;
        vl.padding = new RectOffset(40, 40, 10, 60);
        vl.childControlWidth = true; vl.childControlHeight = true;
        vl.childForceExpandWidth = true; vl.childForceExpandHeight = false;
        var fit = content.gameObject.AddComponent<ContentSizeFitter>();
        fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scroll.content = content;
        scroll.viewport = view;
    }

    protected override void OnShow()
    {
        Rebuild();
        scroll.verticalNormalizedPosition = 1f;
    }

    void Update()
    {
        if (Visible) coinText.text = DDSave.coins.ToString();
    }

    // ---------- Liste ----------

    Text titleText;

    void OnIapChanged() { if (Visible) Rebuild(); }

    void OnDestroy() { DDIAP.Changed -= OnIapChanged; }

    // dedenin harcligi: reklam izleyene birkac saatte bir coin
    public const float AllowanceHours = 3f;
    public static int AllowanceAmount => 120 + 80 * DDRules.Chapter;

    void Allowance()
    {
        double left = AllowanceHours * 3600.0 - (System.DateTime.UtcNow.Ticks - DDSave.allowanceTicks) / (double)System.TimeSpan.TicksPerSecond;
        bool ready = left <= 0 && DDAds.RewardedReady;
        string desc = left > 0
            ? DDLoc.F("ads.allowance.wait", (int)(left / 3600), (int)(left % 3600 / 60))
            : DDLoc.T("ads.allowance.desc");
        Card("Icons/ikon_coin_yigin", DDLoc.T("ads.allowance"), desc, null, -1, 0, "+" + AllowanceAmount, ready, false, () =>
        {
            DDAds.ShowRewarded("allowance", ok =>
            {
                if (!ok) return;
                DDSave.coins += AllowanceAmount;
                DDSave.allowanceTicks = System.DateTime.UtcNow.Ticks;
                DDSave.Save();
                DDApp.I.ShownCoins = DDSave.coins;
                DDAudio.Buy();
                DDApp.I.Toast(DDLoc.F("ads.allowance.got", AllowanceAmount));
                Rebuild();
            });
        });
    }

    // gercek para ile satin almalar
    void Bazaar()
    {
        if (!DDIAP.Available) return;
        Section(DDLoc.T("shop.bazaar"));
        foreach (var it in DDIAP.Items)
        {
            var item = it;
            if (DDIAP.RemoveAdsOwnedSkip(item)) continue;
            bool owned = DDIAP.Owned(item);
            string desc = item.coins > 0 && item.consumable ? DDLoc.F(item.descKey, item.coins) : DDLoc.T(item.descKey);
            Card(item.icon, DDLoc.T(item.nameKey), desc, null, -1, 0, owned ? DDLoc.T("shop.owned") : DDIAP.Price(item),
                 !owned, false, () => DDIAP.Buy(item));
        }
        Footnote(DDLoc.T("shop.restoreHint"));
    }

    void Footnote(string text)
    {
        var t = DDUI.Txt(content, "Not", text, 28, DDUI.Muted);
        t.gameObject.AddComponent<LayoutElement>().preferredHeight = 70;
    }

    void Rebuild()
    {
        for (int i = content.childCount - 1; i >= 0; i--) Destroy(content.GetChild(i).gameObject);
        if (titleText != null) titleText.text = DDLoc.T("shop.title");
        int ch = DDRules.Chapter;

        Allowance();

        Section(DDLoc.T("shop.tools"));
        LevelCard("Icons/ikon_el_fircasi", DDLoc.T("up.brushWidth"), DDLoc.T("up.brushWidth.desc"),
                  DDSave.brushWidthLvl, DDRules.BrushWidthCosts, () => DDSave.brushWidthLvl++, DDLoc.F("toast.upgraded", DDLoc.T("tool.brush")));
        LevelCard("Icons/ikon_sert_firca", DDLoc.T("up.brushPower"), DDLoc.T("up.brushPower.desc"),
                  DDSave.brushPowerLvl, DDRules.BrushPowerCosts, () => DDSave.brushPowerLvl++, DDLoc.F("toast.upgraded", DDLoc.T("tool.brush")));

        // satin alinabilir aletler once, kilitliler sonra (en yakin kilitli tek kart olarak)
        bool shownNextLocked = false;
        foreach (var def in DDTools.All)
        {
            if (def.id == DDTool.Brush) continue;
            var d = def;
            string n = DDLoc.T(d.key);
            if (DDTools.Owned(d.id))
            {
                int lvl = DDTools.Level(d.id);
                LevelCard(d.icon, DDLoc.F("up.toolPower", n), DDLoc.T("up.toolPower.desc"), lvl, d.upgradeCosts,
                          () => DDSave.toolLevels[(int)d.id]++, DDLoc.F("toast.upgraded", n));
            }
            else if (DDTools.Available(d.id))
            {
                Card(d.icon, n, DDLoc.T("tooldesc." + d.key.Substring(5)), null, -1, 0, d.price.ToString(),
                     DDSave.coins >= d.price, false, () => Buy(d.price, () => { DDTools.SetOwned(d.id); DDApp.I.Wash.SetTool(d.id); },
                     DDLoc.F("toast.bought", n), true));
            }
            else if (!shownNextLocked)
            {
                shownNextLocked = true;
                // bolum ilerlemesi: kac bolum kaldi
                float prog = (DDSave.carpetsCleaned) / (float)((d.unlockChapter - 1) * DDRules.CarpetsPerChapter);
                Card(d.icon, n, DDLoc.T("tooldesc." + d.key.Substring(5)), DDLoc.F("shop.unlockAt", d.unlockChapter), -1, prog,
                     d.price.ToString(), false, true, null);
            }
        }

        // atolye: cirak, ip, otomatik hat
        if (ch >= DDRules.ApprenticeChapter)
        {
            Section(DDLoc.T("shop.workshop"));
            if (!DDSave.apprenticeOwned)
                Card("Icons/ikon_cirak", DDLoc.T("ws.name"), DDLoc.T("up.apprentice.desc"), null, -1, 0, DDRules.ApprenticePrice.ToString(),
                     DDSave.coins >= DDRules.ApprenticePrice, false, () => Buy(DDRules.ApprenticePrice, () => { DDSave.apprenticeOwned = true; DDSave.apprenticeProgress = 0f; },
                     DDLoc.F("toast.bought", DDLoc.T("ws.name")), true));
            else
            {
                LevelCard("Icons/ikon_cirak", DDLoc.T("up.appSpeed"), DDLoc.T("up.appSpeed.desc"), DDSave.apprenticeLvl, DDRules.ApprenticeSpeedCosts,
                          () => DDSave.apprenticeLvl++, DDLoc.F("toast.upgraded", DDLoc.T("ws.name")));
                LevelCard("Icons/ikon_dukkan", DDLoc.T("up.rope"), DDLoc.T("up.rope.desc"), DDSave.ropeLvl, DDRules.RopeCosts,
                          () => DDSave.ropeLvl++, DDLoc.F("toast.upgraded", DDLoc.T("up.rope")));
                if (!DDSave.autoLine)
                {
                    if (ch >= DDRules.AutoLineChapter)
                        Card("Icons/ikon_basincli", DDLoc.T("up.auto"), DDLoc.T("up.auto.desc"), null, -1, 0, DDRules.AutoLinePrice.ToString(),
                             DDSave.coins >= DDRules.AutoLinePrice, false, () => Buy(DDRules.AutoLinePrice, () => DDSave.autoLine = true,
                             DDLoc.F("toast.bought", DDLoc.T("up.auto")), true));
                    else
                    {
                        float prog = DDSave.carpetsCleaned / (float)((DDRules.AutoLineChapter - 1) * DDRules.CarpetsPerChapter);
                        Card("Icons/ikon_basincli", DDLoc.T("up.auto"), DDLoc.T("up.auto.desc"), DDLoc.F("shop.unlockAt", DDRules.AutoLineChapter),
                             -1, prog, DDRules.AutoLinePrice.ToString(), false, true, null);
                    }
                }
            }
        }

        Section(DDLoc.T("shop.myShop"));
        LevelCard("Icons/ikon_vitrin", DDLoc.T("up.vitrin"), DDLoc.T("up.vitrin.desc"),
                  DDSave.valueLvl, DDRules.ValueCosts, () => DDSave.valueLvl++, DDLoc.F("toast.upgraded", DDLoc.T("up.vitrin")));

        Bazaar();

        if (ch >= 8) return;
        Section(DDLoc.T("shop.soon"));
        foreach (var def in DDTools.All)
            if (!DDTools.Available(def.id) && def.id != DDTool.Brush)
                Soon(def.icon, DDLoc.T(def.key), DDLoc.F("shop.unlockAt", def.unlockChapter));
        if (ch < DDRules.ApprenticeChapter) Soon("Icons/ikon_cirak", DDLoc.T("soon.apprentice"), DDLoc.F("soon.apprentice.when", DDRules.ApprenticeChapter));
        if (ch < DDRules.ApprenticeChapter) Soon("Icons/ikon_basincli", DDLoc.T("soon.line"), DDLoc.F("soon.line.when", DDRules.AutoLineChapter));
    }

    void Buy(int price, Action apply, string msg, bool unlock = false)
    {
        if (DDSave.coins < price) { DDApp.I.Toast(DDLoc.T("toast.noCoins")); return; }
        DDSave.coins -= price;
        apply();
        DDSave.Save();
        DDApp.I.ShownCoins = DDSave.coins;
        if (unlock) DDAudio.Unlock(); else DDAudio.Buy();
        DDApp.I.Toast(msg);
        float keep = scroll.verticalNormalizedPosition;
        Rebuild();
        Canvas.ForceUpdateCanvases();
        scroll.verticalNormalizedPosition = keep;
    }

    void Section(string label)
    {
        var t = DDUI.Txt(content, label, label, 34, DDUI.Gold, true, TextAnchor.LowerLeft);
        var le = t.gameObject.AddComponent<LayoutElement>();
        le.preferredHeight = 70;
        DDUI.DropShadow(t, DDUI.A(Color.black, 0.6f), 3);
    }

    void LevelCard(string icon, string name, string desc, int lvl, int[] costs, Action apply, string msg)
    {
        bool max = lvl >= costs.Length;
        int price = max ? 0 : costs[lvl];
        Card(icon, name, desc, null, lvl, costs.Length, max ? DDLoc.T("shop.max") : price + "",
             !max && DDSave.coins >= price, false, max ? (UnityAction)null : () => Buy(price, apply, msg));
    }

    // level >= 0: seviye noktalari, level == -1 ve progressLabel != null: kilit ilerleme cubugu
    void Card(string icon, string name, string desc, string progressLabel, int level, float maxOrProgress,
              string price, bool canBuy, bool locked, UnityAction onBuy)
    {
        var card = DDUI.Panel(content, name, locked ? DDUI.CreamDark : DDUI.Cream, 40);
        var le = card.gameObject.AddComponent<LayoutElement>();
        le.preferredHeight = 250;
        DDUI.DropShadow(card, DDUI.CreamShadow, 10);
        var c = card.rectTransform;

        var box = DDUI.Panel(c, "IkonKutusu", locked ? DDUI.Hex("DCC9A6") : DDUI.Hex("FFF8EC"), 30);
        DDUI.Place(box.rectTransform, new Vector2(0, 0.5f), new Vector2(26, 0), new Vector2(190, 190), new Vector2(0, 0.5f));
        var ic = DDUI.Img(box.rectTransform, "Ikon", DDArt.Get(icon), locked ? new Color(1, 1, 1, 0.55f) : Color.white);
        DDUI.Stretch(ic.rectTransform, 14, 14, 14, 14);

        var t = DDUI.Txt(c, "Ad", name, 48, DDUI.Ink, true, TextAnchor.UpperLeft);
        t.resizeTextForBestFit = true; t.resizeTextMinSize = 24; t.resizeTextMaxSize = 48;
        t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Truncate;
        DDUI.Place(t.rectTransform, new Vector2(0, 1), new Vector2(240, -24), new Vector2(480, 60), new Vector2(0, 1));
        var d = DDUI.Txt(c, "Aciklama", desc, 32, DDUI.InkSoft, false, TextAnchor.UpperLeft);
        DDUI.Place(d.rectTransform, new Vector2(0, 1), new Vector2(240, -86), new Vector2(470, 84), new Vector2(0, 1));

        if (level >= 0)
        {
            // seviye noktalari
            int max = Mathf.RoundToInt(maxOrProgress);
            var row = DDUI.Node(c, "Seviye");
            DDUI.Place(row, new Vector2(0, 0), new Vector2(240, 30), new Vector2(470, 22), new Vector2(0, 0));
            float w = (470f - (max - 1) * 8f) / max;
            for (int i = 0; i < max; i++)
            {
                var pip = DDUI.Panel(row, "Nokta" + i, i < level ? DDUI.Copper : DDUI.Hex("E3D0AE"), 11);
                DDUI.Place(pip.rectTransform, new Vector2(0, 0.5f), new Vector2(i * (w + 8f), 0), new Vector2(w, 22), new Vector2(0, 0.5f));
            }
        }
        else if (progressLabel != null)
        {
            var pl = DDUI.Txt(c, "Kilit", progressLabel, 30, DDUI.Ink, true, TextAnchor.LowerLeft);
            DDUI.Place(pl.rectTransform, new Vector2(0, 0), new Vector2(240, 56), new Vector2(470, 44), new Vector2(0, 0));
            var bar = DDUI.Panel(c, "Cubuk", DDUI.Hex("DCC9A6"), 11);
            DDUI.Place(bar.rectTransform, new Vector2(0, 0), new Vector2(240, 30), new Vector2(470, 22), new Vector2(0, 0));
            var fill = DDUI.Panel(bar.rectTransform, "Dolu", DDUI.CopperDark, 11);
            var fr = fill.rectTransform;
            fr.anchorMin = Vector2.zero; fr.anchorMax = new Vector2(Mathf.Clamp(maxOrProgress, 0.05f, 1f), 1);
            fr.offsetMin = fr.offsetMax = Vector2.zero;
        }

        // satin alma dugmesi
        bool isPrice = int.TryParse(price, out _);
        var b = DDUI.Btn(c, "Al", price, canBuy ? DDUI.Green : DDUI.Disabled, canBuy ? DDUI.GreenDark : DDUI.Hex("A88B5C"),
                         canBuy ? Color.white : DDUI.Hex("5A4632"), 46, onBuy, 30, 8);
        DDUI.Place(b.root, new Vector2(1, 0.5f), new Vector2(-26, 0), new Vector2(230, 120), new Vector2(1, 0.5f));
        b.button.interactable = canBuy;
        if (isPrice)
        {
            b.label.alignment = TextAnchor.MiddleRight;
            b.label.rectTransform.offsetMax = new Vector2(-26, 0);
            var coin = DDUI.Img(b.face.rectTransform, "Coin", DDArt.Get("Icons/ikon_coin"), canBuy ? Color.white : new Color(1, 1, 1, 0.5f));
            DDUI.Place(coin.rectTransform, new Vector2(0, 0.5f), new Vector2(16, 0), new Vector2(70, 70), new Vector2(0, 0.5f));
        }
        if (locked && !canBuy)
        {
            var lk = DDUI.Img(c, "KilitIkon", DDArt.Get("Icons/ikon_kilit"), Color.white);
            DDUI.Place(lk.rectTransform, new Vector2(0, 1), new Vector2(160, 0), new Vector2(80, 80), new Vector2(0, 1));
        }
    }

    void Soon(string icon, string name, string when)
    {
        var card = DDUI.Panel(content, name, DDUI.A(DDUI.DarkPill, 0.8f), 40);
        var le = card.gameObject.AddComponent<LayoutElement>();
        le.preferredHeight = 170;
        var c = card.rectTransform;
        var ic = DDUI.Img(c, "Ikon", DDArt.Get(icon), new Color(1, 1, 1, 0.4f));
        DDUI.Place(ic.rectTransform, new Vector2(0, 0.5f), new Vector2(30, 0), new Vector2(130, 130), new Vector2(0, 0.5f));
        var t = DDUI.Txt(c, "Ad", name, 44, DDUI.Cream, true, TextAnchor.LowerLeft);
        DDUI.Place(t.rectTransform, new Vector2(0, 0.5f), new Vector2(190, 4), new Vector2(600, 56), new Vector2(0, 0));
        var w = DDUI.Txt(c, "Ne zaman", when, 32, DDUI.Muted, false, TextAnchor.UpperLeft);
        DDUI.Place(w.rectTransform, new Vector2(0, 0.5f), new Vector2(190, -4), new Vector2(600, 48), new Vector2(0, 1));
        var lk = DDUI.Img(c, "Kilit", DDArt.Get("Icons/ikon_kilit"), new Color(1, 1, 1, 0.7f));
        DDUI.Place(lk.rectTransform, new Vector2(1, 0.5f), new Vector2(-30, 0), new Vector2(90, 90), new Vector2(1, 0.5f));
    }
}
