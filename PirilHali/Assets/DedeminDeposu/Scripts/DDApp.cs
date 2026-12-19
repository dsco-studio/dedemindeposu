using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Oyunun kalbi: her seyi kurar ve ekranlar arasindaki akisi yonetir.
// Sahneye bir sey eklemeye gerek yok: Play'e basinca kendiliginden baslar.
public class DDApp : MonoBehaviour
{
    public static DDApp I { get; private set; }

    public DDWash Wash { get; private set; }
    public DDHud Hud { get; private set; }
    public DDTutorial Tutorial { get; private set; }
    public DDComplete Complete { get; private set; }
    public DDShop Shop { get; private set; }
    public DDChapter ChapterScreen { get; private set; }
    public DDMenu Menu { get; private set; }
    public DDIntro Intro { get; private set; }
    public DDWorkshopScreen Workshop { get; private set; }
    public DDAlbum Album { get; private set; }
    public DDFinal Final { get; private set; }
    public DDWelcome Welcome { get; private set; }
    public DDSettings Settings { get; private set; }

    // oyun ekraninin ustunde acik bir pencere var mi
    public bool OverlayOpen => Shop.Visible || Complete.Visible || ChapterScreen.Visible || Workshop.Visible
                               || Album.Visible || Final.Visible || Welcome.Visible || Settings.Visible;
    public RectTransform UIRoot { get; private set; }

    // ekranda gosterilen coin sayisi (coin ucus animasyonu icin gercek sayidan geride kalabilir)
    public int ShownCoins;

    Camera cam;
    CanvasGroup fader;
    CanvasGroup toastGroup;
    Text toastText;
    float toastUntil;
    bool busy;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AutoStart()
    {
        if (FindAnyObjectByType<DDApp>() == null) new GameObject("DedeminDeposu").AddComponent<DDApp>();
    }

