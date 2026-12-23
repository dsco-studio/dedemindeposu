using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace PirilHali
{
    // Oyun dunyasi: avlu zemini, hali, piksel kir dokusu (Carpet hucre izgarasindan cizilir), nesneler (sakiz, tas,
    // kayip esya, sacak dugumu), parmagi izleyen alet, parcaciklar. Kurallar PHCarpet.cs'de (Unity'siz, bot ile ortak).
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
        public Rect CarpetRect { get; private set; }    // dunya koordinati

        public event Action Changed;                    // su, hedef, alet (HUD yenilensin)
        public event Action LevelWon;
        public event Action MovesRanOut;                // su bitti
        public event Action<CarpetObj, Vector3> ObjCollected;
        public event Action<Tool> ToolSuggested;        // yanlis alet: HUD dogru aleti titretir
        public event Action FirstStroke;

        // ---------------- sahne ----------------
        Camera cam;
        SpriteRenderer bg, shadow, carpetSR, dirtSR, cursorSR, hintSR, under;
        Transform objRoot, itemRoot;
        Texture2D dirtTex;
        Color32[] px;
        int TW, TH;
        const int PXC = 9;                              // hucre basina doku pikseli
        const float ViewHalf = 10f;                     // kamera yari yuksekligi (dunya birimi)
        float[] grain, hairMask, speck, crack, mott;
        Color32 hairCol, paintCol;
        readonly Dictionary<CarpetObj, SpriteRenderer> objSR = new Dictionary<CarpetObj, SpriteRenderer>();
        readonly Dictionary<CarpetObj, float> objSize = new Dictionary<CarpetObj, float>();
        readonly List<SpriteRenderer> tearSR = new List<SpriteRenderer>();
        float tearsDirtyT = -1;

        public static PHBoard Create(Transform parent, Camera cam)
        {
            var go = new GameObject("Tahta");
            go.transform.SetParent(parent, false);
            var b = go.AddComponent<PHBoard>();
            I = b;
            b.cam = cam;
            b.Build();
            return b;
        }

        SpriteRenderer SR(string n, int order, Transform parent = null)
        {
            var go = new GameObject(n);
            go.transform.SetParent(parent ?? transform, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sortingOrder = order;
            sr.sharedMaterial = PHArt.SpriteMat;
            return sr;
        }

        void Build()
        {
            bg = SR("Avlu", -100);
            bg.sprite = PHArt.Get("bg_yard");
            under = SR("HaliAlti", -12);
            under.sprite = PHArt.Shadow;
            under.color = new Color(0, 0, 0, 0.35f);
            under.drawMode = SpriteDrawMode.Sliced;
            carpetSR = SR("Hali", -10);
            itemRoot = new GameObject("Esyalar").transform; itemRoot.SetParent(transform, false);
            dirtSR = SR("Kir", 0);
            objRoot = new GameObject("Nesneler").transform; objRoot.SetParent(transform, false);
            cursorSR = SR("Alet", 500);
            cursorSR.color = new Color(1, 1, 1, 0);
            hintSR = SR("Ipucu", 520);
            hintSR.sprite = PHArt.Icon("hintarrow");
            hintSR.enabled = false;
            BuildPatterns();
            FitCamera();
        }

        public void FitCamera()
        {
            cam.orthographic = true;
            cam.orthographicSize = ViewHalf;
            cam.transform.position = new Vector3(0, 0, -10);
            float vw = ViewHalf * 2f * PHSutun.Oran, vh = ViewHalf * 2f;
            if (bg.sprite != null)
            {
                var s = bg.sprite.bounds.size;
                bg.transform.localScale = Vector3.one * Mathf.Max(vw / s.x, vh / s.y);
            }
            // hali alani: ust HUD (~%21) ile alt alet cubugu (~%23) arasi
            float top = ViewHalf - vh * 0.215f, bottom = -ViewHalf + vh * 0.235f;
            float areaH = (top - bottom) * 0.97f, areaW = vw * 0.94f;
            float w = Mathf.Min(areaW, areaH * 0.8f), h = w / 0.8f;
            float cy = (top + bottom) * 0.5f;
            CarpetRect = new Rect(-w / 2, cy - h / 2, w, h);
            if (carpetSR.sprite != null) LayoutCarpet();
        }

        int lastW, lastH;
        void LateUpdate()
        {
            if (Screen.width != lastW || Screen.height != lastH) { lastW = Screen.width; lastH = Screen.height; FitCamera(); }
        }

        float CellW => CarpetRect.width / Carpet.GW;
        float CellH => CarpetRect.height / Carpet.GH;

        // hali gorselinde saçaklar ust/alt %3: kir izgarasi dokuma alanini kaplar
        const float Fringe = 0.03f;
        Rect Woven => new Rect(CarpetRect.x, CarpetRect.y + CarpetRect.height * Fringe, CarpetRect.width, CarpetRect.height * (1 - 2 * Fringe));

        public Vector3 CellToWorld(float cx, float cy)
        {
            var r = Woven;
            return new Vector3(r.x + cx / Carpet.GW * r.width, r.y + cy / Carpet.GH * r.height, 0);
        }

        public Vector2 WorldToCell(Vector3 w)
        {
            var r = Woven;
            return new Vector2((w.x - r.x) / r.width * Carpet.GW, (w.y - r.y) / r.height * Carpet.GH);
        }

        void LayoutCarpet()
        {
            var r = CarpetRect;
            var s = carpetSR.sprite.bounds.size;
            carpetSR.transform.localPosition = new Vector3(r.center.x, r.center.y, 0);
            carpetSR.transform.localScale = new Vector3(r.width / s.x, r.height / s.y, 1);
            var wv = Woven;
            dirtSR.transform.localPosition = new Vector3(wv.center.x, wv.center.y, 0);
            if (dirtSR.sprite != null)
            {
                var ds = dirtSR.sprite.bounds.size;
                dirtSR.transform.localScale = new Vector3(wv.width / ds.x, wv.height / ds.y, 1);
            }
            under.transform.localPosition = new Vector3(r.center.x + 0.08f, r.center.y - 0.25f, 0);
            under.size = new Vector2(r.width + 1.2f, r.height + 1.0f) / under.transform.lossyScale.x;
            foreach (var kv in objSR) PlaceObj(kv.Key, kv.Value);
            BuildTears();
        }

        // ---------------- bolum yukleme ----------------
        public void LoadLevel(int number) => LoadDef(number, PHLevels.Get(number));
        public void LoadDaily(LevelDef d) => LoadDef(0, d);
        public void Restart() => LoadDef(LevelNumber, IsDaily ? Def : PHLevels.Get(LevelNumber));

        public void NextLevel(int number, Action done) => StartCoroutine(NextRoutine(number, done));

        IEnumerator NextRoutine(int number, Action done)
        {
            InputLocked = true;
            var t0 = transform.position;
            Vector3 a = carpetSR.transform.localPosition;
            yield return PHAnim.Run(0.35f, t =>
            {
                float k = PHAnim.InCubic(t);
                foreach (var sr in new[] { carpetSR, dirtSR, under }) sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, sr == under ? 0.35f * (1 - k) : 1 - k);
                itemRoot.localPosition = objRoot.localPosition = new Vector3(0, -k * 0.6f, 0);
            });
            itemRoot.localPosition = objRoot.localPosition = Vector3.zero;
            LoadLevel(number);
            yield return new WaitForSeconds(0.45f);
            done?.Invoke();
        }

        public float ViewH => cam.orthographicSize * 2f;
        public float ViewW => ViewH * PHSutun.Oran;
        public float ViewTop => cam.transform.position.y + cam.orthographicSize;
        public void SetVisible(bool v)
        {
            carpetSR.enabled = dirtSR.enabled = under.enabled = v;
            objRoot.gameObject.SetActive(v);
            itemRoot.gameObject.SetActive(v);
            if (!v) { cursorSR.color = new Color(1, 1, 1, 0); hintSR.enabled = false; }
        }

        // bolume bagli coroutine'ler (yeni bolum yuklenince durdurulur; NextRoutine gibi disaridakiler etkilenmez)
        readonly List<Coroutine> levelCos = new List<Coroutine>();
        Coroutine Run(IEnumerator e) { var c = StartCoroutine(e); levelCos.Add(c); return c; }

        void LoadDef(int number, LevelDef d)
        {
            foreach (var c in levelCos) if (c != null) StopCoroutine(c);
            levelCos.Clear();
            ranOutPending = false;
            Def = d;
            LevelNumber = number;
            Won = false;
            Strokes = 0; SuperStrokes = 0; BombArmed = false; UsedBoosters = false; WaterBought = 0; WaterByAd = 0;
            stroking = false; hintSR.enabled = false; wrongShown = 0;
            C = new Carpet(d);
            C.Water = C.WaterMax = d.water;
            C.ObjDone += OnObjDone;
            C.TearDone += t => { PHSave.stTears++; PHAudio.Found(); PHHaptics.Play(PHHaptics.Kind.Light); Spark(TearCenter(t), new Color(1f, 0.85f, 0.45f), 10); Changed?.Invoke(); };
            Tools = PHRules.ToolsFor(d);
            if (!Tools.Contains(CurrentTool)) CurrentTool = Tools[0];
            CurrentTool = Tools[0];

            var rng = new System.Random(d.seed);
            hairCol = rng.Next(3) switch { 0 => new Color32(236, 232, 224, 255), 1 => new Color32(214, 140, 70, 255), _ => new Color32(120, 116, 110, 255) };
            paintCol = rng.Next(2) == 0 ? new Color32(48, 120, 210, 255) : new Color32(206, 48, 58, 255);

            carpetSR.sprite = PHArt.Get("Carpets/" + PHCarpetArt.Name(d.carpet));
            foreach (var sr in new[] { carpetSR, dirtSR }) sr.color = Color.white;
            under.color = new Color(0, 0, 0, 0.35f);
            BuildDirtTexture();
            BuildObjects();
            SetVisible(true);
            FitCamera();
            Run(DropIn());
            Changed?.Invoke();
        }

        IEnumerator DropIn()
        {
            float s0 = 1.06f;
            var baseC = carpetSR.transform.localScale; var baseD = dirtSR.transform.localScale;
            yield return PHAnim.Run(0.4f, t =>
            {
                float k = PHAnim.OutBack(t, 1.2f);
                float s = Mathf.LerpUnclamped(s0, 1f, k);
                carpetSR.transform.localScale = baseC * s;
                dirtSR.transform.localScale = baseD * s;
                carpetSR.color = dirtSR.color = new Color(1, 1, 1, Mathf.Clamp01(t * 2.5f));
            }, false);
            carpetSR.transform.localScale = baseC; dirtSR.transform.localScale = baseD;
        }

        // ---------------- kir dokusu ----------------
        void BuildPatterns()
        {
            TW = Carpet.GW * PXC; TH = Carpet.GH * PXC;
            int n = TW * TH;
            grain = new float[n]; hairMask = new float[n]; speck = new float[n]; crack = new float[n]; mott = new float[n];
            var r = new System.Random(12345);
            for (int i = 0; i < n; i++) grain[i] = (float)r.NextDouble() - 0.5f;
            for (int y = 0; y < TH; y++)
                for (int x = 0; x < TW; x++)
                {
                    int i = y * TW + x;
                    float sp = Noise.Value(x * 0.45f + 3.3f, y * 0.45f + 9.1f);
                    speck[i] = sp > 0.55f ? 1f : sp > 0.45f ? (sp - 0.45f) * 10f : 0f;
                    float cr = Mathf.Abs(Noise.Value(x * 0.09f + 51f, y * 0.09f + 17f) - 0.5f);
                    crack[i] = cr < 0.035f ? 1f - cr / 0.035f : 0f;
                    mott[i] = Noise.Fbm(x * 0.028f + 7.7f, y * 0.028f + 2.2f);   // tozun lekeli (benekli) gorunumu
                }
            // kedi tuyu: kivrik ince teller
            int strands = n / 70;
            for (int k = 0; k < strands; k++)
            {
                float x = (float)r.NextDouble() * TW, y = (float)r.NextDouble() * TH;
                float ang = (float)r.NextDouble() * Mathf.PI * 2f, curve = ((float)r.NextDouble() - 0.5f) * 0.3f;
                int len = 8 + r.Next(14);
                for (float s = 0; s < len; s += 0.5f)
                {
                    ang += curve * 0.5f;
                    x += Mathf.Cos(ang) * 0.5f; y += Mathf.Sin(ang) * 0.5f;
                    int ix = (int)x, iy = (int)y;
                    if (ix < 0 || iy < 0 || ix >= TW || iy >= TH) break;
                    hairMask[iy * TW + ix] = 1f;
                }
            }
            px = new Color32[n];
        }

        void BuildDirtTexture()
        {
            if (dirtTex == null)
            {
                dirtTex = new Texture2D(TW, TH, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
                dirtSR.sprite = Sprite.Create(dirtTex, new Rect(0, 0, TW, TH), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
            }
            C.anyDirty = true; C.dirtyX0 = 0; C.dirtyY0 = 0; C.dirtyX1 = Carpet.GW - 1; C.dirtyY1 = Carpet.GH - 1;
            RedrawDirt(true);
        }

        float Sample(float[] a, float fx, float fy)
        {
            // hucre merkezli bilinear
            fx -= 0.5f; fy -= 0.5f;
            int x0 = Mathf.Clamp((int)Mathf.Floor(fx), 0, Carpet.GW - 1), y0 = Mathf.Clamp((int)Mathf.Floor(fy), 0, Carpet.GH - 1);
            int x1 = Mathf.Min(x0 + 1, Carpet.GW - 1), y1 = Mathf.Min(y0 + 1, Carpet.GH - 1);
            float tx = Mathf.Clamp01(fx - x0), ty = Mathf.Clamp01(fy - y0);
            float a0 = a[y0 * Carpet.GW + x0], a1 = a[y0 * Carpet.GW + x1], b0 = a[y1 * Carpet.GW + x0], b1 = a[y1 * Carpet.GW + x1];
            return (a0 + (a1 - a0) * tx) + ((b0 + (b1 - b0) * tx) - (a0 + (a1 - a0) * tx)) * ty;
        }

        float SampleB(bool[] a, float fx, float fy)
        {
            int x = Mathf.Clamp((int)fx, 0, Carpet.GW - 1), y = Mathf.Clamp((int)fy, 0, Carpet.GH - 1);
            return a[y * Carpet.GW + x] ? 1f : 0f;
        }

        static float S01(float e0, float e1, float v) { float t = Mathf.Clamp01((v - e0) / (e1 - e0)); return t * t * (3 - 2 * t); }

        void Over(ref float r, ref float g, ref float b, ref float a, Color32 c, float al)
        {
            if (al <= 0) return;
            r = c.r * al + r * (1 - al); g = c.g * al + g * (1 - al); b = c.b * al + b * (1 - al);
            a = al + a * (1 - al);
        }

        void RedrawDirt(bool full)
        {
            if (!C.anyDirty && !full) return;
            int x0 = Mathf.Max(0, (C.dirtyX0 - 1) * PXC), x1 = Mathf.Min(TW - 1, (C.dirtyX1 + 2) * PXC);
            int y0 = Mathf.Max(0, (C.dirtyY0 - 1) * PXC), y1 = Mathf.Min(TH - 1, (C.dirtyY1 + 2) * PXC);
            if (full) { x0 = 0; y0 = 0; x1 = TW - 1; y1 = TH - 1; }
            C.anyDirty = false;
            var L = C.lay;
            float[] dust = L[(int)Lay.Dust], mud = L[(int)Lay.Mud], cof = L[(int)Lay.Coffee], hair = L[(int)Lay.Hair],
                    stub = L[(int)Lay.Stubborn], mold = L[(int)Lay.Mold], paint = L[(int)Lay.Paint];
            for (int y = y0; y <= y1; y++)
            {
                float fy = (y + 0.5f) / PXC;
                for (int x = x0; x <= x1; x++)
                {
                    float fx = (x + 0.5f) / PXC;
                    int i = y * TW + x;
                    float gr = grain[i];
                    float r = 0, g = 0, b = 0, a = 0;
                    float v;
                    // alttan uste: inatci leke, boya, kahve, kuf, camur, toz, tuy, kopuk
                    v = Sample(stub, fx, fy);
                    if (v > 1f)
                    {
                        float al = S01(8f, 22f, v + gr * 10f) * (0.5f + 0.42f * v / 100f);
                        var c = new Color32((byte)(96 - 20 * v / 100f), 22, 34, 255);
                        if (v < 90f && crack[i] > 0) c = Color32.Lerp(c, new Color32(196, 150, 120, 255), crack[i] * (1f - v / 100f) * 1.2f);
                        Over(ref r, ref g, ref b, ref a, c, al);
                    }
                    v = Sample(paint, fx, fy);
                    if (v > 1f)
                    {
                        float soft = SampleB(C.foam, fx, fy);
                        var c = soft > 0 ? Color32.Lerp(paintCol, new Color32(240, 240, 250, 255), 0.35f) : paintCol;
                        Over(ref r, ref g, ref b, ref a, c, S01(14f, 26f, v + gr * 8f) * 0.96f);
                    }
                    v = Sample(cof, fx, fy);
                    if (v > 1f)
                    {
                        float inner = S01(40f, 85f, v);
                        var c = Color32.Lerp(new Color32(84, 44, 18, 255), new Color32(150, 98, 52, 255), inner);
                        Over(ref r, ref g, ref b, ref a, c, S01(12f, 24f, v + gr * 10f) * (0.62f + 0.2f * (1 - inner)));
                    }
                    v = Sample(mold, fx, fy);
                    if (v > 1f)
                    {
                        var c = Color32.Lerp(new Color32(66, 92, 48, 255), new Color32(110, 128, 70, 255), speck[i]);
                        Over(ref r, ref g, ref b, ref a, c, S01(10f, 40f, v + gr * 16f) * (0.45f + 0.45f * speck[i]));
                    }
                    v = Sample(mud, fx, fy);
                    if (v > 1f)
                    {
                        float wet = SampleB(C.wet, fx, fy);
                        var c = wet > 0 ? new Color32((byte)(64 + gr * 20), (byte)(44 + gr * 14), 28, 255) : new Color32((byte)(104 + gr * 30), (byte)(76 + gr * 22), 48, 255);
                        if (wet > 0 && gr > 0.42f) c = new Color32(150, 130, 110, 255);   // islak parlama
                        Over(ref r, ref g, ref b, ref a, c, S01(14f, 34f, v + gr * 12f) * 0.95f);
                    }
                    v = Sample(dust, fx, fy);
                    if (v > 1f)
                    {
                        float m = mott[i];
                        float sh = 1f + gr * 0.22f;
                        var c = new Color32((byte)Mathf.Clamp((178 - 62 * m) * sh, 0, 255), (byte)Mathf.Clamp((158 - 64 * m) * sh, 0, 255), (byte)Mathf.Clamp((126 - 56 * m) * sh, 0, 255), 255);
                        if (speck[i] > 0.85f && v > 35f) c = new Color32(92, 74, 54, 255);       // kir benekleri
                        Over(ref r, ref g, ref b, ref a, c, S01(4f, 46f, v + gr * 18f) * (0.6f + 0.32f * m));
                    }
                    v = Sample(hair, fx, fy);
                    if (v > 1f && hairMask[i] > 0)
                        Over(ref r, ref g, ref b, ref a, hairCol, S01(10f, 40f, v) * 0.95f);
                    if (C.foam[Mathf.Min(Carpet.GH - 1, (int)fy) * Carpet.GW + Mathf.Min(Carpet.GW - 1, (int)fx)] && speck[i] > 0.5f)
                        Over(ref r, ref g, ref b, ref a, new Color32(255, 255, 255, 255), 0.55f);
                    px[i] = a <= 0.003f ? new Color32(0, 0, 0, 0) : new Color32((byte)Mathf.Min(255, r / a), (byte)Mathf.Min(255, g / a), (byte)Mathf.Min(255, b / a), (byte)(a * 255f));
                }
            }
            dirtTex.SetPixels32(px);
            dirtTex.Apply(false);
        }

        // ---------------- nesneler ----------------
        static readonly string[] ItemNames = { "it_ring", "it_marble", "it_key", "it_button", "it_earring", "it_coin" };
        public static string ItemSprite(int v) => "Obj/" + ItemNames[Mathf.Clamp(v, 0, ItemNames.Length - 1)];

        void BuildObjects()
        {
            foreach (var kv in objSR) if (kv.Value) Destroy(kv.Value.gameObject);
            objSR.Clear(); objSize.Clear();
            foreach (var o in C.objs)
            {
                string spr; Transform parent = objRoot; int order = 20; float size = 1.6f;
                switch (o.kind)
                {
                    case ObjKind.Gum: spr = o.variant == 0 ? "Obj/ob_gum_green" : "Obj/ob_gum_pink"; size = 2.8f; break;
                    case ObjKind.Stone: spr = "Obj/ob_stones"; size = 3.0f; order = 22; break;
                    case ObjKind.Item: spr = ItemSprite(o.variant); parent = itemRoot; order = -5; size = 2.3f; break;
                    default: spr = "Obj/ob_knot"; size = 3.2f; order = 24; break;
                }
                var sr = SR(o.kind.ToString(), order, parent);
                sr.sprite = PHArt.Get(spr);
                objSR[o] = sr;
                sr.transform.localRotation = Quaternion.Euler(0, 0, (o.variant * 37 + (int)(o.x * 13)) % 40 - 20);
                objSize[o] = size;
                PlaceObj(o, sr);
            }
            BuildTears();
        }

        void PlaceObj(CarpetObj o, SpriteRenderer sr)
        {
            if (sr == null || sr.sprite == null) return;
            if (!objSize.TryGetValue(o, out float size)) size = 1.6f;
            float cell = CellW;
            var bs = sr.sprite.bounds.size;
            float k = size * cell / Mathf.Max(bs.x, bs.y);
            if (o.kind == ObjKind.Gum && o.hp == 1) k *= 0.75f;
            sr.transform.localScale = Vector3.one * k;
            var p = CellToWorld(o.x, o.y);
            if (o.kind == ObjKind.Knot) p.y = o.y > Carpet.GH / 2 ? CarpetRect.yMax - CarpetRect.height * 0.012f : CarpetRect.yMin + CarpetRect.height * 0.012f;
            sr.transform.localPosition = p;
        }

        // yirtik: koyu kirik cizgi (dikilince iplik dikisi) — kucuk kareli sprite'lardan
        void BuildTears()
        {
            foreach (var s in tearSR) if (s) Destroy(s.gameObject);
            tearSR.Clear();
            if (C == null) return;
            foreach (var t in C.tears)
                for (int s = 0; s < t.sewn.Length; s++)
                {
                    var a = CellToWorld(t.px[s], t.py[s]); var b = CellToWorld(t.px[s + 1], t.py[s + 1]);
                    var sr = SR("Yirtik", 10, objRoot);
                    sr.sprite = PHArt.Px;
                    var mid = (a + b) * 0.5f; var d = b - a;
                    sr.transform.localPosition = mid;
                    sr.transform.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
                    float pxs = PHArt.Px.bounds.size.x;
                    sr.transform.localScale = new Vector3((d.magnitude + CellW * 0.25f) / pxs, CellW * (t.sewn[s] ? 0.28f : 0.42f) / pxs, 1);
                    sr.color = t.sewn[s] ? new Color(0.93f, 0.8f, 0.5f) : new Color(0.05f, 0.14f, 0.19f, 0.95f);
                    tearSR.Add(sr);
                    if (t.sewn[s])
                    {
                        // capraz dikis izleri
                        int n = Mathf.Max(2, Mathf.RoundToInt(d.magnitude / (CellW * 0.45f)));
                        for (int k = 0; k < n; k++)
                        {
                            var st = SR("Dikis", 11, objRoot);
                            st.sprite = PHArt.Px;
                            st.transform.localPosition = Vector3.Lerp(a, b, (k + 0.5f) / n);
                            st.transform.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg + 90f + (k % 2 == 0 ? 30 : -30));
                            st.transform.localScale = new Vector3(CellW * 0.95f / pxs, CellW * 0.12f / pxs, 1);
                            st.color = new Color(0.78f, 0.22f, 0.18f);
                            tearSR.Add(st);
                        }
                    }
                }
        }

        Vector3 TearCenter(Tear t) => CellToWorld((t.px[0] + t.px[t.px.Length - 1]) / 2, (t.py[0] + t.py[t.py.Length - 1]) / 2);

        void OnObjDone(CarpetObj o)
        {
            objSR.TryGetValue(o, out var sr);
            Vector3 p = sr ? sr.transform.position : CellToWorld(o.x, o.y);
            switch (o.kind)
            {
                case ObjKind.Gum: PHAudio.Gum(); PHSave.stGum++; break;
                case ObjKind.Stone: PHAudio.Play("sfx_select", 0.7f, 0.1f, 0.8f); PHSave.stStones++; break;
                case ObjKind.Item: PHAudio.Found(); PHSave.stItems++; PHSave.itemsSeen |= 1 << o.variant; break;
                case ObjKind.Knot: PHAudio.Found(); PHSave.stKnots++; break;
            }
            PHHaptics.Play(o.kind == ObjKind.Item ? PHHaptics.Kind.Medium : PHHaptics.Kind.Light);
            if (sr) Run(Collect(o, sr));
            ObjCollected?.Invoke(o, p);
            Changed?.Invoke();
        }

        IEnumerator Collect(CarpetObj o, SpriteRenderer sr)
        {
            var tr = sr.transform;
            Vector3 p0 = tr.position, s0 = tr.localScale;
            if (o.kind == ObjKind.Item)
            {
                sr.sortingOrder = 450;
                tr.SetParent(objRoot, true);
                Spark(p0, new Color(1f, 0.9f, 0.5f), 14);
                yield return PHAnim.Run(0.35f, t => tr.localScale = s0 * (1f + 0.6f * PHAnim.OutBack(t)), false);
                yield return new WaitForSeconds(0.25f);
                Vector3 target = cam.ScreenToWorldPoint(new Vector3(Screen.width * 0.5f, Screen.height * 0.86f, 10f));
                yield return PHAnim.Run(0.5f, t =>
                {
                    float k = PHAnim.InCubic(t);
                    tr.position = Vector3.Lerp(p0, target, k) + Vector3.up * Mathf.Sin(t * Mathf.PI) * 1.2f;
                    tr.localScale = s0 * Mathf.Lerp(1.6f, 0.6f, k);
                }, false);
                sr.enabled = false;
                yield break;
            }
            if (o.kind == ObjKind.Knot)
            {
                Spark(p0, new Color(1f, 0.85f, 0.5f), 10);
                yield return PHAnim.Run(0.4f, t => { tr.localScale = s0 * (1f - t); tr.Rotate(0, 0, 900 * Time.deltaTime); }, false);
                sr.enabled = false;
                yield break;
            }
            // sakiz / tas: firlayip kaybolur
            float dir = UnityEngine.Random.value < 0.5f ? -1 : 1;
            yield return PHAnim.Run(0.45f, t =>
            {
                tr.position = p0 + new Vector3(dir * 2.2f * t, 2.6f * t - 5f * t * t, 0);
                tr.localScale = s0 * (1f - 0.5f * t);
                tr.Rotate(0, 0, dir * -500 * Time.deltaTime);
                sr.color = new Color(1, 1, 1, 1 - t * t);
            }, false);
            sr.enabled = false;
        }

        void GumHit(CarpetObj o)
        {
            if (!objSR.TryGetValue(o, out var sr) || sr == null) return;
            PHAudio.Gum();
            PlaceObj(o, sr);
            Run(PHAnim.Punch(sr.transform, 0.2f, 0.2f));
            Crumbs(sr.transform.position, o.variant == 0 ? new Color(0.55f, 0.8f, 0.5f) : new Color(0.95f, 0.65f, 0.75f), 6);
        }

        // ---------------- giris ----------------
        bool stroking, strokeOnCarpet, strokeMoved;
        Vector2 lastCell, downCell; float downT, strokeLen;
        Vector3 toolWorld, cursorPos;
        float cursorA, wobT, effAcc;
        int wrongShown;
        float wrongCooldown;
        public Func<Vector2, bool> TapFilter;           // ogretici: belirli bolgeye izin (dunya koordinati)

        void Update()
        {
            if (C == null) return;
            float dt = Time.deltaTime;
            // son %5: kalan kirli yerler hafifce parildar (oyuncu kucuk noktalari aramak zorunda kalmasin)
            spotT += dt;
            if (spotT > 1.4f && !Won && !InputLocked)
            {
                spotT = 0f;
                if (C.CleanFrac * 100f >= C.Def.cleanPct - 5f) SpotRemaining();
            }
            bool working = false; float removedNow = 0;
            var p = Pointer.current;
            bool canPlay = !InputLocked && !Won && p != null;
            if (canPlay)
            {
                bool pressed = p.press.isPressed;
                Vector2 sp = p.position.ReadValue();
                Vector3 w = cam.ScreenToWorldPoint(new Vector3(sp.x, sp.y, 10f)); w.z = 0;
                if (pressed && !stroking && p.press.wasPressedThisFrame)
                {
                    bool overUI = OverUI(sp);
                    bool inArea = CarpetRect.Contains(new Vector2(w.x, w.y)) || Expand(CarpetRect, 0.6f).Contains(new Vector2(w.x, w.y));
                    if (!overUI && inArea && (TapFilter == null || TapFilter(w)))
                    {
                        stroking = true; strokeMoved = false; strokeLen = 0;
                        downCell = lastCell = WorldToCell(w); downT = PHTime.T;
                        strokeOnCarpet = false;
                        HideHint();
                    }
                }
                if (stroking && pressed)
                {
                    Vector2 cell = WorldToCell(w);
                    if ((cell - downCell).magnitude > 0.45f) strokeMoved = true;
                    if (!PHRules.TapTool(CurrentTool) && !BombArmed && strokeMoved)
                        removedNow += StrokeSegment(lastCell, cell);
                    lastCell = cell;
                    toolWorld = w + (p is Touchscreen ? new Vector3(0, 0.7f, 0) : Vector3.zero);
                    working = strokeMoved && !PHRules.TapTool(CurrentTool) && !BombArmed;
                }
                if (stroking && !pressed) EndStroke();
            }
            else if (stroking) EndStroke();

            UpdateCursor(working, dt);
            if (working) Effects(toolWorld, removedNow, dt);
            PHAudio.Scrub(CurrentTool, working ? Mathf.Clamp01(removedNow / 60f + 0.15f) : 0f);
            RedrawDirt(false);
            if (tearsDirtyT >= 0) { tearsDirtyT = -1; BuildTears(); }
        }

        // basilan nokta bir arayuz ogesinin ustunde mi (dugme, panel): EventSystem guncellemesinin sirasina bagli kalmadan
        static readonly List<RaycastResult> rayHits = new List<RaycastResult>();
        static bool OverUI(Vector2 sp)
        {
            var es = EventSystem.current;
            if (es == null) return false;
            var ped = new PointerEventData(es) { position = sp };
            rayHits.Clear();
            es.RaycastAll(ped, rayHits);
            return rayHits.Count > 0;
        }

        static Rect Expand(Rect r, float m) => new Rect(r.x - m, r.y - m, r.width + 2 * m, r.height + 2 * m);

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
                removed += C.Stamp(super ? Tool.Brush : CurrentTool, c.x, c.y, super);
            }
            if (onLen > 0) { strokeOnCarpet = true; strokeLen += onLen; }
            if (SewnCount() != tearsBefore) tearsDirtyT = 0;
            if (onLen > 0) Changed?.Invoke();
            CheckWrongTool();
            CheckWin();
            return removed;
        }

        int SewnCount() { int k = 0; foreach (var t in C.tears) foreach (var s in t.sewn) if (s) k++; return k; }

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

        IEnumerator WinRoutine()
        {
            InputLocked = true;
            stroking = false;
            yield return new WaitForSeconds(0.25f);
            // kalan ince kir parildayarak kalkar
            float[][] start = new float[(int)Lay.Count][];
            for (int l = 0; l < (int)Lay.Count; l++) start[l] = (float[])C.lay[l].Clone();
            PHAudio.Play("sfx_bubble", 0.7f, 0.1f);
            yield return PHAnim.Run(0.6f, t =>
            {
                for (int l = 0; l < (int)Lay.Count; l++) for (int i = 0; i < start[l].Length; i++) C.lay[l][i] = start[l][i] * (1 - t);
                C.anyDirty = true; C.dirtyX0 = 0; C.dirtyY0 = 0; C.dirtyX1 = Carpet.GW - 1; C.dirtyY1 = Carpet.GH - 1;
            }, false);
            Array.Clear(C.wet, 0, C.wet.Length); Array.Clear(C.foam, 0, C.foam.Length);
            RedrawDirt(true);
            var r = CarpetRect;
            for (int k = 0; k < 26; k++)
                Spark(new Vector3(UnityEngine.Random.Range(r.xMin, r.xMax), UnityEngine.Random.Range(r.yMin, r.yMax), 0), new Color(1f, 0.92f, 0.6f), 2);
            PHAudio.Meow();
            PHHaptics.Play(PHHaptics.Kind.Success);
            yield return new WaitForSeconds(0.75f);
            LevelWon?.Invoke();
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
            C.Bomb(cell.x, cell.y);
            var w = CellToWorld(cell.x, cell.y);
            PHAudio.Play("sfx_steam", 1f, 0f, 0.8f);
            PHHaptics.Play(PHHaptics.Kind.Medium);
            for (int k = 0; k < 18; k++) PHFx.I.SteamPuff(w + (Vector3)UnityEngine.Random.insideUnitCircle * CellW * 4f, CellW * 3f, 2, 1.4f);
            Spark(w, Color.white, 16);
            Changed?.Invoke();
            CheckWin();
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
            if (C == null || Won) return false;
            if (!C.Hint(out float hx, out float hy, out var tool)) return false;
            if (Tools.Contains(tool) && tool != CurrentTool) ToolSuggested?.Invoke(tool);
            var w = CellToWorld(hx, hy);
            if (hintCo != null) StopCoroutine(hintCo);
            hintCo = Run(HintRoutine(w));
            PHSave.stHints++;
            return true;
        }

        Coroutine hintCo;
        IEnumerator HintRoutine(Vector3 w)
        {
            hintSR.enabled = true;
            var s = hintSR.sprite.bounds.size;
            float k = 2.2f / Mathf.Max(s.x, s.y);
            hintSR.transform.localScale = Vector3.one * k;
            hintSR.transform.localRotation = Quaternion.identity;
            for (float t = 0; t < 4f && hintSR.enabled; t += Time.deltaTime)
            {
                hintSR.transform.localPosition = w + new Vector3(0, 1.4f + Mathf.Abs(Mathf.Sin(t * 5f)) * 0.5f, 0);
                hintSR.color = new Color(1, 1, 1, Mathf.Clamp01(t * 4f) * Mathf.Clamp01((4f - t) * 3f));
                yield return null;
            }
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

        // ---------------- imlec / efekt ----------------
        void UpdateCursor(bool show, float dt)
        {
            cursorSR.sprite = PHArt.Icon(BombArmed ? "steambomb" : SuperStrokes > 0 ? "widebrush" : PHCarpetArt.ToolIcon(CurrentTool));
            cursorA = Mathf.MoveTowards(cursorA, show ? 1f : 0f, dt * (show ? 10f : 4f));
            cursorSR.color = new Color(1, 1, 1, cursorA);
            if (cursorA <= 0f) { cursorPos = toolWorld; return; }
            var prev = cursorPos;
            cursorPos = Vector3.Lerp(cursorPos, toolWorld, 1f - Mathf.Exp(-dt * 30f));
            var vel = (cursorPos - prev) / Mathf.Max(dt, 0.001f);
            float moving = Mathf.Clamp01(vel.magnitude / 6f);
            wobT += dt * (8f + 18f * moving);
            float rot = Mathf.Sin(wobT) * 8f * moving + Mathf.Clamp(-vel.x * 2f, -16f, 16f);
            var s = cursorSR.sprite.bounds.size;
            float size = CellW * PHRules.Radius(CurrentTool) * (SuperStrokes > 0 ? 3.2f : 2.4f);
            cursorSR.transform.localScale = Vector3.one * (size / Mathf.Max(s.x, s.y));
            cursorSR.transform.localPosition = cursorPos + new Vector3(0, size * 0.25f, 0);
            cursorSR.transform.localRotation = Quaternion.Euler(0, 0, rot);
        }

        void Effects(Vector3 at, float removed, float dt)
        {
            if (PHFx.I == null) return;
            effAcc += dt;
            float spread = CellW * PHRules.Radius(CurrentTool);
            int lay = C.lastRemovedLayer;
            if (removed > 0.5f && effAcc > 0.05f)
            {
                effAcc = 0;
                Color c = lay switch
                {
                    (int)Lay.Mud => new Color(0.15f, 0.30f, 0.38f),
                    (int)Lay.Coffee => new Color(0.16f, 0.42f, 0.50f),
                    (int)Lay.Hair => new Color(hairCol.r / 255f, hairCol.g / 255f, hairCol.b / 255f),
                    (int)Lay.Mold => new Color(0.45f, 0.55f, 0.3f),
                    (int)Lay.Paint => new Color(paintCol.r / 255f, paintCol.g / 255f, paintCol.b / 255f),
                    (int)Lay.Stubborn => new Color(0.5f, 0.15f, 0.2f),
                    _ => new Color(0.62f, 0.78f, 0.82f),
                };
                Crumbs(at, c, 2);
            }
            switch (CurrentTool)
            {
                case Tool.Hose: if (UnityEngine.Random.value < 0.7f) PHFx.I.Splash(at + (Vector3)UnityEngine.Random.insideUnitCircle * spread * 0.4f, new Color(0.7f, 0.85f, 1f), 2, 2.4f); break;
                case Tool.Spray: if (UnityEngine.Random.value < 0.4f) PHFx.I.Bubbles(at, spread, Color.white, 1); break;
                case Tool.Steam: if (UnityEngine.Random.value < 0.35f) PHFx.I.SteamPuff(at, spread, 1, 0.9f); break;
            }
        }

        void Crumbs(Vector3 at, Color c, int n)
        {
            if (PHFx.I == null) return;
            for (int k = 0; k < n; k++) PHFx.I.Splash(at + (Vector3)UnityEngine.Random.insideUnitCircle * CellW, c, 1, 2.2f);
        }

        float spotT;
        readonly System.Collections.Generic.List<int> spotCells = new System.Collections.Generic.List<int>();
        void SpotRemaining()
        {
            spotCells.Clear();
            for (int i = 0; i < Carpet.GW * Carpet.GH; i++)
            {
                float sum = 0;
                for (int l = 0; l < C.lay.Length; l++) sum += C.lay[l][i];
                if (sum > 6f) spotCells.Add(i);
            }
            int n = Mathf.Min(5, spotCells.Count);
            for (int k = 0; k < n; k++)
            {
                int i = spotCells[UnityEngine.Random.Range(0, spotCells.Count)];
                Spark(CellToWorld(i % Carpet.GW + 0.5f, i / Carpet.GW + 0.5f), new Color(0.65f, 0.95f, 1f), 3);
            }
        }

        void Spark(Vector3 at, Color c, int n) { if (PHFx.I != null) PHFx.I.Sparkles(at, c, n, 1.2f); }

        // ---------------- otomatik oynama (video / test) ----------------
        public IEnumerator VideoPlay(int maxStrokes, float gap) => AutoPlay(maxStrokes, gap, 0.38f);
        public void DebugAutoSolve() { Run(AutoSolveCo()); }
        IEnumerator AutoSolveCo() => AutoPlay(400, 0.05f, 0.3f);

        IEnumerator AutoPlay(int maxStrokes, float gap, float strokeTime)
        {
            for (int s = 0; s < maxStrokes && !Won && C.Water > 0; s++)
            {
                if (!C.Hint(out float hx, out float hy, out var tool)) break;
                if (Tools.Contains(tool) && tool != CurrentTool) { SetTool(tool); yield return new WaitForSeconds(gap * 2f); }
                if (PHRules.TapTool(tool) || IsTapTarget(hx, hy))
                {
                    toolWorld = CellToWorld(hx, hy); cursorA = 1f; cursorPos = toolWorld;
                    DoTap(new Vector2(hx, hy));
                    yield return new WaitForSeconds(gap + 0.15f);
                    continue;
                }
                // bolgeyi yatay surterek gec
                float r = PHRules.Radius(tool) * 1.2f;
                Vector2 a = new Vector2(Mathf.Max(0, hx - 7f), hy), b = new Vector2(Mathf.Min(Carpet.GW, hx + 7f), hy);
                for (int pass = 0; pass < 3 && !Won; pass++)
                {
                    float yy = hy + (pass - 1) * r;
                    Vector2 from = pass % 2 == 0 ? new Vector2(a.x, yy) : new Vector2(b.x, yy), to = pass % 2 == 0 ? new Vector2(b.x, yy) : new Vector2(a.x, yy);
                    Vector2 last = from;
                    for (float t = 0; t < strokeTime && !Won; t += Time.deltaTime)
                    {
                        var c = Vector2.Lerp(from, to, t / strokeTime);
                        toolWorld = CellToWorld(c.x, c.y);
                        float rem = StrokeSegment(last, c);
                        last = c;
                        UpdateCursor(true, Time.deltaTime);
                        Effects(toolWorld, rem, Time.deltaTime);
                        PHAudio.Scrub(CurrentTool, 0.6f);
                        yield return null;
                    }
                    Strokes++; C.Stroke++;
                }
                Changed?.Invoke();
                yield return new WaitForSeconds(gap);
            }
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
