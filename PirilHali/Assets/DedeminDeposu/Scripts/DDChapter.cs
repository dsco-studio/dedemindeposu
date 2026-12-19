using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Bolum gecisi: depo gorseli, kuculen yigin ve dedenin bir sozu.
public class DDChapter : DDScreen
{
    Image oldImg, newImg, dede;
    Text title, sub, quote, buttonLabel;
    CanvasGroup textGroup, buttonGroup;

    protected override void Build()
    {
        var blocker = DDUI.Img(Rt, "Zemin", null, Color.black, true);
        DDUI.Stretch(blocker.rectTransform);
        oldImg = DDUI.Cover(Rt, "Eski", null);
        newImg = DDUI.Cover(Rt, "Yeni", null);
        var shade = DDUI.Img(Rt, "AltGolge", DDUI.Gradient, DDUI.A(Color.black, 0.9f));
        shade.preserveAspect = false;
        shade.rectTransform.anchorMin = Vector2.zero; shade.rectTransform.anchorMax = new Vector2(1, 0.55f);
        shade.rectTransform.offsetMin = shade.rectTransform.offsetMax = Vector2.zero;

        var safe = SafeArea();
        var texts = DDUI.Node(safe, "Yazilar");
        DDUI.Stretch(texts);
        textGroup = DDUI.Group(texts.gameObject);

        // dedenin portresi (gururlu)
        var frame = DDUI.Img(texts, "DedeCerceve", DDUI.Circle, DDUI.Copper);
        DDUI.Place(frame.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 790), new Vector2(300, 300), new Vector2(0.5f, 0));
        var mask = frame.gameObject.AddComponent<Mask>();
        mask.showMaskGraphic = true;
        dede = DDUI.Img(frame.rectTransform, "Dede", null, Color.white);
        dede.preserveAspect = true;
        DDUI.Place(dede.rectTransform, new Vector2(0.5f, 1), new Vector2(0, 0), new Vector2(290, 440), new Vector2(0.5f, 1));

        title = DDUI.Txt(texts, "Baslik", "", 96, DDUI.Gold, true);
        DDUI.Place(title.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 640), new Vector2(1000, 130));
        DDUI.Outline(title, DDUI.A(DDUI.CopperDark, 0.9f), 4);
        sub = DDUI.Txt(texts, "Alt", "", 44, DDUI.Cream);
        DDUI.Place(sub.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 550), new Vector2(1000, 70));
        quote = DDUI.Txt(texts, "Soz", "", 42, DDUI.Muted);
        quote.fontStyle = FontStyle.Italic;
        DDUI.Place(quote.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 420), new Vector2(940, 120));

        var b = DDUI.Btn(safe, "Devam", "", DDUI.Copper, DDUI.CopperDark, Color.white, 58, () => DDApp.I.ChapterContinue());
        DDUI.Place(b.root, new Vector2(0.5f, 0), new Vector2(0, 80), new Vector2(560, 160), new Vector2(0.5f, 0));
        buttonGroup = DDUI.Group(b.root.gameObject);
        buttonLabel = b.label;
    }

    public void Open(int chaptersDone)
    {
        Show(0.4f);
        oldImg.sprite = DDArt.Get(DDRules.DepotFor(chaptersDone - 1));
        newImg.sprite = DDArt.Get(DDRules.DepotFor(chaptersDone));
        Fit(oldImg); Fit(newImg);
        dede.sprite = DDMoods.Portrait(DDMood.Proud);
        if (chaptersDone > DDRules.ChapterCount)
        {
            // sonsuz mod: her 25 halida bir usta seviyesi
            title.text = DDLoc.F("ch.master", chaptersDone - DDRules.ChapterCount);
            sub.text = DDLoc.T("ch.newRugs");
            quote.text = DDLoc.T("ch.q" + Random.Range(1, 10));
        }
        else
        {
            title.text = DDLoc.F("ch.done", chaptersDone);
            int left = Mathf.Max(0, DDRules.TotalCarpets - DDSave.carpetsCleaned);
            sub.text = DDLoc.F("ch.left", left);
            quote.text = DDLoc.T(DDRules.ChapterQuote(chaptersDone));
        }
        buttonLabel.text = DDLoc.T("ch.continue");
        StartCoroutine(Sequence());
    }

    static void Fit(Image img)
    {
        var f = img.GetComponent<AspectRatioFitter>();
        if (f != null && img.sprite != null) f.aspectRatio = img.sprite.rect.width / img.sprite.rect.height;
    }

    IEnumerator Sequence()
    {
        var c = newImg.color; c.a = 0; newImg.color = c;
        textGroup.alpha = 0;
        buttonGroup.alpha = 0;
        buttonGroup.interactable = false;
        yield return new WaitForSeconds(0.8f);

        // yigin gozumuzun onunde kuculur
        DDAudio.Swoosh();
        for (float t = 0; t < 1.6f; t += Time.deltaTime)
        {
            c.a = DDUI.EaseInOut(t / 1.6f);
            newImg.color = c;
            float s = Mathf.Lerp(1.04f, 1f, t / 1.6f);
            newImg.rectTransform.localScale = Vector3.one * s;
            yield return null;
        }
        c.a = 1; newImg.color = c;
        DDAudio.Chapter();
        yield return DDUI.Fade(textGroup, 1f, 0.5f);
        StartCoroutine(DDUI.Pop(title.transform, 0.5f, 0.6f));
        yield return new WaitForSeconds(0.5f);
        buttonGroup.interactable = true;
        yield return DDUI.Fade(buttonGroup, 1f, 0.3f);
    }
}
