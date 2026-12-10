using UnityEngine;
using UnityEngine.UI;

// Dedenin konusma balonu ve parmak isaretiyle oyuncuyu yonlendiren ogretici.
// Oyunu engellemez: tum elemanlar dokunmalari gecirir.
public class DDTutorial : DDScreen
{
    RectTransform bubbleRoot, finger;
    CanvasGroup bubbleGroup, fingerGroup;
    Text bubbleText, nameText;
    Image dedeImg;
    float sayUntil;          // 0 = kosul saglanana kadar kalir
    bool saying;
    enum FingerMode { None, Swipe, PointShop, PointWorkshop }
    FingerMode fingerMode;
    float fingerT;

    public bool Speaking => saying;
    DDWash Wash => DDApp.I.Wash;

    protected override void Build()
    {
        Group.blocksRaycasts = false;
        Group.interactable = false;

        // ---------- Dedenin balonu (alet panelinin hemen ustunde) ----------
        bubbleRoot = DDUI.Node(Rt, "DedeBalonu");
        bubbleRoot.anchorMin = bubbleRoot.anchorMax = new Vector2(0.5f, 0.235f);
        bubbleRoot.pivot = new Vector2(0.5f, 0f);
        bubbleRoot.anchoredPosition = new Vector2(0, 24);
        bubbleRoot.sizeDelta = new Vector2(1020, 300);
        bubbleGroup = DDUI.Group(bubbleRoot.gameObject);
        bubbleGroup.alpha = 0;
        bubbleGroup.blocksRaycasts = false;

        var portraitMask = DDUI.Node(bubbleRoot, "PortreCercevesi");
        DDUI.Place(portraitMask, new Vector2(0, 0), new Vector2(0, 0), new Vector2(270, 300), new Vector2(0, 0));
        portraitMask.gameObject.AddComponent<RectMask2D>();
        dedeImg = DDUI.Img(portraitMask, "Dede", DDArt.Get("Characters/karakter_dede"), Color.white);
        DDUI.Place(dedeImg.rectTransform, new Vector2(0.5f, 1), new Vector2(0, 10), new Vector2(300, 450), new Vector2(0.5f, 1));

        var bubble = DDUI.Panel(bubbleRoot, "Balon", DDUI.Cream, 40);
        var br = bubble.rectTransform;
        br.anchorMin = new Vector2(0, 0); br.anchorMax = new Vector2(1, 1);
        br.offsetMin = new Vector2(250, 20); br.offsetMax = new Vector2(0, -36);
        DDUI.DropShadow(bubble, DDUI.A(Color.black, 0.35f), 8);

        var nameTag = DDUI.Panel(bubbleRoot, "Isim", DDUI.Copper, 24);
        DDUI.Place(nameTag.rectTransform, new Vector2(0, 1), new Vector2(276, 0), new Vector2(150, 56), new Vector2(0, 1));
        nameText = DDUI.Txt(nameTag.rectTransform, "Yazi", "", 34, DDUI.Cream, true);
        var nt = nameText;
        DDUI.Stretch(nt.rectTransform);

        bubbleText = DDUI.Txt(br, "Yazi", "", 38, DDUI.Ink, false, TextAnchor.MiddleLeft);
        DDUI.Stretch(bubbleText.rectTransform, 36, 14, 30, 30);

        // ---------- Parmak ----------
        var f = DDUI.Img(Rt, "Parmak", DDArt.Get("Icons/el_parmak"), Color.white);
        finger = f.rectTransform;
        finger.anchorMin = finger.anchorMax = new Vector2(0.5f, 0.5f);
        finger.pivot = new Vector2(0.47f, 0.06f);
        finger.sizeDelta = new Vector2(170, 170);
        fingerGroup = DDUI.Group(f.gameObject);
        fingerGroup.alpha = 0;
    }

    protected override void OnShow()
    {
        Group.blocksRaycasts = false;
        nameText.text = DDLoc.T("tut.name");
    }

    // ---------- Olaylar ----------

    public void OnCarpetStart()
    {
        EnsureBuilt();
        int no = DDRules.CarpetNo;
        var spec = Wash.Spec;
        if (DDSave.tutorialStep == 0 && no == 1)
        {
            Say(DDLoc.T("tut.start"), 0f, DDMood.Smile);
            fingerMode = FingerMode.Swipe;
            return;
        }
        if (DDSave.tutorialStep <= 2 && no == 2)
        {
            Say(DDLoc.T("tut.shop"), 6f, DDMood.Smile);
            fingerMode = FingerMode.PointShop;
            SetStep(3);
            return;
        }

        if (spec.final) { Say(DDLoc.T("tut.final"), 7f, DDMood.Proud); return; }
        if (DDTools.AvailableChapter(DDRules.ApprenticeChapter) && !DDSave.apprenticeOwned && TryTip(13, "tut.apprentice", DDMood.Smile, true)) return;
        if (DDSave.apprenticeOwned && DDTools.AvailableChapter(DDRules.AutoLineChapter) && !DDSave.autoLine && TryTip(14, "tut.autoLine", DDMood.Proud, true)) return;

        // ilk kez gorulen kir turleri (bit 8+) ve dukkana yeni gelen aletler (bit 0-5); her halida en fazla bir ipucu
        if (spec.silk && TryTip(10, "tut.silk")) return;
        if (spec.hair && TryTip(8, "tut.hair")) return;
        if (spec.spots && TryTip(9, "tut.spot")) return;
        if (spec.grime && TryTip(11, "tut.grime")) return;
        if (spec.stainCover < 1f && DDTools.Owned(DDTool.Hose) && TryTip(12, "tut.stain")) return;

        foreach (var def in DDTools.All)
        {
            if (def.id == DDTool.Brush || DDTools.Owned(def.id) || !DDTools.Available(def.id)) continue;
            if (DDSave.TipSeen((int)def.id)) continue;
            DDSave.MarkTip((int)def.id);
            Say(DDLoc.F("tut.newTool", DDLoc.T(def.key)), 6f, DDMood.Smile);
            fingerMode = FingerMode.PointShop;
            return;
        }
    }

