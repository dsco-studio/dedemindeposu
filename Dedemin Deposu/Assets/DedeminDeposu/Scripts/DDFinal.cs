using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Final: yiginin dibindeki ucan hali, Istanbul uzerinde ucus, yeniden acilan dukkan, jenerik ve sonsuz mod.
// Final gorselleri (Story/final_01..04) yoksa mevcut gorsellerle oynar; ucus sahnesinde hali ustune bindirilir.
public class DDFinal : DDScreen
{
    // jenerikte gorunen isim: kendi adinla ya da studyo adinla degistir
    public const string MakerName = "D&S Co.";

    struct Step
    {
        public string image, fallback, key;
        public bool quote, flying;
        public Step(string i, string f, string k, bool q = false, bool fly = false) { image = i; fallback = f; key = k; quote = q; flying = fly; }
    }

    static readonly Step[] Steps =
    {
        new Step("Story/final_01", "Backgrounds/depo_3", "final.1"),
        new Step("Story/final_01", "Backgrounds/depo_3", "final.2"),
        new Step("Story/final_02", "Backgrounds/depo_3", "final.3", false, true),
        new Step("Story/final_03", "Story/sahne_01", "final.4", false, true),
        new Step("Story/final_03", "Story/sahne_01", "final.5", false, true),
        new Step("Story/final_04", "Backgrounds/arka_dukkan", "final.6"),
        new Step("Story/final_04", "Backgrounds/arka_dukkan", "final.7", true),
    };

    readonly Image[] layers = new Image[2];
    readonly float[] layerStart = new float[2];
    readonly Vector2[] layerPan = new Vector2[2];
    int front;
    string currentImage;

    Text subtitle, tapHint;
    DDUI.ButtonParts skipBtn, continueBtn;
    RectTransform flyer, credits, endlessCard;
    Image flyerImg;
    CanvasGroup flyerGroup, creditsGroup, endlessGroup, storyGroup;
    Text creditsText, endlessTitle, endlessText;
    int step;
    string full;
    float typed, idleSince;
    bool typing, inStory, replay, done;
    bool flyingNow;
    readonly RectTransform[] sparkles = new RectTransform[24];

    const float CharsPerSecond = 30f;
    const float AutoAdvance = 6.5f;

