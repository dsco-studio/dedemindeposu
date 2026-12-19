using UnityEngine;
using UnityEngine.UI;

// Ayarlar: muzik ve efekt sesi, titresim, dil, analitik, satin almalari geri yukle, gizlilik, ana menu, sifirlama.
public class DDSettings : DDScreen
{
    // Gizlilik politikasi sayfasi. Bos birakilirsa dugme gizlenir.
    public const string PrivacyUrl = "https://dsco-studio.github.io/privacy.html";

    Text title, musicLabel, sfxLabel, vibLabel, langLabel, analyticsLabel, analyticsHint, version;
    Slider music, sfx;
    DDUI.ButtonParts vibBtn, langBtn, analyticsBtn, restoreBtn, privacyBtn, consentBtn, menuBtn, resetBtn;
    RectTransform card, list;
    bool fromGame;
    float resetArmedUntil;

    protected override void Build()
    {
        var dim = DDUI.Img(Rt, "Karartma", null, DDUI.A(Color.black, 0.7f), true);
        DDUI.Stretch(dim.rectTransform);
        var safe = SafeArea();

        var c = DDUI.Panel(safe, "Kart", DDUI.Cream, 48, true);
        card = c.rectTransform;
        DDUI.Place(card, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(960, 1640));
        DDUI.DropShadow(c, DDUI.CreamShadow, 12);

        title = DDUI.Txt(card, "Baslik", "", 72, DDUI.Ink, true);
        DDUI.Place(title.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -36), new Vector2(700, 96), new Vector2(0.5f, 1));
        var close = DDUI.Btn(card, "Kapat", "X", DDUI.Copper, DDUI.CopperDark, Color.white, 54, Close, 30, 8);
        DDUI.Place(close.root, new Vector2(1, 1), new Vector2(-28, -28), new Vector2(110, 110));

        list = DDUI.Node(card, "Liste");
        list.anchorMin = Vector2.zero; list.anchorMax = Vector2.one;
        list.offsetMin = new Vector2(50, 40); list.offsetMax = new Vector2(-50, -160);
        var v = list.gameObject.AddComponent<VerticalLayoutGroup>();
        v.spacing = 22;
        v.childControlWidth = true; v.childControlHeight = true;
        v.childForceExpandWidth = true; v.childForceExpandHeight = false;

        // ses
        musicLabel = Row(out var mrow, 110);
        music = MakeSlider(mrow, DDSave.musicVol, x => { DDSave.musicVol = x; });
        sfxLabel = Row(out var srow, 110);
        sfx = MakeSlider(srow, DDSave.sfxVol, x => { DDSave.sfxVol = x; });

        // acik/kapali secimler
        vibLabel = Row(out var vrow, 110);
        vibBtn = Toggle(vrow, () => { DDSave.vibrateOn = !DDSave.vibrateOn; DDSave.Save();
#if UNITY_ANDROID || UNITY_IOS
            if (DDSave.vibrateOn) Handheld.Vibrate();
#endif
            Refresh(); });
        langLabel = Row(out var lrow, 110);
        langBtn = Toggle(lrow, () => { DDSave.lang = DDSave.lang == "tr" ? "en" : "tr"; DDSave.Save(); Refresh(); });
        analyticsLabel = Row(out var arow, 110);
        analyticsBtn = Toggle(arow, () => { DDSave.analyticsOn = !DDSave.analyticsOn; DDSave.Save(); DDAnalytics.ApplyConsent(); Refresh(); });
        analyticsHint = DDUI.Txt(list, "AnalitikAciklama", "", 28, DDUI.InkSoft, false, TextAnchor.UpperLeft);
        analyticsHint.gameObject.AddComponent<LayoutElement>().preferredHeight = 70;
#if !DD_UGS
        // Analitik paketi (UGS) kurulu degil: calismayan bir anahtar gostermeyelim (App Review 2.1 / yaniltici ozellik)
        arow.gameObject.SetActive(false);
        analyticsHint.gameObject.SetActive(false);
#endif

