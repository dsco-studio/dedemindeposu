using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PirilHali
{
    // Oyun tahtasi: bardaklarin yerlesimi, dokunma, dokme animasyonu, geri alma, kazanma.
    // Model (state) hamle aninda guncellenir; gorunum animasyonla yetisir. Boylece hizli oyuncu
    // bir dokme surerken baska bardaklarla oynamaya devam edebilir.
    public class PHBoard : MonoBehaviour
    {
        public static PHBoard I { get; private set; }

        public LevelDef Def { get; private set; }
        public int LevelNumber { get; private set; }
        public int Moves { get; private set; }
        // v2.0: hamle siniri (0 = sinirsiz). Hamle bitince MovesRanOut bir kez tetiklenir; +hamle eklenince yeniden kurulur.
        public int MoveLimit { get; private set; }
        public int MovesLeft => MoveLimit > 0 ? Mathf.Max(0, MoveLimit - Moves) : 999;
        public bool OutOfMoves => MoveLimit > 0 && Moves >= MoveLimit && !Won;
        public int ExtraMovesBought { get; private set; }     // bu denemede alinan +5 hamle paketi sayisi
        public int ExtraMovesByAd { get; private set; }
        public event Action MovesRanOut;
        bool outFired;

        // bolum oncesi guclendirici: ucretsiz hamle (fiyat sayacini etkilemez)
        public void AddMovesFree(int n)
        {
            if (MoveLimit <= 0) return;
            MoveLimit += n;
            outFired = false;
            Changed?.Invoke();
        }

        public void AddMoves(int n, bool byAd)
        {
            MoveLimit += n;
            if (byAd) ExtraMovesByAd++; else ExtraMovesBought++;
            outFired = false;
            InputLocked = false;
            Changed?.Invoke();
        }
        public int UndosLeft { get; private set; }
        public bool UsedUndo { get; private set; }
        public bool ExtraGlassUsed { get; private set; }
        public bool UsedHint { get; private set; }
        // yardim alindi mi (geri al / ipucu / +bardak): en fazla 2 yildiz
        public bool Assisted => UsedUndo || ExtraGlassUsed || UsedHint;
        public bool Won { get; private set; }
        public bool InputLocked;                   // ekran ustu paneller acikken
        public Func<int, bool> TapFilter;          // ogretici: yalnizca belirli bardaklara izin

        public event Action Changed;               // hamle, geri alma vb. (HUD yenilensin)
        public event Action<int, int> GlassCompleted;  // bardak, renk
        public event Action Brewed;
        public event Action LevelWon;
        public event Action StuckChanged;
        public event Action<int, int> Poured;      // kaynak, hedef (ogretici icin)
        public event Action<int, Vector3> ComboHit;
        public event Action LoopDetected;
        public event Action<int> SugarMelted;       // eriyen kup sayisi
        public event Action LidOpened;           // ayni durum tekrar tekrar (oyuncu donuyor)
        readonly Dictionary<string, int> visits = new Dictionary<string, int>();
        bool loopNudged;

        string StateKey()
        {
            var parts = new List<string>(state.Count);
            for (int i = 0; i < state.Count; i++)
                parts.Add((i < lids.Length && lids[i] != 0 ? "L" + lids[i] + ":" : "") + string.Join(",", state[i]));
            parts.Sort(StringComparer.Ordinal);
            return string.Join("|", parts);
        } // ardisik tamamlama (1 = ikinci), bardak agzi

        public bool IsStuck { get; private set; }
        public int GlassCount => glasses.Count;

        Camera cam;
        SpriteRenderer bg;
        readonly List<PHGlass> glasses = new List<PHGlass>();
        List<List<int>> state = new List<List<int>>();
        readonly Stack<List<List<int>>> history = new Stack<List<List<int>>>();
        readonly Stack<int[]> lidHistory = new Stack<int[]>();
        int[] lids = new int[0];                   // kapakli bardaklar: 0 = yok/acik, aksi halde anahtar renk
        public bool HasClosedLid { get { foreach (var k in lids) if (k != 0) return true; return false; } }
        int selected = -1;
        int completeCombo;
        float lastCompleteTime;
        int stream0Order = 395;

        public const int UndosPerLevel = 1;            // v2.0: bolum basina 1 ucretsiz, sonrasi stok / seker

        public static PHBoard Create(Transform parent, Camera cam)
        {
            var go = new GameObject("Tahta");
            go.transform.SetParent(parent, false);
            var b = go.AddComponent<PHBoard>();
            b.cam = cam;
            I = b;
            b.BuildBackground();
            return b;
        }

        // ---------------- kamera ve arka plan ----------------

        public float ViewH => cam.orthographicSize * 2f;
        public float ViewW => ViewH * cam.aspect;
        public float ViewTop => cam.transform.position.y + cam.orthographicSize;

        void BuildBackground()
        {
            bg = new GameObject("ArkaPlan").AddComponent<SpriteRenderer>();
            bg.transform.SetParent(transform, false);
            bg.sprite = PHArt.Get(PHCollection.TableSprite);
            bg.sortingOrder = -100;
            PHGarden.Create(bg.transform);
            // masa susu (koleksiyon): masanin arka sol kosesinde
            decorSr = new GameObject("Sus").AddComponent<SpriteRenderer>();
            decorSr.transform.SetParent(bg.transform, false);
            decorSr.sharedMaterial = PHArt.SpriteMat;
            decorSr.sortingOrder = -55;
            ApplyDecor();
            FitCamera();
            lastW = Screen.width; lastH = Screen.height;
        }

        SpriteRenderer decorSr;
        int layoutRows = 1;

        void ApplyDecor()
        {
            string s = PHCollection.DecorSprite;
            decorSr.sprite = string.IsNullOrEmpty(s) ? null : PHArt.Get(s, 0, new Vector2(0.5f, 0.03f), 200f);
            float sc = s == "decor_sugarbowl" ? 1.25f : 1.05f;
            decorSr.transform.localScale = Vector3.one * sc;
            decorSr.transform.localPosition = new Vector3(-3.6f, 1.75f, 0);
            UpdateDecorVisible();
        }

        // 3 sira bardak varken arka kose dolu: sus yalnizca ana sayfada ve en fazla 2 sirada gorunur
        void UpdateDecorVisible()
        {
            if (decorSr != null) decorSr.enabled = decorSr.sprite != null && (glassesHidden || layoutRows <= 1);
        }

        // koleksiyondan secilen masa / bardak / tabak
        public void ApplySkin()
        {
            bg.sprite = PHArt.Get(PHCollection.TableSprite);
            ApplyDecor();
            foreach (var g in glasses) if (g != null) g.ApplySkin();
        }

        // genislik her zaman 10.8 birim (1080 piksel tasarim)
        public void FitCamera()
        {
            cam.orthographic = true;
            cam.orthographicSize = 10.8f / Mathf.Max(0.3f, cam.aspect) * 0.5f;
            cam.transform.position = new Vector3(0, 0, -10);
            // masa kenari her ekran oraninda ekranin ust %36'sinda kalsin (iPad dahil)
            float s = Mathf.Max(ViewW / 10.8f, ViewH * 0.0521f);
            bg.transform.localScale = new Vector3(s, s, 1);
            float tableY = ViewTop - 0.36f * ViewH;
            bg.transform.position = new Vector3(0, tableY - 19.2f * (0.5f - 0.36f) * s, 0);
        }

        int lastW, lastH;

        void Update()
        {
            // ana sayfa acikken bardak ve tabaklar kesinlikle gizli kalsin (bir kez tabak gorunmesi gozlendi)
            if (glassesHidden)
                foreach (var g in glasses)
                    if (g != null && (g.gameObject.activeSelf || g.SaucerTransform.gameObject.activeSelf)) g.SetVisible(false);
            if (Screen.width != lastW || Screen.height != lastH)
            {
                lastW = Screen.width; lastH = Screen.height;
                FitCamera();
                if (glasses.Count > 0) Layout(false);
            }
        }

        // ---------------- bolum ----------------

        public void LoadLevel(int number) => LoadDef(number, PHLevels.Get(number));

        // bolum gecisi (<= 1 sn): bardaklar sirayla buhar cikararak kalkip kaybolur, ustten bir cay
        // akintisi masaya dokulur, yeni bolumun bardaklari hizlica duserek gelir.
        public void NextLevel(int number, Action done)
        {
            StopAllCoroutines();
            ClearHint();
            StartCoroutine(Transition(number, done));
        }

        IEnumerator Transition(int number, Action done)
        {
            Won = true;                       // gecis boyunca dokunma yok
            Deselect();
            int n = glasses.Count;
            const float lift = 0.26f, stagger = 0.015f;
            var p0 = new Vector3[n];
            var s0 = new float[n];
            for (int i = 0; i < n; i++)
            {
                p0[i] = glasses[i].transform.position;
                s0[i] = glasses[i].transform.localScale.x;
                glasses[i].Busy++;
            }
            // v1.2: ustten dokulen kirmizi akinti kaldirildi (kullanici istegi); PourFx artik cagrilmiyor
            float outT = lift + stagger * n;
            var puffed = new bool[n];
            yield return PHAnim.Run(outT, t =>
            {
                float now = t * outT;
                for (int i = 0; i < n; i++)
                {
                    var g = glasses[i];
                    float u = Mathf.Clamp01((now - stagger * i) / lift);
                    if (u > 0f && !puffed[i])
                    {
                        puffed[i] = true;
                        if (state[i].Count > 0) PHFx.I.SteamPuff(g.RimWorld, g.WidthWorld * 0.5f, 3, 0.7f);
                    }
                    float e = PHAnim.InCubic(u);
                    g.transform.position = p0[i] + Vector3.up * ((PHSave.reduceMotion ? 0f : 1.6f) * e * g.Scale);
                    g.transform.localScale = Vector3.one * s0[i] * (1f - e);
                    g.SaucerTransform.localScale = Vector3.one * g.Scale * 0.82f * (1f - PHAnim.OutCubic(u));
                }
            });
            introFast = true;
            LoadDef(number, PHLevels.Get(number));
            introFast = false;
            done?.Invoke();
        }

        // ustten masaya inen kisa tavsan kani akintisi + sicrama ve buhar
        IEnumerator PourFx()
        {
            yield return new WaitForSeconds(0.12f);
            var sr = MakeStream(Liquid.ColorOf(Liquid.Tavsan));
            sr.name = "GecisAkinti";
            sr.sortingOrder = 2;
            var top = new Vector3(0.25f, ViewTop + 0.5f, 0);
            var bottom = new Vector3(0, ViewTop - ViewH * 0.62f, 0);
            float splash = 0f;
            yield return PHAnim.Run(0.42f, t =>
            {
                if (sr == null) return;
                float head = Mathf.Clamp01(t / 0.45f);                // akinti asagi uzanir
                float tail = Mathf.Clamp01((t - 0.55f) / 0.45f);      // sonra ustten kesilir
                var a = Vector3.Lerp(top, bottom, PHAnim.InCubic(tail));
                var b = Vector3.Lerp(top, bottom, PHAnim.OutCubic(head));
                float w = 0.34f * Mathf.Sin(Mathf.Clamp01(t) * Mathf.PI) + 0.04f;
                SetStream(sr, a, b, w);
                splash -= Time.unscaledDeltaTime;
                if (head >= 1f && tail < 0.9f && splash <= 0f)
                {
                    splash = 0.05f;
                    PHFx.I.Splash(bottom, Liquid.ColorOf(Liquid.Tavsan), 3, 1.1f);
                }
            });
            if (sr != null) Destroy(sr.gameObject);
            PHFx.I.SteamPuff(bottom + Vector3.up * 0.2f, 1.6f, 6, 0.9f);
        }

        bool introFast;
        public void LoadDaily(LevelDef d) => LoadDef(0, d);
        public bool IsDaily => PHLevels.IsDaily(Def);

        void LoadDef(int number, LevelDef def)
        {
            StopAllCoroutines();
            ClearHint();
            foreach (var g in glasses) if (g != null) Destroy(g.gameObject);
            foreach (Transform c in transform) if (c.name == "Akinti") Destroy(c.gameObject);
            ClearCoach();
            glasses.Clear();
            history.Clear();
            lidHistory.Clear();
            selected = -1;
            Moves = 0;
            MoveLimit = PHLevels.MoveLimit(def);
            ExtraMovesBought = 0; ExtraMovesByAd = 0;
            outFired = false;
            UsedUndo = false;
            ExtraGlassUsed = false;
            UsedHint = false;
            Won = false;
            IsStuck = false;
            UndosLeft = UndosPerLevel;
            LevelNumber = number;
            Def = def;
            glassesHidden = false;              // yeni bardaklar gorunur dogar (ana sayfa ardindan tekrar gizler)
            state = PHLevels.BuildState(Def);
            lids = PHLevels.BuildLids(Def, state.Count);
            for (int i = 0; i < state.Count; i++) glasses.Add(PHGlass.Create(transform, i));
            visits.Clear();
            loopNudged = false;
            Layout(false);
            for (int i = 0; i < glasses.Count; i++)
            {
                glasses[i].Render(state[i]);
                glasses[i].SetDone(PHRules.IsGlassDone(state[i]), false);
                glasses[i].SetLid(lids[i], false);
            }
            StartCoroutine(IntroDrop(introFast));
            Changed?.Invoke();
            StuckChanged?.Invoke();
        }

        IEnumerator IntroDrop(bool fast = false)
        {
            float d0 = fast ? 0.32f : 0.42f, st = fast ? 0.02f : 0.045f;
            for (int i = 0; i < glasses.Count; i++) glasses[i].Busy++;
            var starts = new Vector3[glasses.Count];
            bool calm = PHSave.reduceMotion;
            for (int i = 0; i < glasses.Count; i++)
            {
                starts[i] = glasses[i].Home + Vector3.up * (calm ? 0f : 1.2f);
                glasses[i].transform.position = starts[i];
                glasses[i].transform.localScale = Vector3.zero;
            }
            float total = d0 + st * glasses.Count;
            yield return PHAnim.Run(total, t =>
            {
                for (int i = 0; i < glasses.Count; i++)
                {
                    float d = st * i / total;
                    float u = Mathf.Clamp01((t - d) / (d0 / total));
                    var g = glasses[i];
                    g.transform.position = Vector3.LerpUnclamped(starts[i], g.Home, calm ? PHAnim.OutCubic(u) : PHAnim.OutBack(u, 1.4f));
                    g.transform.localScale = Vector3.one * g.Scale * Mathf.Clamp01(PHAnim.OutCubic(u * 1.6f));
                    g.SaucerTransform.localScale = Vector3.one * g.Scale * 0.82f * Mathf.Clamp01(PHAnim.OutCubic(u * 2f));
                }
            });
            for (int i = 0; i < glasses.Count; i++)
            {
                glasses[i].Busy--;
                glasses[i].Place(glasses[i].Home, glasses[i].Scale);
            }
        }

        // satir duzeni: 5'e kadar tek satir, 10'a kadar iki, fazlasi uc satir
        // satir duzeni (v1.2): 1-4 satir arasindan bardaklari EN BUYUK gosteren secilir.
        // Satir tabanlari masanin uzerinde kalir (ust satir tabani masa kenarinin hemen altinda),
        // genislik ve satir araligi birlikte sinirlar. Esitlikte az satir tercih edilir.
        static float[] RowBases(int rows)
        {
            switch (rows)
            {
                case 1: return new[] { 0.64f };
                case 2: return new[] { 0.50f, 0.80f };
                case 3: return new[] { 0.42f, 0.63f, 0.84f };
                default: return new[] { 0.42f, 0.56f, 0.70f, 0.84f };
            }
        }

        float ScaleFor(int n, int rows)
        {
            int perRow = Mathf.CeilToInt(n / (float)rows);
            float usableW = ViewW - 0.7f;
            float spacing = Mathf.Min(2.9f, usableW / Mathf.Max(1, perRow));
            float s = Mathf.Min(rows == 1 ? 1.3f : 1.12f, spacing * 0.78f / 2.2f);
            var bf = RowBases(rows);
            float gap = rows == 1 ? 0.27f : bf[1] - bf[0];
            s = Mathf.Min(s, gap * ViewH / 5.0f);                       // satirlar ust uste binmesin (kaldirma payi dahil)
            s = Mathf.Min(s, (bf[0] - 0.10f) * ViewH / 4.9f);           // ust satir ust bara degmesin
            return s;
        }

        void Layout(bool animate)
        {
            int n = glasses.Count;
            int rows = 1;
            float scale = ScaleFor(n, 1);
            for (int r = 2; r <= 4 && n > 3; r++)
            {
                float sc = ScaleFor(n, r);
                if (sc > scale * 1.04f) { scale = sc; rows = r; }
            }
            layoutRows = rows;
            UpdateDecorVisible();
            int perRow = Mathf.CeilToInt(n / (float)rows);
            float usableW = ViewW - 0.7f;
            float spacing = Mathf.Min(2.9f, usableW / Mathf.Max(1, perRow));
            float[] baseFrac = RowBases(rows);
            float top = ViewTop;
            int idx = 0;
            for (int r = 0; r < rows; r++)
            {
                // fazlalik ust satirlara: 10 -> 4,3,3 ; 7 -> 4,3 ; 5 -> 3,2
                int left = n - idx;
                int count = Mathf.CeilToInt(left / (float)(rows - r));
                count = Mathf.Clamp(Mathf.Min(count, perRow), 1, left);
                float baseY = top - baseFrac[r] * ViewH;
                for (int k = 0; k < count; k++, idx++)
                {
                    float x = (k - (count - 1) * 0.5f) * spacing;
                    var home = new Vector3(x, baseY + 2.11f * scale, 0);
                    var g = glasses[idx];
                    if (animate) StartCoroutine(MoveHome(g, home, scale));
                    else g.Place(home, scale);
                }
            }
        }

        IEnumerator MoveHome(PHGlass g, Vector3 home, float scale)
        {
            g.Busy++;
            Vector3 p0 = g.transform.position;
            float s0 = g.transform.localScale.x;
            g.Home = home;
            g.Scale = scale;
            yield return PHAnim.Run(0.35f, t =>
            {
                float e = PHAnim.InOutCubic(t);
                g.transform.position = Vector3.Lerp(p0, home, e);
                g.transform.localScale = Vector3.one * Mathf.Lerp(s0, scale, e);
            });
            g.Busy--;
            g.Place(home, scale);
        }

        // ---------------- dokunma ----------------

        public void OnTap(Vector2 screenPos)
        {
            if (InputLocked || Won || OutOfMoves) return;
            ClearHint();
            Vector3 w = cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 10f));
            int hit = HitTest(w);
            if (hit < 0)
            {
                Deselect();
                return;
            }
            if (TapFilter != null && !TapFilter(hit)) return;
            if (lids[hit] != 0) { LockedTap(hit); return; }

            var g = glasses[hit];
            if (selected < 0)
            {
                TrySelect(hit);
                return;
            }
            if (hit == selected)
            {
                Deselect();
                PHAudio.Drop();
                return;
            }
            var src = state[selected];
            var dst = state[hit];
            if (PHRules.CanPourAt(state, lids, selected, hit))
            {
                if (g.Busy == 0) DoPour(selected, hit);   // hedef hala dolarken bekle (secim kalir)
                return;
            }
            // gecersiz hedef: kaynak "hayir" der gibi hedefe dogru egilip geri doner,
            // hedef sallanir, arkasinda kirmizi isik ve ustunde carpi belirir, kisa ipucu gosterilir.
            InvalidPour(selected, hit);
        }

        float lastHintTime = -100f;
        float lastLockToast = -100f;

        // kapali bardak: kapak sallanir, bardak titrer, hangi rengin acacagi soylenir
        void LockedTap(int i)
        {
            var g = glasses[i];
            Deselect();
            PHAudio.Error();
            PHHaptics.Play(PHHaptics.Kind.Error);
            StartCoroutine(g.LidWiggle());
            if (g.Busy == 0) StartCoroutine(g.Shake());
            if (Time.unscaledTime - lastLockToast > 2.5f)
            {
                lastLockToast = Time.unscaledTime;
                if (PHRules.IsTimer(lids[i])) PHToast.Show(PHLoc.F("timer.locked", lids[i] - PHRules.Timer), 2.2f);
                else PHToast.Show(PHLoc.F("lid.locked", PHLoc.Lower(PHLoc.T(Liquid.NameKey(lids[i])))), 2.2f);
            }
        }

        void InvalidPour(int from, int to)
        {
            var src = glasses[from];
            var dst = glasses[to];
            PHAudio.Error();
            PHHaptics.Play(PHHaptics.Kind.Error);
            selected = -1;
            if (src.Busy == 0) StartCoroutine(Nope(src, dst.Home.x > src.Home.x ? -1f : 1f));
            else src.SetSelected(false);
            if (dst.Busy == 0) StartCoroutine(dst.Shake());
            StartCoroutine(RedFlash(dst));
            StartCoroutine(Cross(dst.RimWorld + Vector3.up * 0.55f * dst.Scale, dst.Scale));
            if (Time.unscaledTime - lastHintTime > 5f)
            {
                lastHintTime = Time.unscaledTime;
                bool full = state[to].Count >= PHRules.Cap;
                PHToast.Show(PHLoc.T(full ? "err.full" : "err.color"), 1.4f);
            }
        }

        // secili bardak hedefe dogru hafifce egilir, iki kez "hayir" sallar ve yerine iner
        IEnumerator Nope(PHGlass g, float dir)
        {
            g.Busy++;
            Vector3 lifted = g.LiftedPos;
            yield return PHAnim.Run(0.42f, t =>
            {
                float a = Mathf.Sin(t * Mathf.PI * 3f) * (1f - t) * (PHSave.reduceMotion ? 4f : 11f) * dir;
                g.transform.rotation = Quaternion.Euler(0, 0, a);
                g.transform.position = Vector3.Lerp(lifted, g.Home, PHAnim.InCubic(Mathf.Clamp01((t - 0.55f) / 0.45f)));
            });
            g.transform.rotation = Quaternion.identity;
            g.ClearLift();
            g.Busy--;
            g.Place(g.Home, g.Scale);
        }

        IEnumerator RedFlash(PHGlass g)
        {
            var sr = new GameObject("HataIsik").AddComponent<SpriteRenderer>();
            sr.transform.SetParent(transform, false);
            sr.sprite = PHArt.Get("fx_glow");
            sr.sortingOrder = 5;
            sr.transform.position = g.Home + Vector3.up * 0.1f * g.Scale;
            float sz = 4.2f * g.Scale / (sr.sprite.bounds.size.y);
            var c = new Color(0.95f, 0.22f, 0.15f, 0f);
            yield return PHAnim.Run(0.5f, t =>
            {
                if (sr == null) return;
                c.a = Mathf.Sin(t * Mathf.PI) * 0.8f;
                sr.color = c;
                sr.transform.localScale = new Vector3(sz * 0.75f, sz * (0.95f + 0.1f * t), 1f);
            });
            if (sr != null) Destroy(sr.gameObject);
        }

        IEnumerator Cross(Vector3 pos, float scale)
        {
            var root = new GameObject("Carpi").transform;
            root.SetParent(transform, false);
            root.position = pos;
            var bg = root.gameObject.AddComponent<SpriteRenderer>();
            bg.sprite = PHArt.Circle;
            bg.color = new Color(1f, 0.95f, 0.86f, 1f);        // v2.0: renkli kirmizi X ikonu krem daire uzerinde
            bg.sortingOrder = 450;
            var ic = new GameObject("Ikon").AddComponent<SpriteRenderer>();
            ic.transform.SetParent(root, false);
            ic.sprite = PHArt.Icon("close");
            ic.color = Color.white;
            ic.sortingOrder = 451;
            ic.transform.localScale = Vector3.one * 0.55f * (bg.sprite.bounds.size.x / ic.sprite.bounds.size.x);
            float d = 0.95f * Mathf.Max(0.8f, scale) / bg.sprite.bounds.size.x;
            yield return PHAnim.Run(0.75f, t =>
            {
                if (root == null) return;
                float s = t < 0.3f ? PHAnim.OutBack(t / 0.3f, 3f) : 1f;
                root.localScale = Vector3.one * d * s;
                root.position = pos + Vector3.up * 0.25f * scale * PHAnim.OutCubic(t);
                float a = t < 0.6f ? 1f : 1f - (t - 0.6f) / 0.4f;
                bg.color = new Color(0.78f, 0.17f, 0.12f, a);
                ic.color = new Color(1, 1, 1, a);
            });
            if (root != null) Destroy(root.gameObject);
        }

        void TrySelect(int i)
        {
            var g = glasses[i];
            if (g.Busy > 0) return;
            if (state[i].Count > 0 && PHRules.IsSugar(state[i][state[i].Count - 1]))
            {
                PHAudio.Error();
                StartCoroutine(g.Shake());
                if (Time.unscaledTime - lastLockToast > 2.5f) { lastLockToast = Time.unscaledTime; PHToast.Show(PHLoc.T("sugar.top"), 2f); }
                return;
            }
            if (state[i].Count == 0 || g.Done)
            {
                PHAudio.Error();
                StartCoroutine(g.Shake());
                return;
            }
            selected = i;
            g.SetSelected(true);
            PHAudio.Select();
            PHHaptics.Play(PHHaptics.Kind.Light);
        }

        public void Deselect()
        {
            if (selected >= 0 && selected < glasses.Count) glasses[selected].SetSelected(false);
            selected = -1;
        }

        int HitTest(Vector3 w)
        {
            int best = -1;
            float bestD = float.MaxValue;
            for (int i = 0; i < glasses.Count; i++)
            {
                var g = glasses[i];
                float halfW = 1.15f * g.Scale;
                float yMin = g.Home.y - 2.4f * g.Scale;
                float yMax = g.Home.y + 2.7f * g.Scale;
                if (w.y < yMin || w.y > yMax) continue;
                float dx = Mathf.Abs(w.x - g.Home.x);
                if (dx > halfW) continue;
                if (dx < bestD) { bestD = dx; best = i; }
            }
            return best;
        }

        // ---------------- dokme ----------------

        void DoPour(int from, int to)
        {
            history.Push(Clone(state));
            lidHistory.Push((int[])lids.Clone());
            var r = PHRules.Pour(state[from], state[to]);
            r.from = from; r.to = to;
            r.openedLids = PHRules.OpenLids(state[to], lids);
            // v1.2 demlenen bardak: her hamlede sayac azalir (acilanlar dokme bitince animasyonla acilir)
            if (PHRules.AnyTimer(lids))
            {
                r.openedLids.AddRange(PHRules.TickTimers(lids));
                for (int k = 0; k < lids.Length && k < glasses.Count; k++)
                    if (PHRules.IsTimer(lids[k])) glasses[k].TickTimer(lids[k]);
            }
            // ayni duruma 3. kez gelindiyse oyuncu donuyor: bir kez ipucu oner
            string key = StateKey();
            visits.TryGetValue(key, out int seenN);
            visits[key] = seenN + 1;
            if (seenN + 1 >= 3 && !loopNudged) { loopNudged = true; LoopDetected?.Invoke(); }
            Moves++;
            PHSave.stPours++;
            selected = -1;
            StartCoroutine(PourRoutine(r));
            Poured?.Invoke(from, to);
            Changed?.Invoke();
        }

        IEnumerator PourRoutine(PourResult r)
        {
            var src = glasses[r.from];
            var dst = glasses[r.to];
            src.Busy++; dst.Busy++;
            Vector3 startPos = src.LiftedPos;
            src.ClearLift();
            src.BringToFront(true);

            bool right = src.Home.x <= dst.Home.x;
            // v1.2: buyuk bardaklarda ekran disina tasmasin -> yer yoksa hedefin obur tarafindan dok
            float reach = 3.9f * src.Scale, half = ViewW * 0.5f;     // egik bardagin govdesi agizdan ~4 birim tasar
            if (!right && dst.Home.x + reach > half) right = true;
            else if (right && dst.Home.x - reach < -half) right = false;
            float sign = right ? -1f : 1f;
            // fiziksel egim: sivi agiz kenarina tam ulasacak aci (+ akis icin birkac derece)
            float areaBefore = PHGlass.UprightArea(r.srcBefore.Length * PHGlass.UnitH);
            float areaAfter = PHGlass.UprightArea(r.srcAfter.Length * PHGlass.UnitH);
            float angStart = Mathf.Clamp(PHGlass.PourAngle(areaBefore) + 4f, 30f, 118f);
            float angEnd = Mathf.Clamp(PHGlass.PourAngle(Mathf.Max(0.0001f, areaAfter)) + 6f, angStart, 122f);
            float tilt = angStart * sign;
            float sc = src.Scale;
            Vector3 lipLocal = new Vector3(right ? PHGlass.LipRight.x : -PHGlass.LipRight.x, PHGlass.LipRight.y, 0) * sc;
            Vector3 aim = dst.RimWorld + new Vector3(right ? -0.18f : 0.18f, 0.32f, 0) * dst.Scale;
            // 1) kalk ve dokme konumuna git
            float preTilt = tilt * 0.55f;
            Vector3 pourPos = aim - Quaternion.Euler(0, 0, preTilt) * lipLocal;
            float curTilt = preTilt;
            yield return PHAnim.Run(0.24f, t =>
            {
                float e = PHAnim.InOutCubic(t);
                src.transform.position = Vector3.Lerp(startPos, pourPos, e);
                src.SetTilt(Mathf.Lerp(0f, preTilt, e));
                src.RenderVis(SrcVis(r, 0f));
            });

            // 2) dok
            var stream = MakeStream(Liquid.ColorOf(r.color));
            float flow = 0.16f + 0.11f * r.amount;
            bool mixFx = false;
            float splashT = 0f;
            Color streamCol = Liquid.ColorOf(r.color);
            PHAudio.PourSound(r.amount);
            PHHaptics.Play(PHHaptics.Kind.Light);
            yield return PHAnim.Run(flow + 0.08f, t =>
            {
                float tt = Mathf.Clamp01(t * (flow + 0.08f) / 0.08f);
                float p = Mathf.Clamp01((t * (flow + 0.08f) - 0.06f) / flow);
                // sivi azaldikca bardak daha cok egilir; agiz hedefin ustunde sabit kalir
                float ang = Mathf.Lerp(angStart, angEnd, PHAnim.InOutCubic(p)) * sign;
                curTilt = Mathf.Lerp(preTilt, ang, PHAnim.OutCubic(tt));
                src.SetTilt(curTilt);
                src.transform.position = aim - Quaternion.Euler(0, 0, curTilt) * lipLocal;
                src.RenderVis(SrcVis(r, p));
                dst.RenderVis(DstVis(r, p));
                // akinti
                Vector3 lip = src.LipWorld(right);
                float level = r.dstBefore.Length + (r.dstAfter.Length - r.dstBefore.Length) * p;
                Vector3 surf = dst.Home + new Vector3(right ? -0.18f : 0.18f, (PHGlass.LiquidBottom + level * PHGlass.UnitH) * dst.Scale, 0);
                float w = (0.07f + 0.035f * r.amount) * sc * (p < 0.85f ? Mathf.Clamp01(p * 6f) : Mathf.Clamp01((1f - p) / 0.15f));
                SetStream(stream, lip, surf, w);
                splashT -= Time.unscaledDeltaTime;
                if (p > 0.05f && p < 0.92f && splashT <= 0f)
                {
                    splashT = 0.07f;
                    PHFx.I.Splash(surf, streamCol, 2, dst.Scale);
                }
                if (r.melted > 0 && !mixFx && p > 0.08f)
                {
                    mixFx = true;
                    PHAudio.Play("sfx_mix", 0.6f, 0.04f, 1.35f);
                    PHFx.I.Bubbles(surf, dst.WidthWorld * 0.5f, new Color(1f, 0.98f, 0.92f), 14);
                }
                if (r.mixPairs > 0 && !mixFx && p > 0.25f)
                {
                    mixFx = true;
                    PHAudio.Mix();
                    PHFx.I.Bubbles(surf, dst.WidthWorld * 0.5f, Liquid.ColorOf(Liquid.Tavsan), 12);
                }
            });
            Destroy(stream.gameObject);

            // 3) don
            Vector3 back = src.Home;
            Vector3 endPos = src.transform.position;
            float endTilt = curTilt;
            yield return PHAnim.Run(0.26f, t =>
            {
                float e = PHAnim.InOutCubic(t);
                src.transform.position = Vector3.Lerp(endPos, back, e);
                src.SetTilt(Mathf.Lerp(endTilt, 0f, PHAnim.OutCubic(t)));
                src.RenderVis(SrcVis(r, 1f));
            });
            src.SetTilt(0f);
            src.Place(src.Home, src.Scale);
            src.BringToFront(false);
            PHAudio.Drop();

            // kaynak: gizli birim acildiysa bugu dagilir
            if (r.revealed)
            {
                StartCoroutine(RevealTop(src, r.from));
            }
            else src.Render(state[r.from]);
            dst.Render(state[r.to]);

            src.Busy--; dst.Busy--;

            if (r.mixPairs > 0) { PHSave.stBrews++; Brewed?.Invoke(); }
            if (PHRules.IsGlassDone(state[r.to]) && !dst.Done) OnGlassDone(r.to);
            if (r.openedLids != null)
                foreach (int k in r.openedLids)
                    if (k < glasses.Count && lids[k] == 0) { glasses[k].SetLid(0, true); LidOpened?.Invoke(); }
            if (r.melted > 0) SugarMelted?.Invoke(r.melted);
            CheckEnd();
        }

        List<PHGlass.LayerVis> SrcVis(PourResult r, float p)
        {
            var v = new List<PHGlass.LayerVis>();
            int keep = r.srcBefore.Length - r.amount;
            float removed = p * r.amount;
            for (int i = 0; i < r.srcBefore.Length; i++)
            {
                int u = r.srcBefore[i];
                float h = 1f;
                if (i >= keep)
                {
                    int fromTop = r.srcBefore.Length - 1 - i;
                    h = Mathf.Clamp01(1f - (removed - fromTop));
                }
                v.Add(new PHGlass.LayerVis { c = Liquid.ColorOf(u), h = h, hidden = PHRules.IsHidden(u), steam = PHRules.IsHidden(u) ? 1f : 0f, sym = PHRules.Col(u) });
            }
            return v;
        }

        List<PHGlass.LayerVis> DstVis(PourResult r, float p)
        {
            var v = new List<PHGlass.LayerVis>();
            var b = r.dstBefore;
            var a = r.dstAfter;
            if (r.melted > 0)
            {
                // seker: alttakiler sabit, kupler hizla erir (kuculur), cay ustlerine dolar
                int baseN = b.Length - r.melted;
                float melt = PHAnim.OutCubic(Mathf.Clamp01(p * 2.5f));
                for (int i = 0; i < baseN; i++)
                    v.Add(new PHGlass.LayerVis { c = Liquid.ColorOf(b[i]), h = 1f, hidden = PHRules.IsHidden(b[i]), steam = PHRules.IsHidden(b[i]) ? 1f : 0f, sym = PHRules.Col(b[i]) });
                for (int i = 0; i < r.melted; i++)
                    v.Add(new PHGlass.LayerVis { c = Liquid.ColorOf(Liquid.Seker), h = 1f - melt, sym = Liquid.Seker });
                float addedM = p * (a.Length - baseN);
                for (int i = baseN; i < a.Length; i++)
                    v.Add(new PHGlass.LayerVis { c = Liquid.ColorOf(a[i]), h = Mathf.Clamp01(addedM - (i - baseN)), sym = PHRules.Col(a[i]) });
                return v;
            }
            int k = 0;
            while (k < b.Length && k < a.Length && b[k] == a[k]) k++;
            float added = p * (a.Length - b.Length);
            for (int i = 0; i < a.Length; i++)
            {
                if (i < k)
                {
                    v.Add(new PHGlass.LayerVis { c = Liquid.ColorOf(a[i]), h = 1f, hidden = PHRules.IsHidden(a[i]), steam = PHRules.IsHidden(a[i]) ? 1f : 0f, sym = PHRules.Col(a[i]) });
                }
                else if (i < b.Length)
                {
                    // demleme: renk yavasca tavsan kanina doner
                    var c = Color.Lerp(Liquid.ColorOf(b[i]), Liquid.ColorOf(a[i]), PHAnim.InOutCubic(p));
                    v.Add(new PHGlass.LayerVis { c = c, h = 1f, sym = PHRules.Col(p < 0.5f ? b[i] : a[i]) });
                }
                else
                {
                    float h = Mathf.Clamp01(added - (i - b.Length));
                    var c = r.mixPairs > 0 ? Color.Lerp(Liquid.ColorOf(r.color), Liquid.ColorOf(a[i]), PHAnim.InOutCubic(p)) : Liquid.ColorOf(a[i]);
                    v.Add(new PHGlass.LayerVis { c = c, h = h, sym = PHRules.Col(a[i]) });
                }
            }
            return v;
        }

        IEnumerator RevealTop(PHGlass g, int index)
        {
            g.Busy++;
            PHAudio.Reveal();
            var units = state[index];
            Vector3 topPos = g.SurfaceWorld(units.Count) + Vector3.down * PHGlass.UnitH * 0.5f * g.Scale;
            PHFx.I.SteamPuff(topPos, g.WidthWorld * 0.7f, 6, 0.8f);
            yield return PHAnim.Run(0.5f, t =>
            {
                var v = new List<PHGlass.LayerVis>();
                for (int i = 0; i < units.Count; i++)
                {
                    int u = units[i];
                    bool isTop = i == units.Count - 1;
                    bool hid = PHRules.IsHidden(u) || isTop;
                    float steam = PHRules.IsHidden(u) ? 1f : (isTop ? 1f - PHAnim.OutCubic(t) : 0f);
                    v.Add(new PHGlass.LayerVis { c = Liquid.ColorOf(u), h = 1f, hidden = hid, steam = steam, sym = PHRules.Col(u) });
                }
                g.RenderVis(v);
            });
            g.Render(state[index]);
            g.Busy--;
        }

        void OnGlassDone(int index)
        {
            var g = glasses[index];
            g.SetDone(true, true);
            PHSave.stGlasses++;
            completeCombo = Time.time - lastCompleteTime < 4f ? completeCombo + 1 : 0;
            lastCompleteTime = Time.time;
            PHAudio.Complete(completeCombo);
            PHHaptics.Play(PHHaptics.Kind.Medium);
            int col = PHRules.Col(state[index][0]);
            PHFx.I.Sparkles(g.RimWorld, Liquid.ColorOf(col), 12, 0.8f);
            PHFx.I.SteamPuff(g.RimWorld + Vector3.up * 0.1f * g.Scale, g.WidthWorld * 0.7f, 8, 1f);
            if (completeCombo >= 1)
            {
                ComboHit?.Invoke(completeCombo, g.RimWorld);
                if (completeCombo >= 3)
                {
                    // ustalik: buhar patlamasi + hafif ekran sarsintisi
                    PHFx.I.SteamPuff(g.RimWorld + Vector3.up * 0.3f * g.Scale, g.WidthWorld * 1.6f, 16, 1.5f);
                    PHFx.I.Sparkles(g.RimWorld + Vector3.up * 0.4f * g.Scale, PHColors.Gold, 18, 1.4f);
                    PHHaptics.Play(PHHaptics.Kind.Success);
                    StartCoroutine(CamShake(0.32f, 0.09f));
                }
            }
            GlassCompleted?.Invoke(index, col);
        }

        IEnumerator CamShake(float dur, float amp)
        {
            if (PHSave.reduceMotion) yield break;        // hareketi azalt: ekran sarsilmaz
            var basePos = new Vector3(0, 0, -10);
            yield return PHAnim.Run(dur, t =>
            {
                float k = amp * (1f - t);
                cam.transform.position = basePos + new Vector3(Mathf.Sin(t * 70f) * k, Mathf.Cos(t * 53f) * k * 0.6f, 0);
            });
            cam.transform.position = basePos;
        }

        // ---------------- yonlendirme (yeni mekanik ilk kez) ----------------

        readonly List<GameObject> coachObjs = new List<GameObject>();

        void ClearCoach()
        {
            foreach (var o in coachObjs) if (o != null) Destroy(o);
            coachObjs.Clear();
        }

        // seker: sekerli bardagi, kapak: kilitli bardagi gosterir; mekanik kullanilinca ya da 10 sn sonra kaybolur
        public void Coach(int kind)
        {
            int target = -1;
            for (int i = 0; i < state.Count && target < 0; i++)
            {
                if (kind == PHIntroCard.Sugar && state[i].Contains(Liquid.Seker)) target = i;
                if (kind == PHIntroCard.Lid && lids[i] != 0 && !PHRules.IsTimer(lids[i])) target = i;
                if (kind == PHIntroCard.Timer && PHRules.IsTimer(lids[i])) target = i;
            }
            if (target < 0) return;
            string msg = kind == PHIntroCard.Sugar ? PHLoc.T("coach.sugar")
                       : kind == PHIntroCard.Timer ? PHLoc.F("coach.timer", lids[target] - PHRules.Timer)
                                                   : PHLoc.F("coach.lid", PHLoc.Lower(PHLoc.T(Liquid.NameKey(lids[target]))));
            PHToast.Show(msg, 5f);
            StartCoroutine(CoachFx(target, kind));
        }

        IEnumerator CoachFx(int i, int kind)
        {
            ClearCoach();
            var g = glasses[i];
            var glow = HintGlow(g); hintObjs.Remove(glow.gameObject); coachObjs.Add(glow.gameObject);
            var arrow = HintArrow(g, false); hintObjs.Remove(arrow.gameObject); coachObjs.Add(arrow.gameObject);
            float t = 0f;
            while (t < 10f)
            {
                t += Time.unscaledDeltaTime;
                bool used = kind == PHIntroCard.Sugar ? !state[i].Contains(Liquid.Seker) : lids[i] == 0;
                if (used || Won || glow == null) break;
                float k = 0.5f + 0.5f * Mathf.Sin(t * 5f);
                float fade = Mathf.Clamp01(t / 0.3f) * Mathf.Clamp01((10f - t) / 0.6f);
                glow.color = new Color(1f, 0.80f, 0.35f, (0.35f + 0.35f * k) * fade);
                arrow.color = new Color(1, 1, 1, fade);
                float lidUp = kind == PHIntroCard.Lid || kind == PHIntroCard.Timer ? 0.55f : 0f;
                arrow.transform.position = g.RimWorld + Vector3.up * (0.75f + lidUp + 0.2f * k) * g.Scale;
                yield return null;
            }
            ClearCoach();
        }

        // ---------------- akinti ----------------

        SpriteRenderer MakeStream(Color c)
        {
            var sr = new GameObject("Akinti").AddComponent<SpriteRenderer>();
            sr.transform.SetParent(transform, false);
            sr.sprite = PHArt.Get("fx_stream");
            sr.color = c;
            sr.sortingOrder = stream0Order;
            sr.transform.localScale = Vector3.zero;
            return sr;
        }

        static void SetStream(SpriteRenderer sr, Vector3 from, Vector3 to, float width)
        {
            Vector3 d = to - from;
            float len = d.magnitude;
            sr.transform.position = (from + to) * 0.5f;
            float ang = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg + 90f;
            sr.transform.rotation = Quaternion.Euler(0, 0, ang);
            sr.transform.localScale = new Vector3(width / 0.16f, len / 0.64f, 1f);
        }

        // ---------------- bitis kontrolu ----------------

        bool AnyBusy()
        {
            foreach (var g in glasses) if (g.Busy > 0) return true;
            return false;
        }

        void CheckEnd()
        {
            if (Won) return;
            if (PHRules.IsSolved(state))
            {
                if (AnyBusy()) return;   // son animasyon bitince tekrar cagrilir
                Won = true;
                Deselect();
                StartCoroutine(WinSequence());
                return;
            }
            bool stuck = !PHRules.HasUsefulMove(state, lids);
            if (stuck != IsStuck)
            {
                IsStuck = stuck;
                StuckChanged?.Invoke();
            }
            // v2.0: hamle bitti (son dokme animasyonu da bittikten sonra)
            if (OutOfMoves && !outFired && !AnyBusy())
            {
                outFired = true;
                Deselect();
                MovesRanOut?.Invoke();
            }
        }

        IEnumerator WinSequence()
        {
            yield return new WaitForSeconds(0.25f);
            PHAudio.Win();
            PHHaptics.Play(PHHaptics.Kind.Success);
            for (int i = 0; i < glasses.Count; i++)
            {
                var g = glasses[i];
                if (state[i].Count > 0)
                {
                    StartCoroutine(PHAnim.Punch(g.transform, 0.12f, 0.3f));
                    PHFx.I.SteamPuff(g.RimWorld, g.WidthWorld * 0.6f, 4, 0.8f);
                }
                yield return new WaitForSeconds(0.05f);
            }
            PHFx.I.Confetti(new Vector3(0, ViewTop - ViewH * 0.95f, 0), ViewW, 90);
            yield return new WaitForSeconds(0.65f);
            LevelWon?.Invoke();
        }

        // ---------------- geri al / bastan / bardak ekle ----------------

        public bool CanUndo => history.Count > 0 && !Won;

        public bool Undo()
        {
            if (!CanUndo || AnyBusy() || UndosLeft <= 0) return false;
            var prev = history.Pop();
            var prevLids = lidHistory.Count > 0 ? lidHistory.Pop() : new int[0];
            // eklenen bos bardak geri alinmaz
            while (prev.Count < glasses.Count) prev.Add(new List<int>());
            state = prev;
            lids = new int[glasses.Count];
            for (int k = 0; k < prevLids.Length && k < lids.Length; k++) lids[k] = prevLids[k];
            UndosLeft--;
            UsedUndo = true;
            PHSave.stUndos++;
            // v2.0: hamle sinirli bolumde geri alma hamleyi iade etmez (hata duzeltir, hamle kazandirmaz)
            if (MoveLimit <= 0) Moves = Mathf.Max(0, Moves - 1);
            if (!OutOfMoves) outFired = false;
            Deselect();
            for (int i = 0; i < glasses.Count; i++)
            {
                glasses[i].Render(state[i]);
                glasses[i].SetDone(PHRules.IsGlassDone(state[i]), false);
                glasses[i].SetLid(lids[i], false);
                StartCoroutine(PHAnim.Punch(glasses[i].transform, 0.04f, 0.2f));
            }
            PHAudio.Play("sfx_select", 0.6f, 0f, 0.85f);
            IsStuck = false;
            CheckEnd();
            StuckChanged?.Invoke();
            Changed?.Invoke();
            return true;
        }

        // v2.0 Suzgec: tum bugulu (gizli) katmanlari acar
        public bool HasHidden
        {
            get { foreach (var g in state) foreach (var u in g) if (PHRules.IsHidden(u)) return true; return false; }
        }

        public bool RevealHidden()
        {
            if (Won || AnyBusy() || !HasHidden) return false;
            Deselect();
            for (int i = 0; i < state.Count; i++)
            {
                bool any = false;
                for (int k = 0; k < state[i].Count; k++)
                    if (PHRules.IsHidden(state[i][k])) { state[i][k] = PHRules.Col(state[i][k]); any = true; }
                if (!any) continue;
                glasses[i].Render(state[i]);
                StartCoroutine(PHAnim.Punch(glasses[i].transform, 0.08f, 0.3f));
                PHFx.I.Sparkles(glasses[i].RimWorld, PHColors.Gold, 6, 0.6f);
            }
            PHAudio.Play("sfx_reveal", 0.8f);
            UsedHint = true;
            IsStuck = false;
            CheckEnd();
            StuckChanged?.Invoke();
            Changed?.Invoke();
            return true;
        }

        public void AddUndos(int n)
        {
            UndosLeft += n;
            Changed?.Invoke();
        }

        // bolum oncesi guclendirici: +1 Bardak hakkini harcamadan bos bardak
        public bool AddStartGlass()
        {
            if (Won || AnyBusy() || Moves > 0) return false;
            bool used = ExtraGlassUsed;
            ExtraGlassUsed = false;
            bool ok = AddEmptyGlass();
            ExtraGlassUsed = used;
            Changed?.Invoke();
            return ok;
        }

        public bool AddEmptyGlass()
        {
            if (ExtraGlassUsed || Won || AnyBusy()) return false;
            ExtraGlassUsed = true;
            Deselect();
            state.Add(new List<int>());
            System.Array.Resize(ref lids, state.Count);
            var g = PHGlass.Create(transform, glasses.Count);
            glasses.Add(g);
            g.Render(state[state.Count - 1]);
            Layout(true);
            g.transform.localScale = Vector3.zero;
            StartCoroutine(PopIn(g));
            IsStuck = false;
            CheckEnd();
            StuckChanged?.Invoke();
            Changed?.Invoke();
            return true;
        }

        IEnumerator PopIn(PHGlass g)
        {
            yield return new WaitForSeconds(0.3f);
            g.Busy++;
            g.transform.position = g.Home;
            yield return PHAnim.Run(0.4f, t => g.transform.localScale = Vector3.one * g.Scale * PHAnim.OutBack(t, 2f));
            g.Busy--;
            g.Place(g.Home, g.Scale);
            PHAudio.Play("sfx_drop", 0.6f);
            PHFx.I.Sparkles(g.RimWorld, PHColors.Gold, 8, 0.6f);
        }

        public void Restart() => LoadDef(LevelNumber, IsDaily ? Def : PHLevels.Get(LevelNumber));

        // ayar degisince (renk korlugu modu) bardaklari yeniden ciz
        public void RefreshAll()
        {
            for (int i = 0; i < glasses.Count; i++)
            {
                if (glasses[i].Busy == 0) glasses[i].Render(state[i]);
                if (lids[i] != 0) glasses[i].SetLid(lids[i], false);
            }
        }

        // ---------------- ipucu ----------------

        readonly List<GameObject> hintObjs = new List<GameObject>();
        Coroutine hintCo;

        // ipucu: cozucu arka iş parçacığında calisir (zor bolumlerde ana donguyu dondurmasin)
        public bool HintPending { get; private set; }
        public void RequestHint(Action<bool> done)
        {
            if (Won || AnyBusy() || HintPending) { done?.Invoke(false); return; }
            HintPending = true;
            var snap = Clone(state);
            var lsnap = (int[])lids.Clone();
            int movesAt = Moves;
            int from = -1, to = -1;
#if UNITY_WEBGL && !UNITY_EDITOR
            // WebGL'de is parcacigi yok: Task.Run hic bitmiyordu (ipucu calismiyordu) -> ayni karede coz
            var task = System.Threading.Tasks.Task.FromResult(PHSolver.FirstMove(snap, lsnap, out from, out to));
#else
            var task = System.Threading.Tasks.Task.Run(() => PHSolver.FirstMove(snap, lsnap, out from, out to));
#endif
            StartCoroutine(WaitHint(task, movesAt, () => from, () => to, done));
        }

        IEnumerator WaitHint(System.Threading.Tasks.Task<bool> task, int movesAt, Func<int> f, Func<int> t, Action<bool> done)
        {
            while (!task.IsCompleted) yield return null;
            HintPending = false;
            bool ok = !task.IsFaulted && task.Result && Moves == movesAt && !Won && !AnyBusy();
            if (ok)
            {
                ClearHint();
                Deselect();
                UsedHint = true;
                PHSave.stHints++;
                hintCo = StartCoroutine(HintFx(f(), t()));
            }
            done?.Invoke(ok);
        }

        // cozume giden yolun ilk hamlesini bul; varsa goster ve true don
        public bool ShowHint()
        {
            if (Won || AnyBusy()) return false;
            if (!PHSolver.FirstMove(state, lids, out int from, out int to)) return false;
            ClearHint();
            Deselect();
            UsedHint = true;
            PHSave.stHints++;
            hintCo = StartCoroutine(HintFx(from, to));
            return true;
        }

        void ClearHint()
        {
            if (hintCo != null) StopCoroutine(hintCo);
            hintCo = null;
            foreach (var o in hintObjs) if (o != null) Destroy(o);
            hintObjs.Clear();
        }

        // ipucu: kaynak bardak kendiliginden secilip kalkar, kaynaktan hedefe akan altin noktalardan
        // bir yay cizilir, hedefin ustunde asagi bakan ok ziplar. Oyuncu sadece hedefe dokunur.
        IEnumerator HintFx(int from, int to)
        {
            var src = glasses[from];
            var dst = glasses[to];
            selected = from;
            src.SetSelected(true);
            var glowB = HintGlow(dst);
            var arrowB = HintArrow(dst, false);
            const int nDots = 12;
            var dots = new SpriteRenderer[nDots];
            for (int k = 0; k < nDots; k++)
            {
                var d = new GameObject("IpucuNokta").AddComponent<SpriteRenderer>();
                d.transform.SetParent(transform, false);
                d.sprite = PHArt.Circle;
                d.sortingOrder = 451;
                d.color = new Color(1, 0.82f, 0.38f, 0);
                hintObjs.Add(d.gameObject);
                dots[k] = d;
            }
            PHAudio.Play("sfx_reveal", 0.5f, 0f, 1.15f);
            float tt = 0f;
            float dotSize = 0.30f * Mathf.Max(0.8f, dst.Scale) / PHArt.Circle.bounds.size.x;
            while (tt < 5f)
            {
                tt += Time.unscaledDeltaTime;
                float fade = Mathf.Clamp01((5f - tt) / 0.5f) * Mathf.Clamp01(tt / 0.25f);
                float k = 0.5f + 0.5f * Mathf.Sin(tt * 6f);
                // yay: kaynagin agzindan hedefin agzina, ustten kavis
                Vector3 a = src.LiftedPos + Vector3.up * PHGlass.RimY * src.Scale + Vector3.up * 0.25f;
                Vector3 c = dst.RimWorld + Vector3.up * 0.25f * dst.Scale;
                float lift = 1.2f + 0.25f * Mathf.Abs(c.x - a.x);
                Vector3 m = (a + c) * 0.5f + Vector3.up * lift;
                for (int i = 0; i < nDots; i++)
                {
                    float u = Mathf.Repeat(i / (float)nDots + tt * 0.55f, 1f);
                    Vector3 p = (1 - u) * (1 - u) * a + 2 * (1 - u) * u * m + u * u * c;
                    dots[i].transform.position = p;
                    float sz = dotSize * (0.7f + 0.6f * Mathf.Sin(u * Mathf.PI));
                    dots[i].transform.localScale = new Vector3(sz, sz, 1);
                    dots[i].color = new Color(1, 0.82f, 0.38f, fade * Mathf.Sin(u * Mathf.PI) * 0.95f);
                }
                if (glowB) glowB.color = new Color(1f, 0.80f, 0.35f, (0.35f + 0.35f * k) * fade);
                if (arrowB) { arrowB.color = new Color(1, 1, 1, fade); arrowB.transform.position = dst.RimWorld + Vector3.up * (0.75f + 0.2f * k) * dst.Scale; }
                yield return null;
            }
            foreach (var o in hintObjs) if (o != null) Destroy(o);
            hintObjs.Clear();
            hintCo = null;
        }

        SpriteRenderer HintGlow(PHGlass g)
        {
            var sr = new GameObject("IpucuIsik").AddComponent<SpriteRenderer>();
            sr.transform.SetParent(transform, false);
            sr.sprite = PHArt.Get("fx_glow");
            sr.sortingOrder = 5;
            float sz = 4.6f * g.Scale / sr.sprite.bounds.size.y;
            sr.transform.position = g.Home + Vector3.up * 0.1f * g.Scale;
            sr.transform.localScale = new Vector3(sz * 0.75f, sz, 1f);
            sr.color = new Color(1, 0.8f, 0.35f, 0);
            hintObjs.Add(sr.gameObject);
            return sr;
        }

        // kaynakta yukari bakan (al), hedefte asagi bakan (dok) altin ok
        SpriteRenderer HintArrow(PHGlass g, bool up)
        {
            var sr = new GameObject("IpucuOk").AddComponent<SpriteRenderer>();
            sr.transform.SetParent(transform, false);
            sr.sprite = PHArt.Get("ic_hintarrow");
            sr.sortingOrder = 452;
            float sz = 1.15f * Mathf.Max(0.75f, g.Scale) / sr.sprite.bounds.size.y;
            sr.transform.localScale = new Vector3(sz, sz, 1f);
            sr.transform.rotation = Quaternion.Euler(0, 0, up ? 180f : 0f);
            sr.color = new Color(1, 1, 1, 0);
            hintObjs.Add(sr.gameObject);
            return sr;
        }

        // ana sayfa acikken bardaklar gizlenir
        bool glassesHidden;
        public void SetGlassesVisible(bool v)
        {
            glassesHidden = !v;
            foreach (var g in glasses) if (g != null) g.SetVisible(v);
            UpdateDecorVisible();
        }

        // v2.0 tanitim videosu (?video=1): cozucuyle hamle yap, once bardak secilir sonra dokulur
        public IEnumerator VideoPlay(int maxMoves, float gap)
        {
            for (int m = 0; m < maxMoves && !Won; m++)
            {
                while (AnyBusy()) yield return null;
                if (Won || !PHSolver.FirstMove(state, lids, out int f, out int t)) yield break;
                Deselect();
                TrySelect(f);
                yield return new WaitForSeconds(0.32f);
                while (glasses[t].Busy > 0) yield return null;
                if (selected == f) DoPour(f, t);
                yield return new WaitForSeconds(gap);
            }
        }