    bool TryTip(int bit, string key, DDMood mood = DDMood.Think, bool pointWorkshop = false)
    {
        if (DDSave.TipSeen(bit)) return false;
        DDSave.MarkTip(bit);
        Say(DDLoc.T(key), 7f, mood);
        if (pointWorkshop) fingerMode = FingerMode.PointWorkshop;
        return true;
    }

    public void OnCarpetFinished()
    {
        Silence();
        if (DDSave.tutorialStep < 2) SetStep(2);
    }

    void SetStep(int s)
    {
        DDSave.tutorialStep = s;
        DDSave.Save();
    }

    void Say(string text, float seconds, DDMood mood = DDMood.Normal)
    {
        dedeImg.sprite = DDMoods.Portrait(mood);
        bubbleText.text = text;
        saying = true;
        sayUntil = seconds > 0 ? Time.time + seconds : 0f;
        bubbleRoot.localScale = Vector3.one * 0.85f;
    }

    void Silence()
    {
        saying = false;
        fingerMode = FingerMode.None;
    }

    // ---------- Her kare ----------

    void Update()
    {
        if (Wash == null || !Wash.Active) { saying = false; fingerMode = FingerMode.None; }

        // ogretici adimlarinin kosullari
        if (DDSave.tutorialStep == 0 && Wash != null && Wash.Active && Wash.Clean > 0.04f)
        {
            Silence();
            SetStep(1);
        }
        else if (DDSave.tutorialStep == 1 && Wash != null && Wash.Active && Wash.Has(DDLayer.Mud)
                 && Wash.LayerP(DDLayer.Dust) > 0.6f && Wash.LayerP(DDLayer.Mud) < 0.25f)
        {
            Say(DDLoc.T("tut.mud"), 5f, DDMood.Think);
            SetStep(2);
        }

        if (saying && sayUntil > 0f && Time.time > sayUntil) Silence();
        bool overlay = DDApp.I.OverlayOpen;

        // balon
        float target = saying && !overlay ? 1f : 0f;
        bubbleGroup.alpha = Mathf.MoveTowards(bubbleGroup.alpha, target, Time.deltaTime * 5f);
        bubbleRoot.localScale = Vector3.Lerp(bubbleRoot.localScale, Vector3.one, Time.deltaTime * 10f);

        // parmak
        bool showFinger = fingerMode != FingerMode.None && saying && !overlay;
        fingerGroup.alpha = Mathf.MoveTowards(fingerGroup.alpha, showFinger ? 1f : 0f, Time.deltaTime * 4f);
        if (fingerGroup.alpha > 0f) AnimateFinger();
    }

    void AnimateFinger()
    {
        fingerT += Time.deltaTime;
        if (fingerMode == FingerMode.Swipe)
        {
            // halinin ortasinda sola-saga silme hareketi
            var r = Wash.CarpetWorldRect;
            float cycle = 1.6f;
            float k = (fingerT % cycle) / cycle;
            float x = Mathf.Lerp(r.xMin + r.width * 0.2f, r.xMax - r.width * 0.2f, DDUI.EaseInOut(Mathf.PingPong(k * 2f, 1f)));
            float y = r.center.y + Mathf.Sin(k * Mathf.PI * 4f) * r.height * 0.06f - 0.55f;
            SetFingerScreen(Wash.WorldToScreen(new Vector2(x, y)));
            finger.localRotation = Quaternion.Euler(0, 0, -10f);
        }
        else if (fingerMode == FingerMode.PointShop || fingerMode == FingerMode.PointWorkshop)
        {
            var shop = fingerMode == FingerMode.PointShop ? DDApp.I.Hud.ShopButton : DDApp.I.Hud.WorkshopButton;
            Vector2 sp = RectTransformUtility.WorldToScreenPoint(null, shop.position);
            float s = Screen.width / 1080f;
            float bob = Mathf.Abs(Mathf.Sin(fingerT * 4f)) * 30f;
            SetFingerScreen(sp + new Vector2(10f, -95f - bob) * s);
            finger.localRotation = Quaternion.Euler(0, 0, 172f);
        }
    }

    void SetFingerScreen(Vector2 screen)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(Rt, screen, null, out var local);
        finger.anchoredPosition = local;
    }
}

// Dedenin yuz ifadeleri. Gorsel yoksa normal portre kullanilir.
public enum DDMood { Normal, Smile, Think, Proud }

public static class DDMoods
{
    static readonly string[] Paths = { "Characters/karakter_dede", "Characters/dede_gulumseyen", "Characters/dede_dusunceli", "Characters/dede_gururlu" };

    public static Sprite Portrait(DDMood m)
    {
        string p = Paths[(int)m];
        if (m != DDMood.Normal && !DDArt.Exists(p)) p = Paths[0];
        return DDArt.Get(p);
    }
}
