using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// Oyun dunyasi: atolye zemini, hali, alti katmanli kir, parmagi izleyen alet, parcaciklar, sesler.
// Katmanlar ustten alta: tuy, toz, camur, kahve lekesi, kuf, leke. Alet hep en ustteki katmana etki eder.
public class DDWash : MonoBehaviour
{
    // ---------- Disariya acik durum ----------
    public DDTool CurrentTool { get; private set; } = DDTool.Brush;
    public bool InputEnabled { get; set; }
    public bool Active { get; private set; }
    public DDRules.CarpetSpec Spec { get; private set; }
    public float SilkDamage { get; private set; }          // 0..0.3, odulden duser
    public bool DamagingSilk { get; private set; }
    public Rect CarpetWorldRect { get; private set; }
    public event Action Finished;

    public bool Rare => Spec != null && Spec.rare;
    public int CarpetNo => Spec != null ? Spec.no : 1;
    public int Reward => Spec == null ? 0 : Mathf.RoundToInt(Spec.reward * (1f - SilkDamage));
    public bool Has(DDLayer l) => init[(int)l] > 0;
    public float LayerP(DDLayer l) => init[(int)l] <= 0 ? 1f : 1f - rem[(int)l] / (float)init[(int)l];

    // temizlik: mevcut katmanlarin ortalamasi (az piksel kaplayan tuy ve lekeler de sayilsin diye)
    public float Clean
    {
        get
        {
            float sum = 0; int n = 0;
            for (int l = 0; l < L; l++) if (init[l] > 0) { sum += LayerP((DDLayer)l); n++; }
            return n == 0 ? 1f : sum / n;
        }
    }

    // ---------- Sabitler ----------
    const int L = DDTools.LayerCount;
    const float ViewHalf = 5f;
    const float TopUI = 0.225f;
    const float BottomUI = 0.235f;
    const float PxPerUnit = 75f;
    const int GoneBelow = 10;
    const float FinishAt = 0.98f;
    static readonly float[] MaxAlpha = { 1f, 1f, 1f, 0.92f, 0.6f, 0.72f };

    Camera cam;
    SpriteRenderer bgSR, shadowSR, carpetSR, dirtSR, cursorSR;
    readonly Dictionary<DDTool, Sprite> cursors = new Dictionary<DDTool, Sprite>();
    Texture2D dirtTex;

    Color32[] dirt;
    readonly byte[][] lay = new byte[L][];
    readonly Color32[][] col = new Color32[L][];
    sbyte[] grain;
    int dW, dH;
    readonly long[] rem = new long[L], init = new long[L];
    readonly float[] removed = new float[L];
    bool dirtChanged, finished, stroking, hadPoint;
    Vector2 lastPx;
    Vector3 lastWorld;
    float cursorAlpha, sprayAcc, lastWet, puffCooldown;

    // ---------- Kurulum ----------

    public void Init(Camera camera)
    {
        cam = camera;
        bgSR = MakeSR("Zemin", -10);
        shadowSR = MakeSR("Golge", -5);
        shadowSR.sprite = DDUI.SoftSquare;
        shadowSR.color = new Color(0, 0, 0, 0.55f);
        carpetSR = MakeSR("Hali", 0);
        dirtSR = MakeSR("Kir", 1);
        cursorSR = MakeSR("Imlec", 6);
        cursorSR.color = new Color(1, 1, 1, 0);

        foreach (var def in DDTools.All)
            cursors[def.id] = DDArt.World(def.cursor, def.cursorWidth, def.cursorPivot);

        bgSR.sprite = DDArt.World("Backgrounds/arka_yikama", 1f, new Vector2(0.5f, 0.5f));
        bgSR.color = new Color(0.78f, 0.74f, 0.7f);

        SetupParticles();
        Layout();
        SetVisible(false);
    }

    SpriteRenderer MakeSR(string n, int order)
    {
        var go = new GameObject(n);
        go.transform.SetParent(transform, false);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sortingOrder = order;
        return sr;
    }

    public void SetVisible(bool v)
    {
        bgSR.enabled = shadowSR.enabled = carpetSR.enabled = dirtSR.enabled = cursorSR.enabled = v;
        if (!v) DDAudio.StopLoops();
    }

