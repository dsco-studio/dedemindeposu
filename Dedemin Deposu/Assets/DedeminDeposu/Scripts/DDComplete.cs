using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Hali bitti ekrani: "Tertemiz!", odul, coin'lerin sayaca ucusu, haliden cikan hikaye parcasi.
public class DDComplete : DDScreen
{
    Text title, sub, rewardText, noteTitle, noteText, noteTag;
    DDUI.ButtonParts shopBtn, nextBtn, doubleBtn;
    int lastReward;
    bool doubled;
    RectTransform rewardPill, noteCard, buttons;
    Image noteIcon;
    CanvasGroup noteGroup, buttonsGroup;

    protected override void Build()
    {
        var dim = DDUI.Img(Rt, "Karartma", null, DDUI.A(Color.black, 0.35f), true);
        DDUI.Stretch(dim.rectTransform);
        var topShade = DDUI.Img(Rt, "UstGolge", DDUI.Gradient, DDUI.A(DDUI.Walnut, 0.85f));
        topShade.preserveAspect = false;
        topShade.rectTransform.anchorMin = new Vector2(0, 0.62f); topShade.rectTransform.anchorMax = Vector2.one;
        topShade.rectTransform.offsetMin = topShade.rectTransform.offsetMax = Vector2.zero;
        topShade.rectTransform.localScale = new Vector3(1, -1, 1);

        var safe = SafeArea();

        title = DDUI.Txt(safe, "Baslik", "", 140, DDUI.Gold, true);
        DDUI.Place(title.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -150), new Vector2(1000, 170));
        DDUI.Outline(title, DDUI.A(DDUI.CopperDark, 0.9f), 5);
        DDUI.DropShadow(title, DDUI.A(Color.black, 0.5f), 8);

