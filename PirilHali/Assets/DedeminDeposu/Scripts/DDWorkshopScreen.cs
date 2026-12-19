using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Atolye ekrani: cirak Riza, yikama ilerlemesi, kurutma ipinde sallanan halilar ve satis.
public class DDWorkshopScreen : DDScreen
{
    Text title, coinText, appName, appStatus, appInfo, ropeLabel, autoInfo, lockedText;
    Image appFill, portrait;
    RectTransform coinRoot, ropeArea, lockedCard, appCard;
    DDUI.ButtonParts sellAll, hireBtn;
    readonly List<Hanging> hangings = new List<Hanging>();
    readonly List<Drop> drops = new List<Drop>();
    int lastCount = -1, lastCap = -1;

    const int PerRow = 6;
    const float SlotW = 150f, SlotGap = 18f, RowH = 330f;

    class Hanging
    {
        public RectTransform root, carpet;
        public Image img, peg;
        public RectTransform badge;
        public Text badgeText;
        public float phase, dropTimer, swingKick;
    }

    class Drop
    {
        public RectTransform rt;
        public Image img;
        public float vy, life;
    }

    protected override void Build()
    {
        var bg = DDUI.Cover(Rt, "Arka", DDArt.Get("Backgrounds/arka_dukkan"));
        bg.raycastTarget = true;
        var dim = DDUI.Img(Rt, "Karartma", null, DDUI.A(DDUI.Walnut, 0.62f));
        DDUI.Stretch(dim.rectTransform);

        var safe = SafeArea();

        var back = DDUI.Btn(safe, "Geri", "‹", DDUI.WalnutPanel, DDUI.DarkPill, DDUI.Cream, 90, () => DDApp.I.CloseWorkshop(), 30, 8);
        DDUI.Place(back.root, new Vector2(0, 1), new Vector2(32, -30), new Vector2(130, 130));
        back.label.rectTransform.offsetMin = new Vector2(0, 10);

        title = DDUI.Txt(safe, "Baslik", "", 84, DDUI.Cream, true);
        DDUI.Place(title.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -38), new Vector2(520, 110));
        DDUI.DropShadow(title, DDUI.A(Color.black, 0.6f), 5);

        coinText = DDUI.CoinPill(safe, new Vector2(1, 1), new Vector2(-32, -48), out coinRoot);

        // ---------- Cirak karti ----------
        var card = DDUI.Panel(safe, "CirakKarti", DDUI.Cream, 40);
        appCard = card.rectTransform;
        DDUI.Place(appCard, new Vector2(0.5f, 1), new Vector2(0, -200), new Vector2(1000, 300), new Vector2(0.5f, 1));
        DDUI.DropShadow(card, DDUI.CreamShadow, 10);
        var mask = DDUI.Node(appCard, "PortreCercevesi");
        DDUI.Place(mask, new Vector2(0, 0), new Vector2(20, 0), new Vector2(250, 330), new Vector2(0, 0));
        mask.gameObject.AddComponent<RectMask2D>();
        portrait = DDUI.Img(mask, "Riza", DDArt.Get("Characters/karakter_cirak"), Color.white);
        portrait.preserveAspect = true;
        DDUI.Place(portrait.rectTransform, new Vector2(0.5f, 1), new Vector2(0, 0), new Vector2(280, 520), new Vector2(0.5f, 1));

        appName = DDUI.Txt(appCard, "Ad", "", 50, DDUI.Ink, true, TextAnchor.UpperLeft);
        DDUI.Place(appName.rectTransform, new Vector2(0, 1), new Vector2(290, -28), new Vector2(680, 64), new Vector2(0, 1));
        appStatus = DDUI.Txt(appCard, "Durum", "", 36, DDUI.CopperDark, true, TextAnchor.UpperLeft);
        DDUI.Place(appStatus.rectTransform, new Vector2(0, 1), new Vector2(290, -100), new Vector2(680, 50), new Vector2(0, 1));
        var bar = DDUI.Panel(appCard, "Cubuk", DDUI.Hex("DCC9A6"), 14);
        DDUI.Place(bar.rectTransform, new Vector2(0, 1), new Vector2(290, -164), new Vector2(660, 28), new Vector2(0, 1));
        appFill = DDUI.Panel(bar.rectTransform, "Dolu", DDUI.Copper, 14);
        var fr = appFill.rectTransform;
        fr.anchorMin = Vector2.zero; fr.anchorMax = new Vector2(0.1f, 1); fr.offsetMin = fr.offsetMax = Vector2.zero;
        appInfo = DDUI.Txt(appCard, "Bilgi", "", 30, DDUI.InkSoft, false, TextAnchor.UpperLeft);
        DDUI.Place(appInfo.rectTransform, new Vector2(0, 1), new Vector2(290, -214), new Vector2(680, 60), new Vector2(0, 1));

