using UnityEngine;
using UnityEngine.UI;

// Giris hikayesi: 6 sahne, yavasca yaklasan kamera, harf harf yazilan altyazilar.
// Dokununca: yazi bitmediyse tamamlanir, bittiyse sonraki sahneye gecer.
public class DDIntro : DDScreen
{
    struct Step
    {
        public string image, text;
        public bool quote;
        public Step(string i, string t, bool q = false) { image = i; text = t; quote = q; }
    }

    static readonly Step[] Steps =
    {
        new Step("Story/sahne_01", "intro.1"),
        new Step("Story/sahne_02", "intro.2"),
        new Step("Story/sahne_03", "intro.3"),
        new Step("Story/sahne_04", "intro.4"),
        new Step("Story/sahne_04", "intro.5", true),
        new Step("Story/sahne_05", "intro.6"),
        new Step("Story/sahne_06", "intro.7"),
    };

    Image[] layers = new Image[2];
    float[] layerStart = new float[2];
    Vector2[] layerPan = new Vector2[2];
    int front;
    string currentImage;

    Text subtitle, tapHint;
    DDUI.ButtonParts skipBtn;
    int step;
    string full;
    float typed;
    bool typing, done;
    float idleSince;

    const float CharsPerSecond = 34f;
    const float AutoAdvance = 6f;

    protected override void Build()
    {
        var bg = DDUI.Img(Rt, "Siyah", null, Color.black, true);
        DDUI.Stretch(bg.rectTransform);
        layers[0] = DDUI.Cover(Rt, "SahneA", null);
        layers[1] = DDUI.Cover(Rt, "SahneB", null);

        var shade = DDUI.Img(Rt, "AltGolge", DDUI.Gradient, DDUI.A(Color.black, 0.92f));
        shade.preserveAspect = false;
        shade.rectTransform.anchorMin = Vector2.zero; shade.rectTransform.anchorMax = new Vector2(1, 0.42f);
        shade.rectTransform.offsetMin = shade.rectTransform.offsetMax = Vector2.zero;

        // tum ekran dokunma alani
        var tap = DDUI.Img(Rt, "Dokun", null, new Color(0, 0, 0, 0), true);
        DDUI.Stretch(tap.rectTransform);
        var tb = tap.gameObject.AddComponent<Button>();
        tb.transition = Selectable.Transition.None;
        tb.onClick.AddListener(OnTap);

        var safe = SafeArea();
        subtitle = DDUI.Txt(safe, "Altyazi", "", 52, DDUI.Cream);
        DDUI.Place(subtitle.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 230), new Vector2(940, 300), new Vector2(0.5f, 0));
        subtitle.alignment = TextAnchor.LowerCenter;
        subtitle.lineSpacing = 1.15f;
        DDUI.DropShadow(subtitle, DDUI.A(Color.black, 0.9f), 4);

        tapHint = DDUI.Txt(safe, "Ipucu", "", 34, DDUI.Muted);
        DDUI.Place(tapHint.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 120), new Vector2(400, 50));

        skipBtn = DDUI.Btn(safe, "Gec", "", DDUI.A(DDUI.DarkPill, 0.7f), DDUI.A(Color.black, 0.5f), DDUI.Cream, 38,
                            Finish, 30, 6);
        DDUI.Place(skipBtn.root, new Vector2(1, 1), new Vector2(-30, -30), new Vector2(200, 96), new Vector2(1, 1));
    }

    protected override void OnShow()
    {
        DDAudio.Music("muzik_hikaye");
        DDAudio.Ambience(false);
        tapHint.text = DDLoc.T("intro.tap");
        skipBtn.label.text = DDLoc.T("intro.skip");
        step = -1;
        done = false;
        currentImage = null;
        foreach (var l in layers) { var c = l.color; c.a = 0; l.color = c; }
        Next();
    }

    void OnTap()
    {
        if (done) return;
        if (typing) { typed = full.Length; return; }
        Next();
    }

    void Next()
    {
        step++;
        if (step >= Steps.Length) { Finish(); return; }
        var s = Steps[step];

        if (s.image != currentImage)
        {
            currentImage = s.image;
            front = 1 - front;
            var img = layers[front];
            img.sprite = DDArt.Get(s.image);
            var fit = img.GetComponent<AspectRatioFitter>();
            if (fit != null && img.sprite != null) fit.aspectRatio = img.sprite.rect.width / img.sprite.rect.height;
            layerStart[front] = Time.unscaledTime;
            layerPan[front] = Random.insideUnitCircle.normalized * 30f;
            if (step > 0) DDAudio.Swoosh();
        }

        full = DDLoc.T(s.text);
        typed = 0;
        typing = true;
        subtitle.text = "";
        subtitle.color = s.quote ? DDUI.Gold : DDUI.Cream;
        subtitle.fontStyle = s.quote ? FontStyle.Italic : FontStyle.Normal;
        idleSince = Time.unscaledTime;
    }

    void Finish()
    {
        if (done) return;
        done = true;
        DDApp.I.IntroFinished();
    }

    void Update()
    {
        if (!Visible) return;
        float now = Time.unscaledTime;
        float dt = Time.unscaledDeltaTime;

        // capraz gecis ve yavas yaklasma
        for (int i = 0; i < 2; i++)
        {
            var img = layers[i];
            var c = img.color;
            c.a = Mathf.MoveTowards(c.a, i == front ? 1f : 0f, dt / 0.9f);
            img.color = c;
            float k = Mathf.Clamp01((now - layerStart[i]) / 14f);
            img.rectTransform.localScale = Vector3.one * Mathf.Lerp(1.02f, 1.12f, k);
            img.rectTransform.anchoredPosition = layerPan[i] * k;
        }

        // harf harf altyazi
        if (typing)
        {
            typed += dt * CharsPerSecond;
            int n = Mathf.Min(full.Length, Mathf.FloorToInt(typed));
            subtitle.text = full.Substring(0, n);
            if (n >= full.Length) { typing = false; idleSince = now; }
        }
        else if (!done && now - idleSince > AutoAdvance) Next();

        float hint = typing ? 0f : 0.4f + 0.4f * Mathf.Sin(now * 3f);
        tapHint.color = DDUI.A(DDUI.Muted, Mathf.MoveTowards(tapHint.color.a, hint, dt * 3f));
    }
}