#if UNITY_EDITOR
        // gelistirme: hamle kalmamis bir durum yukle ("hamle kalmadi" kartini denemek icin)
        public void DebugStuck()
        {
            var d = new LevelDef { n = LevelNumber, g = new[] { "1,2,1,2", "2,1,2,1", "4,5,4,5" }, h = new int[0], tag = "", par = 0 };
            LoadDef(LevelNumber, d);
            CheckEnd();
        }

        // gelistirme: cozucuyle bolumu kendiliginden oyna (seker/kapak/demleme mekaniklerini uctan uca denemek icin)
        public void DebugAutoSolve() { StopCoroutine(nameof(AutoSolve)); StartCoroutine(nameof(AutoSolve)); }

        IEnumerator AutoSolve()
        {
            while (!Won)
            {
                while (AnyBusy()) yield return null;
                if (Won || !PHSolver.FirstMove(state, lids, out int f, out int t)) yield break;
                Deselect();
                DoPour(f, t);
                yield return new WaitForSeconds(0.25f);
            }
        }

        // gelistirme: kombo yazilari (1, 2, 3) sirayla
        int debugCombo;
        public void DebugCombo()
        {
            debugCombo = debugCombo % 3 + 1;
            var g = glasses[Mathf.Min(debugCombo, glasses.Count - 1)];
            ComboHit?.Invoke(debugCombo, g.RimWorld);
            if (debugCombo >= 3)
            {
                PHFx.I.SteamPuff(g.RimWorld + Vector3.up * 0.3f * g.Scale, g.WidthWorld * 1.6f, 16, 1.5f);
                PHFx.I.Sparkles(g.RimWorld + Vector3.up * 0.4f * g.Scale, PHColors.Gold, 18, 1.4f);
                StartCoroutine(CamShake(0.32f, 0.09f));
            }
            PHAudio.Complete(debugCombo);
        }

        // gelistirme: bolumu aninda kazan (kazanma penceresini denemek icin)
        public void DebugWin()
        {
            if (Won) return;
            Won = true;
            Deselect();
            StartCoroutine(WinSequence());
        }
