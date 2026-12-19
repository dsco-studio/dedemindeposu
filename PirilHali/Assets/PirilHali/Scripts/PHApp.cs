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
        public const int RewardBase = 10, RewardHard = 10, RewardNoUndo = 5;   // v1.x (artik kullanilmiyor)
        // v2.0 kazanma odulu: normal / zor / cok zor + kalan hamle basina 5 (en fazla 8 hamle)
        public static readonly int[] TierReward = { 35, 50, 70 };   // 19.12: hamle bonusu kisildi, temel odul biraz artti
        public const int PerMoveLeft = 2, MovesBonusCap = 10;   // 19.12: bonus fazlaydi (en cok 40 -> 20)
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
        bool brewedToastShown;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (I != null) return;
            if (PHDebugTour.ShotDir != null) { QualitySettings.vSyncCount = 0; Debug.Log("EKRAN_TURU: basladi"); }   // sanal ekran 0 Hz: vsync beklemesin
            var go = new GameObject("PirilHali");
            DontDestroyOnLoad(go);
            I = go.AddComponent<PHApp>();
            I.Init();
        }

        void Init()
        {
            Application.targetFrameRate = PHDebugTour.ShotDir != null ? 20 : 60;
            if (PHDebugTour.VideoMode) { Application.targetFrameRate = -1; Time.captureFramerate = 30; }   // v2.0 tanitim videosu: sabit 30 kare/sn, rAF ile
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            PHSave.Load();

            if (PHDebugTour.ShotDir != null) Debug.Log("EKRAN_TURU: init kayit");
            SetupCamera();
            EnsureEventSystem();
            PHAudio.Create(transform);
            PHFx.Create(transform);

            if (PHDebugTour.ShotDir != null) Debug.Log("EKRAN_TURU: init ses_fx");
            Board = PHBoard.Create(transform, cam);
            BuildCanvas();

            if (PHDebugTour.ShotDir != null) Debug.Log("EKRAN_TURU: init tahta_arayuz");
            Board.LevelWon += OnLevelWon;
            Board.MovesRanOut += () => PHOutOfMoves.Show();          // v2.0: hamle siniri
            Board.Brewed += OnBrewed;
            Board.ComboHit += (c, p) =>
            {
                PHCombo.Show(c, p, cam);
                if (c >= 3) { PHSave.combo3++; PHSave.Save(); PHAchievements.Check(); }
            };
            Board.SugarMelted += k => { PHSave.sugarMelted += k; PHSave.Save(); PHAchievements.Check(); };
            Board.LidOpened += () => { PHSave.lidsOpened++; PHSave.Save(); PHAchievements.Check(); };

            Board.LoadLevel(PHSave.level);
            Board.SetGlassesVisible(false);
            Board.InputLocked = true;
            if (PHDebugTour.ShotDir != null) Debug.Log("EKRAN_TURU: init bolum");
            Hud.SetVisible(false, false);
            home.Show(true);
            PHAudio.ApplyAmbience();
            StartCoroutine(PHAnim.Delay(1.5f, () => PHAchievements.Check()));   // onceki ilerlemeye gore kazanilmis rozetler
            StartCoroutine(PHGameCenter.Authenticate());                          // v1.2: Game Center (yalnizca iOS)
            if (PHDebugTour.ShotDir != null) Debug.Log("EKRAN_TURU: init ana_sayfa");
            PHStore.Init();                                                       // v1.3: "Reklamlari kaldir" satin almasi
            StartCoroutine(PHAnim.Delay(2.5f, () => PHAds.Init()));              // v1.3: onay penceresi acilis animasyonundan sonra
            Wake();
            StartCoroutine(BootCover());                                          // v2.0: logolu acilistan yumusak gecis
            if (PHDebugTour.ShotDir != null) { Debug.Log("EKRAN_TURU: init bitti"); StartCoroutine(PHDebugTour.Heartbeat()); }
            if (PHDebugTour.Wanted) StartCoroutine(PHDebugTour.Run());
            if (PHDebugTour.VideoMode) StartCoroutine(PHDebugTour.VideoRun());       // v2.0: ?video=1 tanitim videosu            // v2.0 test: ?tasma=1 yazi tasmasi turu
        }

        // Acilis ekraninin (Unity splash) aynisi: logolu cini zemin. Oyun ilk karede bununla baslar, sonra ana sayfaya
        // yumusakca gecer; boylece splash bitince siyah kare ya da logosuz zemin gorunmez. (Lokum Ustasi ile ayni.)
        System.Collections.IEnumerator BootCover()
        {
            var tex = Resources.Load<Sprite>("Art/Acilis/acilis_tam");
            if (tex == null) yield break;
            var rt = PHUI.Rect(canvasRt, "AcilisKapak");
            PHUI.Stretch(rt);
            var img = rt.gameObject.AddComponent<RawImage>();
            img.texture = tex.texture;
            img.raycastTarget = true;                                                // gecis bitene kadar dokunma yok
            var grp = rt.gameObject.AddComponent<CanvasGroup>();
            rt.SetAsLastSibling();
            yield return null;
            float a = canvasRt.rect.width / Mathf.Max(1f, canvasRt.rect.height), ta = (float)tex.texture.width / tex.texture.height;
            img.uvRect = a < ta ? new Rect(0.5f - a / ta * 0.5f, 0, a / ta, 1) : new Rect(0, 0.5f - ta / a * 0.5f, 1, ta / a);
            yield return new WaitForSecondsRealtime(0.45f);
            for (float t = 0; t < 0.6f; t += Time.unscaledDeltaTime)
            {
                grp.alpha = 1f - Mathf.SmoothStep(0f, 1f, t / 0.6f);
                yield return null;
            }
            Destroy(rt.gameObject);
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
            cam.backgroundColor = new Color(0.16f, 0.22f, 0.15f);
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
            canvasRt = (RectTransform)go.transform;

            // tahtaya dokunma alani (en altta: butonlar onu ezer)
            var tapRt = PHUI.Rect(canvasRt, "DokunmaAlani");
            PHUI.Stretch(tapRt);
            tapRt.gameObject.AddComponent<CanvasRenderer>();
            var tap = tapRt.gameObject.AddComponent<PHTapArea>();
            tap.color = new Color(0, 0, 0, 0);
            tap.OnTap = p => Board.OnTap(p);

            safe = PHUI.Rect(canvasRt, "GuvenliAlan");
            PHUI.Stretch(safe);
            safe.gameObject.AddComponent<PHSafeArea>();

            Hud = PHHud.Create(safe, Board);
            home = PHHome.Create(canvasRt, safe);

            PHCombo.Init(canvasRt);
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
        // Oyunda dokunmadan 20 sn (menude 4 sn) gecince 30 fps'e iner, dokununca hemen 60'a doner.
        // 90 sn hic dokunulmazsa ekranin kendiliginden kararmasina izin verilir.
        static float lastActive;
        int curFps = -1, curSleep = -99;
        float playAcc;
        public static void Wake() => lastActive = Time.unscaledTime;

        void PowerTick()
        {
            var ptr = UnityEngine.InputSystem.Pointer.current;
            if (ptr != null && ptr.press.isPressed) lastActive = Time.unscaledTime;
            float idle = Time.unscaledTime - lastActive;
            bool menu = HomeOpen || ModalCount() > 0;
            int fps = idle < (menu ? 4f : 20f) ? 60 : 30;
            if (fps != curFps) { curFps = fps; Application.targetFrameRate = fps; }
            int sleep = idle > 90f ? SleepTimeout.SystemSetting : SleepTimeout.NeverSleep;
            if (sleep != curSleep) { curSleep = sleep; Screen.sleepTimeout = sleep; }
            // istatistik: oyunda gecen sure (ana sayfa haric, bosta 60 sn'den fazlasi sayilmaz)
            if (!HomeOpen && idle < 60f)
            {
                playAcc += Time.unscaledDeltaTime;
                if (playAcc >= 1f) { int s = (int)playAcc; PHSave.stSeconds += s; playAcc -= s; }
            }
        }

        void Update()
        {
            PowerTick();
#if UNITY_ANDROID && !UNITY_EDITOR
            // Android geri tusu: acik pencere varsa kapat, oyundaysan ana sayfa, ana sayfadaysan uygulamayi arka plana al
            var kbA = UnityEngine.InputSystem.Keyboard.current;
            if (kbA != null && kbA.escapeKey.wasPressedThisFrame) OnBack();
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
            // C: yonlendirmeyi (seker/kapak) yeniden goster
            if (kb != null && kb.cKey.wasPressedThisFrame && !HomeOpen)
                Board.Coach(PHLevels.HasTimers(Board.Def) ? PHIntroCard.Timer : PHLevels.HasLids(Board.Def) ? PHIntroCard.Lid : PHIntroCard.Sugar);
            // Home: siradaki muzik parcasina gec
            if (kb != null && kb.homeKey.wasPressedThisFrame) { PHAudio.DebugNextTrack(); Debug.Log("Piril Hali muzik: " + PHAudio.NowPlaying); }
            // End: cozucu bolumu kendisi oynar (mekanikleri uctan uca denemek icin)
            if (kb != null && kb.endKey.wasPressedThisFrame && !HomeOpen) Board.DebugAutoSolve();
            // F1: +100 seker (ozellikleri denemek icin)
            if (kb != null && kb.f1Key.wasPressedThisFrame)
            {
                PHSave.coins += 100; PHSave.Save();
                Hud.AnimateCoinsTo(PHSave.coins);
                home.Refresh();
                PHToast.Show("+100 şeker (test)", 1f);
            }
            // gelistirme kisayollari: F5 sonraki bolum, F6 bolum 16, F7 bolum 31, F4 bolum 100
            int jump = 0;
            if (kb != null && kb.tKey.wasPressedThisFrame) jump = 126;
            // Y (gecici): 7 Ara 21:50'de editorde silinen test kaydinin bilinen kismini geri yukler
            if (kb != null && kb.yKey.wasPressedThisFrame)
            {
                PHSave.level = 107; PHSave.coins = 900; PHSave.owned = "g_gold,s_iznik,d_teapot";
                PHSave.selGlass = "g_gold"; PHSave.selSaucer = "s_iznik"; PHSave.selDecor = "d_teapot";
                PHSave.tutorialDone = 31; PHSave.dailyLast = PHSave.Today; PHSave.dailyStreak = 1; PHSave.dailyBest = Mathf.Max(1, PHSave.dailyBest);
                PHSave.bookSeen = 1; PHSave.stars = "";
                PHSave.Save();
                PHToast.Show("Test kaydı geri yüklendi (Bölüm 107)", 2f);
                ShowHome();
                PHAchievements.Check();
            }   // v1.2: T = Bolum 126 (demlenen bardak tanitimi)
            if (kb != null && kb.f5Key.wasPressedThisFrame) jump = Board.LevelNumber + 1;
            if (kb != null && kb.f6Key.wasPressedThisFrame) jump = 16;
            if (kb != null && kb.f7Key.wasPressedThisFrame) jump = 31;
            if (kb != null && kb.pageUpKey.wasPressedThisFrame) jump = 61;       // seker kupu
            if (kb != null && kb.pageDownKey.wasPressedThisFrame) jump = 101;    // kapakli bardak
            if (kb != null && kb.f4Key.wasPressedThisFrame) jump = 100;
            if (kb != null && kb.f3Key.wasPressedThisFrame) jump = 151;              // usta modu
            if (kb != null && kb.f9Key.wasPressedThisFrame && !HomeOpen) Board.DebugStuck();
            // N: "Reklamlari kaldir" satin alimini ac/kapat (yalnizca test)
            if (kb != null && kb.nKey.wasPressedThisFrame)
            {
                PHSave.noAds = !PHSave.noAds;
                PHSave.Save();
                PHToast.Show("noAds = " + PHSave.noAds, 1.5f);
            }
            // F12: kombo yazilarini dene (Guzel / Harika / Ustalik)
            if (kb != null && kb.f12Key.wasPressedThisFrame && !HomeOpen) Board.DebugCombo();
            // F10: gunun cayini yeniden oynanabilir yap · F11: dunu oynamis gibi 6 gunluk seri
            if (kb != null && kb.f10Key.wasPressedThisFrame)
            {
                if (PHSave.dailyLast == PHSave.Today) { PHSave.dailyLast = PHSave.Yesterday; PHSave.dailyStreak = Mathf.Max(0, PHSave.dailyStreak - 1); }
                PHSave.Save(); home.Refresh(); PHToast.Show("Günün çayı sıfırlandı (test)", 1f);
            }
            if (kb != null && kb.f11Key.wasPressedThisFrame)
            {
                PHSave.dailyLast = PHSave.Yesterday; PHSave.dailyStreak = 6; PHSave.dailyBest = Mathf.Max(PHSave.dailyBest, 6);
                PHSave.Save(); home.Refresh(); PHToast.Show("Seri: dün, 6 gün (test)", 1f);
            }
            if (jump > 0)
            {
                PHSave.level = jump; PHSave.Save();
                if (tutorial != null) { Board.TapFilter = null; Destroy(tutorial.gameObject); }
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
            foreach (var m in Board.GetComponentsInChildren<SpriteMask>(true))
                sb.AppendLine("MASK " + m.transform.parent.parent.name + " range=" + m.isCustomRangeActive + " " + m.backSortingOrder + ".." + m.frontSortingOrder + " spr=" + (m.sprite ? m.sprite.name : "-"));
            System.IO.Directory.CreateDirectory("Screenshots");
            System.IO.File.WriteAllText("Screenshots/dump.txt", sb.ToString());
            Debug.Log("Piril Hali: dump yazildi");
        }
#endif

        void OnBack()
        {
            if (tutorial != null) return;
            var modals = ModalRoot.GetComponentsInChildren<PHModal>();
            if (modals.Length > 0)
            {
                var top = modals[modals.Length - 1];
                if (top.BackClosable) top.Close();
                return;
            }
            if (!HomeOpen) { ShowHome(); return; }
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
            home.Hide();
            Hud.SetVisible(true);
            Board.LoadLevel(PHSave.level);       // bardaklar dusme animasyonuyla gelir
            Board.InputLocked = false;
            OnLevelStarted();
        }

        // gunun cayi: ilerlemeyi (PHSave.level) degistirmez
        public void PlayDaily()
        {
            home.Hide();
            Hud.SetVisible(true);
            Board.LoadDaily(PHLevels.GetDaily(PHSave.Today));
            Board.InputLocked = false;
            OnLevelStarted();
        }

        public void ShowHome()
        {
            if (tutorial != null) Destroy(tutorial.gameObject);
            Board.Deselect();
            Board.InputLocked = true;
            Hud.SetVisible(false);
            Board.LoadLevel(PHSave.level);
            Board.SetGlassesVisible(false);
            Board.InputLocked = true;
            home.Show(true);
            Wake();
        }

        public void RestartLevel()
        {
            if (tutorial != null) Destroy(tutorial.gameObject);
            Board.Restart();
            Board.InputLocked = false;
            OnLevelStarted();
        }

        void OnLevelStarted()
        {
            // ogretici yalniz 1. bolumde: baska bolum acilirsa (ornegin haritadan) kalinti balon/isaretci kalmasin
            if (tutorial != null && (Board.LevelNumber != 1 || Board.IsDaily)) { Board.TapFilter = null; Destroy(tutorial.gameObject); tutorial = null; }
            brewedToastShown = false;
            var d = Board.Def;
            if (Board.LevelNumber == 1 && (PHSave.tutorialDone & 1) == 0)
            {
                tutorial = PHTutorial.Run(safe, Board, cam);
                return;
            }
            bool hasHidden = d.h != null && d.h.Length > 0;
            if (hasHidden && (PHSave.tutorialDone & 2) == 0)
            {
                PHIntroCard.Show(false, () => { PHSave.tutorialDone |= 2; PHSave.Save(); });
                return;
            }
            if (PHLevels.HasMix(d) && (PHSave.tutorialDone & 4) == 0)
            {
                PHIntroCard.Show(true, () => { PHSave.tutorialDone |= 4; PHSave.Save(); });
                return;
            }
            if (PHLevels.HasSugar(d) && (PHSave.tutorialDone & 8) == 0)
            {
                PHIntroCard.Show(PHIntroCard.Sugar, () => { PHSave.tutorialDone |= 8; PHSave.Save(); Board.Coach(PHIntroCard.Sugar); });
                return;
            }
            if (PHLevels.HasLids(d) && (PHSave.tutorialDone & 16) == 0)
            {
                PHIntroCard.Show(PHIntroCard.Lid, () => { PHSave.tutorialDone |= 16; PHSave.Save(); Board.Coach(PHIntroCard.Lid); });
                return;
            }
            // v2.0: hamle siniri ilk kez (ogreticiden sonraki ilk sinirli bolum): kisa aciklama
            if (Board.MoveLimit > 0 && Board.LevelNumber >= 2 && (PHSave.tutorialDone & 64) == 0)
            {
                PHAsk.Show(PHLoc2.T("tip.moves.t"), PHLoc2.F("tip.moves.b", PerMoveLeft), PHLoc2.T("tip.ok"), () => { }, true);
                PHSave.tutorialDone |= 64; PHSave.Save();
                return;
            }
            // v1.2: demlenen bardak (sayacli kapak)
            if (PHLevels.HasTimers(d) && (PHSave.tutorialDone & 32) == 0)
            {
                PHIntroCard.Show(PHIntroCard.Timer, () => { PHSave.tutorialDone |= 32; PHSave.Save(); Board.Coach(PHIntroCard.Timer); });
            }
        }

        void OnBrewed()
        {
            if (brewedToastShown) return;
            brewedToastShown = true;
            PHToast.Show(PHLoc.T("toast.brewed"), 1.4f);
        }

        void OnLevelWon()
        {
            if (Board.IsDaily) { OnDailyWon(); return; }
            int n = Board.LevelNumber;
            bool replay = n < PHSave.level && n <= PHLevels.Count;
            bool hard = PHLevels.IsHard(Board.Def);
            int stars = PHLevels.StarsFor(Board.Def.par, Board.Moves, Board.Assisted);
            int reward, bonus;
            if (replay)
            {
                // tekrar oynama: ilerleme degismez, yalnizca kazanilan yeni yildiz basina 5 seker
                int gained = Mathf.Max(0, stars - PHSave.StarsOf(n));
                reward = gained * 5;
                bonus = 0;
            }
            else
            {
                // v2.0: zorluk odulu + kalan hamle bonusu; "temiz seri" yine yardimsiz bitirmeyle
                reward = TierReward[PHLevels.TierOf(Board.Def)];
                bonus = Board.MoveLimit > 0 ? PerMoveLeft * Mathf.Min(Board.MovesLeft, MovesBonusCap) : 0;
                if (!Board.Assisted) { PHSave.streak++; PHSave.bestStreak = Mathf.Max(PHSave.bestStreak, PHSave.streak); }
                else PHSave.streak = 0;
                PHSave.level = Mathf.Max(PHSave.level, n + 1);
            }
            PHSave.coins += reward + bonus;
            // v2.0: her 10 bolumde kucuk seker kesesi
            int purse = !replay && n % PHJourney.PurseEvery == 0 ? PHJourney.PurseCoins : 0;
            PHSave.coins += purse;
            PHSave.SetStars(n, stars);
            PHSave.levelsPlayed++;
            PHSave.Save();
            PHGameCenter.Sync();
            Wake();
            if (tutorial != null) Destroy(tutorial.gameObject);
            var unlocked = replay ? null : PHCollection.UnlockedAt(n);
            int mile = !replay && (n == 50 || n == 100 || n == PHLevels.Count) && (PHSave.milestones & MileBit(n)) == 0 ? n : 0;
            int next = replay && n + 1 < PHSave.level ? n + 1 : PHSave.level;
            PHWin.Show(n, hard, reward, bonus, PHSave.streak, stars, () =>
            {
                System.Action go0 = () => Board.NextLevel(next, () =>
                {
                    Board.InputLocked = false;
                    Hud.Refresh();
                    OnLevelStarted();
                    if (unlocked != null) PHToast.Show(PHLoc.F("col.unlocked", PHLoc.T(unlocked.NameKey)), 2.4f);
                    PHAchievements.Check();
                    MaybeAskReview(n, replay);
                });
                // v1.3: 10. bolumden sonra en az 3 bolumde bir gecis reklami (reklamsiz satin alindiysa hic)
                System.Action go = () => PHAds.AfterLevel(n, go0);
                // v1.2: her 10 bolumde Cay Defteri'ne yeni sayfa
                int page = replay ? -1 : PHTeaBook.PageForLevel(n);
                System.Action withBook0 = page >= 0 ? () => PHBookCard.Show(page, go) : go;
                // v2.0: duraga varildiysa once durak kutlamasi (odul ClaimReached icinde verilir)
                int stop = replay ? -1 : PHJourney.ClaimReached();
                System.Action withBook = stop >= 0 ? () => PHStopCard.Show(stop, () => { Hud.AnimateCoinsTo(PHSave.coins); withBook0(); }) : withBook0;
                if (purse > 0) PHToast.Show(PHLoc2.F("purse", purse), 1.8f);
                if (mile > 0) PHMilestone.Show(mile, withBook);
                else withBook();
            });
        }

        public static int MileBit(int n) => n == 50 ? 1 : n == 100 ? 2 : n == 150 ? 4 : 8;   // 8 = v2.0 son bolum (500)
        public static int MileReward(int n) => n == 50 ? 300 : n == 100 ? 600 : 2000;   // v2.0 ekonomisi (x3)

        // magaza puan istegi: 20. ve 60. bolumden sonra birer kez (Apple kendi sinirlar; veri toplanmaz)
        void MaybeAskReview(int n, bool replay)
        {
            if (replay) return;
            int bit = n == 20 ? 1 : n == 60 ? 2 : 0;
            if (bit == 0 || (PHSave.rated & bit) != 0) return;
            PHSave.rated |= bit;
            PHSave.Save();
            StartCoroutine(PHAnim.Delay(1.2f, () =>
            {
#if UNITY_IOS && !UNITY_EDITOR
                UnityEngine.iOS.Device.RequestStoreReview();
#else
                Debug.Log("Piril Hali: magaza puan istegi (editorde gosterilmez)");
#endif
            }));
        }

        // bolum haritasindan secilen bolum (bitmis bolum = tekrar oynama)
        public void PlayLevel(int n)
        {
            home.Hide();
            Hud.SetVisible(true);
            Board.LoadLevel(n);
            Board.SetGlassesVisible(true);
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
            PHSave.Save();
            PHGameCenter.Sync();
            Wake();
            PHPush.Reschedule();
            PHDailyWin.Show(reward, bonus, PHSave.dailyStreak, () => { ShowHome(); PHAchievements.Check(); PHPush.AskOnce(); });
        }

        public bool Spend(int price)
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
            while (ModalCount() > 0 && t < 2f) { t += Time.unscaledDeltaTime; yield return null; }
            if (PHSave.noAds || ModalCount() > 0) yield break;
            string price = PHStore.NoAdsPrice;
            string body = PHLoc.T("iap.noadsB") + (string.IsNullOrEmpty(price) ? "" : "\n" + price);
            PHAsk.Show(PHLoc.T("iap.noads"), body, PHLoc.T("iap.buy"), () => PHStore.BuyNoAds(ok => { Hud.Refresh(); home.Refresh(); }));
        }

        public void OpenSettings(bool fromGame)
        {
            if (ModalCount() > 0) return;
            Board.Deselect();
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
            AudioListener.pause = paused;              // arka planda ses tamamen durur
            if (!paused) { Wake(); return; }
            PHSave.Save();
            PHSave.PushCloud();
            PHPush.Reschedule();
        }

        void OnApplicationQuit()
        {
            PHSave.Save();
            PHSave.PushCloud();
            PHPush.Reschedule();
        }
    }
}
