using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace PirilHali
{
    // Uygulamanin giris noktasi. Sahne kurulumu gerektirmez: her sey koddan olusturulur.
    public class PHApp : MonoBehaviour
    {
        public const string PrivacyUrl = "https://dsco-studio.github.io/dedemindeposu/privacy.html";
        // v2.0 Piril Hali kazanma odulu: normal / zor / cok zor + kalan su bonusu (her %5 icin 2 jeton, en fazla 20)
        public static readonly int[] TierReward = { 35, 50, 70 };
        public const int PerWater5 = 2, WaterBonusCap = 20;
        public static int WaterBonus(float frac) => Mathf.Min(WaterBonusCap, Mathf.FloorToInt(frac * 20f) * PerWater5);
        public const int DailyBase = 25;
        // seri bonusu: gun sayisi x 5, en fazla +50
        public static int DailyBonus(int streak) => Mathf.Clamp(streak * 5, 0, 50);

        public static PHApp I { get; private set; }

        public PHBoard Board { get; private set; }
        public PHHud Hud { get; private set; }
        public RectTransform ModalRoot { get; private set; }
        public bool HomeOpen => home != null && home.IsOpen;

        Camera cam;
        Canvas canvas;
        CanvasScaler scaler;
        RectTransform canvasRt, safe;
        PHHome home;
        PHTutorial tutorial;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (I != null) return;
            if (PHDebugTour.ShotDir != null) { QualitySettings.vSyncCount = 0; Debug.Log("EKRAN_TURU: basladi"); }   // sanal ekran 0 Hz: vsync beklemesin
            var go = new GameObject("PirilHali");
            DontDestroyOnLoad(go);
            I = go.AddComponent<PHApp>();
#if UNITY_ANDROID && !UNITY_EDITOR
            I.StartCoroutine(I.OnAcilis());
#else
            I.Init();
#endif
        }

        // acilis sureleri (cihaz gunlugunde "ACILIS|adim|sn"): yavas telefonda hangi adimin uzadigini gosterir
        static void Sure(string adim)
        {
#if UNITY_ANDROID || UNITY_IOS
            Debug.Log("ACILIS|" + adim + "|" + Time.realtimeSinceStartup.ToString("F2", System.Globalization.CultureInfo.InvariantCulture));
#endif
        }

        bool hazir;          // oyun kuruldu mu (Android'de once acilis resmi cizilir)
#if UNITY_ANDROID && !UNITY_EDITOR
        // Android: motor acilir acilmaz yalniz acilis resmi cizilir (sistemin duragan resmiyle ayni kare, bkz. PHSplashSetup.AndroidResmi), oyun ondan sonra kurulur:
        // yukleme ve ilk golgelendirici derlemesi surerken ekranda bos/siyah kare kalmaz.
        System.Collections.IEnumerator OnAcilis()
        {
            if (UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline is UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset ra) ra.renderScale = .94f;      // ilk kare de ara dokudan cikar: renkler ilk andan dogru
            Sure("motor"); var k = Camera.main; if (k != null) k.cullingMask = 0;
            var spr = Resources.Load<Sprite>("Art/Acilis/acilis_tam"); GameObject g = null;
            if (spr != null)
            {
                g = new GameObject("OnAcilis", typeof(Canvas)); g.transform.SetParent(transform, false); var c = g.GetComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 30000;
                var r = new GameObject("Resim", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>(); r.transform.SetParent(g.transform, false); r.raycastTarget = false; r.texture = spr.texture;
                var rt = r.rectTransform; rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
                float a = Screen.width / (float)Mathf.Max(1, Screen.height), ta = spr.texture.width / (float)spr.texture.height;
                r.uvRect = a < ta ? new Rect(.5f - a / ta * .5f, 0, a / ta, 1) : new Rect(0, .5f - ta / a * .5f, 1, ta / a);
            }
            float bas = Time.realtimeSinceStartup; for (int i = 0; i < 8 || Time.realtimeSinceStartup - bas < .25f; i++) yield return null;      // resim gercekten ekrana gelsin, agir isler sonra ekran kartina gitsin
            Sure("resim"); Init(); Sure("kurulum");
            for (int i = 0; i < 6; i++) yield return null;      // oyunun kendi acilis kapagi yerine otursun
            if (g != null) Destroy(g);
        }
#endif

        void Init()
        {
            hazir = true;
            Application.targetFrameRate = PHDebugTour.ShotDir != null ? 20 : 60;
            if (PHDebugTour.VideoMode) { Application.targetFrameRate = -1; Time.captureFramerate = 30; }   // v2.0 tanitim videosu: sabit 30 kare/sn, rAF ile
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            PHSave.Load();

            if (PHDebugTour.ShotDir != null) Debug.Log("EKRAN_TURU: init kayit");
            SetupCamera();
            EnsureEventSystem();
            PHAudio.Create(transform);

            if (PHDebugTour.ShotDir != null) Debug.Log("EKRAN_TURU: init ses_fx");
            Board = PHBoard.Create(transform, cam);
            BuildCanvas();

            if (PHDebugTour.ShotDir != null) Debug.Log("EKRAN_TURU: init tahta_arayuz");
            Board.LevelWon += OnLevelWon;
            Board.WashDone += () => Hud.Final(true);
            Board.MovesRanOut += () => PHOutOfMoves.Show();          // v2.0: su bitti

            Board.LoadLevel(PHSave.level);
            Board.SetVisible(false);
            Board.InputLocked = true;
            if (PHDebugTour.ShotDir != null) Debug.Log("EKRAN_TURU: init bolum");
            Hud.SetVisible(false, false);
            home.Show(true);
            PHAudio.ApplyAmbience();
            StartCoroutine(PHAnim.Delay(1.5f, () => PHAchievements.Check()));   // onceki ilerlemeye gore kazanilmis rozetler
            if (PHDebugTour.ShotDir != null) Debug.Log("EKRAN_TURU: init ana_sayfa");
            PHStore.Init();                                                       // v1.3: "Reklamlari kaldir" satin almasi
            StartCoroutine(PHAnim.Delay(2.5f, () => PHAds.Init()));              // v1.3: onay penceresi acilis animasyonundan sonra
            Wake();
            StartCoroutine(BootCover());                                          // v2.0: logolu acilistan yumusak gecis
            if (PHDebugTour.ShotDir != null) { Debug.Log("EKRAN_TURU: init bitti"); StartCoroutine(PHDebugTour.Heartbeat()); }
            if (PHDebugTour.Wanted) StartCoroutine(PHDebugTour.Run());
            PHTest.Kur(); PHAkici.Kur(gameObject); if (PHDebugTour.VideoMode) StartCoroutine(PHDebugTour.VideoRun());       // v2.0: ?video=1 tanitim videosu            // v2.0 test: ?tasma=1 yazi tasmasi turu
        }

        // Acilis standardi (D&S oyunlarinin hepsinde ayni): sistemin acilis resmi oyunun ilk karesinde aynen durur (siyah/gri kare yok),
        // logo ust ortada belirir; sonra resim 0,45 sn'de solup hafifce buyurken logo ana sayfadaki yerine suzulur.
        System.Collections.IEnumerator BootCover()
        {
            var tex = Resources.Load<Sprite>("Art/Acilis/acilis_tam");
            if (tex == null) yield break;
            bool sakin = PHSave.reduceMotion; home.LogoDisarida = true;
            var kok = PHUI.Rect(canvasRt, "AcilisKapak"); PHUI.Stretch(kok);
            var kat = PHUI.Rect(kok, "Resim"); PHUI.Stretch(kat);
            var img = kat.gameObject.AddComponent<RawImage>(); img.texture = tex.texture; img.raycastTarget = true;      // gecis bitene kadar dokunma yok
            var grp = kat.gameObject.AddComponent<CanvasGroup>(); kok.SetAsLastSibling();
            void Kirp() { float a = canvasRt.rect.width / Mathf.Max(1f, canvasRt.rect.height), ta = (float)tex.texture.width / tex.texture.height; img.uvRect = a < ta ? new Rect(0.5f - a / ta * 0.5f, 0, a / ta, 1) : new Rect(0, 0.5f - ta / a * 0.5f, 1, ta / a); }
            int maske = cam.cullingMask; cam.cullingMask = 0;                                                               // ilk iki kare yalniz bu resim: 3B avlunun golgelendiricileri ilk kez derlenirken (Android) ekranda resim durur
            Kirp(); yield return null; Kirp(); yield return null; Kirp(); Sure("kapak"); cam.cullingMask = maske; yield return null; Kirp(); yield return null; Kirp(); Sure("sahne");            // ilk karede de dogru oranda; tuval olcegi ilk karelerde yerine oturdugu icin olculer her karede yeniden okunur
            // logo oyunun dilinde (acilis gorselinin kendisinde yazi yok)
            var b = home.Baslik; var lo = PHUI.Img(kok, "Logo", PHArt.Get(PHLoc.Idx == 0 ? "logo_tr" : "logo_en"), Color.white); lo.preserveAspect = true; lo.raycastTarget = false;
            var lr = lo.rectTransform; PHUI.Place(lr, new Vector2(0.5f, 0.5f), Vector2.zero, b.rect.size); lr.localScale = Vector3.zero;
            Vector2 Ev() => kok.InverseTransformPoint(b.TransformPoint(b.rect.center));                                      // ana sayfadaki yeri
            Vector2 Ust() => sakin ? Ev() : new Vector2(0, canvasRt.rect.height * 0.33f);                                    // acilistaki yeri: ustten %17
            float Boy() => sakin ? 1f : Mathf.Min(canvasRt.rect.width, canvasRt.rect.height * 0.5625f) * 0.66f / b.rect.width;
            float Adim() => Mathf.Min(PHTime.Dt, 1f / 30f);                                                                  // yukleme takilsa da gecis atlanmaz
            if (sakin) lr.localRotation = b.localRotation;
            for (float t = 0; t < 0.45f; t += Adim())
            {
                float u = t / 0.45f; lr.anchoredPosition = Ust(); lr.localScale = Vector3.one * Boy() * (sakin ? 1f : Mathf.LerpUnclamped(0.55f, 1f, PHAnim.OutBack(u, 1.6f))); lo.color = new Color(1, 1, 1, Mathf.Clamp01(u * (sakin ? 1f : 4f)));
                yield return null;
            }
            lo.color = Color.white;
            for (float t = 0; t < 0.5f; t += Adim()) { lr.anchoredPosition = Ust(); lr.localScale = Vector3.one * Boy(); yield return null; }
            if (HomeOpen) home.Show(true);                                           // dugmeler resim solarken yerlerine gelir
            for (float t = 0; t < 0.45f; t += Adim())
            {
                float u = t / 0.45f, e = PHAnim.InOutCubic(u); grp.alpha = 1f - Mathf.SmoothStep(0f, 1f, u);
                if (!sakin) { kat.localScale = Vector3.one * (1f + 0.05f * u); lr.anchoredPosition = Vector2.Lerp(Ust(), Ev(), e); lr.localScale = Vector3.one * Mathf.Lerp(Boy(), 1f, e); lr.localRotation = Quaternion.Slerp(Quaternion.identity, b.localRotation, e); }
                yield return null;
            }
            home.LogoDisarida = false; Destroy(kok.gameObject);
            Sure("ana sayfa");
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
            cam.clearFlags = CameraClearFlags.SolidColor;           // 3.0: bakis ve isik PHDunya'da
        }

        static void EnsureEventSystem()
        {
            if (FindAnyObjectByType<EventSystem>() != null) return;
            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            go.AddComponent<InputSystemUIInputModule>();
            DontDestroyOnLoad(go);
        }

        void BuildCanvas()
        {
            PHSutun.Yonler();                                         // iPad: dort yon
            var go = new GameObject("Arayuz", typeof(RectTransform));
            go.transform.SetParent(transform, false);
            canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            UpdateScalerMatch();
            go.AddComponent<GraphicRaycaster>();
            canvasRt = PHSutun.Kur((RectTransform)go.transform);      // genis pencerede butun arayuz ortadaki sutunda kalir

            // (v2.0: tahta parmagi kendisi okur; arayuz ustundeyse surtme baslamaz)
            safe = PHUI.Rect(canvasRt, "GuvenliAlan");
            PHUI.Stretch(safe);
            safe.gameObject.AddComponent<PHSafeArea>();

            Hud = PHHud.Create(safe, Board);
            home = PHHome.Create(canvasRt, safe);

            ModalRoot = PHUI.Rect(canvasRt, "Pencereler");
            PHUI.Stretch(ModalRoot);
            PHToast.Create(canvasRt);
            PHAchBanner.Create(canvasRt);
        }

        void UpdateScalerMatch()
        {
            // uzun telefonlarda genislige, tablet gibi genis ekranlarda yukseklige uy
            float aspect = (float)Screen.width / Mathf.Max(1, Screen.height);
            scaler.matchWidthOrHeight = aspect > 0.6f ? 1f : 0f;
        }

        int lastW, lastH;

        // ---------------- v1.2: pil / kare hizi ----------------
        // Oyunda dokunmadan 30 sn (menude 20 sn) gecince 30 fps'e iner, dokununca hemen 60'a doner.
        // 90 sn hic dokunulmazsa ekranin kendiliginden kararmasina izin verilir.
        static float lastActive;
        static bool VideoRec => PHDebugTour.VideoMode;
        int curFps = -1, curSleep = -99;
        float playAcc;
        public static void Wake() => lastActive = PHTime.T;

        void PowerTick()
        {
            var ptr = UnityEngine.InputSystem.Pointer.current;
            if (ptr != null && ptr.press.isPressed) lastActive = PHTime.T;
            float idle = PHTime.T - lastActive;
            bool menu = HomeOpen || ModalCount() > 0;
            int fps = idle < (menu ? 20f : 30f) ? 60 : 30;        // 3.0: ana sayfa da canli (3B), hemen yavaslamasin
            // video kaydinda kare hizina dokunma: targetFrameRate>0 olunca WebGL dongusu setTimeout'a gecip rAF disinda da kare uretir
            // (video 2 kat hizli gorunuyordu)
            if (fps != curFps && !VideoRec) { curFps = fps; Application.targetFrameRate = fps == 60 && Application.platform == RuntimePlatform.WebGLPlayer ? -1 : fps; }     // tarayicida 60 = rAF (setTimeout titretiyordu)
            int sleep = idle > 90f ? SleepTimeout.SystemSetting : SleepTimeout.NeverSleep;
            if (sleep != curSleep) { curSleep = sleep; Screen.sleepTimeout = sleep; }
            // istatistik: oyunda gecen sure (ana sayfa haric, bosta 60 sn'den fazlasi sayilmaz)
            if (!HomeOpen && idle < 60f)
            {
                playAcc += PHTime.Dt;
                if (playAcc >= 1f) { int s = (int)playAcc; PHSave.stSeconds += s; playAcc -= s; }
            }
        }

        void Update()
        {
            if (!hazir) return;
            PowerTick();
#if UNITY_ANDROID && !UNITY_EDITOR
            // Android geri tusu: acik pencere varsa kapat, oyundaysan ana sayfa, ana sayfadaysan uygulamayi arka plana al
            if (PHGeriTusu.Al()) OnBack();
#endif
            if (Screen.width != lastW || Screen.height != lastH)
            {
                lastW = Screen.width; lastH = Screen.height;
                UpdateScalerMatch();
            }
#if UNITY_EDITOR
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null && kb.f8Key.wasPressedThisFrame) DumpScene();
            if (kb != null && kb.f2Key.wasPressedThisFrame && !HomeOpen) Board.DebugWin();
            if (kb != null && kb.homeKey.wasPressedThisFrame) { PHAudio.DebugNextTrack(); Debug.Log("Piril Hali muzik: " + PHAudio.NowPlaying); }
            // End: bolumu kendisi oynar (ipucu yolunu izler)
            if (kb != null && kb.endKey.wasPressedThisFrame && !HomeOpen) Board.DebugAutoSolve();
            // F9: suyu bitir (su bitti penceresi)
            if (kb != null && kb.f9Key.wasPressedThisFrame && !HomeOpen) Board.DebugEmptyWater();
            if (kb != null && kb.f1Key.wasPressedThisFrame)
            {
                PHSave.coins += 100; PHSave.Save();
                Hud.AnimateCoinsTo(PHSave.coins);
                home.Refresh();
                PHToast.Show("+100 jeton (test)", 1f);
            }
            if (kb != null && kb.nKey.wasPressedThisFrame) { PHSave.noAds = !PHSave.noAds; PHSave.Save(); PHToast.Show("noAds = " + PHSave.noAds, 1.5f); }
            if (kb != null && kb.f10Key.wasPressedThisFrame)
            {
                if (PHSave.dailyLast == PHSave.Today) { PHSave.dailyLast = PHSave.Yesterday; PHSave.dailyStreak = Mathf.Max(0, PHSave.dailyStreak - 1); }
                PHSave.Save(); home.Refresh(); PHToast.Show("Günün halısı sıfırlandı (test)", 1f);
            }
            // F5 sonraki bolum, F3-F7/PageUp/PageDown: mekanik tanitim bolumleri
            int jump = 0;
            if (kb != null && kb.f5Key.wasPressedThisFrame) jump = Board.LevelNumber + 1;
            if (kb != null && kb.f3Key.wasPressedThisFrame) jump = 6;
            if (kb != null && kb.f4Key.wasPressedThisFrame) jump = 41;
            if (kb != null && kb.f6Key.wasPressedThisFrame) jump = 101;
            if (kb != null && kb.f7Key.wasPressedThisFrame) jump = 161;
            if (kb != null && kb.pageUpKey.wasPressedThisFrame) jump = 201;
            if (kb != null && kb.pageDownKey.wasPressedThisFrame) jump = 251;
            if (jump > 0)
            {
                PHSave.level = Mathf.Max(PHSave.level, jump); PHSave.Save();
                if (tutorial != null) { Board.TutorialMode = false; Destroy(tutorial.gameObject); }
                foreach (var m in ModalRoot.GetComponentsInChildren<PHModal>()) Destroy(m.gameObject);
                if (HomeOpen) home.Hide();
                Hud.SetVisible(true);
                Board.LoadLevel(jump);
                Board.InputLocked = false;
                OnLevelStarted();
            }
#endif
        }

#if UNITY_EDITOR
        // gelistirme: sahnedeki sprite'larin durumunu dosyaya yazar
        void DumpScene()
        {
            var sb = new System.Text.StringBuilder();
            foreach (var sr in Board.GetComponentsInChildren<SpriteRenderer>(true))
            {
                var t = sr.transform;
                string path = t.name;
                for (var p = t.parent; p != null && p != Board.transform; p = p.parent) path = p.name + "/" + path;
                var sg = sr.GetComponentInParent<UnityEngine.Rendering.SortingGroup>();
                sb.AppendLine(path + " en=" + sr.enabled + "/" + sr.gameObject.activeInHierarchy + " spr=" + (sr.sprite ? sr.sprite.name : "-") +
                              " col=" + sr.color + " ord=" + sr.sortingOrder + " grp=" + (sg ? sg.sortingOrder.ToString() : "-") +
                              " mask=" + sr.maskInteraction + " pos=" + t.position + " lscale=" + t.lossyScale + " mat=" + (sr.sharedMaterial ? sr.sharedMaterial.name : "-"));
            }
            System.IO.Directory.CreateDirectory("Screenshots");
            System.IO.File.WriteAllText("Screenshots/dump.txt", sb.ToString());
            Debug.Log("Piril Hali: dump yazildi");
        }
#endif

#if UNITY_ANDROID || UNITY_EDITOR
        float geriZamani = -9f;      // ana sayfada geri tusuna son basis
#endif
        void OnBack()
        {
            var modals = ModalRoot.GetComponentsInChildren<PHModal>();
            if (modals.Length > 0)
            {
                var top = modals[modals.Length - 1];
                if (top.BackClosable) top.Close(); else if (top.Geri != null) { var g = top.Geri; top.Geri = null; top.Close(g); }
                return;
            }
            if (!HomeOpen) { ShowHome(); return; }
#if UNITY_ANDROID || UNITY_EDITOR
            // yanlislikla cikilmasin: ilk basista sorar, 2,5 sn icinde ikinci basista oyun arkaya gecer
            if (Time.unscaledTime - geriZamani > 2.5f) { geriZamani = Time.unscaledTime; PHToast.Show(PHLoc.T("back.again"), 2f); return; }
            geriZamani = -9f;
#endif
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (var up = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var act = up.GetStatic<AndroidJavaObject>("currentActivity"))
                    act.Call<bool>("moveTaskToBack", true);
            }
            catch (System.Exception) { }
#endif
        }

        public int ModalCount() => ModalRoot == null ? 0 : ModalRoot.GetComponentsInChildren<PHModal>().Length;

        // ---------------- akis ----------------

        public void Play()
        {
            PHAudio.SetMusic(1 + PHSave.level % 2);   // iki oyun parcasi bolum bolum degisir
            home.Hide();
            Hud.SetVisible(true);
            Board.LoadLevel(PHSave.level);       // hali dusme animasyonuyla gelir
            Board.InputLocked = false;
            OnLevelStarted();
        }

        // gunun cayi: ilerlemeyi (PHSave.level) degistirmez
        public void PlayDaily()
        {
            PHAudio.SetGameMusic(true);
            home.Hide();
            Hud.SetVisible(true);
            Board.LoadDaily(PHLevels.GetDaily(PHSave.Today));
            Board.InputLocked = false;
            OnLevelStarted();
        }

        public void ShowHome()
        {
            PHOlay.BolumBitti(false, Board.Strokes, 0, Board.UsedBoosters, Board.OutOfWater ? "moves" : "quit");
            if (tutorial != null) Destroy(tutorial.gameObject);
            Board.TutorialMode = false;
            PHAudio.SetGameMusic(false);
            Board.InputLocked = true;
            Hud.SetVisible(false);
            Board.LoadLevel(PHSave.level);
            Board.SetVisible(false);
            Board.InputLocked = true;
            home.Show(true);
            Wake();
        }

        public void RestartLevel()
        {
            PHOlay.BolumBitti(false, Board.Strokes, 0, Board.UsedBoosters, Board.OutOfWater ? "moves" : "restart");
            if (tutorial != null) Destroy(tutorial.gameObject);
            Board.Restart();
            Board.InputLocked = false;
            OnLevelStarted();
        }

        int hikayeBolum;
        void OnLevelStarted()
        {
            // ogretici yalniz 1. bolumde
            if (tutorial != null && (Board.LevelNumber != 1 || Board.IsDaily)) { Board.TutorialMode = false; Destroy(tutorial.gameObject); tutorial = null; }
            var d = Board.Def;
            PHOlay.BolumBasla(Board.LevelNumber, Board.IsDaily ? "daily" : Board.LevelNumber > PHLevels.Count ? "master" : Board.LevelNumber < PHSave.level ? "replay" : "normal");
            if (Board.LevelNumber == 1 && !Board.IsDaily && (PHSave.tutorialDone & (1 << 21)) == 0)
            {
                tutorial = PHTutorial.Run(safe, Board, cam);
                return;
            }
            // yeni mekanik: Pamuk anlatir, sonra hali uzerinde gosterir
            if (d.intro >= 1 && (PHSave.tutorialDone & (1 << d.intro)) == 0)
            {
                int m = d.intro;
                Board.InputLocked = true;
                PHIntroCard.Show(m, () => { PHSave.tutorialDone |= 1 << m; PHSave.Save(); Board.InputLocked = false; Board.Coach(m); });
                return;
            }
            // su deposu: ilk kez 2. bolumde kisa aciklama
            if (Board.LevelNumber >= 2 && (PHSave.tutorialDone & (1 << 20)) == 0)
            {
                Board.InputLocked = true;
                PHIntroCard.Show(PHIntroCard.Water, () => { PHSave.tutorialDone |= 1 << 20; PHSave.Save(); Board.InputLocked = false; });
                return;
            }
            // 2.1.1: hikayeli hali: musteri halisini anlatir (bolum gecilene kadar oturumda bir kez)
            if (d.story >= 0 && Board.LevelNumber == PHSave.level && hikayeBolum != Board.LevelNumber)
            {
                hikayeBolum = Board.LevelNumber;
                Board.InputLocked = true;
                PHStoryCard.Show(d, () => Board.InputLocked = false);
            }
        }

        void OnLevelWon()
        {
            if (Board.IsDaily) { OnDailyWon(); return; }
            int n = Board.LevelNumber;
            bool replay = n < PHSave.level && n <= PHLevels.Count;
            bool hard = PHLevels.IsHard(Board.Def);
            int stars = PHLevels.StarsFor(Board.WaterFrac, false);
            PHOlay.BolumBitti(true, Board.Strokes, stars, Board.UsedBoosters);
            if (PHWeekRug.AddStars(stars)) PHToast.Show(PHLoc2.T("wr.ready"), 2.4f);
            int reward, bonus;
            if (replay)
            {
                int gained = Mathf.Max(0, stars - PHSave.StarsOf(n));
                reward = gained * 5;
                bonus = 0;
            }
            else
            {
                reward = TierReward[Board.Def.story >= 0 ? 1 : PHLevels.TierOf(Board.Def)];   // hikayeli hali zor bolum kadar kazandirir
                bonus = WaterBonus(Board.WaterFrac);
                if (!Board.UsedBoosters) { PHSave.streak++; PHSave.bestStreak = Mathf.Max(PHSave.bestStreak, PHSave.streak); }
                else PHSave.streak = 0;
                PHSave.level = Mathf.Max(PHSave.level, n + 1);
            }
            PHSave.coins += reward + bonus;
            int purse = !replay && n % PHJourney.PurseEvery == 0 ? PHJourney.PurseCoins : 0;
            PHSave.coins += purse;
            PHSave.SetStars(n, stars);
            PHSave.levelsPlayed++;
            PHSave.stCarpets++;
            PHSave.stStubborn += Board.C.StubTotal;
            if (n == 1) PHSave.tutorialDone |= 1 << 21;
            if (stars >= 3) PHSave.stPerfect++;
            int albumNew = PHAlbum.Collect(Board.Def.carpet);
            PHSave.Save();
            Wake();
            if (tutorial != null) { Board.TutorialMode = false; Destroy(tutorial.gameObject); }
            var unlocked = replay ? null : PHCollection.UnlockedAt(n);
            int mile = !replay && (n == 100 || n == 240 || n == PHLevels.Count) && (PHSave.milestones & MileBit(n)) == 0 ? n : 0;
            int next = replay && n + 1 < PHSave.level ? n + 1 : PHSave.level;
            PHWin.Show(n, hard, reward, bonus, PHSave.streak, stars, () =>
            {
                System.Action go0 = () => { Hud.Final(false); Board.NextLevel(next, () =>
                {
                    PHAudio.SetMusic(1 + next % 2);
                    Board.InputLocked = false;
                    Hud.Refresh();
                    OnLevelStarted();
                    if (unlocked != null) PHToast.Show(PHLoc2.F("shopd.unlocked", unlocked.DisplayName), 2.4f);
                    PHAchievements.Check();
                    MaybeAskReview(n, replay);
                }); };
                System.Action go = () => PHAds.AfterLevel(n, go0);
                System.Action withBook0 = albumNew >= 0 ? () => PHBookCard.Show(albumNew, go) : go;
                int stop = replay ? -1 : PHJourney.ClaimReached();
                System.Action withBook = stop >= 0 ? () => PHStopCard.Show(stop, () => { Hud.AnimateCoinsTo(PHSave.coins); withBook0(); }) : withBook0;
                if (purse > 0) PHToast.Show(PHLoc2.F("purse", purse), 1.8f);
                if (mile > 0) PHMilestone.Show(mile, withBook);
                else withBook();
            }, mile > 0 ? (System.Action)null : () => { Hud.Final(false); ShowHome(); PHAchievements.Check(); });
        }

        public static int MileBit(int n) => n == 100 ? 1 : n == 240 ? 2 : 4;
        public static int MileReward(int n) => n == 100 ? 500 : n == 240 ? 1000 : 2500;

        // magaza puan istegi: 8., 25. ve 80. bolumden sonra birer kez (Apple yilda en fazla 3 kez gosterir)
        void MaybeAskReview(int n, bool replay)
        {
            if (replay) return;
            int bit = n == 8 ? 4 : n == 25 ? 8 : n == 80 ? 16 : 0;      // 2.1: eskiden 20/60; cogu oyuncu oraya gelmeden birakiyordu
            if (bit == 0 || (PHSave.rated & bit) != 0) return;
            PHSave.rated |= bit;
            PHSave.Save();
            StartCoroutine(PHAnim.Delay(1.2f, () => PHOlay.PuanIste(n)));   // iOS: StoreKit, Android: Google Play penceresi
        }

        // bolum haritasindan secilen bolum (bitmis bolum = tekrar oynama)
        public void PlayLevel(int n)
        {
            PHAudio.SetMusic(1 + n % 2);
            home.Hide();
            Hud.SetVisible(true);
            Board.LoadLevel(n);
            Board.InputLocked = false;
            OnLevelStarted();
        }

        public void OpenMap()
        {
            if (ModalCount() > 0) return;
            PHJourneyMap.Show();            // v2.0: cay yolculugu (duraga dokununca bolumleri acilir)
        }

        public void OpenBook()
        {
            if (ModalCount() > 0) return;
            PHBookPanel.Show();
        }

        public void OpenAchievements()
        {
            if (ModalCount() > 0) return;
            PHAchPanel.Show();
        }

        void OnDailyWon()
        {
            PHOlay.BolumBitti(true, Board.Strokes, 0, Board.UsedBoosters);
            if (PHWeekRug.AddStars(3)) PHToast.Show(PHLoc2.T("wr.ready"), 2.4f);
            int reward = 0, bonus = 0;
            int today = PHSave.Today;
            if (PHSave.dailyLast != today)          // gunde bir kez odul
            {
                PHSave.dailyStreak = PHSave.dailyLast == PHSave.Yesterday ? PHSave.dailyStreak + 1 : 1;
                PHSave.dailyLast = today;
                PHSave.dailyBest = Mathf.Max(PHSave.dailyBest, PHSave.dailyStreak);
                reward = DailyBase;
                bonus = DailyBonus(PHSave.dailyStreak);
                PHSave.coins += reward + bonus;
                PHSave.stDaily++;
            }
            PHSave.levelsPlayed++;
            PHSave.stCarpets++;
            PHSave.Save();
            Wake();
            PHPush.Reschedule();
            PHDailyWin.Show(reward, bonus, PHSave.dailyStreak, () => { ShowHome(); PHAchievements.Check(); PHPush.AskOnce(); });
        }

        // ne: neye harcandi (olay kaydi icin)
        public bool Spend(int price, string ne = "")
        {
            if (PHSave.coins < price)
            {
                PHToast.Show(PHLoc.T("buy.short"));
                PHAudio.Error();
                if (FindAnyObjectByType<PHShop>() == null) PHShop.Show();   // v2.0: seker yetmezse Carsi acilir (Lokum gibi)
                return false;
            }
            PHSave.coins -= price;
            PHSave.Save();
            PHOlay.Harcadi(price, ne);
            Hud.AnimateCoinsTo(PHSave.coins);
            home.Refresh();
            return true;
        }

        public void OpenCollection()
        {
            if (ModalCount() > 0) return;
            PHCollectionPanel.Show();
        }

        public void RefreshHome() => home.Refresh();

        // "Reklamlari kaldir" teklifi (her 4. gecis reklamindan sonra ve Ayarlar'dan)
        // acik pencere kapanirken cagrilabilir (ayarlar, kazanma karti): once kapanmasini bekle
        public void OfferNoAds() => StartCoroutine(OfferNoAdsCo());

        System.Collections.IEnumerator OfferNoAdsCo()
        {
            float t = 0;
            while (ModalCount() > 0 && t < 2f) { t += PHTime.Dt; yield return null; }
            if (PHSave.noAds || ModalCount() > 0) yield break;
            string price = PHStore.NoAdsPrice;
            string body = PHLoc.T("iap.noadsB") + (string.IsNullOrEmpty(price) ? "" : "\n" + price);
            PHAsk.Show(PHLoc.T("iap.noads"), body, PHLoc.T("iap.buy"), () => PHStore.BuyNoAds(ok => { Hud.Refresh(); home.Refresh(); }));
        }

        public void OpenSettings(bool fromGame)
        {
            if (ModalCount() > 0) return;
            PHSettings.Show(fromGame);
        }

        public void OnLanguageChanged()
        {
            var tut = FindAnyObjectByType<PHTutorial>();
            if (tut != null) tut.RefreshLanguage();
            Hud.RefreshTexts();
            home.Refresh();
        }

        public void ResetProgress()
        {
            PHSave.ResetProgress();
            PHSave.Load(false);
            ShowHome();
            Hud.Refresh();
            home.Refresh();
            PHAudio.ApplyAmbience();
        }

        void OnApplicationPause(bool paused)
        {
            if (!hazir) return;                        // kayit daha okunmadi: uzerine yazma
            AudioListener.pause = paused;              // arka planda ses tamamen durur
            if (!paused) { Wake(); return; }
            PHSave.Save();
            PHSave.PushCloud();
            PHPush.Reschedule();
        }

        void OnApplicationQuit()
        {
            if (!hazir) return;
            PHSave.Save();
            PHSave.PushCloud();
            PHPush.Reschedule();
        }
    }
}