        sub = DDUI.Txt(safe, "Alt", "", 42, DDUI.Cream);
        DDUI.Place(sub.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -300), new Vector2(1000, 120), new Vector2(0.5f, 1));
        sub.alignment = TextAnchor.UpperCenter;
        sub.supportRichText = true;
        DDUI.DropShadow(sub, DDUI.A(Color.black, 0.6f), 4);

        // odul
        var pill = DDUI.Panel(safe, "Odul", DDUI.A(DDUI.DarkPill, 0.94f), 60);
        rewardPill = pill.rectTransform;
        DDUI.Place(rewardPill, new Vector2(0.5f, 0.5f), new Vector2(0, 40), new Vector2(520, 170));
        var o = pill.gameObject.AddComponent<Outline>();
        o.effectColor = DDUI.GoldDark; o.effectDistance = new Vector2(4, -4);
        var stack = DDUI.Img(rewardPill, "Coinler", DDArt.Get("Icons/ikon_coin_yigin"), Color.white);
        DDUI.Place(stack.rectTransform, new Vector2(0, 0.5f), new Vector2(26, 0), new Vector2(140, 140), new Vector2(0, 0.5f));
        rewardText = DDUI.Txt(rewardPill, "Sayi", "+0", 96, DDUI.Gold, true, TextAnchor.MiddleLeft);
        DDUI.Stretch(rewardText.rectTransform, 190, 0, 20, 0);

        // hikaye parcasi
        var card = DDUI.Panel(safe, "Not", DDUI.Cream, 36);
        noteCard = card.rectTransform;
        DDUI.Place(noteCard, new Vector2(0.5f, 0.5f), new Vector2(0, -230), new Vector2(940, 230));
        DDUI.DropShadow(card, DDUI.CreamShadow, 10);
        noteCard.localRotation = Quaternion.Euler(0, 0, -1.5f);
        noteIcon = DDUI.Img(noteCard, "Ikon", DDArt.Get("Icons/ikon_not"), Color.white);
        DDUI.Place(noteIcon.rectTransform, new Vector2(0, 0.5f), new Vector2(24, 0), new Vector2(170, 170), new Vector2(0, 0.5f));
        noteTag = DDUI.Txt(noteCard, "Etiket", "", 28, DDUI.CopperDark, true, TextAnchor.UpperLeft);
        DDUI.Place(noteTag.rectTransform, new Vector2(0, 1), new Vector2(214, -22), new Vector2(700, 40), new Vector2(0, 1));
        noteTitle = DDUI.Txt(noteCard, "Baslik", "", 40, DDUI.Ink, true, TextAnchor.UpperLeft);
        DDUI.Place(noteTitle.rectTransform, new Vector2(0, 1), new Vector2(214, -60), new Vector2(700, 52), new Vector2(0, 1));
        noteText = DDUI.Txt(noteCard, "Metin", "", 34, DDUI.InkSoft, false, TextAnchor.UpperLeft);
        DDUI.Place(noteText.rectTransform, new Vector2(0, 1), new Vector2(214, -112), new Vector2(690, 110), new Vector2(0, 1));
        noteGroup = DDUI.Group(card.gameObject);

        // butonlar
        buttons = DDUI.Node(safe, "Butonlar");
        DDUI.Band(buttons, 0, 50, 160, 40, 0);
        shopBtn = DDUI.Btn(buttons, "Dukkan", "", DDUI.Cream, DDUI.CreamShadow, DDUI.Ink, 54, () => DDApp.I.OpenShop());
        shopBtn.root.anchorMin = new Vector2(0, 0); shopBtn.root.anchorMax = new Vector2(0.48f, 1);
        shopBtn.root.offsetMin = shopBtn.root.offsetMax = Vector2.zero;
        nextBtn = DDUI.Btn(buttons, "Sonraki", "", DDUI.Copper, DDUI.CopperDark, Color.white, 54, () => DDApp.I.NextCarpet());
        nextBtn.root.anchorMin = new Vector2(0.52f, 0); nextBtn.root.anchorMax = new Vector2(1, 1);
        nextBtn.root.offsetMin = nextBtn.root.offsetMax = Vector2.zero;
        buttonsGroup = DDUI.Group(buttons.gameObject);

        // reklam izle: odulu ikiye katla
        doubleBtn = DDUI.Btn(safe, "IkiKat", "", DDUI.Green, DDUI.GreenDark, Color.white, 44, OnDouble, 40, 10);
        DDUI.Place(doubleBtn.root, new Vector2(0.5f, 0), new Vector2(0, 250), new Vector2(780, 130), new Vector2(0.5f, 0));
        doubleBtn.label.resizeTextForBestFit = true; doubleBtn.label.resizeTextMinSize = 28; doubleBtn.label.resizeTextMaxSize = 44;
        doubleBtn.root.gameObject.SetActive(false);
    }

    public void Open(int carpetNo, int reward, bool rare, bool hasNote, DDRules.Note note)
    {
        Show(0.3f);
        title.text = DDLoc.T("done.title");
        noteTag.text = DDLoc.T("done.found");
        shopBtn.label.text = DDLoc.T("done.shop");
        nextBtn.label.text = DDLoc.T("done.next");
        sub.text = (rare ? DDLoc.T("done.rare") : "") + DDLoc.F("done.sub", carpetNo);
        float dmg = DDApp.I.Wash.SilkDamage;
        if (dmg > 0.005f) sub.text += "\n<color=#F08A6A>" + DDLoc.F("done.damaged", Mathf.RoundToInt(dmg * 100f)) + "</color>";
        noteCard.gameObject.SetActive(hasNote);
        if (hasNote)
        {
            noteIcon.sprite = DDArt.Get("Icons/" + note.icon);
            noteTitle.text = DDLoc.T(note.titleKey);
            noteText.text = DDLoc.T(note.textKey);
        }
        StartCoroutine(Sequence(reward, hasNote));
    }

    IEnumerator Sequence(int reward, bool hasNote)
    {
        rewardText.text = "+0";
        lastReward = reward;
        doubled = false;
        doubleBtn.root.gameObject.SetActive(false);
        noteGroup.alpha = 0;
        buttonsGroup.alpha = 0;
        buttonsGroup.interactable = false;
        rewardPill.localScale = Vector3.zero;

        StartCoroutine(DDUI.Pop(title.transform, 0.55f, 0.3f));
        yield return new WaitForSeconds(0.35f);
        yield return DDUI.Pop(rewardPill, 0.4f, 0.2f);

        // odul sayaci
        for (float t = 0; t < 0.6f; t += Time.deltaTime)
        {
            rewardText.text = "+" + Mathf.RoundToInt(Mathf.Lerp(0, reward, t / 0.6f));
            yield return null;
        }
        rewardText.text = "+" + reward;

        // coin'ler sayaca ucar
        yield return FlyCoins(reward);

        if (hasNote)
        {
            DDAudio.Paper();
            Vector2 end = noteCard.anchoredPosition;
            for (float t = 0; t < 0.45f; t += Time.deltaTime)
            {
                float k = DDUI.EaseOut(t / 0.45f);
                noteGroup.alpha = k;
                noteCard.anchoredPosition = end + Vector2.down * (1f - k) * 80f;
                yield return null;
            }
            noteCard.anchoredPosition = end;
            noteGroup.alpha = 1;
        }

        buttonsGroup.interactable = true;
        if (DDAds.RewardedReady && reward > 0)
        {
            doubleBtn.label.text = DDLoc.F("ads.double", reward);
            doubleBtn.root.gameObject.SetActive(true);
            StartCoroutine(DDUI.Pop(doubleBtn.root, 0.35f, 0.6f));
        }
        yield return DDUI.Fade(buttonsGroup, 1f, 0.3f);
    }

    void OnDouble()
    {
        if (doubled || DDAds.Busy) return;
        DDAds.ShowRewarded("double_reward", ok =>
        {
            if (!ok || doubled) return;
            doubled = true;
            doubleBtn.root.gameObject.SetActive(false);
            DDSave.coins += lastReward;
            DDSave.Save();
            rewardText.text = "+" + (lastReward * 2);
            StartCoroutine(DDUI.Pop(rewardPill, 0.4f, 0.8f));
            StartCoroutine(FlyCoins(lastReward));
        });
    }

    void Update()
    {
        if (!Visible || !doubleBtn.root.gameObject.activeSelf) return;
        doubleBtn.root.localScale = Vector3.one * (1f + 0.03f * Mathf.Sin(Time.unscaledTime * 4f));
    }

    IEnumerator FlyCoins(int reward)
    {
        var target = DDApp.I.Hud.CoinTarget;
        Vector2 fromScreen = RectTransformUtility.WorldToScreenPoint(null, rewardPill.position);
        Vector2 toScreen = RectTransformUtility.WorldToScreenPoint(null, target.position) + new Vector2(-90f * Screen.width / 1080f, 0);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(Rt, fromScreen, null, out var from);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(Rt, toScreen, null, out var to);

        int count = Mathf.Clamp(reward / 3, 5, 12);
        int startCoins = DDApp.I.ShownCoins;
        int arrived = 0;
        var sprite = DDArt.Get("Icons/ikon_coin");
        for (int i = 0; i < count; i++)
        {
            int idx = i;
            StartCoroutine(OneCoin(sprite, from + Random.insideUnitCircle * 60f, to, () =>
            {
                arrived++;
                DDApp.I.ShownCoins = startCoins + Mathf.RoundToInt(reward * arrived / (float)count);
                DDAudio.Coin();
            }));
            yield return new WaitForSeconds(0.06f);
        }
        while (arrived < count) yield return null;
        DDApp.I.ShownCoins = DDSave.coins;
    }

    IEnumerator OneCoin(Sprite s, Vector2 from, Vector2 to, System.Action onArrive)
    {
        var img = DDUI.Img(Rt, "Coin", s, Color.white);
        var rt = img.rectTransform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(96, 96);
        Vector2 ctrl = Vector2.Lerp(from, to, 0.35f) + new Vector2(Random.Range(-260f, 260f), 220f);
        float dur = 0.65f;
        for (float t = 0; t < dur; t += Time.deltaTime)
        {
            float k = DDUI.EaseInOut(t / dur);
            Vector2 a = Vector2.Lerp(from, ctrl, k), b = Vector2.Lerp(ctrl, to, k);
            rt.anchoredPosition = Vector2.Lerp(a, b, k);
            rt.localScale = Vector3.one * Mathf.Lerp(1.1f, 0.6f, k);
            yield return null;
        }
        Destroy(img.gameObject);
        onArrive?.Invoke();
    }
}
