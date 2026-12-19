using UnityEngine;
using UnityEngine.UI;

// Koleksiyon albümü: yikanan hali turleri ve halilarin arasindan cikan hatiralar.
public class DDAlbum : DDScreen
{
    Text title, progress;
    RectTransform content;
    ScrollRect scroll;
    DDUI.ButtonParts tabRugs, tabMemories;
    bool memories;

    protected override void Build()
    {
        var bg = DDUI.Cover(Rt, "Arka", DDArt.Get("Backgrounds/arka_dukkan"));
        bg.raycastTarget = true;
        var dim = DDUI.Img(Rt, "Karartma", null, DDUI.A(DDUI.Walnut, 0.7f));
        DDUI.Stretch(dim.rectTransform);
        var safe = SafeArea();

        var back = DDUI.Btn(safe, "Geri", "‹", DDUI.WalnutPanel, DDUI.DarkPill, DDUI.Cream, 90, () => DDApp.I.CloseAlbum(), 30, 8);
        DDUI.Place(back.root, new Vector2(0, 1), new Vector2(32, -30), new Vector2(130, 130));
        back.label.rectTransform.offsetMin = new Vector2(0, 10);

        title = DDUI.Txt(safe, "Baslik", "", 84, DDUI.Cream, true);
        DDUI.Place(title.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -38), new Vector2(560, 110));
        DDUI.DropShadow(title, DDUI.A(Color.black, 0.6f), 5);

        tabRugs = DDUI.Btn(safe, "SekmeHalilar", "", DDUI.Copper, DDUI.CopperDark, Color.white, 44, () => SetTab(false), 34, 10);
        DDUI.Place(tabRugs.root, new Vector2(0.5f, 1), new Vector2(-235, -190), new Vector2(450, 120), new Vector2(0.5f, 1));
        tabMemories = DDUI.Btn(safe, "SekmeHatiralar", "", DDUI.WalnutPanel, DDUI.DarkPill, DDUI.Cream, 44, () => SetTab(true), 34, 10);
        DDUI.Place(tabMemories.root, new Vector2(0.5f, 1), new Vector2(235, -190), new Vector2(450, 120), new Vector2(0.5f, 1));

