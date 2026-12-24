using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PirilHali
{
    // 3.0 hali: ilmekli yuzey, kir katmanlari (kurallardaki 32x40 hucre yumusatilarak buyutulur), kopuk-su izi benzetimi,
    // havin fircayla yatmasi, rulo acilma/sarilma ve ipte asili hali. Dunya olcusu 8 x 11 birim, merkez (0,0,0).
    public class PHHaliG : MonoBehaviour
    {
        public const float W = 8, L = 11, Ust = .16f; const int GW = Carpet.GW, GH = Carpet.GH, IZW = 224, IZH = 384;
        static Mesh orgu; MeshRenderer r; Material m, izM; Texture2D hA, hB; RenderTexture kA, kB, iz0, iz1, yo0, yo1; Transform sacakO, sacakA; MeshRenderer sO, sA;
        readonly float[][] g = new float[8][]; readonly Color32[] pA = new Color32[GW * GH], pB = new Color32[GW * GH]; bool izVar, temizle = true; public float KopukErime = .07f, SuKuruma = .018f;
        struct D { public Vector4 a, b; } readonly List<D> izB = new List<D>(), yoB = new List<D>(); readonly Vector4[] dA = new Vector4[24], dB = new Vector4[24]; float izT;
        static readonly int iBas = Shader.PropertyToID("_Bas"), iRulo = Shader.PropertyToID("_Rulo"), iParla = Shader.PropertyToID("uParla"), iAs = Shader.PropertyToID("_As");
        // ipteki hali
        MeshRenderer ipR; Material ipM; Transform ipT, mandal; public bool Asili { get; private set; }

        public static PHHaliG Kur(Transform ust) { var go = new GameObject("Hali3"); go.transform.SetParent(ust, false); var h = go.AddComponent<PHHaliG>(); h.Hazirla(); return h; }

        static Mesh Orgu()
        {
            if (orgu != null) return orgu; const int nx = 72, nz = 100; const float ken = .09f; var v = new Vector3[(nx + 1) * (nz + 1)]; var n = new Vector3[v.Length]; var u = new Vector2[v.Length]; var t = new int[nx * nz * 6]; int o = 0;
            for (int j = 0; j <= nz; j++) for (int i = 0; i <= nx; i++)
                {
                    // kenarda siklasan izgara: yuvarlak kenar puruzsuz olsun
                    float a = i / (float)nx, b = j / (float)nz; a = Kenar(a, W); b = Kenar(b, L); float x = a * W - W / 2, z = b * L - L / 2; float[] d = { a * W, (1 - a) * W, b * L, (1 - b) * L }; int w = 0; for (int k = 1; k < 4; k++) if (d[k] < d[w]) w = k; float e = d[w];
                    float q = 1 - Mathf.Min(e / ken, 1); v[o] = new Vector3(x, Ust * Mathf.Sqrt(Mathf.Max(0, 1 - q * q)) + .010f * Mathf.Sin(x * 1.7f + z * .9f) * Mathf.Min(e, 1), z); var yon = w == 0 ? Vector3.left : w == 1 ? Vector3.right : w == 2 ? Vector3.back : Vector3.forward; n[o] = e < ken ? (yon * q + Vector3.up * Mathf.Sqrt(Mathf.Max(0.02f, 1 - q * q))).normalized : Vector3.up; u[o] = new Vector2(a, b); o++;
                }
            o = 0; for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++) { int a = j * (nx + 1) + i; t[o++] = a; t[o++] = a + nx + 1; t[o++] = a + nx + 2; t[o++] = a; t[o++] = a + nx + 2; t[o++] = a + 1; }
            orgu = new Mesh { name = "Hali" }; orgu.vertices = v; orgu.normals = n; orgu.uv = u; orgu.triangles = t; orgu.bounds = new Bounds(Vector3.zero, new Vector3(16, 16, 26)); orgu.UploadMeshData(true); return orgu;
        }
        static float Kenar(float a, float boy) { float k = .12f / boy, s = .055f; if (a < s) return a / s * k; if (a > 1 - s) return 1 - (1 - a) / s * k; return k + (a - s) / (1 - 2 * s) * (1 - 2 * k); }

        static Texture2D Dk(string ad) => Resources.Load<Texture2D>("Doku/" + ad);
        void Hazirla()
        {
            for (int i = 0; i < 8; i++) g[i] = new float[GW * GH]; var go = new GameObject("Yuzey"); go.transform.SetParent(transform, false); go.AddComponent<MeshFilter>().sharedMesh = Orgu(); r = go.AddComponent<MeshRenderer>(); m = Yeni(); PHModel.Ayar(r, m, true);
            hA = Tx(); hB = Tx(); kA = RT(128, 176, RenderTextureFormat.ARGB32); kB = RT(128, 176, RenderTextureFormat.ARGB32); yo0 = RT(160, 220, RenderTextureFormat.ARGB32); yo1 = RT(160, 220, RenderTextureFormat.ARGB32);
            var f = SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBHalf) ? RenderTextureFormat.ARGBHalf : RenderTextureFormat.ARGB32; yari = f == RenderTextureFormat.ARGBHalf; iz0 = RT(IZW, IZH, f); iz1 = RT(IZW, IZH, f);
            izM = new Material(PHModel.Golgelendirici("PHIz")); izM.SetTexture("_Gur", Dk("gurultu")); m.SetTexture("tKirA", kA); m.SetTexture("tKirB", kB); m.SetTexture("tYon", yo0); Shader.SetGlobalTexture("tIz", iz0);
            sA = PHModel.Koy(transform, "sacak", new Vector3(0, 0, L / 2), 0, 1, PHModel.Malzeme(Color.white, .35f)); sO = PHModel.Koy(transform, "sacak", new Vector3(0, 0, -L / 2), 180, 1, PHModel.Malzeme(Color.white, .35f)); sacakA = sA.transform; sacakO = sO.transform;
            // ipteki hali
            var ig = new GameObject("IpHali"); ig.transform.SetParent(transform, false); ipT = ig.transform; ipT.localPosition = new Vector3(0, PHDunya.IpY - .06f, PHDunya.IpZ); ipT.localScale = Vector3.one * .62f; var iy = new GameObject("Yuzey"); iy.transform.SetParent(ipT, false); iy.AddComponent<MeshFilter>().sharedMesh = Orgu(); ipR = iy.AddComponent<MeshRenderer>(); ipM = Yeni(); ipM.SetFloat("uKirli", 0); ipM.SetVector(iAs, new Vector4(1, 1, 0, 0)); ipM.SetFloat(PHModel.iCull, 0); PHModel.Ayar(ipR, ipM, true);
            mandal = new GameObject("Mandallar").transform; mandal.SetParent(ipT, false); var mm = PHModel.Malzeme(PHModel.H("C98B4B")); for (int k = 0; k <= 3; k++) Mandal(mandal, new Vector3((k / 3f - .5f) * 7.6f, .10f, 0), mm); ipT.gameObject.SetActive(false);
        }
        bool yari;
        static void Mandal(Transform ust, Vector3 p, Material mm) { var g = GameObject.CreatePrimitive(PrimitiveType.Cube); Object.Destroy(g.GetComponent<Collider>()); g.name = "Mandal"; g.transform.SetParent(ust, false); g.transform.localPosition = p; g.transform.localScale = new Vector3(.20f, .72f, .30f); var me = g.GetComponent<MeshFilter>().mesh; int n = me.vertexCount; var c = new Color32[n]; var e = new List<Vector4>(n); for (int i = 0; i < n; i++) { c[i] = new Color32(255, 255, 255, 255); e.Add(new Vector4(1, 0, .2f, 3 / 255f)); } me.colors32 = c; me.SetUVs(0, e); PHModel.Ayar(g.GetComponent<MeshRenderer>(), mm, true); }
        static Material Yeni() { var m = new Material(PHModel.Golgelendirici("PHHali")); m.SetTexture("tTel", Dk("tel")); m.SetTexture("tCamur", Dk("camur")); m.SetTexture("tKirA", Texture2D.blackTexture); m.SetTexture("tKirB", Texture2D.blackTexture); m.SetTexture("tYon", Dk("yon_duz") != null ? Dk("yon_duz") : Texture2D.grayTexture); return m; }
        static Texture2D Tx() => new Texture2D(GW, GH, TextureFormat.RGBA32, false, true) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
        static RenderTexture RT(int w, int h, RenderTextureFormat f) { var t = new RenderTexture(w, h, 0, f, RenderTextureReadWrite.Linear) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, useMipMap = false }; t.Create(); return t; }
        // Blit etkin hedefi degistirip oyle birakir; acilista ekran resmi ters cizilmesin diye eski hedef geri konur
        static void Ciz(Texture a, RenderTexture b, Material k, int gecis) { var e = RenderTexture.active; Graphics.Blit(a, b, k, gecis); RenderTexture.active = e; }
        static void Bosalt(RenderTexture t, Color c) { var e = RenderTexture.active; RenderTexture.active = t; GL.Clear(false, true, c); RenderTexture.active = e; }

        public void Yukle(string desen, Color32 tuy, Color32 boya)
        {
            var d = Dk("Hali/" + desen); m.SetTexture("tHali", d); m.SetVector("uTuyR", (Color)tuy); m.SetVector("uBoyaR", (Color)boya); temizle = true; izB.Clear(); yoB.Clear(); m.SetVector(iParla, new Vector4(-9, .2f, 0, 0)); m.SetVector(iBas, Vector4.zero);
        }
        public void IpDesen(string desen) => ipM.SetTexture("tHali", Dk("Hali/" + desen));
        public void Gorun(bool v) { r.enabled = v; if (!v) sA.enabled = sO.enabled = false; }

        // kurallardaki kir -> hedef; hemen=false ise yumusak gecis
        public void Kir(Carpet c, float dt, bool hemen)
        {
            float k = hemen ? 1 : 1 - Mathf.Exp(-dt * 13f); bool deg = hemen; for (int l = 0; l < 7; l++) { var h = c.lay[l]; var a = g[l]; for (int i = 0; i < a.Length; i++) { float d = h[i] - a[i]; if (d > -.25f && d < .25f) { if (d != 0) { a[i] = h[i]; deg = true; } continue; } a[i] += d * k; deg = true; } }
            { var a = g[7]; for (int i = 0; i < a.Length; i++) { float d = (c.wet[i] ? 100f : 0f) - a[i]; if (d > -.4f && d < .4f) continue; a[i] += d * (hemen ? 1 : 1 - Mathf.Exp(-dt * 6f)); deg = true; } }
            if (!deg) return; const float s = 2.55f; for (int i = 0; i < pA.Length; i++) { pA[i] = new Color32((byte)(g[0][i] * s), (byte)(g[1][i] * s), (byte)(g[2][i] * s), (byte)(g[3][i] * s)); pB[i] = new Color32((byte)(g[4][i] * s), (byte)(g[5][i] * s), (byte)(g[6][i] * s), (byte)(g[7][i] * s)); }
            hA.SetPixels32(pA); hA.Apply(false); hB.SetPixels32(pB); hB.Apply(false); Ciz(hA, kA, izM, 2); Ciz(hB, kB, izM, 2);
        }
        // iz damgasi: kopuk (0..1: varilacak kalinlik, her damga yaklastirir; 1..2: aninda kopuk-1 kalinlikta; eksi: siler), su, kirlilik (kirAg: agirlik)
        public void Damga(Vector3 p, float yari, float kopuk, float su, float kir, float kirAg) { if (izB.Count < 72) izB.Add(new D { a = new Vector4(p.x, p.z, yari, Random.value * 9), b = new Vector4(kopuk, su, kir, kirAg) }); }
        public void Yon(Vector3 p, float yari, Vector3 d, float guc) { var y = new Vector2(d.x, d.z); if (y.sqrMagnitude < 1e-6f || yoB.Count > 48) return; y.Normalize(); yoB.Add(new D { a = new Vector4(p.x, p.z, yari, 0), b = new Vector4(y.x, y.y, guc, 0) }); }
        public void Bas(Vector3 p, float yari, float guc) => m.SetVector(iBas, new Vector4(p.x, p.z, yari, guc));

        void LateUpdate()
        {
            if (temizle) { temizle = false; Bosalt(iz0, Color.clear); Bosalt(iz1, Color.clear); Bosalt(yo0, new Color(.5f, .5f, 0, 1)); Bosalt(yo1, new Color(.5f, .5f, 0, 1)); izVar = false; }
            float dt = Mathf.Min(PHTime.Dt, .1f); izT += dt; if (izB.Count > 0) izVar = true; const float ADIM = 1 / 40f;
            if (izVar && izT >= ADIM)
            {
                float a = Mathf.Min(izT, .1f); izT = 0; int n = Doldur(izB); izM.SetInt("_N", n); izM.SetVectorArray("_D", dA); izM.SetVectorArray("_E", dB); izM.SetVector("_Z", new Vector4(a, PHTime.T % 97, KopukErime, SuKuruma)); izM.SetVector("_Gider", new Vector4(-4.95f, 6.35f, 1, yari ? 0 : 1)); Ciz(iz0, iz1, izM, 0); (iz0, iz1) = (iz1, iz0); Shader.SetGlobalTexture("tIz", iz0);
            }
            if (yoB.Count > 0) { int n = Doldur(yoB); izM.SetInt("_N", n); izM.SetVectorArray("_D", dA); izM.SetVectorArray("_E", dB); Ciz(yo0, yo1, izM, 1); (yo0, yo1) = (yo1, yo0); m.SetTexture("tYon", yo0); }
        }
        int Doldur(List<D> b) { int n = Mathf.Min(24, b.Count); for (int i = 0; i < n; i++) { dA[i] = b[i].a; dB[i] = b[i].b; } b.RemoveRange(0, n); return n; }

        // ---------------- hareketler ----------------
        const float Kat = .17f, IcR = .12f;
        void Rulo(float s) { if (s >= L - .02f) { m.SetVector(iRulo, new Vector4(99, 1, Kat, 0)); m.SetFloat(PHModel.iCull, 2); return; } float R = Mathf.Sqrt(IcR * IcR + (L - s) * Kat / Mathf.PI); m.SetVector(iRulo, new Vector4(s, R, Kat, 1)); m.SetFloat(PHModel.iCull, 0); }
        // rulo halinde gelir, oyuncuya dogru acilir
        public IEnumerator Ac(float sure)
        {
            r.enabled = sA.enabled = true; sO.enabled = false; sacakA.localScale = Vector3.one; if (PHSave.reduceMotion) sure = .05f; Rulo(.7f); PHAudio.Play("sfx_hali_ac", .5f, .06f); float son = .7f;
            yield return PHAnim.Run(sure, t => { float k = PHAnim.InOutCubic(t); son = Mathf.Lerp(.7f, L, k); Rulo(son); }); Rulo(L); sO.enabled = true; PHDunya.I.Sars(.05f, .16f); PHAudio.Play("sfx_hali_kon", .45f, .05f); PHHaptics.Play(PHHaptics.Kind.Light);
            for (int i = -4; i <= 4; i++) PHEfekt.Toz(new Vector3(i * .95f, .1f, -L / 2 - .1f), 2, new Color(.80f, .71f, .57f, .55f), .3f, 1.3f); StartCoroutine(PHAnim.Run(.28f, t => sacakO.localScale = new Vector3(1, 1, Mathf.LerpUnclamped(.2f, 1, PHAnim.OutBack(t, 2.4f)))));
        }
        public void AcikYap() { Rulo(L); r.enabled = sA.enabled = sO.enabled = true; sacakO.localScale = Vector3.one; }
        public IEnumerator Sar(float sure) { sO.enabled = false; PHAudio.Play("sfx_hali_topla", .32f, .05f); yield return PHAnim.Run(sure, t => Rulo(Mathf.Lerp(L - .05f, .7f, PHAnim.InOutCubic(t)))); Gorun(false); }
        public IEnumerator Parla(float sure) { yield return PHAnim.Run(sure, t => m.SetVector(iParla, new Vector4(Mathf.Lerp(-.35f, 1.95f, t), .16f, .55f, 0))); m.SetVector(iParla, new Vector4(-9, .2f, 0, 0)); }
        // ipe birakilir: yukaridan acilir, sallanip durulur
        public IEnumerator As(float sure)
        {
            Asili = true; ipT.gameObject.SetActive(true); PHAudio.Play("sfx_hali_as", .32f, .05f); yield return PHAnim.Run(sure, t => { float k = PHAnim.OutBack(t, 1.25f); ipT.localScale = new Vector3(.62f, .62f * Mathf.LerpUnclamped(.06f, 1, k), .62f); ipM.SetVector(iAs, new Vector4(1, Mathf.Lerp(2.6f, 1.9f, t), 0, 0)); }); PHAudio.Play("sfx_hali_kon", .30f, .05f, 1.15f); StartCoroutine(PHAnim.Run(2.2f, t => ipM.SetVector(iAs, new Vector4(1, Mathf.Lerp(1.9f, 1f, PHAnim.OutCubic(t)), 0, 0))));
        }
        public void AsiliYap() { Asili = true; ipT.gameObject.SetActive(true); ipT.localScale = Vector3.one * .62f; ipM.SetVector(iAs, new Vector4(1, 1, 0, 0)); }
        public void IptenAl() { Asili = false; if (ipT != null) ipT.gameObject.SetActive(false); }
        void OnDestroy() { foreach (var t in new[] { kA, kB, iz0, iz1, yo0, yo1 }) if (t != null) t.Release(); }
    }
}
