using UnityEngine;
using UnityEngine.UI;

// Ana sayfa: gece vitrini, titreyen lamba, suzulen toz, logo ve "Oyna".
public class DDMenu : DDScreen
{
    Image lampGlow, cellarGlow;
    RectTransform logo, play;
    Text subtitle, info, soundLabel, playLabel, storyLabel, langLabel;
    RectTransform[] motes;
    Vector2[] moteSeed;

    protected override void Build()
    {
        var bg = DDUI.Cover(Rt, "Arka", DDArt.Get("Backgrounds/arka_anasayfa"));
        bg.raycastTarget = true;
        var art = bg.rectTransform;

        // lamba ve bodrum penceresi isiklari (gorselin kendi koordinatlarinda)
        lampGlow = DDUI.Img(art, "LambaIsigi", DDUI.SoftCircle, new Color(1f, 0.72f, 0.32f, 0.45f));
        lampGlow.preserveAspect = false;
        lampGlow.rectTransform.anchorMin = lampGlow.rectTransform.anchorMax = new Vector2(0.5f, 0.69f);
        lampGlow.rectTransform.sizeDelta = new Vector2(520, 520);
        cellarGlow = DDUI.Img(art, "BodrumIsigi", DDUI.SoftCircle, new Color(1f, 0.6f, 0.25f, 0.25f));
        cellarGlow.preserveAspect = false;
        cellarGlow.rectTransform.anchorMin = cellarGlow.rectTransform.anchorMax = new Vector2(0.5f, 0.29f);
        cellarGlow.rectTransform.sizeDelta = new Vector2(560, 220);

        // kapidan suzulen toz zerrecikleri
        motes = new RectTransform[22];
        moteSeed = new Vector2[motes.Length];
        for (int i = 0; i < motes.Length; i++)
        {
            var m = DDUI.Img(art, "Toz" + i, DDUI.SoftCircle, new Color(1f, 0.85f, 0.6f, 0.6f));
            motes[i] = m.rectTransform;
            motes[i].anchorMin = motes[i].anchorMax = new Vector2(0.5f, 0.5f);
            float s = Random.Range(8f, 20f);
            motes[i].sizeDelta = new Vector2(s, s);
            moteSeed[i] = new Vector2(Random.value * 100f, Random.Range(0.02f, 0.06f));
        }

        var topShade = DDUI.Img(Rt, "UstGolge", DDUI.Gradient, DDUI.A(Color.black, 0.75f));
        topShade.preserveAspect = false;
        topShade.rectTransform.anchorMin = new Vector2(0, 0.6f); topShade.rectTransform.anchorMax = Vector2.one;
        topShade.rectTransform.offsetMin = topShade.rectTransform.offsetMax = Vector2.zero;
        topShade.rectTransform.localScale = new Vector3(1, -1, 1);
        var botShade = DDUI.Img(Rt, "AltGolge", DDUI.Gradient, DDUI.A(Color.black, 0.8f));
        botShade.preserveAspect = false;
        botShade.rectTransform.anchorMin = Vector2.zero; botShade.rectTransform.anchorMax = new Vector2(1, 0.35f);
        botShade.rectTransform.offsetMin = botShade.rectTransform.offsetMax = Vector2.zero;

        var safe = SafeArea();

        // logo
        var lg = DDUI.Img(safe, "Logo", DDArt.Get("Logo/logo_amblem"), Color.white);
        logo = lg.rectTransform;
        DDUI.Place(logo, new Vector2(0.5f, 1), new Vector2(0, -70), new Vector2(400, 400), new Vector2(0.5f, 1));
        var gameName = DDUI.Txt(safe, "OyunAdi", "Dedemin Deposu", 124, DDUI.Cream, true);
        DDUI.Place(gameName.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -470), new Vector2(1060, 160), new Vector2(0.5f, 1));
        DDUI.Outline(gameName, DDUI.A(DDUI.CopperDark, 1f), 5);
        DDUI.DropShadow(gameName, DDUI.A(Color.black, 0.7f), 9);
        // Ingilizce alt baslik (Turkcede bos)
        subtitle = DDUI.Txt(safe, "AltBaslik", "", 50, DDUI.Gold, true);
        DDUI.Place(subtitle.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -612), new Vector2(1000, 70), new Vector2(0.5f, 1));
        subtitle.fontStyle = FontStyle.Italic;
        DDUI.DropShadow(subtitle, DDUI.A(Color.black, 0.8f), 5);

        // alt kisim
        info = DDUI.Txt(safe, "Bilgi", "", 38, DDUI.Muted);
        DDUI.Place(info.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 560), new Vector2(900, 56));
        DDUI.DropShadow(info, DDUI.A(Color.black, 0.8f), 3);

        var p = DDUI.Btn(safe, "Oyna", "", DDUI.Copper, DDUI.CopperDark, Color.white, 92, OnPlay, 56, 14);
        play = p.root;
        DDUI.Place(play, new Vector2(0.5f, 0), new Vector2(0, 340), new Vector2(620, 196), new Vector2(0.5f, 0));
        DDUI.DropShadow(p.label, DDUI.A(DDUI.CopperDark, 0.8f), 5);
        playLabel = p.label;

        var story = DDUI.Btn(safe, "Hikaye", "", DDUI.WalnutPanel, DDUI.DarkPill, DDUI.Cream, 40,
                             () => DDApp.I.PlayIntroFromMenu(), 34, 10);
        DDUI.Place(story.root, new Vector2(0.5f, 0), new Vector2(-335, 170), new Vector2(300, 124), new Vector2(0.5f, 0));
        storyLabel = story.label;
        var sound = DDUI.Btn(safe, "Ayarlar", "", DDUI.WalnutPanel, DDUI.DarkPill, DDUI.Cream, 40, () => DDApp.I.OpenSettings(false), 34, 10);
        DDUI.Place(sound.root, new Vector2(0.5f, 0), new Vector2(0, 170), new Vector2(300, 124), new Vector2(0.5f, 0));
        soundLabel = sound.label;
        var lang = DDUI.Btn(safe, "Dil", "", DDUI.WalnutPanel, DDUI.DarkPill, DDUI.Cream, 40, ToggleLanguage, 34, 10);
        DDUI.Place(lang.root, new Vector2(0.5f, 0), new Vector2(335, 170), new Vector2(300, 124), new Vector2(0.5f, 0));
        langLabel = lang.label;
        foreach (var l in new[] { storyLabel, soundLabel, langLabel })
        {
            l.resizeTextForBestFit = true; l.resizeTextMinSize = 26; l.resizeTextMaxSize = 40;
        }

        var album = DDUI.IconBtn(safe, "Album", DDArt.Get("Icons/ikon_not"), DDUI.WalnutPanel, DDUI.DarkPill,
                                 () => DDApp.I.OpenAlbum(), 0.78f);
        DDUI.Place(album.root, new Vector2(1, 1), new Vector2(-36, -36), new Vector2(130, 130));

    }

    protected override void OnShow()
    {
        DDAudio.Music("muzik_anasayfa");
        DDAudio.Ambience(false);
        RefreshTexts();
        StartCoroutine(DDUI.Pop(logo, 0.7f, 0.5f));
    }

    public void Refresh() => RefreshTexts();

    void RefreshTexts()
    {
        subtitle.text = DDLoc.T("game.subtitle");
        info.text = DDSave.carpetsCleaned > 0
            ? DDLoc.F("menu.info", DDRules.CarpetNo, DDSave.coins)
            : DDLoc.T("menu.welcome");
        soundLabel.text = DDLoc.T("menu.settings");
        playLabel.text = DDLoc.T("menu.play");
        storyLabel.text = DDLoc.T("menu.story");
        langLabel.text = DDLoc.T("menu.lang");
    }

    void OnPlay() { DDApp.I.StartGame(); }

    void ToggleLanguage()
    {
        DDSave.lang = DDSave.lang == "tr" ? "en" : "tr";
        DDSave.Save();
        RefreshTexts();
    }

    void Update()
    {
        if (!Visible) return;
        float t = Time.unscaledTime;

        // lamba titremesi
        float flick = 0.38f + 0.1f * Mathf.PerlinNoise(t * 3f, 0.3f) + 0.05f * Mathf.Sin(t * 13f);
        lampGlow.color = new Color(1f, 0.72f, 0.32f, flick);
        cellarGlow.color = new Color(1f, 0.6f, 0.25f, 0.18f + 0.1f * Mathf.PerlinNoise(t * 1.3f, 7f));

        // "Oyna" nefes alir
        float breathe = 1f + 0.035f * Mathf.Sin(t * 2.6f);
        play.localScale = new Vector3(breathe, breathe, 1);

        // toz zerrecikleri yavasca yukselir
        var art = (RectTransform)lampGlow.rectTransform.parent;
        float w = art.rect.width, h = art.rect.height;
        for (int i = 0; i < motes.Length; i++)
        {
            float speed = moteSeed[i].y;
            float k = Mathf.Repeat(moteSeed[i].x + t * speed, 1f);
            float x = (Mathf.PerlinNoise(moteSeed[i].x, t * 0.15f) - 0.5f) * 0.3f;
            motes[i].anchoredPosition = new Vector2(x * w, Mathf.Lerp(-0.12f, 0.2f, k) * h);
            var img = motes[i].GetComponent<Image>();
            img.color = new Color(1f, 0.85f, 0.6f, 0.55f * Mathf.Sin(k * Mathf.PI) * (0.6f + 0.4f * Mathf.Sin(t * 3f + i)));
        }
    }
}
