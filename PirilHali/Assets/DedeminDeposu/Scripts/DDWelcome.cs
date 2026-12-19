using UnityEngine;
using UnityEngine.UI;

// Geri donus penceresi: oyuncu yokken ciragin yaptiklari.
public class DDWelcome : DDScreen
{
    Text title, body, coinsText, capText;
    RectTransform card, coinRow;
    DDUI.ButtonParts ok, go, adBtn;
    int bonus, earned;

    protected override void Build()
    {
        var dim = DDUI.Img(Rt, "Karartma", null, DDUI.A(Color.black, 0.65f), true);
        DDUI.Stretch(dim.rectTransform);

        var c = DDUI.Panel(Rt, "Kart", DDUI.Cream, 48, true);
        card = c.rectTransform;
        DDUI.Place(card, new Vector2(0.5f, 0.5f), new Vector2(0, -40), new Vector2(920, 1040));
        DDUI.DropShadow(c, DDUI.CreamShadow, 12);

        var mask = DDUI.Node(card, "Portre");
        DDUI.Place(mask, new Vector2(0.5f, 1), new Vector2(0, 170), new Vector2(340, 340), new Vector2(0.5f, 1));
        var circle = DDUI.Img(mask, "Daire", DDUI.Circle, DDUI.Copper);
        DDUI.Stretch(circle.rectTransform);
        var m = circle.gameObject.AddComponent<Mask>();
        m.showMaskGraphic = true;
        var face = DDUI.Img(circle.rectTransform, "Riza", DDArt.Get("Characters/karakter_cirak"), Color.white);
        face.preserveAspect = true;
        DDUI.Place(face.rectTransform, new Vector2(0.5f, 1), new Vector2(0, 10), new Vector2(330, 620), new Vector2(0.5f, 1));

        title = DDUI.Txt(card, "Baslik", "", 76, DDUI.Ink, true);
        DDUI.Place(title.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -190), new Vector2(860, 96), new Vector2(0.5f, 1));
        body = DDUI.Txt(card, "Metin", "", 40, DDUI.InkSoft);
        DDUI.Place(body.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -290), new Vector2(820, 170), new Vector2(0.5f, 1));

        var pill = DDUI.Panel(card, "Coin", DDUI.A(DDUI.DarkPill, 0.94f), 50);
        coinRow = pill.rectTransform;
        DDUI.Place(coinRow, new Vector2(0.5f, 1), new Vector2(0, -470), new Vector2(460, 130), new Vector2(0.5f, 1));
        var stack = DDUI.Img(coinRow, "Yigin", DDArt.Get("Icons/ikon_coin_yigin"), Color.white);
        DDUI.Place(stack.rectTransform, new Vector2(0, 0.5f), new Vector2(18, 0), new Vector2(110, 110), new Vector2(0, 0.5f));
        coinsText = DDUI.Txt(coinRow, "Sayi", "", 72, DDUI.Gold, true, TextAnchor.MiddleLeft);
        DDUI.Stretch(coinsText.rectTransform, 150, 0, 16, 0);

        capText = DDUI.Txt(card, "Sinir", "", 28, DDUI.InkSoft);
        DDUI.Place(capText.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -606), new Vector2(840, 80), new Vector2(0.5f, 1));
        capText.fontStyle = FontStyle.Italic;

        ok = DDUI.Btn(card, "Tamam", "", DDUI.Copper, DDUI.CopperDark, Color.white, 52, Close, 40, 12);
        adBtn = DDUI.Btn(card, "Reklam", "", DDUI.Green, DDUI.GreenDark, Color.white, 40, OnAd, 40, 10);
        DDUI.Place(adBtn.root, new Vector2(0.5f, 0), new Vector2(0, 220), new Vector2(760, 124), new Vector2(0.5f, 0));
        adBtn.label.resizeTextForBestFit = true; adBtn.label.resizeTextMinSize = 26; adBtn.label.resizeTextMaxSize = 40;
        go = DDUI.Btn(card, "Atolye", "", DDUI.Green, DDUI.GreenDark, Color.white, 46, () => { Close(); DDApp.I.OpenWorkshop(); }, 40, 12);
    }

    public void Open(Vector3Int result)
    {
        Show(0.3f);
        title.text = DDLoc.T("off.title");
        string text = DDLoc.F("off.washed", result.x);
        if (result.y > 0) text += "\n" + DDLoc.F("off.sold", result.y);
        int waiting = DDWorkshop.DryCount;
        if (waiting > 0) text += "\n" + DDLoc.F("off.waiting", waiting);
        body.text = text;
        coinRow.gameObject.SetActive(result.z > 0);
        coinsText.text = "+" + result.z;
        capText.text = DDLoc.T("off.cap");

        ok.label.text = DDLoc.T("off.ok");
        go.label.text = DDLoc.T("off.go");
        bool showGo = waiting > 0 && DDApp.I.Hud.Visible;
        go.root.gameObject.SetActive(showGo);
        if (showGo)
        {
            DDUI.Place(ok.root, new Vector2(0.5f, 0), new Vector2(-200, 50), new Vector2(360, 150), new Vector2(0.5f, 0));
            DDUI.Place(go.root, new Vector2(0.5f, 0), new Vector2(200, 50), new Vector2(380, 150), new Vector2(0.5f, 0));
        }
        else DDUI.Place(ok.root, new Vector2(0.5f, 0), new Vector2(0, 50), new Vector2(520, 150), new Vector2(0.5f, 0));

        // reklam izleyene bir o kadar daha
        earned = result.z;
        bonus = Mathf.Max(result.z, result.x * DDRules.ApprenticeValue);
        bool showAd = bonus > 0 && DDAds.RewardedReady;
        adBtn.root.gameObject.SetActive(showAd);
        if (showAd) adBtn.label.text = DDLoc.F("ads.doubleOffline", bonus);

        if (result.z > 0) DDAudio.Buy(); else DDAudio.Paper();
        StartCoroutine(DDUI.Pop(card, 0.45f, 0.7f));
    }

    void OnAd()
    {
        if (DDAds.Busy || bonus <= 0) return;
        DDAds.ShowRewarded("double_offline", watched =>
        {
            if (!watched) return;
            DDSave.coins += bonus;
            DDSave.Save();
            DDApp.I.ShownCoins = DDSave.coins;
            coinRow.gameObject.SetActive(true);
            coinsText.text = "+" + (earned + bonus);
            StartCoroutine(DDUI.Pop(coinRow, 0.4f, 0.7f));
            DDAudio.Buy();
            adBtn.root.gameObject.SetActive(false);
            bonus = 0;
        });
    }

    void Close()
    {
        Hide(0.25f);
        DDApp.I.ShownCoins = DDSave.coins;
        DDApp.I.RefreshInput();
    }
}