        // ---------- Kurutma ipi ----------
        ropeLabel = DDUI.Txt(safe, "IpBasligi", "", 34, DDUI.Gold, true, TextAnchor.MiddleLeft);
        DDUI.Place(ropeLabel.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -540), new Vector2(1000, 56), new Vector2(0.5f, 1));
        DDUI.DropShadow(ropeLabel, DDUI.A(Color.black, 0.6f), 3);
        ropeArea = DDUI.Node(safe, "Ip");
        DDUI.Place(ropeArea, new Vector2(0.5f, 1), new Vector2(0, -610), new Vector2(1040, RowH * 2), new Vector2(0.5f, 1));
        for (int r = 0; r < 2; r++)
        {
            var line = DDUI.Panel(ropeArea, "Halat" + r, DDUI.Hex("B08A5A"), 4);
            DDUI.Place(line.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -24 - r * RowH), new Vector2(1040, 9), new Vector2(0.5f, 0.5f));
            DDUI.DropShadow(line, DDUI.A(Color.black, 0.5f), 4);
        }

        // ---------- Alt kisim ----------
        sellAll = DDUI.Btn(safe, "HepsiniSat", "", DDUI.Green, DDUI.GreenDark, Color.white, 54, OnSellAll, 44, 12);
        DDUI.Place(sellAll.root, new Vector2(0.5f, 0), new Vector2(0, 150), new Vector2(760, 170), new Vector2(0.5f, 0));
        autoInfo = DDUI.Txt(safe, "OtomatikHat", "", 32, DDUI.Muted);
        DDUI.Place(autoInfo.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 50), new Vector2(960, 90), new Vector2(0.5f, 0));
        DDUI.DropShadow(autoInfo, DDUI.A(Color.black, 0.7f), 3);

        // ---------- Cirak yokken ----------
        var lc = DDUI.Panel(safe, "Kilitli", DDUI.A(DDUI.DarkPill, 0.92f), 44, true);
        lockedCard = lc.rectTransform;
        DDUI.Place(lockedCard, new Vector2(0.5f, 0.5f), new Vector2(0, -140), new Vector2(940, 560));
        lockedText = DDUI.Txt(lockedCard, "Yazi", "", 42, DDUI.Cream);
        DDUI.Place(lockedText.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -50), new Vector2(840, 260), new Vector2(0.5f, 1));
        hireBtn = DDUI.Btn(lockedCard, "IseAl", "", DDUI.Green, DDUI.GreenDark, Color.white, 52, OnHire, 40, 12);
        DDUI.Place(hireBtn.root, new Vector2(0.5f, 0), new Vector2(0, 60), new Vector2(520, 160), new Vector2(0.5f, 0));
        var coin = DDUI.Img(hireBtn.face.rectTransform, "Coin", DDArt.Get("Icons/ikon_coin"), Color.white);
        DDUI.Place(coin.rectTransform, new Vector2(0, 0.5f), new Vector2(26, 0), new Vector2(84, 84), new Vector2(0, 0.5f));
        hireBtn.label.rectTransform.offsetMin = new Vector2(110, 0);

        DDWorkshop.Washed += OnWashed;
        DDWorkshop.AutoSold += OnAutoSold;
    }

    void OnDestroy()
    {
        DDWorkshop.Washed -= OnWashed;
        DDWorkshop.AutoSold -= OnAutoSold;
    }

    protected override void OnShow()
    {
        title.text = DDLoc.T("ws.title");
        appName.text = DDLoc.T("ws.name");
        lastCount = lastCap = -1;
        DDApp.I.ShownCoins = DDSave.coins;
        StartCoroutine(DDUI.Pop(appCard, 0.4f, 0.85f));
    }

    // ---------- Halilarin yerlesimi ----------

    Vector2 SlotPos(int i)
    {
        int row = i / PerRow, col = i % PerRow;
        int inRow = Mathf.Min(PerRow, DDRules.RopeCapacity - row * PerRow);
        float rowW = inRow * SlotW + (inRow - 1) * SlotGap;
        float x = -rowW / 2f + SlotW / 2f + col * (SlotW + SlotGap);
        return new Vector2(x, -24 - row * RowH);
    }

    void RebuildRope()
    {
        foreach (var h in hangings) Destroy(h.root.gameObject);
        hangings.Clear();
        int cap = DDRules.RopeCapacity;
        for (int i = 0; i < cap; i++)
        {
            var h = new Hanging { phase = Random.value * 6f };
            h.root = DDUI.Node(ropeArea, "Yer" + i);
            DDUI.Place(h.root, new Vector2(0.5f, 1), SlotPos(i), new Vector2(SlotW, 260), new Vector2(0.5f, 1));
            h.carpet = DDUI.Node(h.root, "Hali");
            DDUI.Place(h.carpet, new Vector2(0.5f, 1), new Vector2(0, -6), new Vector2(SlotW, 230), new Vector2(0.5f, 1));
            h.img = DDUI.Img(h.carpet, "Gorsel", null, Color.white, true);
            DDUI.Place(h.img.rectTransform, new Vector2(0.5f, 1), Vector2.zero, new Vector2(SlotW, 220), new Vector2(0.5f, 1));
            int idx = i;
            var b = h.img.gameObject.AddComponent<Button>();
            b.transition = Selectable.Transition.None;
            b.onClick.AddListener(() => OnTapCarpet(idx));
            h.peg = DDUI.Panel(h.root, "Mandal", DDUI.Hex("8A5A30"), 6);
            DDUI.Place(h.peg.rectTransform, new Vector2(0.5f, 1), new Vector2(0, 14), new Vector2(26, 44), new Vector2(0.5f, 1));
            var badge = DDUI.Panel(h.root, "Rozet", DDUI.A(DDUI.DarkPill, 0.92f), 26);
            h.badge = badge.rectTransform;
            DDUI.Place(h.badge, new Vector2(0.5f, 0), new Vector2(0, -6), new Vector2(150, 54), new Vector2(0.5f, 1));
            h.badgeText = DDUI.Txt(h.badge, "Yazi", "", 30, DDUI.Gold, true);
            DDUI.Stretch(h.badgeText.rectTransform, 6, 0, 6, 0);
            hangings.Add(h);
        }
        lastCap = cap;
    }

    void OnWashed(int index)
    {
        if (!Visible || index >= hangings.Count) return;
        DDAudio.Splash();
        hangings[index].swingKick = 1f;
    }

    void OnAutoSold(int count, int coins)
    {
        if (!Visible) return;
        foreach (var h in hangings) h.swingKick = Mathf.Max(h.swingKick, 0.3f);
    }

    // ---------- Etkilesim ----------

    void OnTapCarpet(int i)
    {
        if (i >= DDWorkshop.Rope.Count) return;
        if (!DDWorkshop.Rope[i].Dry) { hangings[i].swingKick = 0.6f; return; }
        var from = hangings[i].carpet;
        int coins = DDWorkshop.SellOne(i);
        if (coins > 0)
        {
            DDAudio.Buy();
            StartCoroutine(FlyCoins(from, coins, 4));
        }
    }

    void OnSellAll()
    {
        int dry = DDWorkshop.DryCount;
        if (dry == 0) { DDApp.I.Toast(DDLoc.T("ws.nothing")); return; }
        // ucus baslangici: ilk kuru halinin yeri
        RectTransform from = sellAll.root;
        for (int i = 0; i < DDWorkshop.Rope.Count && i < hangings.Count; i++)
            if (DDWorkshop.Rope[i].Dry) { from = hangings[i].carpet; break; }
        int coins = DDWorkshop.SellDry();
        DDAudio.Buy();
        StartCoroutine(FlyCoins(from, coins, Mathf.Clamp(dry * 2, 5, 14)));
    }

    void OnHire()
    {
        if (!DDTools.AvailableChapter(DDRules.ApprenticeChapter)) return;
        if (DDSave.coins < DDRules.ApprenticePrice) { DDApp.I.Toast(DDLoc.T("toast.noCoins")); return; }
        DDSave.coins -= DDRules.ApprenticePrice;
        DDSave.apprenticeOwned = true;
        DDSave.apprenticeProgress = 0f;
        DDSave.Save();
        DDApp.I.ShownCoins = DDSave.coins;
        DDAudio.Unlock();
        DDApp.I.Toast(DDLoc.F("toast.bought", DDLoc.T("ws.name")));
        lastCount = -1;
    }

    IEnumerator FlyCoins(RectTransform fromRt, int coins, int count)
    {
        Vector2 fromScreen = RectTransformUtility.WorldToScreenPoint(null, fromRt.position);
        Vector2 toScreen = RectTransformUtility.WorldToScreenPoint(null, coinRoot.position) + new Vector2(-90f * Screen.width / 1080f, 0);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(Rt, fromScreen, null, out var from);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(Rt, toScreen, null, out var to);
        int start = DDSave.coins - coins;
        int arrived = 0;
        var sprite = DDArt.Get("Icons/ikon_coin");
        for (int i = 0; i < count; i++)
        {
            StartCoroutine(OneCoin(sprite, from + Random.insideUnitCircle * 50f, to, () =>
            {
                arrived++;
                DDApp.I.ShownCoins = start + Mathf.RoundToInt(coins * arrived / (float)count);
                DDAudio.Coin();
            }));
            yield return new WaitForSeconds(0.05f);
        }
        while (arrived < count) yield return null;
        DDApp.I.ShownCoins = DDSave.coins;
    }

    IEnumerator OneCoin(Sprite s, Vector2 from, Vector2 to, System.Action onArrive)
    {
        var img = DDUI.Img(Rt, "Coin", s, Color.white);
        var rt = img.rectTransform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(84, 84);
        Vector2 ctrl = Vector2.Lerp(from, to, 0.35f) + new Vector2(Random.Range(-200f, 200f), 200f);
        float dur = 0.6f;
        for (float t = 0; t < dur; t += Time.deltaTime)
        {
            float k = DDUI.EaseInOut(t / dur);
            Vector2 a = Vector2.Lerp(from, ctrl, k), b = Vector2.Lerp(ctrl, to, k);
            rt.anchoredPosition = Vector2.Lerp(a, b, k);
            rt.localScale = Vector3.one * Mathf.Lerp(1.1f, 0.7f, k);
            yield return null;
        }
        Destroy(img.gameObject);
        onArrive();
    }

    // ---------- Her kare ----------

    void Update()
    {
        if (!Visible) return;
        float t = Time.time, dt = Time.deltaTime;
        coinText.text = DDApp.I.ShownCoins.ToString();

        bool owned = DDSave.apprenticeOwned;
        lockedCard.gameObject.SetActive(!owned);
        appCard.gameObject.SetActive(owned);
        ropeArea.gameObject.SetActive(owned);
        ropeLabel.gameObject.SetActive(owned);
        sellAll.root.gameObject.SetActive(owned);
        autoInfo.gameObject.SetActive(owned);

        if (!owned)
        {
            bool avail = DDTools.AvailableChapter(DDRules.ApprenticeChapter);
            lockedText.text = avail ? DDLoc.T("ws.locked.buy") : DDLoc.F("ws.locked.soon", DDRules.ApprenticeChapter);
            hireBtn.root.gameObject.SetActive(avail);
            bool can = DDSave.coins >= DDRules.ApprenticePrice;
            hireBtn.label.text = DDRules.ApprenticePrice.ToString();
            hireBtn.face.color = can ? DDUI.Green : DDUI.Disabled;
            hireBtn.shadow.color = can ? DDUI.GreenDark : DDUI.Hex("A88B5C");
            return;
        }

        // cirak
        var rope = DDWorkshop.Rope;
        bool full = DDWorkshop.RopeFull;
        appStatus.text = full ? DDLoc.T("ws.waiting") : DDLoc.F("ws.washing", Mathf.FloorToInt(DDSave.apprenticeProgress * 100f));
        appStatus.color = full ? new Color(0.72f, 0.25f, 0.15f) : DDUI.CopperDark;
        appFill.rectTransform.anchorMax = new Vector2(Mathf.Max(0.03f, DDSave.apprenticeProgress), 1);
        appInfo.text = DDLoc.F("ws.speed", Mathf.RoundToInt(DDRules.ApprenticeWashTime), DDRules.ApprenticeValue);
        // calisirken portre hafifce sallanir
        portrait.rectTransform.localRotation = Quaternion.Euler(0, 0, full ? 0f : Mathf.Sin(t * 5f) * 1.5f);

        // ip
        if (DDRules.RopeCapacity != lastCap) RebuildRope();
        ropeLabel.text = DDLoc.F("ws.rope", rope.Count, DDRules.RopeCapacity);
        for (int i = 0; i < hangings.Count; i++)
        {
            var h = hangings[i];
            bool has = i < rope.Count;
            h.carpet.gameObject.SetActive(has);
            h.badge.gameObject.SetActive(has);
            h.peg.color = has ? DDUI.Hex("8A5A30") : DDUI.A(DDUI.Hex("8A5A30"), 0.35f);
            if (!has) continue;
            var slot = rope[i];
            var sprite = DDArt.Get("Carpets/" + DDRules.CarpetTypes[slot.type]);
            if (h.img.sprite != sprite)
            {
                h.img.sprite = sprite;
                h.swingKick = Mathf.Max(h.swingKick, 0.8f);
                // halinin oranini koru, ustu mandala degsin
                float aspect = sprite != null ? sprite.rect.height / sprite.rect.width : 1.4f;
                float w = Mathf.Min(SlotW, 225f / aspect);
                h.img.rectTransform.sizeDelta = new Vector2(w, w * aspect);
            }

            float wet = Mathf.Clamp01(slot.dryLeft / DDRules.DryTime);
            h.img.color = Color.Lerp(Color.white, new Color(0.55f, 0.6f, 0.72f), wet * 0.8f);
            h.swingKick = Mathf.MoveTowards(h.swingKick, 0f, dt * 0.8f);
            float swing = Mathf.Sin(t * 1.7f + h.phase) * (1.2f + 6f * h.swingKick);
            h.carpet.localRotation = Quaternion.Euler(0, 0, swing);

            if (slot.Dry)
            {
                h.badgeText.text = "+" + DDRules.ApprenticeValue;
                h.badgeText.color = DDUI.Gold;
                h.badge.anchoredPosition = new Vector2(0, -6 + Mathf.Abs(Mathf.Sin(t * 3f + h.phase)) * 8f);
            }
            else
            {
                h.badgeText.text = Mathf.CeilToInt(slot.dryLeft) + " sn";
                h.badgeText.color = DDUI.Muted;
                h.badge.anchoredPosition = new Vector2(0, -6);
                // islak halidan su damlar
                h.dropTimer -= dt;
                if (h.dropTimer <= 0f)
                {
                    h.dropTimer = Random.Range(0.25f, 0.7f) / Mathf.Max(0.3f, wet);
                    SpawnDrop(h);
                }
            }
        }
        UpdateDrops(dt);

        int dryValue = DDWorkshop.DryValue;
        sellAll.label.text = dryValue > 0 ? DDLoc.F("ws.sellAll", dryValue) : DDLoc.T("ws.nothing");
        sellAll.face.color = dryValue > 0 ? DDUI.Green : DDUI.Disabled;
        sellAll.shadow.color = dryValue > 0 ? DDUI.GreenDark : DDUI.Hex("A88B5C");
        sellAll.root.localScale = Vector3.one * (dryValue > 0 ? 1f + 0.03f * Mathf.Sin(t * 3f) : 1f);

        if (DDSave.autoLine) autoInfo.text = DDLoc.T("ws.auto.on");
        else if (DDTools.AvailableChapter(DDRules.AutoLineChapter)) autoInfo.text = DDLoc.T("ws.auto.buy");
        else autoInfo.text = DDLoc.F("ws.auto.off", DDRules.AutoLineChapter);
    }

    void SpawnDrop(Hanging h)
    {
        var img = DDUI.Img(ropeArea, "Damla", DDUI.Circle, new Color(0.7f, 0.85f, 1f, 0.8f));
        var rt = img.rectTransform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1);
        rt.sizeDelta = new Vector2(12, 16);
        rt.anchoredPosition = h.root.anchoredPosition + new Vector2(Random.Range(-SlotW * 0.4f, SlotW * 0.4f), -190f);
        drops.Add(new Drop { rt = rt, img = img, vy = 0f, life = 0.6f });
    }

    void UpdateDrops(float dt)
    {
        for (int i = drops.Count - 1; i >= 0; i--)
        {
            var d = drops[i];
            d.life -= dt;
            d.vy -= 1800f * dt;
            d.rt.anchoredPosition += new Vector2(0, d.vy * dt);
            var c = d.img.color; c.a = Mathf.Clamp01(d.life / 0.3f) * 0.8f; d.img.color = c;
            if (d.life <= 0f) { Destroy(d.rt.gameObject); drops.RemoveAt(i); }
        }
    }
}