    public void SetTool(DDTool t)
    {
        if (DDTools.Owned(t)) CurrentTool = t;
    }

    float ViewW => ViewHalf * 2f * cam.aspect;

    void Layout()
    {
        cam.orthographic = true;
        cam.orthographicSize = ViewHalf;
        cam.transform.SetPositionAndRotation(new Vector3(0, 0, -10), Quaternion.identity);
        if (bgSR.sprite != null)
        {
            float sw = bgSR.sprite.bounds.size.x, sh = bgSR.sprite.bounds.size.y;
            bgSR.transform.localScale = Vector3.one * Mathf.Max(ViewW / sw, ViewHalf * 2f / sh);
        }
    }

    // ---------- Yeni hali ----------

    public void Begin()
    {
        Layout();
        int no = DDRules.CarpetNo;
        bool rare = no >= 3 && !DDRules.IsFinalCarpet(no) && UnityEngine.Random.value < DDRules.RareChance;
        Spec = DDRules.Spec(no, rare);
        float aspect = DDArt.Aspect("Carpets/" + Spec.image);

        float top = ViewHalf - ViewHalf * 2f * TopUI;
        float bottom = -ViewHalf + ViewHalf * 2f * BottomUI;
        float areaH = (top - bottom) * 0.94f;
        float areaW = ViewW * 0.9f;
        float w = Mathf.Min(areaW, areaH / aspect);
        float h = w * aspect;
        float cy = (top + bottom) * 0.5f;
        CarpetWorldRect = new Rect(-w / 2f, cy - h / 2f, w, h);

        if (carpetSR.sprite) Destroy(carpetSR.sprite);
        carpetSR.sprite = DDArt.World("Carpets/" + Spec.image, w, new Vector2(0.5f, 0.5f));
        carpetSR.transform.localPosition = new Vector3(0, cy, 0);

        dW = Mathf.Max(64, Mathf.RoundToInt(w * PxPerUnit));
        dH = Mathf.Max(64, Mathf.RoundToInt(h * PxPerUnit));
        if (dirtTex) Destroy(dirtTex);
        if (dirtSR.sprite) Destroy(dirtSR.sprite);
        dirtTex = GenerateDirt(dW, dH);
        dirtSR.sprite = Sprite.Create(dirtTex, new Rect(0, 0, dW, dH), new Vector2(0.5f, 0.5f), dW / w, 0, SpriteMeshType.FullRect);
        dirtSR.transform.localPosition = carpetSR.transform.localPosition;

        shadowSR.transform.localPosition = new Vector3(0.08f, cy - 0.18f, 0);
        shadowSR.transform.localScale = new Vector3(w * 1.12f, h * 1.08f, 1);

        SilkDamage = 0f;
        finished = stroking = hadPoint = false;
        Active = true;
        SetVisible(true);
        if (!DDTools.Owned(CurrentTool)) CurrentTool = DDTool.Brush;
        cursorSR.color = new Color(1, 1, 1, 0);
        cursorAlpha = 0;
        StartCoroutine(DropIn());
    }

    IEnumerator DropIn()
    {
        var tC = carpetSR.transform; var tD = dirtSR.transform; var tS = shadowSR.transform;
        Vector3 c0 = tC.localPosition;
        Vector3 sScale = tS.localScale;
        for (float t = 0; t < 0.5f; t += Time.deltaTime)
        {
            float k = DDUI.EaseOut(t / 0.5f);
            tC.localScale = tD.localScale = Vector3.one * Mathf.Lerp(1.12f, 1f, k);
            tC.localPosition = tD.localPosition = c0 + Vector3.up * (1f - k) * 0.4f;
            tS.localScale = sScale * Mathf.Lerp(1.25f, 1f, k);
            var c = shadowSR.color; c.a = 0.55f * k; shadowSR.color = c;
            yield return null;
        }
        tC.localScale = tD.localScale = Vector3.one;
        tC.localPosition = tD.localPosition = c0;
        tS.localScale = sScale;
    }

    public void End()
    {
        Active = false;
        InputEnabled = false;
        SetVisible(false);
    }

    // ---------- Kir uretimi ----------