    void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;
    }

    void Start()
    {
        Application.targetFrameRate = 60;
        Screen.orientation = ScreenOrientation.Portrait;
        DDSave.Load();
        DDWorkshop.Load();
        // oyuncu yokken ciragin yaptiklari
        var offline = DDSave.lastSeenTicks > 0
            ? DDWorkshop.SimulateOffline((System.DateTime.UtcNow.Ticks - DDSave.lastSeenTicks) / (double)System.TimeSpan.TicksPerSecond)
            : Vector3Int.zero;
        ShownCoins = DDSave.coins;

        DisableOldPrototype();
        SetupCamera();
        EnsureEventSystem();
        BuildCanvas();
        DDAudio.Create(transform);

        Wash = new GameObject("Yikama").AddComponent<DDWash>();
        Wash.transform.SetParent(transform, false);
        Wash.Init(cam);
        Wash.Finished += OnCarpetFinished;
        // otomatik hat sattiginda sayac guncellensin (hali bitti animasyonu sirasinda degil)
        DDWorkshop.AutoSold += OnAutoSold;

        // ekranlar (siralama = ust uste binme sirasi)
        Hud = DDScreen.Make<DDHud>(UIRoot, "OyunEkrani");
        Tutorial = DDScreen.Make<DDTutorial>(UIRoot, "Ogretici");
        Complete = DDScreen.Make<DDComplete>(UIRoot, "HaliBitti");
        ChapterScreen = DDScreen.Make<DDChapter>(UIRoot, "BolumGecisi");
        Shop = DDScreen.Make<DDShop>(UIRoot, "Dukkan");
        Workshop = DDScreen.Make<DDWorkshopScreen>(UIRoot, "Atolye");
        Menu = DDScreen.Make<DDMenu>(UIRoot, "AnaSayfa");
        Album = DDScreen.Make<DDAlbum>(UIRoot, "Album");
        Settings = DDScreen.Make<DDSettings>(UIRoot, "Ayarlar");
        Intro = DDScreen.Make<DDIntro>(UIRoot, "GirisHikayesi");
        Final = DDScreen.Make<DDFinal>(UIRoot, "Final");
        Welcome = DDScreen.Make<DDWelcome>(UIRoot, "HosGeldin");
        BuildToast();
        BuildFader();

        if (!DDSave.introSeen) Intro.Show(0f);
        else Menu.Show(0f);
        StartCoroutine(DDUI.Fade(fader, 0f, 0.6f));
        if (DDSave.introSeen && offline.x > 0) StartCoroutine(ShowWelcomeLater(offline, 0.9f));

        // servisler: reklam izni + reklamlar, bulut kaydi + analitik + satin alma
        StartCoroutine(DDAds.InitRoutine());
        DDCloud.Init();
        DDAnalytics.Event("session_start", "carpet", DDSave.carpetsCleaned);
    }

    // ---------- Kurulum yardimcilari ----------

    void DisableOldPrototype()
    {
        foreach (var mb in FindObjectsByType<MonoBehaviour>())
            if (mb != null && mb.GetType().Name == "CarpetWashPrototype") mb.gameObject.SetActive(false);
    }

    void SetupCamera()
    {
        cam = Camera.main;
        if (cam == null)
        {
            var go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            cam = go.AddComponent<Camera>();
        }
        cam.orthographic = true;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = DDUI.Walnut;
        // sablon sahnedeki son-islem (renkleri soldurur) kapatilir; resimler oldugu gibi gorunsun
        foreach (var v in FindObjectsByType<UnityEngine.Rendering.Volume>()) v.enabled = false;
    }

    void EnsureEventSystem()
    {
        if (FindAnyObjectByType<EventSystem>() != null) return;
        var go = new GameObject("EventSystem");
        go.AddComponent<EventSystem>();
        go.AddComponent<InputSystemUIInputModule>();
    }

    void BuildCanvas()
    {
        var go = new GameObject("Arayuz", typeof(RectTransform));
        go.layer = 5;
        go.transform.SetParent(transform, false);
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        var sc = go.AddComponent<CanvasScaler>();
        sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        sc.referenceResolution = new Vector2(1080, 1920);
        sc.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        sc.matchWidthOrHeight = 0f;
        go.AddComponent<GraphicRaycaster>();
        UIRoot = (RectTransform)go.transform;
    }

    void BuildFader()
    {
        var img = DDUI.Img(UIRoot, "Karartma", null, Color.black, true);
        DDUI.Stretch(img.rectTransform);
        fader = DDUI.Group(img.gameObject);
        fader.alpha = 1f;
        fader.blocksRaycasts = false;
    }

    void BuildToast()
    {
        var bg = DDUI.Panel(UIRoot, "Bildirim", DDUI.A(DDUI.DarkPill, 0.92f), 44);
        var rt = bg.rectTransform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.32f);
        rt.sizeDelta = new Vector2(900, 110);
        toastText = DDUI.Txt(rt, "Yazi", "", 40, DDUI.Gold, true);
        DDUI.Stretch(toastText.rectTransform, 24, 0, 24, 0);
        toastGroup = DDUI.Group(bg.gameObject);
        toastGroup.alpha = 0;
        toastGroup.blocksRaycasts = false;
    }

    public void Toast(string msg, float seconds = 2.2f)
    {
        toastText.text = msg;
        toastUntil = Time.unscaledTime + seconds;
        toastGroup.transform.SetAsLastSibling();
        fader.transform.SetAsLastSibling();
    }

    void OnAutoSold(int count, int coins)
    {
        if (Complete != null && Complete.Visible) return;
        ShownCoins = DDSave.coins;
        if (Hud != null && (Hud.Visible || Workshop.Visible)) DDAudio.Coin();
    }

    void OnDestroy()
    {
        DDWorkshop.AutoSold -= OnAutoSold;
        if (I == this) I = null;
    }

    IEnumerator ShowWelcomeLater(Vector3Int result, float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        Welcome.Open(result);
        RefreshInput();
    }

    // arka plana alininca kaydet; geri gelince gecen sureyi hesapla
    System.DateTime pausedAt;
    bool paused;

    void OnApplicationPause(bool pause)
    {
        if (pause)
        {
            paused = true;
            pausedAt = System.DateTime.UtcNow;
            DDWorkshop.Store();
            DDSave.Save();
            DDCloud.SaveNow();
        }
        else if (paused)
        {
            paused = false;
            double secs = (System.DateTime.UtcNow - pausedAt).TotalSeconds;
            var r = DDWorkshop.SimulateOffline(secs);
            if (r.x > 0 && secs > 60 && !Intro.Visible && !Final.Visible) StartCoroutine(ShowWelcomeLater(r, 0.3f));
        }
    }

    void OnApplicationQuit()
    {
        DDWorkshop.Store();
        DDSave.Save();
    }

    void Update()
    {
        DDWorkshop.Update(Time.unscaledDeltaTime);
        DDCloud.Tick();
#if UNITY_EDITOR
        DebugKeys();
#endif
        if (toastGroup != null)
        {
            float target = Time.unscaledTime < toastUntil ? 1f : 0f;
            toastGroup.alpha = Mathf.MoveTowards(toastGroup.alpha, target, Time.unscaledDeltaTime * 5f);
        }
    }

