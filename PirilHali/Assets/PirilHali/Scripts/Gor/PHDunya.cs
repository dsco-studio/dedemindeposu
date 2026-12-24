using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace PirilHali
{
    // 3.0: tek kamera, tek gunes, tas avlu ve cevresi. Uc bakis: Bolum (hali yukaridan), Duvar (bitince ipteki hali), Ev (ana sayfa).
    // Ev ve bolum ayni avluda gecer; model yerlesimi tools/art/model/avlu_sahne.py ile ayni sayilar.
    public class PHDunya : MonoBehaviour
    {
        public static PHDunya I; public Camera Kam; public Light Gunes; public Transform Avlu; Transform gunesT;
        public enum Bakis { Bolum, Duvar, Ev } public Bakis Simdi { get; private set; } = Bakis.Ev;
        struct Poz { public Vector3 p; public Quaternion r; public float fov; }
        Poz poz; Coroutine hareket; int sonW, sonH; float sonUst = -1; public float Salin = 1;            // ana sayfada kameranin hafif nefesi
        static readonly int gY = Shader.PropertyToID("uGunY"), gG = Shader.PropertyToID("uGun"), gK = Shader.PropertyToID("uGok"), gYe = Shader.PropertyToID("uYer"), gZ = Shader.PropertyToID("uZaman");

        public static PHDunya Kur(Transform ust, Camera k) { var g = new GameObject("Dunya"); g.transform.SetParent(ust, false); I = g.AddComponent<PHDunya>(); I.Kam = k; I.Hazirla(); return I; }
        void Hazirla()
        {
            foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) l.enabled = false;
            Kam.clearFlags = CameraClearFlags.SolidColor; Kam.backgroundColor = PHModel.H("9AD3F2"); Kam.cullingMask = ~0; Kam.orthographic = false; Kam.allowHDR = false; Kam.allowMSAA = true; Kam.useOcclusionCulling = false; Kam.nearClipPlane = 4; Kam.farClipPlane = 110;
            var ek = Kam.GetUniversalAdditionalCameraData(); if (ek != null) { ek.renderPostProcessing = false; ek.renderShadows = true; ek.antialiasing = AntialiasingMode.None; ek.requiresDepthOption = CameraOverrideOption.Off; ek.requiresColorOption = CameraOverrideOption.Off; }
            var gg = new GameObject("Gunes"); gg.transform.SetParent(transform, false); gunesT = gg.transform; Gunes = gg.AddComponent<Light>(); Gunes.type = LightType.Directional; Gunes.shadows = LightShadows.Soft; Gunes.shadowStrength = 1; Gunes.shadowBias = .02f; Gunes.shadowNormalBias = .30f; RenderSettings.sun = Gunes;
            foreach (var (ad, dosya) in new[] { ("tGur", "gurultu"), ("tKopuk", "kopuk"), ("tIlmek", "ilmek") }) Shader.SetGlobalTexture(ad, Resources.Load<Texture2D>("Doku/" + dosya));
            Shader.SetGlobalTexture("tIz", Texture2D.blackTexture); Isik(0); PHEfekt.Kur(transform, Kam); AvluKur(); Uygula(poz = Hesapla(Bakis.Ev));
        }

        // gunun saatleri: bolumler ilerledikce isik degisir (0 kusluk, 1 ogle, 2 ikindi, 3 aksamustu)
        int isik = -1; readonly List<MeshRenderer> fenerler = new List<MeshRenderer>();
        public void Isik(int k)
        {
            k = Mathf.Clamp(k, 0, 3); if (k == isik) return; isik = k;
            Vector3 y = k switch { 1 => new Vector3(-.30f, .88f, -.38f), 2 => new Vector3(.62f, .66f, -.44f), 3 => new Vector3(.74f, .46f, -.50f), _ => new Vector3(-.50f, .74f, -.46f) }; y.Normalize();
            Vector3 gu = k switch { 1 => new Vector3(1.40f, 1.30f, 1.12f), 2 => new Vector3(1.50f, 1.16f, .78f), 3 => new Vector3(1.42f, .88f, .56f), _ => new Vector3(1.42f, 1.24f, .98f) };
            Vector3 go = k switch { 1 => new Vector3(.44f, .53f, .64f), 2 => new Vector3(.42f, .46f, .58f), 3 => new Vector3(.40f, .39f, .56f), _ => new Vector3(.42f, .50f, .62f) };
            Vector3 ye = k switch { 1 => new Vector3(.35f, .29f, .22f), 2 => new Vector3(.36f, .26f, .18f), 3 => new Vector3(.34f, .22f, .18f), _ => new Vector3(.34f, .27f, .20f) };
            Shader.SetGlobalVector(gY, y); Shader.SetGlobalVector(gG, gu); Shader.SetGlobalVector(gK, go); Shader.SetGlobalVector(gYe, ye); gunesT.rotation = Quaternion.LookRotation(-y); if (Kam != null) Kam.backgroundColor = k == 3 ? PHModel.H("F6B98A") : k == 2 ? PHModel.H("B9DDF0") : PHModel.H("9AD3F2");
        }

        // ---------------- avlu ----------------
        void AvluKur()
        {
            var g = new GameObject("Avlu"); g.transform.SetParent(transform, false); Avlu = g.transform; var t = Avlu;
            // zemin
            var z = new GameObject("Zemin"); z.transform.SetParent(t, false); var m = new Mesh { name = "Zemin" }; m.SetVertices(new List<Vector3> { new Vector3(-40, 0, -34), new Vector3(40, 0, -34), new Vector3(40, 0, 11), new Vector3(-40, 0, 11) }); m.SetTriangles(new[] { 0, 3, 2, 0, 2, 1 }, 0); m.RecalculateBounds(); z.AddComponent<MeshFilter>().sharedMesh = m;
            var zm = new Material(PHModel.Golgelendirici("PHZemin")); zm.SetTexture("tTas", Resources.Load<Texture2D>("Doku/tas_c")); zm.SetTexture("tTasN", Resources.Load<Texture2D>("Doku/tas_n")); var zr = z.AddComponent<MeshRenderer>(); PHModel.Ayar(zr, zm, false);
            var salla = PHModel.Malzeme(Color.white, 1);
            for (int k = -1; k <= 1; k++) { PHModel.Koy(t, "duvar", new Vector3(k * 27, 0, 9.6f)); PHModel.Koy(t, "sacak_kiremit", new Vector3(k * 27, 0, 9.7f)); }
            PHModel.Koy(t, "cesme", new Vector3(-3.7f, 0, 9.15f)); PHModel.Koy(t, "kapi", new Vector3(1.0f, 0, 9.2f), 0, .95f); PHModel.Koy(t, "pencere", new Vector3(4.7f, 3.2f, 9.2f)); PHModel.Koy(t, "begonvil", new Vector3(-6.3f, 7.4f, 9.0f), 0, 1.25f, salla);
            PHModel.Koy(t, "saksi2", new Vector3(-6.4f, 0, 8.0f), 0, .95f, salla); PHModel.Koy(t, "saksi", new Vector3(3.5f, 0, 8.3f), 20, .95f, salla); PHModel.Koy(t, "saksi", new Vector3(5.0f, 0, 7.9f), 140, 1.12f, salla); PHModel.Koy(t, "gider", new Vector3(-4.95f, 0, 6.35f)); PHModel.Koy(t, "hortum", new Vector3(-5.6f, 0, 3.6f), 70, .85f);
            PHModel.Koy(t, "kova", new Vector3(4.75f, 0, -6.9f), 30, 1.05f); PHModel.Koy(t, "tas_bakir", new Vector3(3.3f, 0, -6.92f), 0, 1.1f); PHModel.Koy(t, "sabun", new Vector3(-2.6f, 0, -6.95f), 20, 1.05f); PHModel.Koy(t, "tabure", new Vector3(-4.7f, 0, -7.6f), 10, .95f); fenerler.Add(PHModel.Koy(t, "fener", new Vector3(5.4f, 0, 5.9f), 20, .8f));
            // genis ekranda gorunen yanlar
            PHModel.Koy(t, "pencere", new Vector3(-9.6f, 3.2f, 9.2f)); PHModel.Koy(t, "saksi", new Vector3(-8.4f, 0, 8.2f), 60, 1.05f, salla); PHModel.Koy(t, "saksi2", new Vector3(8.3f, 0, 8.0f), 40, 1, salla); PHModel.Koy(t, "begonvil", new Vector3(8.6f, 7.6f, 9.0f), 0, 1.2f, salla);
            var rm = new[] { PHModel.Malzeme(PHModel.H("C0423C")), PHModel.Malzeme(PHModel.H("2C6F9E")), PHModel.Malzeme(PHModel.H("3F8F63")) }; PHModel.Koy(t, "rulo_hali", new Vector3(7.6f, 0, 4.6f), 82, .95f, rm[0]); PHModel.Koy(t, "rulo_hali", new Vector3(8.75f, 0, 4.7f), 86, .95f, rm[1]); PHModel.Koy(t, "rulo_hali", new Vector3(8.2f, .92f, 4.65f), 84, .95f, rm[2]);
            PHModel.Koy(t, "tabure", new Vector3(-8.0f, 0, 2.6f), 40, 1.05f); PHModel.Koy(t, "tas_bakir", new Vector3(-8.0f, 1.14f, 2.6f), 0, 1.0f);
            // cesme suyu
            SuJeti(t, new Vector3(-3.7f, 1.84f, 8.55f), new Vector3(-3.7f, .74f, 8.45f), .060f, .085f, 1.6f); g.AddComponent<PHCesme>();
            // ip ve iki yandaki halilar
            var ip = new Vector3[25]; for (int i = 0; i < 25; i++) { float x = -9 + i * .75f; ip[i] = new Vector3(x, IpY - .10f + .0055f * x * x, IpZ); } Tup(t, ip, .045f, PHModel.Malzeme(PHModel.H("EADFC6")));
        }
        public const float IpY = 7.75f, IpZ = 7.75f;

        // su sutunu (cesme, hortum jeti): a'dan b'ye incelen/kalinlasan kapali boru
        static Mesh jetM; public static MeshRenderer SuJeti(Transform ust, Vector3 a, Vector3 b, float ra, float rb, float hiz)
        {
            var g = new GameObject("SuJeti"); g.transform.SetParent(ust, false); var m = new Mesh { name = "Jet" }; const int N = 12, S = 8; var v = new List<Vector3>(); var n = new List<Vector3>(); var u = new List<Vector2>(); var t = new List<int>();
            for (int j = 0; j <= S; j++) for (int i = 0; i <= N; i++) { float q = i * Mathf.PI * 2 / N, k = j / (float)S, r = Mathf.Lerp(ra, rb, k); var d = new Vector3(Mathf.Cos(q), Mathf.Sin(q), 0); v.Add(new Vector3(d.x * r, d.y * r, k)); n.Add(d); u.Add(new Vector2(i / (float)N, k)); }
            for (int j = 0; j < S; j++) for (int i = 0; i < N; i++) { int o = j * (N + 1) + i; t.Add(o); t.Add(o + N + 1); t.Add(o + N + 2); t.Add(o); t.Add(o + N + 2); t.Add(o + 1); }
            m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, u); m.SetTriangles(t, 0); m.bounds = new Bounds(new Vector3(0, 0, .5f), Vector3.one * 1.4f); g.AddComponent<MeshFilter>().sharedMesh = m; var r_ = g.AddComponent<MeshRenderer>(); var mal = new Material(PHModel.Golgelendirici("PHSuJet")); mal.SetFloat("_Hiz", hiz); PHModel.Ayar(r_, mal, false); JetYer(g.transform, a, b); return r_;
        }
        public static void JetYer(Transform t, Vector3 a, Vector3 b) { t.position = a; var d = b - a; float l = Mathf.Max(d.magnitude, .01f); t.rotation = Quaternion.LookRotation(d / l, Mathf.Abs(d.y / l) > .95f ? Vector3.forward : Vector3.up); t.localScale = new Vector3(1, 1, l); }
        static void Tup(Transform ust, Vector3[] p, float r, Material mal)
        {
            const int N = 7; int S = p.Length; var v = new Vector3[S * N]; var n = new Vector3[S * N]; var c = new Color32[S * N]; var e = new Vector4[S * N]; var t = new List<int>();
            for (int j = 0; j < S; j++) { var d = (p[Mathf.Min(S - 1, j + 1)] - p[Mathf.Max(0, j - 1)]).normalized; var x = Vector3.Cross(Vector3.up, d).normalized; var y = Vector3.Cross(d, x); for (int i = 0; i < N; i++) { float q = i * Mathf.PI * 2 / N; var k = x * Mathf.Cos(q) + y * Mathf.Sin(q); int o = j * N + i; v[o] = p[j] + k * r; n[o] = k; c[o] = new Color32(255, 255, 255, 255); e[o] = new Vector4(1, 0, .05f, 7 / 255f); if (j < S - 1) { int a = o, b = j * N + (i + 1) % N; t.Add(a); t.Add(a + N); t.Add(b + N); t.Add(a); t.Add(b + N); t.Add(b); } } }
            var m = new Mesh { name = "Ip" }; m.vertices = v; m.normals = n; m.colors32 = c; m.SetUVs(0, new List<Vector4>(e)); m.SetTriangles(t, 0); m.RecalculateBounds(); var g = new GameObject("Ip"); g.transform.SetParent(ust, false); g.AddComponent<MeshFilter>().sharedMesh = m; PHModel.Ayar(g.AddComponent<MeshRenderer>(), mal, true);
        }

        // ---------------- kamera ----------------
        static readonly Vector3[] bolumN = { new Vector3(-4.02f, .1f, -6.05f), new Vector3(4.02f, .1f, -6.05f), new Vector3(-4.02f, .1f, 6.0f), new Vector3(4.02f, .1f, 6.0f) };
        static readonly Vector3[] duvarN = { new Vector3(-3.35f, IpY + .25f, IpZ), new Vector3(3.35f, IpY + .25f, IpZ), new Vector3(-3.35f, .55f, IpZ), new Vector3(3.35f, .55f, IpZ) };
        static readonly Vector3[] evN = { new Vector3(-5.0f, 9.5f, 8.6f), new Vector3(5.0f, 9.5f, 8.6f), new Vector3(-3.4f, 0, 1.6f), new Vector3(3.4f, 0, 1.6f) };
        Poz Hesapla(Bakis b)
        {
            float sutun = PHSutun.W / Mathf.Max(1f, Screen.width); float en = Screen.width / Mathf.Max(1f, (float)Screen.height), u = PHKenar.Ust; sonUst = u;     // u: centik payi; ust cubuk indigi kadar sahne de iner
            switch (b)
            {
                case Bakis.Bolum: return Sigdir(bolumN, 62, 30.5f, new Rect(.5f - .4775f * sutun, .232f, .955f * sutun, .565f - Mathf.Min(.045f, u * .83f)), en);
                case Bakis.Duvar: { float o = PHSutun.Oran, ch = o > .6f ? 1920f : 1080f / o, alt = (PHWin.KartAlt + PHWin.KartBoy + 26) / ch; return Sigdir(duvarN, 13, 30, new Rect(.5f - .47f * sutun, alt, .94f * sutun, .955f - Mathf.Max(0, u - .01f) - alt), en); }
                default: return Sigdir(evN, 11, 34, new Rect(.5f - .56f * sutun, .20f, 1.12f * sutun, .755f), en);
            }
        }
        // noktalarin hepsi verilen ekran bolgesine (0..1) sigacak ve ortalanacak kamera yeri
        static Poz Sigdir(Vector3[] n, float egim, float fov, Rect bolge, float en)
        {
            var q = Quaternion.Euler(egim, 0, 0); Vector3 F = q * Vector3.forward, U = q * Vector3.up, R = Vector3.right, h = Vector3.zero; foreach (var a in n) h += a / n.Length; float ty = Mathf.Tan(fov * .5f * Mathf.Deg2Rad), tx = ty * en, uz = 34;
            for (int it = 0; it < 24; it++)
            {
                var p = h - F * uz; float x0 = 9, x1 = -9, y0 = 9, y1 = -9; foreach (var a in n) { var r = a - p; float z = Mathf.Max(.5f, Vector3.Dot(r, F)), x = Vector3.Dot(r, R) / (z * tx), y = Vector3.Dot(r, U) / (z * ty); x0 = Mathf.Min(x0, x); x1 = Mathf.Max(x1, x); y0 = Mathf.Min(y0, y); y1 = Mathf.Max(y1, y); }
                float k = Mathf.Max((x1 - x0) / (bolge.width * 2), (y1 - y0) / (bolge.height * 2)); h += R * ((x0 + x1) * .5f - (bolge.center.x * 2 - 1)) * uz * tx + U * ((y0 + y1) * .5f - (bolge.center.y * 2 - 1)) * uz * ty; uz = Mathf.Clamp(uz * Mathf.Lerp(1, k, .8f), 12, 90);
            }
            return new Poz { p = h - F * uz, r = q, fov = fov };
        }
        void Uygula(Poz p) { Kam.transform.SetPositionAndRotation(p.p, p.r); Kam.fieldOfView = p.fov; }
        public void Git(Bakis b, float sure)
        {
            Simdi = b; if (hareket != null) StopCoroutine(hareket); var h = Hesapla(b); if (sure <= 0 || PHSave.reduceMotion) { poz = h; Uygula(poz); hareket = null; return; } hareket = StartCoroutine(Yuru(h, sure));
        }
        IEnumerator Yuru(Poz h, float sure) { var a = poz; yield return PHAnim.Run(sure, t => { float k = PHAnim.InOutCubic(t); poz = new Poz { p = Vector3.Lerp(a.p, h.p, k), r = Quaternion.Slerp(a.r, h.r, k), fov = Mathf.Lerp(a.fov, h.fov, k) }; Uygula(poz); }); hareket = null; }

        float sars, sarsG; public void Sars(float guc, float sure = .22f) { if (PHSave.reduceMotion) return; sars = sure; sarsG = guc; }
        void Update()
        {
            Shader.SetGlobalFloat(gZ, PHTime.T % 3600f); if (Screen.width != sonW || Screen.height != sonH || PHKenar.Ust != sonUst) { sonW = Screen.width; sonH = Screen.height; if (hareket == null) { poz = Hesapla(Simdi); Uygula(poz); } }
            if (hareket != null) return; Vector3 ek = Vector3.zero;
            if (Simdi != Bakis.Bolum && !PHSave.reduceMotion) { float t = PHTime.T; ek = Kam.transform.right * Mathf.Sin(t * .31f) * .16f + Kam.transform.up * Mathf.Sin(t * .23f) * .09f; }
            if (sars > 0) { sars -= PHTime.Dt; ek += (Vector3)Random.insideUnitCircle * sarsG * Mathf.Clamp01(sars * 5); } Kam.transform.SetPositionAndRotation(poz.p + ek, poz.r);
        }
        public Vector3 Zemin(Vector2 ekran, float y = .15f) { var r = Kam.ScreenPointToRay(ekran); float t = (y - r.origin.y) / Mathf.Min(r.direction.y, -.0001f); return r.origin + r.direction * t; }
    }

    // cesme: damlalar ve halkalar, arada avluda suzulen baloncuk ve tacyaprak
    public class PHCesme : MonoBehaviour
    {
        float a, b, c; void Update()
        {
            float dt = PHTime.Dt; a -= dt; b -= dt; c -= dt; var p = new Vector3(-3.7f, .76f, 8.42f);
            if (a <= 0) { a = .11f; PHEfekt.Hava(p + new Vector3(PHEfekt.R(-.08f, .08f), .02f, 0), new Vector3(PHEfekt.R(-.6f, .6f), PHEfekt.R(.5f, 1.2f), PHEfekt.R(-.6f, .2f)), PHEfekt.Goz.Damla, .07f, .03f, .32f, new Color(.93f, .98f, 1, .9f), .9f, 0, .74f); }
            if (b <= 0) { b = .55f; PHEfekt.Yer(p, PHEfekt.Goz.Halka, .12f, .95f, 1.1f, new Color(1, 1, 1, .55f)); }
            if (c <= 0 && !PHSave.reduceMotion) { c = PHEfekt.R(1.2f, 3.2f); if (Random.value < .5f) PHEfekt.Balon(new Vector3(4.75f, 1.0f, -6.9f), 2, .4f, .26f); else PHEfekt.Hava(new Vector3(PHEfekt.R(-7f, -3f), 6.8f, 7.6f), new Vector3(PHEfekt.R(.2f, .8f), -.8f, PHEfekt.R(-1.0f, -.2f)), PHEfekt.Goz.Tac, .20f, .20f, 6.5f, PHColors.Hex("E8439B"), 0, PHEfekt.R(-120, 120), .05f); }
        }
    }
}