    Texture2D GenerateDirt(int w, int h)
    {
        int count = w * h;
        dirt = new Color32[count];
        grain = new sbyte[count];
        for (int l = 0; l < L; l++) { lay[l] = new byte[count]; col[l] = new Color32[count]; rem[l] = 0; }

        var s = Spec;
        float s1 = UnityEngine.Random.value * 100f, s2 = UnityEngine.Random.value * 100f;
        float s3 = UnityEngine.Random.value * 100f, s4 = UnityEngine.Random.value * 100f;
        var rnd = new System.Random(UnityEngine.Random.Range(0, int.MaxValue));

        byte[] dust = lay[(int)DDLayer.Dust], mud = lay[(int)DDLayer.Mud], stain = lay[(int)DDLayer.Stain], grime = lay[(int)DDLayer.Grime];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int i = y * w + x;
                float nd = Fbm(x, y, 0.03f, s1), nm = Fbm(x, y, 0.036f, s2), ns = Fbm(x, y, 0.024f, s3);
                float fine = (float)rnd.NextDouble();
                grain[i] = (sbyte)Mathf.RoundToInt((fine - 0.5f) * 50f);

                dust[i] = (byte)Mathf.Lerp(90f, 255f, nd);
                mud[i] = Cover(nm, s.mudCover, 110f, 255f);
                stain[i] = Cover(ns, s.stainCover, 80f, 230f);
                col[(int)DDLayer.Dust][i] = Scale(Color32.Lerp(new Color32(196, 184, 160, 255), new Color32(160, 146, 122, 255), nd), 0.85f + 0.2f * fine);
                col[(int)DDLayer.Mud][i] = Scale(Color32.Lerp(new Color32(96, 72, 46, 255), new Color32(52, 40, 28, 255), nm), 0.9f + 0.15f * fine);
                col[(int)DDLayer.Stain][i] = Color32.Lerp(new Color32(122, 118, 84, 255), new Color32(92, 86, 62, 255), ns);

                if (s.grime)
                {
                    float ng = Fbm(x, y, 0.05f, s4);
                    grime[i] = (byte)Mathf.Lerp(110f, 235f, ng);
                    col[(int)DDLayer.Grime][i] = Scale(Color32.Lerp(new Color32(92, 98, 72, 255), new Color32(62, 66, 50, 255), ng), 0.9f + 0.15f * fine);
                }
            }

        if (s.spots) PaintSpots(w, h, rnd);
        if (s.hair) PaintHair(w, h, rnd);