#if UNITY_EDITOR
    // Test kisayollari (sadece Unity Editor'de, telefonda calismaz):
    // F1 +1000 coin · F2 haliyi bitir · F3 bolumun son halisina atla · F4 finali oynat · F5 atolyede 10 dk ilerle
    void DebugKeys()
    {
        var k = UnityEngine.InputSystem.Keyboard.current;
        if (k == null) return;
        if (k.f1Key.wasPressedThisFrame) { DDSave.coins += 1000; DDSave.Save(); ShownCoins = DDSave.coins; Toast("+1000 coin (test)"); }
        if (k.f2Key.wasPressedThisFrame) Wash.DebugFinish();
        if (k.f3Key.wasPressedThisFrame)
        {
            DDSave.carpetsCleaned = Mathf.Max(DDSave.carpetsCleaned, DDRules.Chapter * DDRules.CarpetsPerChapter - 1);
            DDSave.Save();
            Toast("Test: " + DDLoc.F("hud.carpet", DDRules.CarpetNo) + " (F2 ile bitir)");
        }
        if (k.f4Key.wasPressedThisFrame) PlayFinale(true);
        if (k.f5Key.wasPressedThisFrame) { for (int i = 0; i < 300; i++) DDWorkshop.Tick(2f, true); Toast("Test: atölye +10 dk"); }
    }