    protected override void Build()
    {
        var bg = DDUI.Img(Rt, "Siyah", null, Color.black, true);
        DDUI.Stretch(bg.rectTransform);
        layers[0] = DDUI.Cover(Rt, "SahneA", null);
        layers[1] = DDUI.Cover(Rt, "SahneB", null);

        // ucan hali (final_02/03 gorseli yoksa) ve isiltilar
        flyer = DDUI.Node(Rt, "UcanHali");
        DDUI.Place(flyer, new Vector2(0.5f, 0.5f), new Vector2(0, 120), new Vector2(560, 560));
        flyerImg = DDUI.Img(flyer, "Hali", DDArt.Get("Carpets/hali_08_ucan"), Color.white);
        flyerImg.preserveAspect = true;
        DDUI.Stretch(flyerImg.rectTransform);
        flyerGroup = DDUI.Group(flyer.gameObject);
        flyerGroup.alpha = 0;
        flyerGroup.blocksRaycasts = false;
        for (int i = 0; i < sparkles.Length; i++)
        {
            var s = DDUI.Img(Rt, "Isilti" + i, DDUI.SoftCircle, new Color(1f, 0.85f, 0.45f, 0f));
            sparkles[i] = s.rectTransform;
            sparkles[i].anchorMin = sparkles[i].anchorMax = new Vector2(0.5f, 0.5f);
            sparkles[i].sizeDelta = new Vector2(40, 40);
        }

        var shade = DDUI.Img(Rt, "AltGolge", DDUI.Gradient, DDUI.A(Color.black, 0.92f));
        shade.preserveAspect = false;
        shade.rectTransform.anchorMin = Vector2.zero; shade.rectTransform.anchorMax = new Vector2(1, 0.42f);
        shade.rectTransform.offsetMin = shade.rectTransform.offsetMax = Vector2.zero;

        var tap = DDUI.Img(Rt, "Dokun", null, new Color(0, 0, 0, 0), true);
        DDUI.Stretch(tap.rectTransform);
        var tb = tap.gameObject.AddComponent<Button>();
        tb.transition = Selectable.Transition.None;
        tb.onClick.AddListener(OnTap);

        var safe = SafeArea();
        var story = DDUI.Node(safe, "Hikaye");
        DDUI.Stretch(story);
        storyGroup = DDUI.Group(story.gameObject);
        storyGroup.blocksRaycasts = false;
        subtitle = DDUI.Txt(story, "Altyazi", "", 52, DDUI.Cream);
        DDUI.Place(subtitle.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 230), new Vector2(940, 320), new Vector2(0.5f, 0));
        subtitle.alignment = TextAnchor.LowerCenter;
        subtitle.lineSpacing = 1.15f;
        DDUI.DropShadow(subtitle, DDUI.A(Color.black, 0.9f), 4);
        tapHint = DDUI.Txt(story, "Ipucu", "", 34, DDUI.Muted);
        DDUI.Place(tapHint.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 120), new Vector2(400, 50));

        skipBtn = DDUI.Btn(safe, "Gec", "", DDUI.A(DDUI.DarkPill, 0.7f), DDUI.A(Color.black, 0.5f), DDUI.Cream, 38, Skip, 30, 6);
        DDUI.Place(skipBtn.root, new Vector2(1, 1), new Vector2(-30, -30), new Vector2(200, 96), new Vector2(1, 1));

        // jenerik
        var cr = DDUI.Node(safe, "Jenerik");
        DDUI.Stretch(cr);
        creditsGroup = DDUI.Group(cr.gameObject);
        creditsGroup.alpha = 0; creditsGroup.blocksRaycasts = false;
        var crDim = DDUI.Img(cr, "Karartma", null, DDUI.A(Color.black, 0.7f));
        crDim.rectTransform.anchorMin = new Vector2(-0.2f, -0.2f); crDim.rectTransform.anchorMax = new Vector2(1.2f, 1.2f);
        crDim.rectTransform.offsetMin = crDim.rectTransform.offsetMax = Vector2.zero;
        credits = DDUI.Node(cr, "Yazilar");
        DDUI.Place(credits, new Vector2(0.5f, 0), new Vector2(0, -1400), new Vector2(1000, 1400), new Vector2(0.5f, 1));
        creditsText = DDUI.Txt(credits, "Metin", "", 46, DDUI.Cream);
        DDUI.Stretch(creditsText.rectTransform);
        creditsText.alignment = TextAnchor.UpperCenter;
        creditsText.lineSpacing = 1.3f;
        creditsText.supportRichText = true;

        // sonsuz mod karti
        var ec = DDUI.Panel(safe, "SonsuzMod", DDUI.Cream, 48);
        endlessCard = ec.rectTransform;
        DDUI.Place(endlessCard, new Vector2(0.5f, 0.5f), new Vector2(0, 0), new Vector2(920, 700));
        DDUI.DropShadow(ec, DDUI.CreamShadow, 12);
        endlessGroup = DDUI.Group(ec.gameObject);
        endlessGroup.alpha = 0; endlessGroup.blocksRaycasts = false;
        var logo = DDUI.Img(endlessCard, "Hali", DDArt.Get("Carpets/hali_08_ucan"), Color.white);
        logo.preserveAspect = true;
        DDUI.Place(logo.rectTransform, new Vector2(0.5f, 1), new Vector2(0, 120), new Vector2(300, 260), new Vector2(0.5f, 1));
        endlessTitle = DDUI.Txt(endlessCard, "Baslik", "", 66, DDUI.Ink, true);
        DDUI.Place(endlessTitle.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -160), new Vector2(860, 90), new Vector2(0.5f, 1));
        endlessText = DDUI.Txt(endlessCard, "Metin", "", 40, DDUI.InkSoft);
        DDUI.Place(endlessText.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -260), new Vector2(800, 200), new Vector2(0.5f, 1));
        continueBtn = DDUI.Btn(endlessCard, "Devam", "", DDUI.Copper, DDUI.CopperDark, Color.white, 54, Continue, 40, 12);
        DDUI.Place(continueBtn.root, new Vector2(0.5f, 0), new Vector2(0, 50), new Vector2(620, 160), new Vector2(0.5f, 0));
    }

    public void Play(bool isReplay)
    {
        replay = isReplay;
        Show(0.6f);
    }

    protected override void OnShow()
    {
        DDAudio.Music("muzik_final");
        DDAudio.Ambience(false);
        tapHint.text = DDLoc.T("intro.tap");
        skipBtn.label.text = DDLoc.T("intro.skip");
        endlessTitle.text = DDLoc.T("endless.title");
        endlessText.text = DDLoc.T("endless.text");
        continueBtn.label.text = DDLoc.T(replay ? "off.ok" : "endless.continue");
        creditsGroup.alpha = 0;
        endlessGroup.alpha = 0; endlessGroup.blocksRaycasts = false;
        storyGroup.alpha = 1;
        skipBtn.root.gameObject.SetActive(true);
        step = -1;
        done = false;
        inStory = true;
        currentImage = null;
        foreach (var l in layers) { var c = l.color; c.a = 0; l.color = c; }
        Next();
    }

    void OnTap()
    {
        if (!inStory) return;
        if (typing) { typed = full.Length; return; }
        Next();
    }

    void Skip()
    {
        if (inStory) { inStory = false; StartCoroutine(CreditsAndEnd()); }
        else if (!done) { StopAllCoroutines(); ShowEndless(); }
    }

    void Next()
    {
        step++;
        if (step >= Steps.Length) { inStory = false; StartCoroutine(CreditsAndEnd()); return; }
        var s = Steps[step];
        bool hasArt = DDArt.Exists(s.image);
        string img = hasArt ? s.image : s.fallback;
        flyingNow = s.flying && !hasArt;

        if (img != currentImage)
        {
            currentImage = img;
            front = 1 - front;
            var l = layers[front];
            l.sprite = DDArt.Get(img);
            var fit = l.GetComponent<AspectRatioFitter>();
            if (fit != null && l.sprite != null) fit.aspectRatio = l.sprite.rect.width / l.sprite.rect.height;
            layerStart[front] = Time.unscaledTime;
            layerPan[front] = Random.insideUnitCircle.normalized * 30f;
            if (step > 0) DDAudio.Swoosh();
        }
        if (step == 2) DDAudio.Rare();

        full = DDLoc.T(s.key);
        typed = 0;
        typing = true;
        subtitle.text = "";
        subtitle.color = s.quote ? DDUI.Gold : DDUI.Cream;
        subtitle.fontStyle = s.quote ? FontStyle.Italic : FontStyle.Normal;
        idleSince = Time.unscaledTime;
    }

    IEnumerator CreditsAndEnd()
    {
        flyingNow = false;
        skipBtn.root.gameObject.SetActive(true);
        yield return DDUI.Fade(storyGroup, 0f, 0.5f);
        string gold = "#F2B53A", muted = "#CDB89A";
        creditsText.text =
            $"<size=90><color={gold}>{DDLoc.T("credits.title")}</color></size>\n" +
            (DDLoc.English ? $"<i>{DDLoc.T("game.subtitle")}</i>\n" : "") + "\n\n" +
            $"<color={muted}>{DDLoc.T("credits.made")}</color>\n{MakerName}\n\n" +
            $"<color={muted}>{DDLoc.T("credits.story")}</color>\n{MakerName}\n\n" +
            $"<color={muted}>{DDLoc.T("credits.music")}</color>\n{MakerName}\n\n\n" +
            $"<i>{DDLoc.T("credits.dedication")}</i>\n\n\n\n" +
            $"<size=60><color={gold}>{DDLoc.T("credits.thanks")}</color></size>";
        credits.anchoredPosition = new Vector2(0, -60);
        yield return DDUI.Fade(creditsGroup, 1f, 0.8f);
        // yazilar yavasca yukari kayar
        float dur = 16f;
        float travel = 1400f + ((RectTransform)credits.parent).rect.height * 0.55f;
        for (float t = 0; t < dur; t += Time.unscaledDeltaTime)
        {
            credits.anchoredPosition = new Vector2(0, -60 + travel * (t / dur));
            yield return null;
        }
        ShowEndless();
    }

    void ShowEndless()
    {
        done = true;
        skipBtn.root.gameObject.SetActive(false);
        StartCoroutine(DDUI.Fade(creditsGroup, 0f, 0.5f));
        endlessGroup.blocksRaycasts = true;
        StartCoroutine(DDUI.Fade(endlessGroup, 1f, 0.5f));
        StartCoroutine(DDUI.Pop(endlessCard, 0.5f, 0.6f));
        DDAudio.Chapter();
    }

    void Continue()
    {
        DDApp.I.FinaleFinished(replay);
    }

    void Update()
    {
        if (!Visible) return;
        float now = Time.unscaledTime, dt = Time.unscaledDeltaTime;

        for (int i = 0; i < 2; i++)
        {
            var img = layers[i];
            var c = img.color;
            c.a = Mathf.MoveTowards(c.a, i == front ? 1f : 0f, dt / 1.1f);
            img.color = c;
            float k = Mathf.Clamp01((now - layerStart[i]) / 14f);
            img.rectTransform.localScale = Vector3.one * Mathf.Lerp(1.02f, 1.12f, k);
            img.rectTransform.anchoredPosition = layerPan[i] * k;
        }

        // ucan hali: suzulur, dalgalanir, arkasinda isilti birakir
        flyerGroup.alpha = Mathf.MoveTowards(flyerGroup.alpha, flyingNow ? 1f : 0f, dt / 0.8f);
        if (flyerGroup.alpha > 0f)
        {
            flyer.anchoredPosition = new Vector2(Mathf.Sin(now * 0.6f) * 60f, 120 + Mathf.Sin(now * 1.3f) * 30f);
            flyer.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(now * 0.9f) * 4f);
            flyer.localScale = new Vector3(1f, 0.92f + 0.08f * Mathf.Sin(now * 2.1f), 1f);
        }
        for (int i = 0; i < sparkles.Length; i++)
        {
            float life = Mathf.Repeat(now * 0.5f + i / (float)sparkles.Length, 1f);
            var img = sparkles[i].GetComponent<Image>();
            float a = flyerGroup.alpha * Mathf.Sin(life * Mathf.PI) * 0.8f;
            img.color = new Color(1f, 0.85f, 0.45f, a);
            float sx = Mathf.Sin(i * 12.9898f) * 240f;
            sparkles[i].anchoredPosition = flyer.anchoredPosition + new Vector2(sx - 120f * life, -180f - 260f * life);
            sparkles[i].localScale = Vector3.one * (1.2f - life);
        }

        if (inStory)
        {
            if (typing)
            {
                typed += dt * CharsPerSecond;
                int n = Mathf.Min(full.Length, Mathf.FloorToInt(typed));
                subtitle.text = full.Substring(0, n);
                if (n >= full.Length) { typing = false; idleSince = now; }
            }
            else if (now - idleSince > AutoAdvance) Next();
            float hint = typing ? 0f : 0.4f + 0.4f * Mathf.Sin(now * 3f);
            tapHint.color = DDUI.A(DDUI.Muted, Mathf.MoveTowards(tapHint.color.a, hint, dt * 3f));
        }
    }
}
