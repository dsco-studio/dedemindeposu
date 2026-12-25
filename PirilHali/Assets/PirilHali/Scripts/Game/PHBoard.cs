using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace PirilHali
{
    // Oyun sahnesi (3.0, 3B): kurallar PHCarpet.cs'de (Unity'siz, bot ile ortak); gorunum Scripts/Gor altinda
    // (PHDunya avlu+kamera, PHHaliG hali+kir+kopuk+su, PHAletG aletler, PHPamuk, PHEfekt). Bu sinif ikisini baglar.
    public class PHBoard : MonoBehaviour
    {
        public static PHBoard I { get; private set; }

        // ---------------- disariya acik durum ----------------
        public LevelDef Def { get; private set; }
        public Carpet C { get; private set; }
        public int LevelNumber { get; private set; }
        public bool IsDaily => PHLevels.IsDaily(Def);
        public bool Won { get; private set; }
        public bool InputLocked;
        public bool TutorialMode;                       // ilk bolum ogreticisi (guclendirici/ipucu gizli)
        public Tool CurrentTool { get; private set; } = Tool.Brush;
        public List<Tool> Tools { get; private set; } = new List<Tool> { Tool.Brush };
        public float Water => C == null ? 0 : C.Water;
        public float WaterMax => C == null ? 1 : C.WaterMax;
        public float WaterFrac => C == null ? 1 : Mathf.Clamp01(C.Water / Mathf.Max(1f, C.WaterMax));
        public bool OutOfWater => C != null && C.Water <= 0.001f && !Won;
        public int Strokes { get; private set; }        // bu denemedeki surtme sayisi (baslangic guclendiricisi icin)
        public int SuperStrokes { get; private set; }   // kalan super firca vurusu
        public bool BombArmed { get; private set; }
        public bool UsedBoosters { get; private set; }
        public int WaterBought { get; private set; }    // bu denemede alinan su paketi (fiyat artar)

        public event Action Changed;                    // su, hedef, alet (HUD yenilensin)
        public event Action LevelWon;
        public event Action WashDone;                   // hedef tamam: HUD cekilir, final baslar
        public event Action MovesRanOut;                // su bitti
        public event Action<CarpetObj, Vector3> ObjCollected;
        public event Action<Tool> ToolSuggested;        // yanlis alet: HUD dogru aleti titretir
        public event Action FirstStroke;

        // ---------------- sahne ----------------
        Camera cam; PHDunya dunya; PHHaliG hali; PHAletG alet; PHPamuk pamuk; SpriteRenderer hintSR; Transform nesneKok; MeshFilter yirtikM; bool evde = true, ilk = true, acik;
        Color32 hairCol, paintCol; readonly Dictionary<CarpetObj, Transform> objT = new Dictionary<CarpetObj, Transform>(); readonly Dictionary<CarpetObj, MeshRenderer> objR = new Dictionary<CarpetObj, MeshRenderer>(); float tearsDirtyT = -1;
        public const float HW = PHHaliG.W, HL = PHHaliG.L, Ust = PHHaliG.Ust; public const float CellW = HW / Carpet.GW, CellH = HL / Carpet.GH;

        public static PHBoard Create(Transform parent, Camera cam)
        {
            var go = new GameObject("Tahta"); go.transform.SetParent(parent, false); var b = go.AddComponent<PHBoard>(); I = b; b.cam = cam; b.Build(); return b;
        }
        void Build()
        {
            dunya = PHDunya.Kur(transform, cam); hali = PHHaliG.Kur(transform); alet = PHAletG.Kur(transform); pamuk = PHPamuk.Kur(transform); nesneKok = new GameObject("Nesneler").transform; nesneKok.SetParent(transform, false);
            var y = new GameObject("Yirtiklar"); y.transform.SetParent(nesneKok, false); yirtikM = y.AddComponent<MeshFilter>(); yirtikM.sharedMesh = new Mesh { name = "Yirtik" }; PHModel.Ayar(y.AddComponent<MeshRenderer>(), PHModel.Malzeme(Color.white), false);
            var h = new GameObject("Ipucu"); h.transform.SetParent(transform, false); hintSR = h.AddComponent<SpriteRenderer>(); hintSR.sharedMaterial = PHArt.SpriteMat; hintSR.sprite = PHArt.Icon("hintarrow"); hintSR.sortingOrder = 520; hintSR.enabled = false;
        }

        // hucre (0..32, 0..40) <-> dunya; hali merkezde, y = halinin ustu
        public Vector3 CellToWorld(float cx, float cy) => new Vector3(cx / Carpet.GW * HW - HW / 2, Ust, cy / Carpet.GH * HL - HL / 2);
        public Vector2 WorldToCell(Vector3 w) => new Vector2((w.x + HW / 2) / HW * Carpet.GW, (w.z + HL / 2) / HL * Carpet.GH);
        public Vector3 Nokta(float u, float v) => new Vector3((u - .5f) * HW, Ust, (v - .5f) * HL);

        // ---------------- bolum yukleme ----------------
        public void LoadLevel(int number) => LoadDef(number, PHLevels.Get(number));
        public void LoadDaily(LevelDef d) => LoadDef(0, d);
        public void Restart() => LoadDef(LevelNumber, IsDaily ? Def : PHLevels.Get(LevelNumber));
        public void NextLevel(int number, Action done) => StartCoroutine(NextRoutine(number, done));
        IEnumerator NextRoutine(int number, Action done) { InputLocked = true; LoadLevel(number); yield return new WaitForSeconds(0.9f); done?.Invoke(); }

        // v = false: ana sayfa (avlu, ipte son yikanan hali, ortada Pamuk)
        public void SetVisible(bool v)
        {
            if (v) return; Durdur(); evde = true; acik = false; hintSR.enabled = false; hali.Gorun(false); nesneKok.gameObject.SetActive(false); alet.Goster(false); hali.Bas(Vector3.zero, 1, 0); PHEfekt.Temizle(); int son = Mathf.Max(1, PHSave.level - 1); hali.IpDesen(PHCarpetArt.Name(PHLevels.Get(son).carpet)); hali.AsiliYap(); pamuk.Bak = null; pamuk.Otur(new Vector3(.12f, 0, 2.7f), 0, 3.65f); dunya.Isik(IsikOf(PHSave.level)); dunya.Git(PHDunya.Bakis.Ev, ilk ? 0 : .9f); ilk = false;
        }
        static int IsikOf(int n) => n <= 0 ? 1 : (n - 1) / 10 % 4;

        // bolume bagli coroutine'ler (yeni bolum yuklenince durdurulur)
        readonly List<Coroutine> levelCos = new List<Coroutine>();
        Coroutine Run(IEnumerator e) { var c = StartCoroutine(e); levelCos.Add(c); return c; }
        void Durdur() { foreach (var c in levelCos) if (c != null) StopCoroutine(c); levelCos.Clear(); hali.StopAllCoroutines(); }

        void LoadDef(int number, LevelDef d)
        {
            Durdur(); ranOutPending = false; Def = d; LevelNumber = number; Won = false; Strokes = 0; SuperStrokes = 0; BombArmed = false; UsedBoosters = false; WaterBought = 0; WaterByAd = 0; stroking = false; hintSR.enabled = false; wrongShown = 0; finalde = false; oto = false; kalkan = 0;
            C = new Carpet(d); C.Water = C.WaterMax = d.water; C.ObjDone += OnObjDone;
            C.TearDone += t => { PHSave.stTears++; PHAudio.Found(); PHHaptics.Play(PHHaptics.Kind.Light); PHEfekt.Pirilti(TearCenter(t), 9, new Color(1f, 0.85f, 0.45f)); Changed?.Invoke(); };
            Tools = PHRules.ToolsFor(d); CurrentTool = Tools[0];
            var rng = new System.Random(d.seed); hairCol = rng.Next(3) switch { 0 => new Color32(240, 236, 228, 255), 1 => new Color32(222, 146, 74, 255), _ => new Color32(118, 114, 108, 255) }; paintCol = rng.Next(2) == 0 ? new Color32(38, 112, 214, 255) : new Color32(212, 40, 52, 255);
            string ad = PHCarpetArt.Name(d.carpet); hali.Yukle(ad, hairCol, paintCol); hali.KopukErime = .07f; hali.SuKuruma = .018f; hali.Kir(C, 0, true); hali.Bas(Vector3.zero, 1, 0); hali.IpDesen(ad); hali.IptenAl(); BuildObjects(); PHEfekt.Temizle();
            evde = false; dunya.Isik(IsikOf(number)); dunya.Git(PHDunya.Bakis.Bolum, .85f); pamuk.Otur(new Vector3(3.05f, 0, 7.15f), 0, 1.75f); alet.Dinlen(); alet.Goster(true); acik = false; Run(Acilis()); Changed?.Invoke();
        }
        IEnumerator Acilis()
        {
            nesneKok.gameObject.SetActive(false); yield return hali.Ac(PHDebugTour.ShotDir != null ? .05f : .85f); nesneKok.gameObject.SetActive(true); acik = true;
            foreach (var kv in objT) { var t = kv.Value; var o = t.localScale; StartCoroutine(PHAnim.Run(.3f, k => { if (t != null) t.localScale = o * Mathf.LerpUnclamped(.2f, 1, PHAnim.OutBack(k, 2)); })); }
        }

        // ---------------- nesneler ----------------
        static readonly string[] ItemNames = { "it_ring", "it_marble", "it_key", "it_button", "it_earring", "it_coin" }; static readonly string[] ItemModel = { "yuzuk", "misket", "anahtar", "dugme", "kupe", "para" };
        public static string ItemSprite(int v) => "Obj/" + ItemNames[Mathf.Clamp(v, 0, ItemNames.Length - 1)];
        void BuildObjects()
        {
            foreach (var kv in objT) if (kv.Value) Destroy(kv.Value.gameObject); objT.Clear(); objR.Clear();
            foreach (var o in C.objs)
            {
                string mo; float b; Material m = null; float a = (o.variant * 47 + (int)(o.x * 13)) % 360; var p = CellToWorld(o.x, o.y);
                switch (o.kind)
                {
                    case ObjKind.Gum: mo = "sakiz"; b = 1.02f; m = PHModel.Malzeme(PHModel.H(o.variant == 0 ? "7CC45A" : "F27FA5")); break;
                    case ObjKind.Stone: mo = "tas" + Mathf.Abs(o.variant) % 3; b = .95f; break;
                    case ObjKind.Item: mo = ItemModel[Mathf.Clamp(o.variant, 0, 5)]; b = .92f; m = PHModel.Malzeme(Color.white, 0, -.55f); p.y -= .10f; break;
                    default: mo = "dugum"; b = 1.12f; p.z = o.y > Carpet.GH / 2 ? HL / 2 + .20f : -HL / 2 - .20f; p.y = .05f; break;
                }
                var r = PHModel.Koy(nesneKok, mo, p, a, b, m); objT[o] = r.transform; objR[o] = r;
            }
            BuildTears();
        }

        // yirtik: koyu yarik + kenar iplikleri; dikilen parca kirmizi capraz dikis olur. Hepsi tek orgu.
        readonly List<Vector3> yv = new List<Vector3>(), yn = new List<Vector3>(); readonly List<Color32> yc = new List<Color32>(); readonly List<Vector4> ye = new List<Vector4>(); readonly List<int> yt = new List<int>();
        void Cubuk(Vector3 a, Vector3 b, float r, Color32 c, float mal, float par, float yassi = 1)
        {
            var d = (b - a).normalized; var x = Vector3.Cross(Vector3.up, d).normalized; if (x.sqrMagnitude < .5f) x = Vector3.right; var y = Vector3.Cross(d, x); int o = yv.Count; const int N = 6;
            for (int j = 0; j < 2; j++) for (int i = 0; i < N; i++) { float q = i * Mathf.PI * 2 / N; var n = x * Mathf.Cos(q) + y * Mathf.Sin(q) * yassi; yv.Add((j == 0 ? a : b) + n * r); yn.Add((x * Mathf.Cos(q) * yassi + y * Mathf.Sin(q)).normalized); yc.Add(c); ye.Add(new Vector4(1, 0, par, mal / 255f)); }
            for (int i = 0; i < N; i++) { int k = (i + 1) % N; yt.Add(o + i); yt.Add(o + N + i); yt.Add(o + N + k); yt.Add(o + i); yt.Add(o + N + k); yt.Add(o + k); }
        }
        void BuildTears()
        {
            yv.Clear(); yn.Clear(); yc.Clear(); ye.Clear(); yt.Clear();
            if (C != null) foreach (var t in C.tears)
                for (int s = 0; s < t.sewn.Length; s++)
                {
                    var a = CellToWorld(t.px[s], t.py[s]); var b = CellToWorld(t.px[s + 1], t.py[s + 1]); var d = b - a; float l = d.magnitude; d /= Mathf.Max(l, .001f); var yan = Vector3.Cross(Vector3.up, d); var ek = d * .05f; var rr = new System.Random(s * 31 + (int)(t.px[0] * 7));
                    if (!t.sewn[s])
                    {
                        Cubuk(a - ek, b + ek, .115f, new Color32(26, 17, 14, 255), 0, 0, .12f); int n = Mathf.Max(3, (int)(l / .07f));
                        for (int k = 0; k < n; k++) { float q = (k + (float)rr.NextDouble()) / n, u = .09f + .10f * (float)rr.NextDouble(); int y = k % 2 == 0 ? 1 : -1; var p = Vector3.Lerp(a, b, q) + yan * y * .13f; Cubuk(p + Vector3.up * .005f, p - yan * y * u + d * ((float)rr.NextDouble() - .5f) * .12f + Vector3.up * .035f, .012f, k % 3 == 0 ? new Color32(222, 200, 160, 255) : new Color32(168, 72, 56, 255), 7, .05f); }
                    }
                    else { int n = Mathf.Max(2, Mathf.RoundToInt(l / .16f)); for (int k = 0; k < n; k++) { var p = Vector3.Lerp(a, b, (k + .5f) / n) + Vector3.up * .02f; Cubuk(p - yan * .15f - d * .06f, p + yan * .15f + d * .06f, .024f, new Color32(226, 58, 48, 255), 7, .12f); } Cubuk(a, b, .02f, new Color32(150, 60, 48, 255), 7, .05f, .5f); }
                }
            var m = yirtikM.sharedMesh; m.Clear(); if (yv.Count == 0) return; m.SetVertices(yv); m.SetNormals(yn); m.SetColors(yc); m.SetUVs(0, ye); m.SetTriangles(yt, 0); m.RecalculateBounds();
        }
        Vector3 TearCenter(Tear t) => CellToWorld((t.px[0] + t.px[t.px.Length - 1]) / 2, (t.py[0] + t.py[t.py.Length - 1]) / 2);

        void OnObjDone(CarpetObj o)
        {
            objT.TryGetValue(o, out var t); Vector3 p = t ? t.position : CellToWorld(o.x, o.y);
            switch (o.kind)
            {
                case ObjKind.Gum: PHAudio.Gum(); PHSave.stGum++; break;
                case ObjKind.Stone: PHAudio.Play("sfx_tas", 0.7f, 0.1f); PHSave.stStones++; break;
                case ObjKind.Item: PHAudio.Found(); PHSave.stItems++; PHSave.itemsSeen |= 1 << o.variant; pamuk.Mutlu(1.2f); break;
                case ObjKind.Knot: PHAudio.Found(); PHSave.stKnots++; break;
            }
            PHHaptics.Play(o.kind == ObjKind.Item ? PHHaptics.Kind.Medium : PHHaptics.Kind.Light); if (t) StartCoroutine(Collect(o, t)); ObjCollected?.Invoke(o, p); Changed?.Invoke();
        }
        IEnumerator Collect(CarpetObj o, Transform t)
        {
            Vector3 p0 = t.position, s0 = t.localScale; Quaternion q0 = t.rotation;
            if (o.kind == ObjKind.Item)
            {
                if (objR.TryGetValue(o, out var r)) r.sharedMaterial = PHModel.Malzeme(Color.white, 0, .12f); PHEfekt.Pirilti(p0 + Vector3.up * .3f, 14, new Color(1f, 0.9f, 0.5f)); PHEfekt.Halka(p0 + Vector3.up * .05f, .4f, 2.2f, .5f, new Color(1, .95f, .7f, .8f));
                yield return PHAnim.Run(0.45f, k => { if (t == null) return; t.position = p0 + Vector3.up * 1.6f * PHAnim.OutBack(k); t.localScale = s0 * (1 + .9f * PHAnim.OutBack(k)); t.rotation = Quaternion.Euler(-55 * k, 0, 0) * Quaternion.Euler(0, 360 * PHAnim.OutCubic(k), 0) * q0; }, false);
                yield return new WaitForSeconds(0.22f); if (t == null) yield break; var a = t.position; var sa = t.localScale; Vector3 h = cam.ScreenToWorldPoint(new Vector3(Screen.width * 0.5f, Screen.height * 0.87f, 24f));
                yield return PHAnim.Run(0.5f, k => { if (t == null) return; float e = PHAnim.InCubic(k); t.position = Vector3.Lerp(a, h, e) + Vector3.up * Mathf.Sin(k * Mathf.PI) * 1.0f; t.localScale = sa * Mathf.Lerp(1f, 0.3f, e); t.Rotate(0, 400 * Time.deltaTime, 0, Space.World); }, false);
                if (t) t.gameObject.SetActive(false); yield break;
            }
            if (o.kind == ObjKind.Knot) { PHEfekt.Pirilti(p0, 8, new Color(1f, 0.85f, 0.5f)); yield return PHAnim.Run(0.4f, k => { if (t == null) return; t.localScale = s0 * (1f - k); t.position = p0 + Vector3.up * k * .8f; t.Rotate(0, 900 * Time.deltaTime, 0); }, false); if (t) t.gameObject.SetActive(false); yield break; }
            float yon = p0.x < 0 ? -1 : 1; if (o.kind == ObjKind.Stone) { PHEfekt.Toz(p0, 6, new Color(.62f, .53f, .42f, .8f), .3f, 1.6f); PHAudio.Play("sfx_pat", .35f, .1f, 1.3f); }
            yield return PHAnim.Run(0.75f, k => { if (t == null) return; float s = k * .75f; t.position = new Vector3(p0.x + yon * 7.5f * s, Mathf.Max(.05f, p0.y + 7.4f * s - 11.5f * s * s), p0.z + 1.2f * s); t.Rotate(new Vector3(300, 200, yon * -420) * Time.deltaTime); if (k > .8f) t.localScale = s0 * (1 - (k - .8f) * 5); }, false); if (t) t.gameObject.SetActive(false);
        }
        void GumHit(CarpetObj o)
        {
            if (!objT.TryGetValue(o, out var t) || t == null) return; PHAudio.Gum(); t.localScale = Vector3.one * .78f; Run(PHAnim.Punch(t, 0.25f, 0.25f)); PHEfekt.Toz(t.position + Vector3.up * .1f, 6, o.variant == 0 ? new Color(0.45f, 0.75f, 0.35f) : new Color(0.95f, 0.5f, 0.66f), .2f, 1.5f);
        }

        // ---------------- giris ----------------
        public Vector3? Gosterim; public bool Suruyor => stroking;      // ogretici: alet bu noktada gezinir
        bool stroking, strokeOnCarpet, strokeMoved, oto, finalde, aletTut, aletCalis; Vector2 lastCell, downCell; float downT, strokeLen, kalkan, spotT, efT, izMes; Vector3 toolWorld; int wrongShown; float wrongCooldown; public Func<Vector2, bool> TapFilter;           // ogretici: belirli bolgeye izin
        static bool Dokunmatik(Pointer p) => p is Touchscreen;

        void Update()
        {
            if (C == null || evde) return; float dt = Time.deltaTime; spotT += dt;
            if (spotT > 1.4f && !Won && !InputLocked && acik) { spotT = 0f; if (C.CleanFrac * 100f >= C.Def.cleanPct - 5f) SpotRemaining(); }
            var p = Pointer.current; bool canPlay = !InputLocked && !Won && acik && p != null;
            if (!oto && !finalde)
            {
                aletTut = aletCalis = false;
                if (canPlay)
                {
                    bool pressed = p.press.isPressed; Vector2 sp = p.position.ReadValue(); Vector3 w = dunya.Zemin(sp);
                    if (pressed && !stroking && p.press.wasPressedThisFrame)
                    {
                        bool inArea = Mathf.Abs(w.x) < HW / 2 + .45f && Mathf.Abs(w.z) < HL / 2 + .55f;
                        if (!OverUI(sp) && inArea && (TapFilter == null || TapFilter(w))) { stroking = true; strokeMoved = false; strokeLen = 0; izMes = 9; downCell = lastCell = WorldToCell(w); downT = PHTime.T; strokeOnCarpet = false; HideHint(); }
                    }
                    if (stroking && pressed)
                    {
                        Vector2 cell = WorldToCell(w); if ((cell - downCell).magnitude > 0.45f) strokeMoved = true; if (!PHRules.TapTool(CurrentTool) && !BombArmed && strokeMoved) kalkan += StrokeSegment(lastCell, cell);
                        lastCell = cell; toolWorld = w + new Vector3(0, 0, Dokunmatik(p) ? .22f : 0); aletTut = true; aletCalis = strokeMoved && !PHRules.TapTool(CurrentTool) && !BombArmed;
                    }
                    if (stroking && (!pressed || strokeMoved && !Won && C.Water <= .001f)) EndStroke();      // su bitince parmak kalkmasa da kart gelsin
                }
                else if (stroking) EndStroke();
            }
            float rem = kalkan; kalkan = 0; if (!finalde) { bool super = SuperStrokes > 0; alet.Guncelle(PHAletG.Ad(CurrentTool, super, BombArmed), Gosterim ?? toolWorld, aletTut || Gosterim.HasValue, aletCalis, dt); hali.Bas(alet.Yer, .85f, aletCalis && CurrentTool != Tool.Hose && CurrentTool != Tool.Spray ? 1 : 0); if (aletCalis) Effects(alet.Yer, rem, dt); PHAudio.Scrub(super ? Tool.Brush : CurrentTool, aletCalis ? Mathf.Clamp01(alet.Hiz.magnitude / 14f) : 0f, Mathf.Clamp01(rem / 60f)); }
            pamuk.Bak = aletTut || finalde ? alet.Yer : (Vector3?)null; hali.Kir(C, dt, false); if (tearsDirtyT >= 0) { tearsDirtyT = -1; BuildTears(); } oto = false;
        }

        // basilan nokta bir arayuz ogesinin ustunde mi (dugme, panel): EventSystem guncellemesinin sirasina bagli kalmadan
        static readonly List<RaycastResult> rayHits = new List<RaycastResult>();
        static bool OverUI(Vector2 sp) { var es = EventSystem.current; if (es == null) return false; var ped = new PointerEventData(es) { position = sp }; rayHits.Clear(); es.RaycastAll(ped, rayHits); return rayHits.Count > 0; }

        float StrokeSegment(Vector2 a, Vector2 b)
        {
            float len = Vector2.Distance(a, b);
            if (len < 0.0001f) return 0;
            int n = Mathf.Max(1, Mathf.CeilToInt(len / PHRules.StampStep));
            float removed = 0, onLen = 0;
            int tearsBefore = SewnCount();
            bool super = SuperStrokes > 0;
            for (int k = 1; k <= n; k++)
            {
                if (C.Water <= 0) break;
                var c = Vector2.Lerp(a, b, k / (float)n);
                bool on = c.x > -0.5f && c.y > -1.2f && c.x < Carpet.GW + 0.5f && c.y < Carpet.GH + 1.2f;
                if (!on) continue;
                float segCost = len / n * PHRules.Cost(CurrentTool) * (super ? 0.5f : 1f);
                C.Water = Mathf.Max(0, C.Water - segCost);
                onLen += len / n;
                float r1 = C.Stamp(super ? Tool.Brush : CurrentTool, c.x, c.y, super); removed += r1; izMes += len / n * CellW; if (izMes > .20f) { izMes = 0; Iz(CellToWorld(c.x, c.y), b - a, r1, super); }
            }
            if (onLen > 0) { strokeOnCarpet = true; strokeLen += onLen; }
            if (SewnCount() != tearsBefore) tearsDirtyT = 0;
            if (onLen > 0) Changed?.Invoke();
            CheckWrongTool();
            CheckWin();
            return removed;
        }

        int SewnCount() { int k = 0; foreach (var t in C.tears) foreach (var s in t.sewn) if (s) k++; return k; }

        // her damganin gorunen izi: kopuk, su, kirlilik ve havin yatma yonu
        void Iz(Vector3 w, Vector2 d, float r1, bool super)
        {
            var yon = new Vector3(d.x, 0, d.y); float g = Mathf.Clamp01(r1 / 90f); float kir = C.lastRemovedLayer switch { (int)Lay.Mud => .95f, (int)Lay.Coffee => .75f, (int)Lay.Stubborn => .5f, (int)Lay.Mold => .5f, (int)Lay.Dust => .50f, _ => .12f };
            switch (super ? Tool.Brush : CurrentTool)
            {
                case Tool.Brush: hali.Damga(w, super ? 1.25f : .78f, (super ? .72f : .55f) + g * (super ? .22f : .35f), .09f + g * .06f, kir * g, .18f + .4f * g); hali.Yon(w, super ? 1.15f : .72f, yon, 1); break;
                case Tool.Hose: hali.Damga(w, .95f, -.80f, .55f, kir * g * .8f, .5f); break;
                case Tool.Spray: hali.Damga(w, .62f, .40f + g * .22f, .06f, 0, .4f); break;
                case Tool.Roller: hali.Yon(w, .78f, yon, .85f); hali.Damga(w, .7f, -.25f, 0, 0, 0); break;
                case Tool.Steam: hali.Damga(w, .72f, -.14f, .07f, 0, .2f); hali.Yon(w, .7f, yon, .7f); break;
                case Tool.Comb: hali.Yon(w, .7f, yon, 1); break;
            }
        }

        void EndStroke()
        {
            stroking = false;
            bool tap = !strokeMoved && PHTime.T - downT < 0.45f;
            if (tap) DoTap(downCell);
            else if (strokeOnCarpet)
            {
                Strokes++;
                if (Strokes == 1) FirstStroke?.Invoke();
                if (SuperStrokes > 0) { SuperStrokes--; Changed?.Invoke(); }
                // kisa dokunus-surtme: en az yarim hucre su
                if (strokeLen < 0.5f) C.Water = Mathf.Max(0, C.Water - (0.5f - strokeLen) * PHRules.Cost(CurrentTool));
            }
            C.Stroke++;
            Changed?.Invoke();
            CheckWin();
            if (!Won && C.Water <= 0.001f) Run(RanOutSoon());
        }

        bool ranOutPending;
        IEnumerator RanOutSoon()
        {
            if (ranOutPending) yield break;
            ranOutPending = true;
            yield return new WaitForSeconds(0.5f);
            while (PHApp.I.ModalCount() > 0) yield return null;      // kart acilirken surtmeye devam eden parmak kalkinca ikinci bir "su bitti" karti acilmasin
            ranOutPending = false;
            if (!Won && C.Water <= 0.001f) { PHAudio.Fail(); MovesRanOut?.Invoke(); }
        }

        void DoTap(Vector2 cell)
        {
            if (BombArmed)
            {
                BombArmed = false;
                UseBombAt(cell);
                return;
            }
            var hit = C.Tap(CurrentTool, cell.x, cell.y);
            if (hit != null)
            {
                if (hit.kind == ObjKind.Gum && CurrentTool != Tool.Scraper)
                {
                    SuggestTool(Tool.Scraper);
                }
                else
                {
                    if (hit.kind == ObjKind.Gum) { C.Water = Mathf.Max(0, C.Water - PHRules.ScrapeCost); if (!hit.done) GumHit(hit); }
                    Strokes++;
                    if (Strokes == 1) FirstStroke?.Invoke();
                }
                Changed?.Invoke();
                CheckWin();
                if (!Won && C.Water <= 0.001f) Run(RanOutSoon());
                return;
            }
            if (CurrentTool == Tool.Scraper) { PHAudio.Error(); return; }
            // surtmesiz dokunus: kucuk bir damga (yarim hucre su)
            if (cell.x > -0.5f && cell.y > -0.5f && cell.x < Carpet.GW + 0.5f && cell.y < Carpet.GH + 0.5f && C.Water > 0)
            {
                C.Water = Mathf.Max(0, C.Water - 0.5f * PHRules.Cost(CurrentTool));
                C.Stamp(SuperStrokes > 0 ? Tool.Brush : CurrentTool, cell.x, cell.y, SuperStrokes > 0);
                Changed?.Invoke();
                CheckWrongTool();
                CheckWin();
            }
        }

        void CheckWrongTool()
        {
            if (C.wrongToolHits < 25 || PHTime.T < wrongCooldown) return;
            C.wrongToolHits = 0;
            wrongCooldown = PHTime.T + 6f;
            // aletin altindaki hucre icin dogru alet
            int ix = Mathf.Clamp((int)lastCell.x, 0, Carpet.GW - 1), iy = Mathf.Clamp((int)lastCell.y, 0, Carpet.GH - 1);
            var best = PHRules.BestToolAt(C, Carpet.Idx(ix, iy));
            if (best != CurrentTool && Tools.Contains(best)) SuggestTool(best);
        }

        void SuggestTool(Tool t)
        {
            PHAudio.Error();
            ToolSuggested?.Invoke(t);
        }

        public void SetTool(Tool t)
        {
            if (!Tools.Contains(t)) return;
            if (BombArmed) BombArmed = false;
            CurrentTool = t;
            PHAudio.Select();
            Changed?.Invoke();
        }

        void CheckWin()
        {
            if (Won || !C.Won) return;
            Won = true;
            Changed?.Invoke();
            Run(WinRoutine());
        }

        // hedef tamam: kopuk cosar -> hortumla durulama (parmagini basan kendi durular) -> gunes seridi -> hali sarilir, duvardaki ipe asilir
        bool atla; IEnumerator Bekle(float s) { for (float t = 0; t < s && !atla; t += Time.deltaTime) { var p = Pointer.current; if (p != null && p.press.wasPressedThisFrame) atla = true; yield return null; } }
        IEnumerator WinRoutine()
        {
            InputLocked = true; stroking = false; atla = false; HideHint(); WashDone?.Invoke(); bool az = PHSave.reduceMotion || PHDebugTour.ShotDir != null; yield return new WaitForSeconds(0.12f);
            float[][] start = new float[(int)Lay.Count][]; for (int l = 0; l < (int)Lay.Count; l++) start[l] = (float[])C.lay[l].Clone(); PHAudio.Play("sfx_kopur", 0.55f, 0.04f); PHHaptics.Play(PHHaptics.Kind.Medium); Vector3 son = alet.Yer; son.x = Mathf.Clamp(son.x, -3.5f, 3.5f); son.z = Mathf.Clamp(son.z, -5, 5);
            // kopuk son noktadan halka halka yayilir
            var kare = new List<Vector3>(); for (int j = 0; j < 9; j++) for (int i = 0; i < 6; i++) kare.Add(new Vector3((i + .5f) / 6 * HW - HW / 2 + UnityEngine.Random.Range(-.25f, .25f), Ust, (j + .5f) / 9 * HL - HL / 2 + UnityEngine.Random.Range(-.25f, .25f))); kare.Sort((x, y) => (x - son).sqrMagnitude.CompareTo((y - son).sqrMagnitude)); int kk = 0; hali.KopukErime = .01f;
            yield return PHAnim.Run(az ? .1f : 0.46f, t => { for (int l = 0; l < (int)Lay.Count; l++) for (int i = 0; i < start[l].Length; i++) C.lay[l][i] = start[l][i] * (1 - t); while (kk < kare.Count && kk <= t * kare.Count) { var q = kare[kk++]; hali.Damga(q, 1.15f, UnityEngine.Random.Range(1.70f, 1.96f), .25f, .10f, .5f); if (kk % 2 == 0) PHEfekt.KopukPuf(q, 2, .5f, .26f, 1.2f); if (kk % 3 == 0) PHEfekt.Balon(q, 2, .6f, .30f); } }, false);
            Array.Clear(C.wet, 0, C.wet.Length); Array.Clear(C.foam, 0, C.foam.Length);
            if (!az) { yield return new WaitForSeconds(.12f); yield return Durula(); }
            hali.KopukErime = 2.2f; hali.SuKuruma = .10f; alet.Goster(false); StartCoroutine(hali.Parla(.75f)); PHAudio.Play("sfx_parla", .6f, 0); PHHaptics.Play(PHHaptics.Kind.Success); pamuk.Zipla(2); for (int k = 0; k < 22; k++) PHEfekt.Pirilti(Nokta(UnityEngine.Random.value, UnityEngine.Random.value), 2, new Color(1f, 0.95f, 0.72f), .5f, .5f); yield return Bekle(.30f); PHAudio.Meow(); yield return Bekle(az ? .1f : .55f);
            // ipe
            finalde = false; dunya.Git(PHDunya.Bakis.Duvar, az || atla ? .25f : 1.0f); StartCoroutine(hali.Sar(az || atla ? .12f : .50f)); nesneKok.gameObject.SetActive(false); yield return Bekle(az ? .1f : .46f); pamuk.Otur(new Vector3(2.22f, 0, 6.5f), 0, 2.2f); pamuk.Bak = new Vector3(0, 4.5f, 7.6f); StartCoroutine(hali.As(az ? .05f : .60f)); yield return Bekle(az ? .1f : .62f);
            PHEfekt.Pirilti(new Vector3(0, 4.4f, 7.2f), 16, new Color(1f, 0.95f, 0.72f), 2.4f, .5f); evde = true; LevelWon?.Invoke();
        }
        IEnumerator Durula()
        {
            // hortum kopuklu yerleri serit serit kendisi durular; parmagini gezdiren oyuncu dizginleri eline alir. Kopuk kalmayinca biter.
            finalde = true; const int NX = 6, NZ = 9; var kopuklu = new bool[NX * NZ]; for (int i = 0; i < kopuklu.Length; i++) kopuklu[i] = true; int kalan = kopuklu.Length; float t = 0, ses = 0, durgun = 9, hizO = LevelNumber > 40 ? 30f : 24f, sag = 1; Vector2 sonP = default;
            Vector3 h = new Vector3(-3.4f, Ust, 5.2f), son = h; alet.Birak(h); Vector3 Hucre(int i) => new Vector3((i % NX + .5f) / NX * HW - HW / 2, Ust, HL / 2 - (i / NX + .5f) / NZ * HL);
            while (kalan > 0 && t < 5.5f)
            {
                float dt = Mathf.Min(Time.deltaTime, .05f); t += dt; var p = Pointer.current; bool elde = false; if (p != null && p.press.isPressed) { var ps = p.position.ReadValue(); durgun = (ps - sonP).sqrMagnitude > 3f ? 0 : durgun + dt; sonP = ps; var w = dunya.Zemin(ps); if (durgun < .22f && Mathf.Abs(w.x) < 4.8f && Mathf.Abs(w.z) < 6.4f) { h = w; elde = true; } } else durgun = 9;
                if (!elde)
                {
                    int sat = -1; for (int i = 0; i < kopuklu.Length && sat < 0; i++) if (kopuklu[i]) sat = i / NX; int he = -1; for (int q = 0; q < NX; q++) { int x = sag > 0 ? NX - 1 - q : q; if (kopuklu[sat * NX + x]) { he = sat * NX + x; break; } }
                    var hv = Hucre(he) + new Vector3(sag * .35f, 0, -.25f); h = Vector3.MoveTowards(h, hv, hizO * dt); if ((h - hv).sqrMagnitude < .01f) sag = -sag;
                }
                alet.Guncelle("hortum", h, true, true, dt); var y = alet.Yer; int n = Mathf.Clamp(Mathf.CeilToInt((y - son).magnitude / .45f), 1, 10); for (int i = 1; i <= n; i++) { var d = Vector3.Lerp(son, y, i / (float)n); hali.Damga(d, 1.75f, -.90f, .8f, .08f, .5f); for (int q = 0; q < kopuklu.Length; q++) if (kopuklu[q]) { var m = Hucre(q) - d; m.y = 0; if (m.sqrMagnitude < 1.10f) { kopuklu[q] = false; kalan--; } } }
                son = y; efT += dt; if (efT > .03f) { efT = 0; PHEfekt.Damla(y, 3, new Color(.92f, .98f, 1, .95f), .25f, 2.9f, .15f); PHEfekt.KopukPuf(y, 1, .7f, .24f, 2.4f); if (UnityEngine.Random.value < .3f) PHEfekt.Balon(y, 1, .7f, .3f); }
                PHAudio.Surdur("loop_hortum", .8f, 1.02f + .05f * Mathf.Sin(t * 5)); PHAudio.Surdur("loop_kopuk", .3f); ses -= dt; if (ses <= 0) { ses = .42f; PHHaptics.Play(PHHaptics.Kind.Light); } pamuk.Bak = y; yield return null;
            }
            for (int j = 0; j < 9; j++) for (int i = 0; i < 6; i++) hali.Damga(new Vector3((i + .5f) / 6 * HW - HW / 2, Ust, (j + .5f) / 9 * HL - HL / 2), 1.3f, -.6f, .05f, 0, .3f); alet.Guncelle("hortum", h, true, false, .016f); if ((alet.Yer - new Vector3(3.3f, 0, 7)).magnitude < 4) pamuk.Silkelen();
        }

        // ---------------- guclendiriciler ----------------
        public void AddWater(float amount, bool bought)
        {
            if (C == null) return;
            C.Water += amount;
            C.WaterMax = Mathf.Max(C.WaterMax, C.Water);
            if (bought) WaterBought++;
            PHAudio.Play("sfx_spray", 0.6f, 0f, 1.2f);
            Changed?.Invoke();
        }
        public float WaterPack => Mathf.Max(10f, Mathf.Ceil(Def.water * 0.25f / 5f) * 5f);
        public int WaterByAd { get; private set; }

        // su bitti penceresinden: depo paketi (reklam ya da jeton); oyun kaldigi yerden surer
        public void AddWaterPack(bool byAd)
        {
            if (byAd) WaterByAd++; else WaterBought++;
            AddWater(WaterPack, false);
            InputLocked = false;
        }

        public void AddSuperStrokes(int n) { SuperStrokes += n; UsedBoosters = true; PHAudio.Play("sfx_star", 0.6f); Changed?.Invoke(); }

        public void ArmBomb() { BombArmed = true; UsedBoosters = true; PHAudio.Select(); Changed?.Invoke(); }
        public void CancelBomb() { BombArmed = false; Changed?.Invoke(); }

        void UseBombAt(Vector2 cell)
        {
            C.Bomb(cell.x, cell.y); var w = CellToWorld(cell.x, cell.y); PHAudio.Play("sfx_bomba", 1f, 0.03f); PHHaptics.Play(PHHaptics.Kind.Medium); dunya.Sars(.14f, .3f); PHEfekt.Halka(w + Vector3.up * .1f, .6f, 4.6f, .55f, new Color(1, 1, 1, .9f)); PHEfekt.KopukPuf(w, 26, .9f, .42f, 4.2f); PHEfekt.Balon(w, 14, 1.3f, .36f); PHEfekt.Buhar(w, 8, 1.0f, 1.3f);
            for (int i = 0; i < 9; i++) { float a = i * .7f; hali.Damga(w + new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * (i == 0 ? 0 : 1.0f), 1.0f, 1.9f, .4f, .2f, .4f); } Changed?.Invoke(); CheckWin();
        }

        public int UseMagnet()
        {
            UsedBoosters = true;
            int k = C.Magnet();
            if (k > 0) PHAudio.Magnet();
            Changed?.Invoke();
            CheckWin();
            return k;
        }

        public bool HasMagnetTargets
        {
            get { if (C == null) return false; foreach (var o in C.objs) if (!o.done && (o.kind == ObjKind.Item || o.kind == ObjKind.Stone)) return true; return false; }
        }

        // ---------------- ipucu ----------------
        public bool ShowHint()
        {
            if (C == null || Won) return false; if (!C.Hint(out float hx, out float hy, out var tool)) return false; if (Tools.Contains(tool) && tool != CurrentTool) ToolSuggested?.Invoke(tool);
            if (hintCo != null) StopCoroutine(hintCo); hintCo = Run(HintRoutine(CellToWorld(hx, hy))); PHSave.stHints++; pamuk.Mutlu(1f); return true;
        }
        Coroutine hintCo;
        IEnumerator HintRoutine(Vector3 w)
        {
            hintSR.enabled = true; var s = hintSR.sprite.bounds.size; float k = 1.7f / Mathf.Max(s.x, s.y); hintSR.transform.localScale = Vector3.one * k; float hal = 0;
            for (float t = 0; t < 4f && hintSR.enabled; t += Time.deltaTime) { hintSR.transform.position = w + cam.transform.up * (1.0f + Mathf.Abs(Mathf.Sin(t * 5f)) * 0.45f) + Vector3.up * .6f; hintSR.transform.rotation = cam.transform.rotation; hintSR.color = new Color(1, 1, 1, Mathf.Clamp01(t * 4f) * Mathf.Clamp01((4f - t) * 3f)); hal -= Time.deltaTime; if (hal <= 0) { hal = .63f; PHEfekt.Halka(w + Vector3.up * .03f, .3f, 1.7f, .6f, new Color(1f, .86f, .35f, .9f)); } yield return null; }
            hintSR.enabled = false;
        }
        void HideHint() { hintSR.enabled = false; }

        // tanitim yonlendirmesi: mekanigin ilk ornegine ok
        public void Coach(int mech)
        {
            if (C == null) return;
            Vector3? at = null;
            foreach (var o in C.objs)
            {
                if (o.done) continue;
                if ((mech == Mech.Gum && o.kind == ObjKind.Gum) || (mech == Mech.Stone && o.kind == ObjKind.Stone) ||
                    (mech == Mech.Knot && o.kind == ObjKind.Knot) || (mech == Mech.Item && o.kind == ObjKind.Item)) { at = CellToWorld(o.x, o.y); break; }
            }
            if (at == null && mech == Mech.Tear && C.tears.Count > 0) at = TearCenter(C.tears[0]);
            if (at == null)
            {
                Lay l = mech switch { Mech.Mud => Lay.Mud, Mech.Coffee => Lay.Coffee, Mech.Hair => Lay.Hair, Mech.Stubborn => Lay.Stubborn, Mech.Mold => Lay.Mold, Mech.Paint => Lay.Paint, _ => Lay.Dust };
                float best = 0; int bi = -1;
                for (int i = 0; i < C.lay[(int)l].Length; i++) if (C.lay[(int)l][i] > best) { best = C.lay[(int)l][i]; bi = i; }
                if (bi >= 0) at = CellToWorld(bi % Carpet.GW + 0.5f, bi / Carpet.GW + 0.5f);
            }
            if (at != null) { if (hintCo != null) StopCoroutine(hintCo); hintCo = Run(HintRoutine(at.Value)); }
            var tool = mech switch { Mech.Mud => Tool.Hose, Mech.Coffee => Tool.Spray, Mech.Hair => Tool.Roller, Mech.Gum => Tool.Scraper, Mech.Stubborn => Tool.Spray, Mech.Mold => Tool.Steam, Mech.Knot => Tool.Comb, Mech.Paint => Tool.Spray, Mech.Tear => Tool.Needle, _ => Tool.Brush };
            if (Tools.Contains(tool)) ToolSuggested?.Invoke(tool);
        }

        // ---------------- efekt ----------------
        void Effects(Vector3 at, float removed, float dt)
        {
            efT += dt; if (efT < .045f) return; efT = 0; float g = Mathf.Clamp01(removed / 45f), hz = Mathf.Clamp01(alet.Hiz.magnitude / 10f); int lay = C.lastRemovedLayer; at.y = Ust;
            if (removed > .5f)
                switch (lay)
                {
                    case (int)Lay.Mud: PHEfekt.Damla(at, 2, new Color(.40f, .25f, .13f, 1), .45f, 1.9f, .16f); break;
                    case (int)Lay.Coffee: PHEfekt.Damla(at, 1, new Color(.36f, .20f, .10f, .9f), .4f, 1.5f, .12f); break;
                    case (int)Lay.Hair: PHEfekt.Kil(at, 1, hairCol); break;
                    case (int)Lay.Mold: PHEfekt.Toz(at, 1, new Color(.42f, .52f, .28f, .9f), .4f); break;
                    case (int)Lay.Paint: PHEfekt.Damla(at, 2, paintCol, .4f, 1.6f, .14f); break;
                    case (int)Lay.Stubborn: PHEfekt.Damla(at, 1, new Color(.45f, .08f, .14f, .95f), .4f, 1.4f, .12f); break;
                    default: PHEfekt.Toz(at, 1, new Color(.66f, .56f, .43f, .75f), .5f); break;
                }
            switch (SuperStrokes > 0 ? Tool.Brush : CurrentTool)
            {
                case Tool.Brush: if (UnityEngine.Random.value < .25f + .5f * hz) PHEfekt.KopukPuf(at, 1, .55f, .17f + .10f * g, 1.3f); if (UnityEngine.Random.value < .10f + .14f * hz) PHEfekt.Balon(at, 1, .6f, .24f); break;
                case Tool.Hose: PHEfekt.Damla(at, 2, new Color(.92f, .98f, 1, .95f), .2f, 2.4f, .14f); if (UnityEngine.Random.value < .3f) PHEfekt.Halka(at + Vector3.up * .02f, .2f, 1.4f, .4f, new Color(1, 1, 1, .5f)); break;
                case Tool.Spray: PHEfekt.Hava(at + new Vector3(PHEfekt.R(-.1f, .1f), .75f, -.55f), new Vector3(PHEfekt.R(-.5f, .5f), -1.4f, 1.3f), PHEfekt.Goz.Buhar, .22f, .75f, .34f, new Color(1, 1, 1, .6f)); if (UnityEngine.Random.value < .35f) PHEfekt.Balon(at, 1, .4f, .20f); break;
                case Tool.Steam: PHEfekt.Buhar(at, 1, .5f, .8f); break;
            }
        }

        readonly List<int> spotCells = new List<int>();
        void SpotRemaining()
        {
            spotCells.Clear(); for (int i = 0; i < Carpet.GW * Carpet.GH; i++) { float sum = 0; for (int l = 0; l < C.lay.Length; l++) sum += C.lay[l][i]; if (sum > 6f) spotCells.Add(i); }
            int n = Mathf.Min(5, spotCells.Count); for (int k = 0; k < n; k++) { int i = spotCells[UnityEngine.Random.Range(0, spotCells.Count)]; PHEfekt.Pirilti(CellToWorld(i % Carpet.GW + 0.5f, i / Carpet.GW + 0.5f), 3, new Color(0.65f, 0.95f, 1f), .3f); }
        }

        // ---------------- otomatik oynama (video / test) ----------------
        public IEnumerator VideoPlay(int maxStrokes, float gap) => AutoPlay(maxStrokes, gap, 0.38f);
        public void DebugAutoSolve() { Run(AutoSolveCo()); }
        IEnumerator AutoSolveCo() => AutoPlay(400, 0.05f, 0.3f);
        IEnumerator AutoPlay(int maxStrokes, float gap, float strokeTime)
        {
            while (!acik) yield return null;
            for (int s = 0; s < maxStrokes && !Won && C.Water > 0; s++)
            {
                if (!C.Hint(out float hx, out float hy, out var tool)) break; if (Tools.Contains(tool) && tool != CurrentTool) { SetTool(tool); yield return new WaitForSeconds(gap * 2f); }
                if (PHRules.TapTool(tool) || IsTapTarget(hx, hy)) { toolWorld = CellToWorld(hx, hy); alet.Birak(toolWorld); DoTap(new Vector2(hx, hy)); yield return new WaitForSeconds(gap + 0.15f); continue; }
                // bolgeyi yatay surterek gec
                float r = PHRules.Radius(tool) * 1.2f; Vector2 a = new Vector2(Mathf.Max(0, hx - 7f), hy), b = new Vector2(Mathf.Min(Carpet.GW, hx + 7f), hy);
                for (int pass = 0; pass < 3 && !Won; pass++)
                {
                    float yy = hy + (pass - 1) * r; Vector2 from = pass % 2 == 0 ? new Vector2(a.x, yy) : new Vector2(b.x, yy), to = pass % 2 == 0 ? new Vector2(b.x, yy) : new Vector2(a.x, yy), last = from; izMes = 9;
                    for (float t = 0; t < strokeTime && !Won; t += Time.deltaTime) { var c = Vector2.Lerp(from, to, t / strokeTime) + new Vector2(0, Mathf.Sin(t * 9 + s) * .5f); toolWorld = CellToWorld(c.x, c.y); kalkan += StrokeSegment(last, c); last = c; oto = aletTut = aletCalis = true; yield return null; }
                    Strokes++; C.Stroke++;
                }
                Changed?.Invoke(); yield return new WaitForSeconds(gap);
            }
        }

        // tanitim videosu: eldeki aletle halinin (x0..x1, y0..y1 oranlari) uzerinden yukaridan asagi S cizerek tek hamlede gecer
        public IEnumerator VideoSerpme(float sure, int sira, float x0 = 0, float x1 = 1, float y0 = 0, float y1 = 1)
        {
            while (!acik) yield return null;
            Vector2 P(float u) { float q = Mathf.Clamp01(u) * sira; int j = Mathf.Min(sira - 1, (int)q); float f = Mathf.SmoothStep(0, 1, q - j); if (j % 2 == 1) f = 1 - f; float d = (j + Mathf.Clamp01((q - j - .8f) / .2f)) / Mathf.Max(1, sira - 1); return new Vector2(Mathf.Lerp(x0, x1, f) * Carpet.GW, Mathf.Lerp(y1, y0, Mathf.Clamp01(d)) * Carpet.GH); }
            var last = P(0); izMes = 9;
            for (float t = 0; t < sure && !Won; t += Time.deltaTime) { var c = P(t / sure); toolWorld = CellToWorld(c.x, c.y); kalkan += StrokeSegment(last, c); last = c; oto = aletTut = aletCalis = true; yield return null; }
            Strokes++; C.Stroke++; Changed?.Invoke();
        }

        // tanitim videosu: sakizlari sirayla kazir
        public IEnumerator VideoKazi(int n, float ara)
        {
            while (!acik) yield return null; int k = 0;
            for (int i = 0; i < C.objs.Count && k < n; i++) { var o = C.objs[i]; if (o.done || o.kind != ObjKind.Gum) continue; k++; for (int v = 0; v < 6 && !o.done; v++) { toolWorld = CellToWorld(o.x, o.y); alet.Birak(toolWorld); DoTap(new Vector2(o.x, o.y)); yield return new WaitForSeconds(ara / 3f); } yield return new WaitForSeconds(ara / 2f); }
        }

        bool IsTapTarget(float x, float y)
        {
            foreach (var o in C.objs) if (!o.done && (o.kind == ObjKind.Gum || o.kind == ObjKind.Stone) && Mathf.Abs(o.x - x) < 0.01f && Mathf.Abs(o.y - y) < 0.01f) return true;
            return false;
        }

        public void DebugWin()
        {
            if (Won || C == null) return;
            foreach (var l in C.lay) Array.Clear(l, 0, l.Length);
            foreach (var o in C.objs) if (!o.done) { o.done = true; o.hp = 0; }
            foreach (var t in C.tears) { for (int s = 0; s < t.sewn.Length; s++) t.sewn[s] = true; t.done = true; }
            C.anyDirty = true;
            CheckWin();
        }

        // magaza gorselleri: halinin sol-ust kismi yariya kadar temizlenmis gibi (capraz sinir), su biraz harcanmis
        public void DebugShowcase(float frac = 0.5f)
        {
            if (C == null) return;
            for (float y = 0; y < Carpet.GH; y += 1.2f)
            {
                float lim = Carpet.GW * frac * 1.5f - (Carpet.GH - y) * 0.45f;
                for (float x = 0; x < lim && x < Carpet.GW; x += 0.35f) C.Stamp(Tool.Brush, x, Carpet.GH - y, true);
            }
            C.Water = C.WaterMax * 0.62f;
            Changed?.Invoke();
        }

        public void DebugGuc(int super, bool bomba) { SuperStrokes = super; BombArmed = bomba; }
        public void DebugEmptyWater() { if (C != null) { C.Water = 0.0f; Changed?.Invoke(); Run(RanOutSoon()); } }
    }

    // hali gorselleri ve alet ikonlari
    public static class PHCarpetArt
    {
        public static readonly string[] Names =
        {
            "hali_usak", "hali_milas", "hali_kula", "hali_hereke", "hali_konya", "hali_kayseri", "hali_isparta", "hali_yoruk", "hali_saray",
            "hali_bergama", "hali_kars", "hali_dosemealti", "hali_hereke2", "hali_canakkale", "hali_sivas", "hali_kilim", "hali_ladik", "hali_istanbul",
        };
        public static int Count => Names.Length;
        public static string Name(int i) => Names[Mathf.Clamp(i, 0, Names.Length - 1)];

        public static string ToolIcon(Tool t) => t switch
        {
            Tool.Brush => "brush", Tool.Hose => "hose", Tool.Spray => "spray", Tool.Roller => "roller", Tool.Scraper => "scraper",
            Tool.Steam => "steam", Tool.Comb => "comb", Tool.Needle => "needle", _ => "brush",
        };
    }
}