#endif

    // siyaha karar, ortada degisikligi yap, geri acil
    public void FadeThrough(Action mid, float outTime = 0.35f, float inTime = 0.45f)
    {
        if (busy) return;
        StartCoroutine(FadeCo(mid, outTime, inTime));
    }

    IEnumerator FadeCo(Action mid, float outTime, float inTime)
    {
        busy = true;
        fader.blocksRaycasts = true;
        fader.transform.SetAsLastSibling();
        yield return DDUI.Fade(fader, 1f, outTime);
        mid?.Invoke();
        yield return null;
        yield return DDUI.Fade(fader, 0f, inTime);
        fader.blocksRaycasts = false;
        busy = false;
    }

    // ---------- Akis ----------

    public void PlayIntroFromMenu()
    {
        FadeThrough(() => { Menu.Hide(0); Intro.Show(0); });
    }

    public void IntroFinished()
    {
        bool first = !DDSave.introSeen;
        DDSave.introSeen = true;
        DDSave.Save();
        if (first) StartGame();
        else FadeThrough(() => { Intro.Hide(0); Menu.Show(0); });
    }

    public void StartGame()
    {
        FadeThrough(() =>
        {
            Intro.Hide(0);
            Menu.Hide(0);
            Hud.Show(0);
            Tutorial.Show(0);
            BeginCarpet();
        }, 0.4f, 0.6f);
    }

    public void BackToMenu()
    {
        FadeThrough(() =>
        {
            Hud.Hide(0); Tutorial.Hide(0); Complete.Hide(0); Shop.Hide(0); Workshop.Hide(0); Album.Hide(0); Settings.Hide(0);
            Wash.End();
            Menu.Show(0);
        });
    }

    void BeginCarpet()
    {
        ShownCoins = DDSave.coins;
        Wash.Begin();
        if (Wash.Rare) Toast(DDLoc.T("toast.rare"), 2.5f);
        RefreshInput();
        Tutorial.OnCarpetStart();
    }

    void OnCarpetFinished()
    {
        int reward = Wash.Reward;
        int no = Wash.CarpetNo;
        bool hasNote = DDRules.NoteFor(no, out var note);
        DDSave.carpetsCleaned++;
        DDSave.coins += reward;
        int type = DDRules.TypeIndex(Wash.Spec.image);
        if (type >= 0) DDSave.carpetTypeCounts[type]++;
        if (hasNote) DDSave.notesFound++;
        DDSave.Save();
        DDCloud.SaveSoon();
        DDAnalytics.Event("carpet_done", new System.Collections.Generic.Dictionary<string, object>
        {
            { "carpet", no }, { "chapter", DDRules.ChapterOf(no) }, { "reward", reward }, { "rare", Wash.Rare ? 1 : 0 }
        });
        if (no % DDRules.CarpetsPerChapter == 0) DDAnalytics.Event("chapter_done", "chapter", no / DDRules.CarpetsPerChapter);
        Complete.Open(no, reward, Wash.Rare, hasNote, note);
        RefreshInput();
        Tutorial.OnCarpetFinished();
    }

    public void NextCarpet()
    {
        Complete.Hide();
        ShownCoins = DDSave.coins;
        if (DDSave.carpetsCleaned == DDRules.TotalCarpets && !DDSave.finaleSeen)
            PlayFinale(false);
        else if (DDSave.carpetsCleaned % DDRules.CarpetsPerChapter == 0)
            ChapterScreen.Open(DDSave.carpetsCleaned / DDRules.CarpetsPerChapter);
        else
            DDAds.MaybeInterstitial(BeginCarpet);
    }

    public void ChapterContinue()
    {
        ChapterScreen.Hide();
        BeginCarpet();
    }

    // ---------- Atolye, albüm, final ----------

    public void OpenWorkshop()
    {
        Workshop.Show(0.25f);
        RefreshInput();
    }

    public void CloseWorkshop()
    {
        Workshop.Hide(0.2f);
        StartCoroutine(RefreshLater());
    }

    public void OpenAlbum()
    {
        Album.Show(0.25f);
        RefreshInput();
    }

    public void CloseAlbum()
    {
        Album.Hide(0.2f);
        StartCoroutine(RefreshLater());
    }

    public void PlayFinale(bool replay)
    {
        FadeThrough(() => { Final.Play(replay); RefreshInput(); }, 0.8f, 0.8f);
    }

    public void FinaleFinished(bool replay)
    {
        bool first = !DDSave.finaleSeen;
        DDSave.finaleSeen = true;
        DDSave.Save();
        FadeThrough(() =>
        {
            Final.Hide(0);
            if (replay && !first)
            {
                DDAudio.Music(Hud.Visible ? "muzik_oyun" : "muzik_anasayfa");
                RefreshInput();
                return;
            }
            Complete.Hide(0);
            Album.Hide(0);
            Menu.Hide(0);
            Hud.Show(0);
            Tutorial.Show(0);
            BeginCarpet();
        }, 0.6f, 0.8f);
    }

    // ---------- Ayarlar ----------

    public void OpenSettings(bool inGame)
    {
        Settings.Open(inGame);
        RefreshInput();
    }

    public void CloseSettings() => StartCoroutine(RefreshLater());

    // buluttan daha ileri bir kayit yuklendiginde: oyundaysak ana sayfaya don
    public void OnSaveReplaced()
    {
        if (Hud.Visible) BackToMenu();
        else Menu.Refresh();
    }

    public void OpenShop()
    {
        Shop.Show(0.25f);
        RefreshInput();
    }

    public void CloseShop()
    {
        Shop.Hide(0.2f);
        StartCoroutine(RefreshLater());
    }

    IEnumerator RefreshLater() { yield return null; RefreshInput(); }

    public void RefreshInput()
    {
        if (Wash == null) return;
        Wash.InputEnabled = Wash.Active && Hud.Visible && !OverlayOpen;
    }
}