        for (int l = 0; l < L; l++)
        {
            long sum = 0;
            var a = lay[l];
            for (int i = 0; i < count; i++) sum += a[i];
            rem[l] = init[l] = sum;
        }
        for (int i = 0; i < count; i++) Compose(i);

        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        tex.SetPixels32(dirt);
        tex.Apply();
        return tex;
    }

    // kahve ve sarap lekeleri: duzensiz kenarli, kenari koyulasan halkalar
    void PaintSpots(int w, int h, System.Random rnd)
    {
        var spot = lay[(int)DDLayer.Spot];
        var sc = col[(int)DDLayer.Spot];
        int n = 3 + rnd.Next(5);
        float seed = (float)rnd.NextDouble() * 50f;
        for (int k = 0; k < n; k++)
        {
            float cx = w * (0.15f + 0.7f * (float)rnd.NextDouble());
            float cy = h * (0.15f + 0.7f * (float)rnd.NextDouble());
            float r = w * (0.04f + 0.06f * (float)rnd.NextDouble());
            bool wine = rnd.NextDouble() < 0.4;
            var baseC = wine ? new Color32(104, 28, 48, 255) : new Color32(98, 60, 30, 255);
            int x0 = Mathf.Max(0, (int)(cx - r * 1.4f)), x1 = Mathf.Min(w - 1, (int)(cx + r * 1.4f));
            int y0 = Mathf.Max(0, (int)(cy - r * 1.4f)), y1 = Mathf.Min(h - 1, (int)(cy + r * 1.4f));
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    float dx = x - cx, dy = y - cy;
                    float ang = Mathf.Atan2(dy, dx);
                    float wobble = 1f + 0.28f * (Mathf.PerlinNoise(seed + k * 3.1f + Mathf.Cos(ang) * 1.5f, seed + Mathf.Sin(ang) * 1.5f) - 0.5f) * 2f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy) / (r * wobble);
                    if (d >= 1f) continue;
                    int i = y * w + x;
                    spot[i] = 255;
                    float ring = d > 0.78f ? 0.7f : 1f - 0.15f * d;
                    sc[i] = Scale(baseC, ring);
                }
        }
    }

    // kedi tuyleri: ince, hafif kivrik teller
    void PaintHair(int w, int h, System.Random rnd)
    {
        var hair = lay[(int)DDLayer.Hair];
        var hc = col[(int)DDLayer.Hair];
        Color32[] cats = { new Color32(150, 148, 144, 255), new Color32(214, 140, 70, 255), new Color32(236, 230, 218, 255), new Color32(46, 42, 40, 255) };
        var cat = cats[rnd.Next(cats.Length)];
        int strands = w * h / 420;
        for (int k = 0; k < strands; k++)
        {
            float x = (float)rnd.NextDouble() * w, y = (float)rnd.NextDouble() * h;
            float ang = (float)rnd.NextDouble() * Mathf.PI * 2f;
            float curve = ((float)rnd.NextDouble() - 0.5f) * 0.25f;
            int len = 10 + rnd.Next(20);
            var c = Scale(cat, 0.8f + 0.4f * (float)rnd.NextDouble());
            for (float s = 0; s < len; s += 0.5f)
            {
                ang += curve * 0.5f;
                x += Mathf.Cos(ang) * 0.5f;
                y += Mathf.Sin(ang) * 0.5f;
                int ix = (int)x, iy = (int)y;
                if (ix < 1 || iy < 1 || ix >= w - 1 || iy >= h - 1) break;
                int i = iy * w + ix;
                hair[i] = 255; hc[i] = c;
                int j = i + (Mathf.Abs(Mathf.Cos(ang)) > 0.7f ? w : 1); // ikinci piksel: tel bir bucuk piksel kalinliginda
                if (hair[j] < 150) { hair[j] = 150; hc[j] = c; }
            }
        }
    }

    static byte Cover(float noise, float cover, float lo, float hi)
    {
        if (noise <= cover) return 0;
        float t = cover <= 0f ? noise : (noise - cover) / (1f - cover);
        return (byte)Mathf.Lerp(lo, hi, t);
    }

    static float Fbm(int x, int y, float f, float s)
    {
        float a = Mathf.PerlinNoise(x * f + s, y * f + s);
        float b = Mathf.PerlinNoise(x * f * 2.3f + s * 1.7f, y * f * 2.3f + s * 1.7f);
        float c = Mathf.PerlinNoise(x * f * 5.1f + s * 2.9f, y * f * 5.1f + s * 2.9f);
        return Mathf.Clamp01(a * 0.55f + b * 0.3f + c * 0.15f);
    }

    static Color32 Scale(Color32 c, float k)
    {
        return new Color32((byte)Mathf.Min(255f, c.r * k), (byte)Mathf.Min(255f, c.g * k), (byte)Mathf.Min(255f, c.b * k), 255);
    }

    float Vis(int t, int i) => t <= 0 ? 0f : Mathf.Clamp01((t + grain[i] - 30f) / 30f);

    // katmanlari alttan uste birlestirir: leke, kuf, kahve, camur, toz, tuy
    void Compose(int i)
    {
        float r = 0, g = 0, b = 0, a = 0;
        for (int l = L - 1; l >= 0; l--)
        {
            int t = lay[l][i];
            if (t == 0) continue;
            float al = Vis(t, i) * MaxAlpha[l];
            if (al <= 0f) continue;
            var c = col[l][i];
            r = c.r * al + r * (1f - al);
            g = c.g * al + g * (1f - al);
            b = c.b * al + b * (1f - al);
            a = al + a * (1f - al);
        }
        if (a <= 0.002f) { dirt[i] = new Color32(0, 0, 0, 0); return; }
        dirt[i] = new Color32((byte)(r / a), (byte)(g / a), (byte)(b / a), (byte)(a * 255f));
    }

    // ---------- Ana dongu ----------

    void Update()
    {
        if (!Active) return;
        float dt = Time.deltaTime;
        for (int l = 0; l < L; l++) removed[l] = 0f;
        DamagingSilk = false;
        float movePx = 0f;
        bool working = false;
        Vector3 toolWorld = lastWorld;

        var p = Pointer.current;
        if (p != null && InputEnabled && !finished)
        {
            bool pressed = p.press.isPressed;
            Vector2 sp = p.position.ReadValue();
            if (pressed && !stroking)
            {
                bool overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
                if (!overUI && sp.y > Screen.height * BottomUI && sp.y < Screen.height * (1f - TopUI * 0.9f)) stroking = true;
            }
            if (!pressed) stroking = false;

            if (stroking)
            {
                Vector3 w = cam.ScreenToWorldPoint(new Vector3(sp.x, sp.y, 10f));
                w.z = 0;
                if (p is Touchscreen) w.y += 0.55f; // alet parmagin biraz ustunde gorunsun
                toolWorld = w;
                if (WorldToDirt(w, out Vector2 px))
                {
                    if (!hadPoint)
                    {
                        if (CurrentTool == DDTool.Hose || CurrentTool == DDTool.Pressure) DDAudio.Splash();
                        Stamp(px);
                    }
                    else
                    {
                        movePx = Vector2.Distance(lastPx, px);
                        StampLine(lastPx, px);
                    }
                    lastPx = px;
                    hadPoint = true;
                    working = true;
                }
                else hadPoint = false;
                lastWorld = w;
            }
        }
        else stroking = false;
        if (!stroking) hadPoint = false;

        // ipek + basincli yikama = hasar
        if (working && Spec.silk && DDTools.Get(CurrentTool).damagesSilk)
        {
            DamagingSilk = true;
            SilkDamage = Mathf.Min(0.3f, SilkDamage + dt * 0.03f);
        }

        UpdateCursor(toolWorld, stroking, dt);
        if (working) SpawnToolEffects(toolWorld, dt);
        UpdateAudio(working, movePx, dt);
        UpdateParticles(dt);

        if (dirtChanged)
        {
            dirtTex.SetPixels32(dirt);
            dirtTex.Apply(false);
            dirtChanged = false;
            if (Clean >= FinishAt && MinLayerP() >= 0.95f) Finish();
        }
    }

    float MinLayerP()
    {
        float m = 1f;
        for (int l = 0; l < L; l++) if (init[l] > 0) m = Mathf.Min(m, LayerP((DDLayer)l));
        return m;
    }

    bool WorldToDirt(Vector3 w, out Vector2 px)
    {
        var r = CarpetWorldRect;
        float u = (w.x - r.xMin) / r.width, v = (w.y - r.yMin) / r.height;
        px = new Vector2(u * dW, v * dH);
        return u >= -0.05f && u <= 1.05f && v >= -0.05f && v <= 1.05f;
    }

    // ---------- Imlec ----------

    Vector3 cursorPos;
    float wobbleT;

    void UpdateCursor(Vector3 at, bool show, float dt)
    {
        cursors.TryGetValue(CurrentTool, out var spr);
        cursorSR.sprite = spr;
        cursorAlpha = Mathf.MoveTowards(cursorAlpha, show ? 1f : 0f, dt * (show ? 10f : 4f));
        var tint = DamagingSilk ? Color.Lerp(Color.white, new Color(1f, 0.45f, 0.4f), 0.5f + 0.5f * Mathf.Sin(Time.time * 18f)) : Color.white;
        tint.a = cursorAlpha;
        cursorSR.color = tint;
        if (cursorAlpha <= 0f) { cursorPos = at; return; }

        Vector3 prev = cursorPos;
        cursorPos = Vector3.Lerp(cursorPos, at, 1f - Mathf.Exp(-dt * 30f));
        Vector3 vel = (cursorPos - prev) / Mathf.Max(dt, 0.001f);
        float moving = Mathf.Clamp01(vel.magnitude / 4f);
        wobbleT += dt * (8f + 18f * moving);

        float rot;
        switch (CurrentTool)
        {
            case DDTool.Brush: rot = Mathf.Sin(wobbleT) * 7f * moving + Mathf.Clamp(-vel.x * 3f, -14f, 14f); break;
            case DDTool.Roller: rot = Mathf.Clamp(-vel.x * 2f, -10f, 10f); break;
            case DDTool.Pressure: rot = Mathf.Sin(wobbleT * 2f) * 1.5f; break;
            default: rot = Mathf.Sin(wobbleT * 0.5f) * 3f; break;
        }
        cursorSR.transform.localPosition = cursorPos;
        cursorSR.transform.localRotation = Quaternion.Euler(0, 0, rot);
    }

    // ---------- Silme ----------

    void StampLine(Vector2 from, Vector2 to)
    {
        float step = DDTools.Radius(CurrentTool) * 0.3f;
        float dist = Vector2.Distance(from, to);
        if (dist < 0.01f) { Stamp(to); return; }
        int n = Mathf.CeilToInt(dist / step);
        for (int i = 1; i <= n; i++) Stamp(Vector2.Lerp(from, to, i / (float)n));
    }

    void Stamp(Vector2 c)
    {
        var def = DDTools.Get(CurrentTool);
        float r = DDTools.Radius(CurrentTool);
        float mult = DDTools.Mult(CurrentTool) * 255f;
        int x0 = Mathf.Max(0, (int)(c.x - r)), x1 = Mathf.Min(dW - 1, (int)(c.x + r));
        int y0 = Mathf.Max(0, (int)(c.y - r)), y1 = Mathf.Min(dH - 1, (int)(c.y + r));
        float r2 = r * r;

        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                float dx = x - c.x, dy = y - c.y;
                float d2 = dx * dx + dy * dy;
                if (d2 > r2) continue;
                int i = y * dW + x;

                // en ustteki mevcut katman
                int top = -1;
                for (int l = 0; l < L; l++) if (lay[l][i] > 0) { top = l; break; }
                if (top < 0) continue;
                float pw = def.power[top];
                if (pw <= 0f) continue;

                int o = lay[top][i];
                int n = Reduce(o, pw * mult * (1f - d2 / r2));
                if (n == o) continue;
                lay[top][i] = (byte)n;
                rem[top] -= o - n;
                removed[top] += o - n;
                Compose(i);
                dirtChanged = true;
            }
    }

    static int Reduce(int value, float amount)
    {
        if (amount <= 0f) return value;
        int n = value - Mathf.CeilToInt(amount);
        return n < GoneBelow ? 0 : n;
    }

    // test kisayolu (yalnizca Editor): haliyi aninda bitir
    public void DebugFinish() { if (Active && !finished) Finish(); }

    void Finish()
    {
        finished = true;
        stroking = false;
        for (int l = 0; l < L; l++) { Array.Clear(lay[l], 0, lay[l].Length); rem[l] = 0; }
        for (int i = 0; i < dirt.Length; i++) dirt[i] = new Color32(0, 0, 0, 0);
        dirtTex.SetPixels32(dirt);
        dirtTex.Apply(false);

        SparkleBurst();
        DDAudio.StopLoops();
        if (Rare || Spec.final) DDAudio.Rare(); else DDAudio.Done();
#if UNITY_ANDROID || UNITY_IOS
        if (DDSave.vibrateOn) Handheld.Vibrate();
#endif
        StartCoroutine(FinishedLater());
    }

    IEnumerator FinishedLater()
    {
        yield return new WaitForSeconds(0.9f);
        InputEnabled = false;
        Finished?.Invoke();
    }

    // ---------- Ses ----------

    void UpdateAudio(bool working, float movePx, float dt)
    {
        float speed01 = Mathf.Clamp01(movePx / Mathf.Max(dt, 0.001f) / 400f);
        float total = 0; for (int l = 0; l < L; l++) total += removed[l];
        bool removing = total > 0f;
        var def = DDTools.Get(CurrentTool);

        float b = 0f;
        if (working && CurrentTool == DDTool.Brush) b = (0.15f + 0.65f * speed01) * (removing ? 1f : 0.45f);
        float wet = removed[(int)DDLayer.Mud] > removed[(int)DDLayer.Dust] ? 1f : (removed[(int)DDLayer.Dust] > 0f ? 0f : lastWet);
        lastWet = wet;
        DDAudio.Brush(b * 0.9f, 0.85f + 0.4f * speed01, wet);

        if (working && def.loop != null)
        {
            float v = def.loopVolume * (removing ? 1f : 0.8f);
            if (CurrentTool == DDTool.Roller) v *= 0.4f + 0.6f * speed01;
            DDAudio.ToolLoop(def.loop, v);
        }

        if (working && CurrentTool == DDTool.Brush && removed[(int)DDLayer.Dust] > 18000f && Time.time > puffCooldown)
        {
            DDAudio.Puff();
            puffCooldown = Time.time + 0.45f;
        }
    }

    // ---------- Parcaciklar ----------

    struct Particle
    {
        public SpriteRenderer sr;
        public Vector3 vel;
        public float age, life, size0, size1, gravity, drag;
        public Color col;
        public bool on;
    }
    Particle[] parts;
    int nextPart;

    void SetupParticles()
    {
        var sprite = Sprite.Create(DDUI.SoftCircle.texture, DDUI.SoftCircle.rect, new Vector2(0.5f, 0.5f), DDUI.SoftCircle.rect.width);
        var root = new GameObject("Parcaciklar").transform;
        root.SetParent(transform, false);
        parts = new Particle[240];
        for (int i = 0; i < parts.Length; i++)
        {
            var go = new GameObject("p");
            go.transform.SetParent(root, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 4;
            sr.enabled = false;
            parts[i].sr = sr;
        }
    }

    void Spawn(Vector3 pos, Vector3 vel, float life, float size0, float size1, Color c, float gravity, float drag)
    {
        for (int k = 0; k < parts.Length; k++)
        {
            int i = (nextPart + k) % parts.Length;
            if (parts[i].on) continue;
            nextPart = (i + 1) % parts.Length;
            parts[i].on = true;
            parts[i].age = 0f;
            parts[i].life = life;
            parts[i].vel = vel;
            parts[i].size0 = size0;
            parts[i].size1 = size1;
            parts[i].col = c;
            parts[i].gravity = gravity;
            parts[i].drag = drag;
            var sr = parts[i].sr;
            sr.transform.localPosition = pos;
            sr.transform.localScale = Vector3.one * size0;
            sr.color = new Color(c.r, c.g, c.b, 0f);
            sr.enabled = true;
            return;
        }
    }

    void UpdateParticles(float dt)
    {
        for (int i = 0; i < parts.Length; i++)
        {
            if (!parts[i].on) continue;
            parts[i].age += dt;
            float t = parts[i].age / parts[i].life;
            var sr = parts[i].sr;
            if (t >= 1f) { parts[i].on = false; sr.enabled = false; continue; }
            parts[i].vel.y += parts[i].gravity * dt;
            parts[i].vel *= Mathf.Max(0f, 1f - parts[i].drag * dt);
            sr.transform.localPosition += parts[i].vel * dt;
            sr.transform.localScale = Vector3.one * Mathf.Lerp(parts[i].size0, parts[i].size1, t);
            Color c = parts[i].col;
            c.a *= Mathf.Clamp01(t / 0.12f) * (1f - t);
            sr.color = c;
        }
    }

    static float R(float a, float b) => UnityEngine.Random.Range(a, b);
    static Vector3 Circle(float s) => UnityEngine.Random.insideUnitCircle * s;
    static int CountFor(float amount) => (int)amount + (UnityEngine.Random.value < amount - (int)amount ? 1 : 0);

    void SpawnToolEffects(Vector3 at, float dt)
    {
        float spread = DDTools.Radius(CurrentTool) * CarpetWorldRect.width / dW;
        var def = DDTools.Get(CurrentTool);

        // her alette: kalkan toz, camur kirintisi ve tuy
        for (int k = CountFor(Mathf.Clamp(removed[(int)DDLayer.Dust] / 4000f, 0f, 4f)); k > 0; k--)
        {
            float sh = R(0.9f, 1.1f);
            Spawn(at + Circle(spread), new Vector3(R(-0.6f, 0.6f), R(0.4f, 1.1f), 0f), R(0.7f, 1.2f), R(0.12f, 0.22f),
                  R(0.4f, 0.7f), new Color(0.78f * sh, 0.72f * sh, 0.6f * sh, R(0.4f, 0.65f)), 0.2f, 1.8f);
        }
        for (int k = CountFor(Mathf.Clamp(removed[(int)DDLayer.Mud] / 3200f, 0f, 5f)); k > 0; k--)
        {
            Vector2 dir = UnityEngine.Random.insideUnitCircle.normalized;
            float sh = R(0.8f, 1.1f);
            Spawn(at + Circle(spread * 0.8f), new Vector3(dir.x, Mathf.Abs(dir.y) + 0.3f, 0f) * R(0.8f, 1.8f), R(0.4f, 0.7f),
                  R(0.04f, 0.075f), 0.03f, new Color(0.34f * sh, 0.26f * sh, 0.17f * sh, 0.95f), -6f, 0.8f);
        }
        for (int k = CountFor(Mathf.Clamp(removed[(int)DDLayer.Hair] / 1500f, 0f, 3f)); k > 0; k--)
        {
            Spawn(at + Circle(spread), new Vector3(R(-0.3f, 0.3f), R(0.2f, 0.6f), 0f), R(0.6f, 1.0f), R(0.05f, 0.09f),
                  R(0.1f, 0.16f), new Color(0.85f, 0.82f, 0.78f, 0.7f), 0.1f, 2f);
        }

        switch (CurrentTool)
        {
            case DDTool.Hose:
            case DDTool.Pressure:
            {
                bool strong = CurrentTool == DDTool.Pressure;
                sprayAcc += dt * (strong ? 140f : 70f);
                while (sprayAcc >= 1f)
                {
                    sprayAcc -= 1f;
                    Vector2 dir = UnityEngine.Random.insideUnitCircle.normalized;
                    float sp = strong ? R(2.5f, 4.2f) : R(1.4f, 2.8f);
                    Spawn(at + Circle(spread * 0.4f), new Vector3(dir.x, dir.y * 0.6f + 0.8f, 0f) * sp, R(0.3f, 0.55f),
                          R(0.05f, 0.09f), 0.02f, new Color(def.particle.r, def.particle.g, def.particle.b, R(0.55f, 0.85f)), -7f, 0.6f);
                }
                if (removed[(int)DDLayer.Stain] + removed[(int)DDLayer.Mud] > 0f && UnityEngine.Random.value < 0.5f)
                    Spawn(at + Circle(spread), new Vector3(R(-0.4f, 0.4f), R(0.1f, 0.5f), 0f), R(0.5f, 0.8f), 0.2f, 0.45f,
                          new Color(0.55f, 0.53f, 0.4f, 0.35f), 0f, 1.5f);
                break;
            }
            case DDTool.Remover:
            {
                sprayAcc += dt * 40f;
                while (sprayAcc >= 1f)
                {
                    sprayAcc -= 1f;
                    Spawn(at + Circle(spread * 0.7f), new Vector3(R(-0.5f, 0.5f), R(0.2f, 0.8f), 0f), R(0.4f, 0.7f),
                          R(0.04f, 0.08f), R(0.12f, 0.2f), new Color(def.particle.r, def.particle.g, def.particle.b, 0.5f), -1f, 1.5f);
                }
                if (removed[(int)DDLayer.Spot] > 0f && UnityEngine.Random.value < 0.6f) // kopuk
                    Spawn(at + Circle(spread), Vector3.up * R(0.05f, 0.2f), R(0.6f, 1.0f), R(0.08f, 0.14f), R(0.16f, 0.26f),
                          new Color(1f, 1f, 1f, 0.75f), 0f, 2f);
                break;
            }
            case DDTool.Steam:
            {
                sprayAcc += dt * 26f;
                while (sprayAcc >= 1f)
                {
                    sprayAcc -= 1f;
                    Spawn(at + Circle(spread * 0.6f), new Vector3(R(-0.25f, 0.25f), R(0.5f, 1.1f), 0f), R(0.9f, 1.5f),
                          R(0.15f, 0.25f), R(0.5f, 0.9f), new Color(1f, 1f, 1f, R(0.25f, 0.4f)), 0.3f, 1.2f);
                }
                break;
            }
        }
    }

    void SparkleBurst()
    {
        var r = CarpetWorldRect;
        for (int k = 0; k < 60; k++)
            Spawn(new Vector3(R(r.xMin, r.xMax), R(r.yMin, r.yMax), 0f), new Vector3(0f, R(0.2f, 0.7f), 0f), R(0.8f, 1.5f),
                  0.04f, R(0.18f, 0.32f), new Color(1f, 0.85f, 0.4f, R(0.6f, 1f)), 0f, 0.5f);
    }

    public Vector2 WorldToScreen(Vector2 world) => cam.WorldToScreenPoint(new Vector3(world.x, world.y, 0));
}