        // dugmeler
        restoreBtn = ListButton(DDUI.WalnutPanel, DDUI.DarkPill, DDUI.Cream, () => DDIAP.Restore());
        privacyBtn = ListButton(DDUI.WalnutPanel, DDUI.DarkPill, DDUI.Cream, () => Application.OpenURL(PrivacyUrl + "?lang=" + DDSave.lang));
        consentBtn = ListButton(DDUI.WalnutPanel, DDUI.DarkPill, DDUI.Cream, () => DDAds.ShowPrivacyOptions());
        menuBtn = ListButton(DDUI.Copper, DDUI.CopperDark, Color.white, () => { Hide(0.2f); DDApp.I.BackToMenu(); });
        resetBtn = ListButton(new Color(0, 0, 0, 0), new Color(0, 0, 0, 0), new Color(0.7f, 0.25f, 0.15f), OnReset);
        resetBtn.label.fontStyle = FontStyle.Normal;

        version = DDUI.Txt(card, "Surum", "", 26, DDUI.InkSoft);
        DDUI.Place(version.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 14), new Vector2(880, 40), new Vector2(0.5f, 0));
        version.resizeTextForBestFit = true; version.resizeTextMinSize = 16; version.resizeTextMaxSize = 26;
    }

    // ---------- Yapi parcalari ----------

    Text Row(out RectTransform row, float h)
    {
        row = DDUI.Node(list, "Satir");
        row.gameObject.AddComponent<LayoutElement>().preferredHeight = h;
        var t = DDUI.Txt(row, "Ad", "", 42, DDUI.Ink, true, TextAnchor.MiddleLeft);
        t.rectTransform.anchorMin = new Vector2(0, 0); t.rectTransform.anchorMax = new Vector2(0.45f, 1);
        t.rectTransform.offsetMin = t.rectTransform.offsetMax = Vector2.zero;
        t.resizeTextForBestFit = true; t.resizeTextMinSize = 28; t.resizeTextMaxSize = 42;
        return t;
    }

    Slider MakeSlider(RectTransform row, float value, System.Action<float> onChange)
    {
        var root = DDUI.Node(row, "Kaydirici");
        root.anchorMin = new Vector2(0.47f, 0.5f); root.anchorMax = new Vector2(1f, 0.5f);
        root.sizeDelta = new Vector2(0, 70); root.anchoredPosition = Vector2.zero;
        var bg = DDUI.Panel(root, "Yol", DDUI.Hex("DCC9A6"), 18);
        bg.rectTransform.anchorMin = new Vector2(0, 0.5f); bg.rectTransform.anchorMax = new Vector2(1, 0.5f);
        bg.rectTransform.sizeDelta = new Vector2(0, 26);
        var fillArea = DDUI.Node(root, "DoluAlan");
        fillArea.anchorMin = new Vector2(0, 0.5f); fillArea.anchorMax = new Vector2(1, 0.5f);
        fillArea.sizeDelta = new Vector2(-40, 26);
        var fill = DDUI.Panel(fillArea, "Dolu", DDUI.Copper, 18);
        fill.rectTransform.sizeDelta = new Vector2(40, 0);
        var handleArea = DDUI.Node(root, "TutamakAlani");
        handleArea.anchorMin = Vector2.zero; handleArea.anchorMax = Vector2.one;
        handleArea.offsetMin = new Vector2(30, 0); handleArea.offsetMax = new Vector2(-30, 0);
        var handle = DDUI.Img(handleArea, "Tutamak", DDUI.Circle, DDUI.CopperDark, true);
        handle.rectTransform.sizeDelta = new Vector2(64, 64);
        var inner = DDUI.Img(handle.rectTransform, "Ic", DDUI.Circle, DDUI.Gold);
        DDUI.Stretch(inner.rectTransform, 10, 10, 10, 10);

        var s = root.gameObject.AddComponent<Slider>();
        s.fillRect = fill.rectTransform;
        s.handleRect = handle.rectTransform;
        s.targetGraphic = handle;
        s.direction = Slider.Direction.LeftToRight;
        s.minValue = 0; s.maxValue = 1;
        s.value = value;
        s.onValueChanged.AddListener(x => onChange(x));
        // birakinca kaydet ve ornek ses cal
        var trigger = root.gameObject.AddComponent<UnityEngine.EventSystems.EventTrigger>();
        var up = new UnityEngine.EventSystems.EventTrigger.Entry { eventID = UnityEngine.EventSystems.EventTriggerType.PointerUp };
        up.callback.AddListener(_ => { DDSave.Save(); DDAudio.Coin(); });
        trigger.triggers.Add(up);
        return s;
    }

    DDUI.ButtonParts Toggle(RectTransform row, UnityEngine.Events.UnityAction onClick)
    {
        var b = DDUI.Btn(row, "Secim", "", DDUI.Green, DDUI.GreenDark, Color.white, 38, onClick, 34, 8);
        b.root.anchorMin = new Vector2(1, 0.5f); b.root.anchorMax = new Vector2(1, 0.5f);
        b.root.pivot = new Vector2(1, 0.5f);
        b.root.sizeDelta = new Vector2(300, 96);
        b.root.anchoredPosition = Vector2.zero;
        return b;
    }

    DDUI.ButtonParts ListButton(Color face, Color shadow, Color text, UnityEngine.Events.UnityAction onClick)
    {
        var b = DDUI.Btn(list, "Dugme", "", face, shadow, text, 38, onClick, 34, 8);
        b.root.gameObject.AddComponent<LayoutElement>().preferredHeight = 104;
        return b;
    }

    static void SetToggle(DDUI.ButtonParts b, bool on, string onText, string offText)
    {
        b.label.text = on ? onText : offText;
        b.face.color = on ? DDUI.Green : DDUI.Disabled;
        b.shadow.color = on ? DDUI.GreenDark : DDUI.Hex("A88B5C");
    }

    // ---------- Acma, kapama ----------

    public void Open(bool inGame)
    {
        fromGame = inGame;
        Show(0.25f);
    }

    protected override void OnShow()
    {
        music.SetValueWithoutNotify(DDSave.musicVol);
        sfx.SetValueWithoutNotify(DDSave.sfxVol);
        resetArmedUntil = 0;
        Refresh();
        StartCoroutine(DDUI.Pop(card, 0.35f, 0.85f));
    }

    void Refresh()
    {
        title.text = DDLoc.T("set.title");
        musicLabel.text = DDLoc.T("set.music");
        sfxLabel.text = DDLoc.T("set.sfx");
        vibLabel.text = DDLoc.T("set.vibration");
        langLabel.text = DDLoc.T("set.language");
        analyticsLabel.text = DDLoc.T("set.analytics");
        analyticsHint.text = DDLoc.T("set.analytics.desc");
        SetToggle(vibBtn, DDSave.vibrateOn, DDLoc.T("set.on"), DDLoc.T("set.off"));
        SetToggle(analyticsBtn, DDSave.analyticsOn, DDLoc.T("set.on"), DDLoc.T("set.off"));
        langBtn.label.text = DDSave.lang == "tr" ? "Türkçe" : "English";
        restoreBtn.label.text = DDLoc.T("set.restore");
        privacyBtn.label.text = DDLoc.T("set.privacy");
        consentBtn.label.text = DDLoc.T("set.consent");
        menuBtn.label.text = DDLoc.T("set.menu");
        resetBtn.label.text = DDLoc.T("menu.reset");
        privacyBtn.root.gameObject.SetActive(!string.IsNullOrEmpty(PrivacyUrl));
        consentBtn.root.gameObject.SetActive(DDAds.PrivacyOptionsRequired);
        menuBtn.root.gameObject.SetActive(fromGame);
        resetBtn.root.gameObject.SetActive(!fromGame);
        string id = DDCloud.PlayerId;
        version.text = "Dedemin Deposu " + Application.version + (string.IsNullOrEmpty(id) ? "" : "  ·  ID: " + id);
    }

    void OnReset()
    {
        if (Time.unscaledTime > resetArmedUntil)
        {
            resetArmedUntil = Time.unscaledTime + 3f;
            DDApp.I.Toast(DDLoc.T("toast.resetConfirm"));
            return;
        }
        resetArmedUntil = 0;
        DDSave.ResetAll();
        DDWorkshop.Load();
        DDApp.I.ShownCoins = 0;
        DDApp.I.Toast(DDLoc.T("toast.reset"));
        DDApp.I.Menu.Refresh();
    }

    void Close()
    {
        DDSave.Save();
        Hide(0.2f);
        DDApp.I.Menu.Refresh();
        DDApp.I.CloseSettings();
    }
}
