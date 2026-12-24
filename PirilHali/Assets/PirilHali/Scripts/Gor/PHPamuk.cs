using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace PirilHali
{
    // Pamuk (3.0, ikinci hali): oyunun kendi Pamuk cizimleri avluda canlanir. Her poz 1024'luk bir cizimdir; ustundeki 32x32 izgara kemik gibi bukulur
    // (bas, yuz donusu, kulaklar, kollar, kuyruk, nefes; agirliklar tools/art/pamuk/kukla.py -> Resources/Model/pamuk_kukla.bytes).
    // Kare hep kameraya bakar; yere dusen golge ayni silueti ikinci (gorunmez, gunese hafif donuk) bir kareden alir.
    public class PHPamuk : MonoBehaviour
    {
        public static PHPamuk I; public Vector3? Bak;
        enum Poz { Ev, Dusun, Sevinc, Saskin, Gurur, Esne }
        static readonly string[] adlar = { "ev", "dusun", "sevinc", "saskin", "gurur", "esne" };
        const int N = 32, V = (N + 1) * (N + 1); const float K = 1024, Adim = K / N, TabanY = 1000, OrtaX = 512, Boy = 860;
        // yere degen golge: orta x, en (kedi boyu = 1)
        static readonly Vector2[] dipK = { new Vector2(0, .66f), new Vector2(.07f, 1.02f), new Vector2(0, .62f), new Vector2(0, .62f), new Vector2(0, .56f), new Vector2(.05f, 1.02f) };
        class Veri { public readonly Vector2[] p = new Vector2[7]; public Vector4 goz; public readonly float[][] w = new float[7][]; public int[] tri; public Texture2D tex, gozT; }
        readonly Veri[] veri = new Veri[6];
        Mesh m; Material mal, dipM; Transform govde, golge, dip; readonly Vector3[] v = new Vector3[V];
        static readonly int iDoku = Shader.PropertyToID("_Doku"), iGoz = Shader.PropertyToID("_Goz"), iKutu = Shader.PropertyToID("_GozKutu"), iKap = Shader.PropertyToID("_Kap"), iTon = Shader.PropertyToID("_Ton"), gG = Shader.PropertyToID("uGun"), gK = Shader.PropertyToID("uGok");

        Vector3 yer; float boy = 3.6f; Poz poz = Poz.Ev, hedef = Poz.Ev; int gecici = -1; float geciciT, gec = 9;                     // gec: poz gecisinin suresi (ezil, degis, uza)
        float mutlu, kirp = 2, goz = 6, gozS, evT = 13, bosT, kulT = 2, kulS, rast, yaw, pit, hy, hp, egB, egH, sicraY, ezme = 1, egim, titre; bool kulSag; Coroutine is_;

        public static PHPamuk Kur(Transform ust) { var g = new GameObject("Pamuk3"); g.transform.SetParent(ust, false); I = g.AddComponent<PHPamuk>(); I.Hazirla(); return I; }
        void Hazirla()
        {
            var b = Resources.Load<TextAsset>("Model/pamuk_kukla").bytes; int o = 12; float F() { float f = System.BitConverter.ToSingle(b, o); o += 4; return f; }
            for (int i = 0; i < 6; i++)
            {
                var q = veri[i] = new Veri(); for (int j = 0; j < 7; j++) q.p[j] = new Vector2(F(), F()); float x0 = F(), y0 = F(), x1 = F(), y1 = F(); if (x1 > x0) q.goz = new Vector4(x0 / K, 1 - y1 / K, K / (x1 - x0), K / (y1 - y0));
                for (int j = 0; j < 7; j++) { var w = q.w[j] = new float[V]; for (int k = 0; k < V; k++) w[k] = b[o + k] / 255f; o += V; }
                var t = new List<int>(); for (int k = 0; k < N * N; k++) if (b[o + k] != 0) { int a = k / N * (N + 1) + k % N, c = a + N + 1; t.Add(a); t.Add(a + 1); t.Add(c + 1); t.Add(a); t.Add(c + 1); t.Add(c); } q.tri = t.ToArray(); o += N * N;
                q.tex = Resources.Load<Texture2D>("Doku/Pamuk/" + adlar[i]); if (q.goz.z > 0) q.gozT = Resources.Load<Texture2D>("Doku/Pamuk/" + adlar[i] + "_goz"); if (q.tex == null) Debug.LogError("Pamuk dokusu yok: " + adlar[i]);
            }
            m = new Mesh { name = "Pamuk" }; m.MarkDynamic(); var uv = new Vector2[V]; for (int i = 0; i < V; i++) uv[i] = new Vector2(i % (N + 1) / (float)N, 1 - i / (N + 1) / (float)N); m.vertices = v; m.uv = uv; m.bounds = new Bounds(new Vector3(0, .5f, 0), new Vector3(1.9f, 1.9f, .4f));
            mal = new Material(PHModel.Golgelendirici("PHKedi")) { renderQueue = 3010 };
            govde = Kare("Govde", mal); golge = Kare("Golge", mal); golge.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.ShadowsOnly;
            // ayak dibindeki yumusak karanlik
            var s = new Texture2D(64, 64, TextureFormat.RGBA32, false) { name = "PamukDip", wrapMode = TextureWrapMode.Clamp }; var c32 = new Color32[4096]; for (int i = 0; i < 4096; i++) { float r = new Vector2(i % 64 - 31.5f, i / 64 - 31.5f).magnitude / 31.5f, a = Mathf.Clamp01(1 - r); c32[i] = new Color32(255, 255, 255, (byte)(255 * a * a * (3 - 2 * a))); } s.SetPixels32(c32); s.Apply(false, true);
            var d = new GameObject("Dip"); d.transform.SetParent(transform, false); dip = d.transform; var dm = new Mesh { name = "PamukDip" }; dm.vertices = new[] { new Vector3(-.5f, 0, -.5f), new Vector3(.5f, 0, -.5f), new Vector3(.5f, 0, .5f), new Vector3(-.5f, 0, .5f) }; dm.uv = new[] { Vector2.zero, Vector2.right, Vector2.one, Vector2.up }; var k_ = new Color(.10f, .06f, .05f, .62f); dm.colors = new[] { k_, k_, k_, k_ }; dm.triangles = new[] { 0, 3, 2, 0, 2, 1 }; d.AddComponent<MeshFilter>().sharedMesh = dm;
            dipM = new Material(PHModel.Golgelendirici("PHEfekt")) { renderQueue = 2990 }; dipM.SetTexture("_Atlas", s); PHModel.Ayar(d.AddComponent<MeshRenderer>(), dipM, false); Giy(Poz.Ev);
        }
        Transform Kare(string ad, Material ml) { var g = new GameObject(ad); g.transform.SetParent(transform, false); g.AddComponent<MeshFilter>().sharedMesh = m; PHModel.Ayar(g.AddComponent<MeshRenderer>(), ml, false); return g.transform; }
        void Giy(Poz p) { poz = p; var q = veri[(int)p]; m.triangles = q.tri; m.bounds = new Bounds(new Vector3(0, .5f, 0), new Vector3(1.9f, 1.9f, .4f)); mal.SetTexture(iDoku, q.tex); mal.SetTexture(iGoz, q.gozT != null ? q.gozT : Texture2D.blackTexture); mal.SetVector(iKutu, q.goz); }
        void OnDestroy() { if (m != null) Destroy(m); if (mal != null) Destroy(mal); if (dipM != null) Destroy(dipM); }

        // yer: avludaki noktasi, olcek: kedinin boyu (birim). a: eski cagri uyumu icin durur (cizim hep oyuncuya bakar)
        public void Otur(Vector3 p, float a, float olcek) { Kes(); yer = p; boy = olcek; gecici = -1; evT = 13; bosT = 0; }
        void Kes() { if (is_ != null) StopCoroutine(is_); is_ = null; sicraY = 0; ezme = 1; egim = 0; titre = 0; }
        void Gecici(Poz p, float sure) { gecici = (int)p; geciciT = sure; }
        public void Mutlu(float sure) { mutlu = Mathf.Max(mutlu, sure); if (sure >= 1.1f && gecici < 0) { Gecici(Poz.Sevinc, sure + .5f); if (is_ == null && !PHSave.reduceMotion && isActiveAndEnabled) is_ = StartCoroutine(Zip(1, .45f)); } }
        public void Zipla(int kac = 2) { mutlu = 1.8f; Gecici(Poz.Sevinc, kac * .62f + 1.5f); Kes(); if (!PHSave.reduceMotion && isActiveAndEnabled) is_ = StartCoroutine(Zip(kac, 1)); }
        IEnumerator Zip(int kac, float guc)
        {
            yield return PHTime.Wait(.10f); for (int i = 0; i < kac; i++)
            {
                yield return PHAnim.Run(.11f, t => ezme = 1 - .15f * guc * t); PHEfekt.Toz(yer + Vector3.up * .05f, 3, new Color(.85f, .78f, .66f, .5f), .12f * boy, .8f); float yon = i % 2 == 0 ? 1 : -1;
                yield return PHAnim.Run(.38f, t => { float h = 4 * t * (1 - t); sicraY = h * .34f * guc; ezme = 1 + .09f * guc * (1 - h) * Mathf.Sin(t * Mathf.PI) + .05f * guc * (1 - Mathf.Abs(2 * t - 1)); egim = yon * Mathf.Sin(t * Mathf.PI) * 5 * guc; });
                yield return PHAnim.Run(.17f, t => { sicraY = 0; egim = 0; ezme = 1 - Mathf.Sin(t * Mathf.PI) * .15f * guc; });
            }
            ezme = 1; sicraY = 0; egim = 0; is_ = null;
        }
        public void Dene(int p) => Gecici((Poz)Mathf.Clamp(p, 0, 5), 4);      // sinama: ?test=1, komut "kedi 5"
        // su sicradi: sasirir, hizla silkelenir
        public void Silkelen() { if (is_ != null || PHSave.reduceMotion || !isActiveAndEnabled) return; Gecici(Poz.Saskin, 1.5f); is_ = StartCoroutine(Silk()); }
        IEnumerator Silk() { yield return PHTime.Wait(.22f); PHAudio.Play("sfx_silkin", .55f, .06f); PHEfekt.Damla(yer + Vector3.up * .55f * boy, 12, new Color(.93f, .98f, 1, .9f), .2f * boy, 2.0f, .11f); yield return PHAnim.Run(.75f, t => { float k = Mathf.Sin(t * Mathf.PI); titre = Mathf.Sin(t * 62) * k; egim = Mathf.Sin(t * 58) * 3.5f * k; }); titre = 0; egim = 0; is_ = null; }

        void LateUpdate()
        {
            var D = PHDunya.I; if (D == null || D.Kam == null) return; float dt = Mathf.Min(PHTime.Dt, .05f), T = PHTime.T; bool sakin = PHSave.reduceMotion; mutlu -= dt; kirp -= dt; rast -= dt; goz -= dt; gozS -= dt; kulT -= dt; kulS -= dt;
            // hangi poz: gorunume gore ana poz, ustune gecici haller
            var ptr = Pointer.current; bosT += dt; if ((ptr != null && ptr.press.isPressed) || Bak.HasValue || D.Simdi == PHDunya.Bakis.Duvar) bosT = 0; if (bosT > 34 && gecici < 0) { bosT = 0; Gecici(Poz.Esne, 4.2f); } if (gecici == (int)Poz.Esne && ptr != null && ptr.press.isPressed) geciciT = 0;
            if (gecici >= 0) { geciciT -= dt; if (geciciT <= 0) gecici = -1; } Poz ana = D.Simdi == PHDunya.Bakis.Bolum ? Poz.Dusun : D.Simdi == PHDunya.Bakis.Duvar ? Poz.Gurur : Poz.Ev;
            if (ana == Poz.Ev && gecici < 0) { evT -= dt; if (evT <= 0) { evT = Random.Range(14f, 22f); Gecici(Poz.Gurur, Random.Range(4.5f, 6.5f)); } }
            Poz iste = gecici >= 0 ? (Poz)gecici : ana; if (iste != hedef) { hedef = iste; gec = 0; } float ez = 1; if (hedef != poz || gec < .34f) { gec += dt; if (sakin) { if (hedef != poz) Giy(hedef); } else if (gec < .09f) ez = 1 - .13f * Mathf.Sin(gec / .09f * Mathf.PI * .5f); else { if (hedef != poz) Giy(hedef); float u = Mathf.Clamp01((gec - .09f) / .25f); ez = 1 - .13f * (1 - u) * Mathf.Cos(u * 9.5f); } }
            var q = veri[(int)poz]; bool yerde = poz == Poz.Dusun || poz == Poz.Esne;

            // yuz: aleti izler, yoksa sagi solu suzer
            var kt = D.Kam.transform; float yh = Mathf.Sin(T * .37f) * .55f + Mathf.Sin(T * .83f + 2) * .20f, ph = Mathf.Sin(T * .53f + 1) * .35f; if (Bak.HasValue) { var a = D.Kam.WorldToViewportPoint(yer + kt.up * boy * .74f); var b = D.Kam.WorldToViewportPoint(Bak.Value); yh = Mathf.Clamp((b.x - a.x) * 3.0f, -1, 1); ph = Mathf.Clamp((a.y - b.y) * 2.4f, -1, 1); }
            if (sakin) { yh *= .4f; ph *= .4f; } yaw = Mathf.SmoothDamp(yaw, yh, ref hy, .20f, 20, dt); pit = Mathf.SmoothDamp(pit, ph, ref hp, .20f, 20, dt); if (rast <= 0) { rast = Random.Range(2.2f, 5.5f); egH = sakin ? 0 : Random.Range(-2.6f, 2.6f); } egB = Mathf.Lerp(egB, egH, 1 - Mathf.Exp(-dt * 3));
            // goz kirpma, ana sayfada arada bir goz kirpis (sag goz) + basparmak
            if (kirp < -.12f) kirp = Random.Range(1.8f, 5.0f); float kap = kirp < 0 ? 1 : 0; if (mutlu > 0 && poz != Poz.Ev) kap = 1; float kapS = kap; bool goster = gozS > 0; if (poz == Poz.Ev && gecici < 0 && goz <= 0) { goz = Random.Range(6f, 11f); gozS = .62f; } if (goster && poz == Poz.Ev) { kap = 0; kapS = 1; }
            if (q.gozT == null) kap = kapS = 0; mal.SetVector(iKap, new Vector4(kap, kapS, 0, 0));
            // kulak seyirmesi
            if (kulT <= 0) { kulT = Random.Range(1.8f, 5.2f); kulS = .30f; kulSag = Random.value < .5f; } float kul = kulS > 0 && !sakin ? -13 * Mathf.Abs(Mathf.Sin(kulS / .30f * Mathf.PI * 2)) : 0, kl = kulSag ? 0 : -kul, kr = kulSag ? kul : 0;
            // kuyruk ve kollar
            float hiz = mutlu > 0 ? 7.5f : 1.5f, gen = mutlu > 0 ? 9 : 7, kuy = yerde ? (.5f + .5f * Mathf.Sin(T * 1.7f)) * 4.5f : Mathf.Sin(T * hiz) * gen + Mathf.Sin(T * .7f) * 2.5f; if (poz == Poz.Saskin) kuy += Mathf.Sin(T * 23) * 2; if (sakin) kuy *= .3f;
            float ka = 0, kb = 0; if (!sakin) switch (poz)
            {
                case Poz.Ev: ka = Mathf.Sin(T * 1.3f) * 1.3f - (goster ? Mathf.Sin(gozS / .62f * Mathf.PI) * 7 : 0); break;
                case Poz.Sevinc: ka = Mathf.Sin(T * 11) * 6; kb = Mathf.Sin(T * 11 + 1.1f) * -6; break;
                case Poz.Saskin: ka = Mathf.Sin(T * 27) * 2; kb = Mathf.Sin(T * 25) * 2; break;
                case Poz.Gurur: ka = Mathf.Sin(T * 1.7f) * 2; break;
            }
            Buk(q, kl, kr, yaw, pit, egB, ka, kb, kuy, sakin ? 0 : Mathf.Sin(T * 2.1f) * (poz == Poz.Esne ? 1.8f : 1)); m.vertices = v;

            // yerlesim: gorunen kare kameraya paralel ve biraz one alinir (saksi, duvar basini kesmesin); golge karesi gunese doner
            float s = ezme * ez, sx = 2 - s, h = sicraY * boy; var taban = yer + Vector3.up * h; float sal = sakin ? 0 : Mathf.Sin(T * 1.05f) * .7f, one = Mathf.Lerp(.985f, .95f, Mathf.InverseLerp(15, 55, kt.eulerAngles.x)); var don = Quaternion.Euler(0, 0, egim + sal); var olc = new Vector3(boy * sx, boy * s, boy);
            govde.SetPositionAndRotation(kt.position + (taban + kt.right * titre * .035f * boy - kt.position) * one, kt.rotation * don); govde.localScale = olc * one;
            var g = D.Gunes.transform.forward; g.y = 0; golge.SetPositionAndRotation(taban, Quaternion.LookRotation(Vector3.Slerp(Vector3.forward, g.sqrMagnitude > .001f ? g.normalized : Vector3.forward, .28f)) * don); golge.localScale = olc;
            var dk = dipK[(int)poz]; float dy = 1 - Mathf.Clamp01(sicraY * 1.6f); dip.position = new Vector3(yer.x + dk.x * boy, .012f, yer.z + .03f * boy); dip.localScale = new Vector3(dk.y * boy * (.75f + .25f * dy), 1, dk.y * boy * .42f * (.75f + .25f * dy)); dip.gameObject.SetActive(dy > .05f);
            // gunun isigi: kusluk ayarina gore ton (aksamustu turuncuya doner)
            Vector4 gu = Shader.GetGlobalVector(gG), go = Shader.GetGlobalVector(gK); mal.SetVector(iTon, new Vector4(Tn(gu.x, go.x, 1.111f), Tn(gu.y, go.y, 1.044f), Tn(gu.z, go.z, .949f), 1));
        }
        static float Tn(float gun, float gok, float olc) => Mathf.Pow(Mathf.Max(.05f, gun * .62f + gok * .55f) / olc, .60f);

        // izgarayi buk: tools/art/pamuk/kukla.py icindeki bozuk() ile ayni sira ve sayilar
        void Buk(Veri q, float kl, float kr, float yw, float pt, float bas, float ka, float kb, float kuy, float nef)
        {
            float dkl = kl * Mathf.Deg2Rad, dkr = kr * Mathf.Deg2Rad, dba = bas * Mathf.Deg2Rad, dka = ka * Mathf.Deg2Rad, dkb = kb * Mathf.Deg2Rad, dku = kuy * Mathf.Deg2Rad; var w = q.w; var p = q.p;
            for (int i = 0; i < V; i++)
            {
                float x = i % (N + 1) * Adim, y = i / (N + 1) * Adim; Don(ref x, ref y, p[2], dkl * w[2][i]); Don(ref x, ref y, p[3], dkr * w[3][i]); float f = w[6][i]; x += yw * f * 30; y += pt * f * 22; Don(ref x, ref y, p[0], dba * w[0][i]); Don(ref x, ref y, p[4], dka * w[4][i]); Don(ref x, ref y, p[5], dkb * w[5][i]); Don(ref x, ref y, p[1], dku * w[1][i]);
                float h = (TabanY - y) / Boy; v[i] = new Vector3((x - OrtaX) / Boy * (1 + .010f * nef * Mathf.Clamp01(4 * h * (1 - h))), h * (1 + .011f * nef), 0);
            }
        }
        static void Don(ref float x, ref float y, Vector2 p, float t) { if (t < 1e-4f && t > -1e-4f) return; float c = 1 - .5f * t * t, s = t * (1 - t * t / 6), dx = x - p.x, dy = y - p.y; x = p.x + dx * c - dy * s; y = p.y + dx * s + dy * c; }
    }
}