#endif

        // ---------------- ogretici yardimcilari ----------------

        public Vector3 GlassTopWorld(int i) => glasses[i].RimWorld;
        public Vector3 GlassCenterWorld(int i) => glasses[i].Home;

        // basit ipucu: once tamamlayan, sonra ayni renge, sonra bos bardaga dokme
        public bool FindHint(out int from, out int to)
        {
            from = to = -1;
            int bestScore = int.MaxValue;
            for (int i = 0; i < state.Count; i++)
            {
                if (state[i].Count == 0 || PHRules.IsGlassDone(state[i])) continue;
                PHRules.TopRun(state[i], out int sc, out int sn);
                bool uniform = sn == state[i].Count;
                for (int j = 0; j < state.Count; j++)
                {
                    if (i == j || !PHRules.CanPour(state[i], state[j])) continue;
                    int score;
                    if (state[j].Count == 0) { if (uniform) continue; score = 3; }
                    else
                    {
                        PHRules.TopRun(state[j], out int dc, out int dn);
                        score = dc == sc ? (dn + sn >= PHRules.Cap ? 0 : 1) : 2;
                    }
                    if (score < bestScore) { bestScore = score; from = i; to = j; }
                }
            }
            return from >= 0;
        }

        static List<List<int>> Clone(List<List<int>> s)
        {
            var c = new List<List<int>>(s.Count);
            foreach (var g in s) c.Add(new List<int>(g));
            return c;
        }
    }
}