        progress = DDUI.Txt(safe, "Ilerleme", "", 34, DDUI.Muted);
        DDUI.Place(progress.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -330), new Vector2(900, 50), new Vector2(0.5f, 1));

        var view = DDUI.Node(safe, "Liste");
        view.anchorMin = Vector2.zero; view.anchorMax = Vector2.one;
        view.offsetMin = new Vector2(0, 30); view.offsetMax = new Vector2(0, -400);
        view.gameObject.AddComponent<RectMask2D>();
        view.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, 0);
        scroll = view.gameObject.AddComponent<ScrollRect>();
        scroll.horizontal = false;
        scroll.scrollSensitivity = 30;
        content = DDUI.Node(view, "Icerik");
        content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1);
        content.pivot = new Vector2(0.5f, 1);
        content.offsetMin = content.offsetMax = Vector2.zero;
        var fit = content.gameObject.AddComponent<ContentSizeFitter>();
        fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scroll.viewport = view;
        scroll.content = content;
    }

    protected override void OnShow()
    {
        title.text = DDLoc.T("album.title");
        tabRugs.label.text = DDLoc.T("album.rugs");
        tabMemories.label.text = DDLoc.T("album.memories");
        SetTab(memories);
    }

    void SetTab(bool mem)
    {
        memories = mem;
        Style(tabRugs, !mem);
        Style(tabMemories, mem);
        for (int i = content.childCount - 1; i >= 0; i--) Destroy(content.GetChild(i).gameObject);
        // eski yerlesim bilesenleri kaldirilip yenisi eklenir
        var oldGrid = content.GetComponent<GridLayoutGroup>();
        var oldList = content.GetComponent<VerticalLayoutGroup>();
        if (oldGrid) DestroyImmediate(oldGrid);
        if (oldList) DestroyImmediate(oldList);
        if (mem) BuildMemories(); else BuildRugs();
        scroll.verticalNormalizedPosition = 1f;
    }

    static void Style(DDUI.ButtonParts b, bool on)
    {
        b.face.color = on ? DDUI.Copper : DDUI.WalnutPanel;
        b.shadow.color = on ? DDUI.CopperDark : DDUI.DarkPill;
        b.label.color = on ? Color.white : DDUI.Muted;
    }

    // ---------- Halilar ----------

    void BuildRugs()
    {
        var g = content.gameObject.AddComponent<GridLayoutGroup>();
        g.cellSize = new Vector2(470, 520);
        g.spacing = new Vector2(30, 30);
        g.padding = new RectOffset(40, 40, 10, 60);
        g.childAlignment = TextAnchor.UpperCenter;
        g.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        g.constraintCount = 2;

        int seen = 0;
        for (int i = 0; i < DDRules.CarpetTypes.Length; i++)
        {
            int count = DDSave.carpetTypeCounts[i];
            if (count > 0) seen++;
            var card = DDUI.Panel(content, "Hali" + i, count > 0 ? DDUI.Cream : DDUI.A(DDUI.DarkPill, 0.85f), 36);
            if (count > 0) DDUI.DropShadow(card, DDUI.CreamShadow, 8);
            var c = card.rectTransform;
            var img = DDUI.Img(c, "Gorsel", DDArt.Get("Carpets/" + DDRules.CarpetTypes[i]), count > 0 ? Color.white : new Color(0.05f, 0.03f, 0.02f, 0.85f));
            img.preserveAspect = true;
            DDUI.Place(img.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -24), new Vector2(420, 340), new Vector2(0.5f, 1));
            var name = DDUI.Txt(c, "Ad", count > 0 ? DDLoc.T("rug." + i) : "?", 38, count > 0 ? DDUI.Ink : DDUI.Muted, true);
            DDUI.Place(name.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 74), new Vector2(440, 56), new Vector2(0.5f, 0));
            var sub = DDUI.Txt(c, "Sayi", count > 0 ? DDLoc.F("album.count", count) : DDLoc.T("album.unknown"), 30,
                               count > 0 ? DDUI.CopperDark : DDUI.Muted);
            DDUI.Place(sub.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 26), new Vector2(440, 44), new Vector2(0.5f, 0));
        }
        progress.text = DDLoc.F("album.found", seen, DDRules.CarpetTypes.Length);
    }

    // ---------- Hatiralar ----------

    void BuildMemories()
    {
        var v = content.gameObject.AddComponent<VerticalLayoutGroup>();
        v.spacing = 24;
        v.padding = new RectOffset(40, 40, 10, 60);
        v.childControlWidth = true; v.childControlHeight = true;
        v.childForceExpandWidth = true; v.childForceExpandHeight = false;

        int found = 0;
        for (int k = 0; k < DDRules.NoteCount; k++)
        {
            int carpet = DDRules.NoteCarpet(k);
            bool has = DDSave.carpetsCleaned >= carpet;
            if (has) found++;
            var note = DDRules.NoteByIndex(k);
            var card = DDUI.Panel(content, "Not" + k, has ? DDUI.Cream : DDUI.A(DDUI.DarkPill, 0.85f), 32);
            card.gameObject.AddComponent<LayoutElement>().preferredHeight = has ? 250 : 150;
            var c = card.rectTransform;
            var icon = DDUI.Img(c, "Ikon", DDArt.Get(has ? "Icons/" + note.icon : "Icons/ikon_kilit"), has ? Color.white : new Color(1, 1, 1, 0.5f));
            icon.preserveAspect = true;
            DDUI.Place(icon.rectTransform, new Vector2(0, 0.5f), new Vector2(24, 0), new Vector2(has ? 170 : 100, has ? 170 : 100), new Vector2(0, 0.5f));
            float x = has ? 214 : 150;
            if (has)
            {
                var t = DDUI.Txt(c, "Baslik", DDLoc.T(note.titleKey), 38, DDUI.Ink, true, TextAnchor.UpperLeft);
                DDUI.Place(t.rectTransform, new Vector2(0, 1), new Vector2(x, -22), new Vector2(740, 50), new Vector2(0, 1));
                var b = DDUI.Txt(c, "Metin", DDLoc.T(note.textKey), 32, DDUI.InkSoft, false, TextAnchor.UpperLeft);
                DDUI.Place(b.rectTransform, new Vector2(0, 1), new Vector2(x, -74), new Vector2(740, 160), new Vector2(0, 1));
                b.resizeTextForBestFit = true; b.resizeTextMinSize = 24; b.resizeTextMaxSize = 32;
            }
            else
            {
                var t = DDUI.Txt(c, "Kilit", DDLoc.F("album.noteLocked", DDRules.ChapterOf(carpet)), 32, DDUI.Muted, false, TextAnchor.MiddleLeft);
                DDUI.Place(t.rectTransform, new Vector2(0, 0.5f), new Vector2(x, 0), new Vector2(800, 100), new Vector2(0, 0.5f));
            }
        }
        progress.text = DDLoc.F("album.found", found, DDRules.NoteCount);

        if (DDSave.finaleSeen)
        {
            var b = DDUI.Btn(content, "Final", DDLoc.T("album.replay"), DDUI.Copper, DDUI.CopperDark, Color.white, 46, () => DDApp.I.PlayFinale(true), 40, 12);
            b.root.gameObject.AddComponent<LayoutElement>().preferredHeight = 150;
        }
    }
}
