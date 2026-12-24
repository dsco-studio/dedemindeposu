using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace PirilHali
{
    // 3.0 parcaciklari: hepsi iki dinamik orguyle cizilir (yer izi + hava). Atlas: Resources/Doku/parca3 (tools/art/doku/parca.py).
    public class PHEfekt : MonoBehaviour
    {
        public static PHEfekt I;
        public enum Goz { Nokta, Halka, Balon, Damla, Kopuk, Pirilti, Buhar, Tac, Kil, Toz, Konfeti, Yaprak, Kalp, Cizgi, Yildiz, SuYildiz }
        struct P { public Vector3 p, v; public float t, omur, boy, boy2, aci, don, yer, zemin, sur; public Color c; public byte goz; public bool havada, uzan; }
        readonly List<P> l = new List<P>(700); Mesh yerM, havaM; Camera cam; public Transform Hedef;
        readonly List<Vector3> v1 = new List<Vector3>(), v2 = new List<Vector3>(); readonly List<Color32> c1 = new List<Color32>(), c2 = new List<Color32>(); readonly List<Vector2> u1 = new List<Vector2>(), u2 = new List<Vector2>(); readonly List<int> i1 = new List<int>(), i2 = new List<int>();

        public static void Kur(Transform ust, Camera k)
        {
            var g = new GameObject("Efekt3"); g.transform.SetParent(ust, false); I = g.AddComponent<PHEfekt>(); I.cam = k; var m = new Material(PHModel.Golgelendirici("PHEfekt")); m.SetTexture("_Atlas", Resources.Load<Texture2D>("Doku/parca3")); I.yerM = I.Parca("Yer", m, 0); I.havaM = I.Parca("Hava", m, 10);
        }
        Mesh Parca(string ad, Material mal, int sira)
        {
            var g = new GameObject(ad); g.transform.SetParent(transform, false); var m = new Mesh { name = ad }; m.MarkDynamic(); m.bounds = new Bounds(Vector3.zero, Vector3.one * 200); g.AddComponent<MeshFilter>().sharedMesh = m; var r = g.AddComponent<MeshRenderer>(); PHModel.Ayar(r, new Material(mal) { renderQueue = 3000 + sira }, false); r.receiveShadows = false; return m;
        }
        public static void Temizle() { if (I != null) I.l.Clear(); }
        void Ekle(P p) { if (l.Count < 900) l.Add(p); }
        public static float R(float a, float b) => Random.Range(a, b);
        static bool Az => PHSave.reduceMotion;
        public static void Yer(Vector3 p, Goz g, float boy, float boy2, float omur, Color c, float aci = 0) { if (I != null) I.Ekle(new P { p = p, goz = (byte)g, boy = boy, boy2 = boy2, omur = omur, c = c, aci = aci }); }
        public static void Hava(Vector3 p, Vector3 v, Goz g, float boy, float boy2, float omur, Color c, float yer = 0, float don = 0, float zemin = -99, float sur = 0, bool uzan = false) { if (I != null) I.Ekle(new P { p = p, v = v, goz = (byte)g, boy = boy, boy2 = boy2, omur = omur, c = c, havada = true, yer = yer, don = don, aci = don != 0 ? R(0, 360) : 0, zemin = zemin, sur = sur, uzan = uzan }); }

        static Vector3 Dag(float r) { var d = Random.insideUnitCircle * r; return new Vector3(d.x, 0, d.y); }
        public static void Damla(Vector3 p, int n, Color c, float yay = .3f, float hiz = 2.2f, float boy = .13f) { if (Az) n = (n + 1) / 2; for (int i = 0; i < n; i++) { var d = Dag(1); Hava(p + d * yay, new Vector3(d.x * hiz, R(.5f, 1f) * hiz * 1.4f, d.z * hiz), Goz.Damla, boy * R(.7f, 1.3f), boy * .5f, R(.35f, .6f), c, 1, 0, .1f, 0, true); } }
        public static void Balon(Vector3 p, int n, float yay = .5f, float boy = .24f) { if (Az) n = (n + 1) / 2; for (int i = 0; i < n; i++) Hava(p + Dag(yay) + Vector3.up * R(.1f, .3f), new Vector3(R(-.3f, .3f), R(.35f, 1.0f), R(-.25f, .35f)), Goz.Balon, boy * R(.35f, 1.25f), boy * R(.7f, 1.4f), R(.9f, 2.4f), new Color(1, 1, 1, .95f), 0, R(-25, 25), -99, .5f); }
        public static void KopukPuf(Vector3 p, int n, float yay = .35f, float boy = .22f, float hiz = 1.4f) { if (Az) n = (n + 1) / 2; for (int i = 0; i < n; i++) { var d = Dag(1); Hava(p + d * yay, new Vector3(d.x * hiz, R(.6f, 1.6f), d.z * hiz), Goz.Kopuk, boy * R(.6f, 1.2f), boy * .4f, R(.4f, .8f), new Color(.97f, .98f, 1, 1), .75f, R(-160, 160), .16f); } }
        public static void Buhar(Vector3 p, int n, float yay = .4f, float boy = .8f) { if (Az) n = (n + 1) / 2; for (int i = 0; i < n; i++) Hava(p + Dag(yay), new Vector3(R(-.3f, .3f), R(.7f, 1.7f), R(-.1f, .4f)), Goz.Buhar, boy * R(.5f, .9f), boy * R(1.5f, 2.3f), R(.7f, 1.4f), new Color(1, 1, 1, .55f), 0, R(-40, 40), -99, .8f); }
        public static void Pirilti(Vector3 p, int n, Color c, float yay = .6f, float boy = .34f) { if (Az) n = (n + 1) / 2; for (int i = 0; i < n; i++) Hava(p + Dag(yay) + Vector3.up * R(.05f, .5f), new Vector3(0, R(.15f, .6f), 0), Goz.Pirilti, boy * R(.5f, 1.2f), .02f, R(.45f, 1.0f), c, 0, R(-70, 70)); }
        public static void Toz(Vector3 p, int n, Color c, float yay = .4f, float hiz = 1.1f) { if (Az) n = (n + 1) / 2; for (int i = 0; i < n; i++) { var d = Dag(1); Hava(p + d * yay, new Vector3(d.x * hiz, R(.3f, 1.1f), d.z * hiz), Goz.Toz, R(.12f, .30f), .10f, R(.35f, .7f), c, .55f, R(-200, 200), .1f); } }
        public static void Kil(Vector3 p, int n, Color c) { for (int i = 0; i < n; i++) { var d = Dag(1); Hava(p + d * .4f, new Vector3(d.x, R(.6f, 1.6f), d.z), Goz.Kil, R(.22f, .40f), .16f, R(.4f, .8f), c, .5f, R(-260, 260), .1f); } }
        public static void Halka(Vector3 p, float boy, float boy2, float omur, Color c) => Yer(p, Goz.Halka, boy, boy2, omur, c);
        static readonly Color[] KR = { PHColors.Hex("22AE97"), PHColors.Hex("E9B44C"), PHColors.Hex("E0605A"), PHColors.Hex("4FC3D9"), PHColors.Hex("F1FAFA"), PHColors.Hex("D92C86") };
        public static void Konfeti(Vector3 p, int n, float yay = 3f, float guc = 1) { if (Az) n /= 4; for (int i = 0; i < n; i++) Hava(p + new Vector3(R(-yay, yay), R(0, .5f), R(-.4f, .4f)), new Vector3(R(-2.2f, 2.2f), R(4f, 9f), R(-1.4f, 1.4f)) * guc, i % 6 == 0 ? Goz.Yildiz : i % 4 == 0 ? Goz.Tac : Goz.Konfeti, R(.17f, .32f), .14f, R(1.4f, 2.6f), KR[Random.Range(0, KR.Length)], 1, R(-420, 420), -99, 1.7f); }

        // kameranin onunde, ekranin alt ucte birinden yukari
        public static void Kutla(int n = 120) { if (I == null || I.cam == null) return; var a = I.cam.ViewportToWorldPoint(new Vector3(.5f, .40f, 21)); float en = (I.cam.ViewportToWorldPoint(new Vector3(1, .4f, 21)) - a).magnitude; Konfeti(a, n, Mathf.Min(en, 6f), 1); }

        void LateUpdate()
        {
            float dt = Mathf.Min(PHTime.Dt, .05f); v1.Clear(); v2.Clear(); c1.Clear(); c2.Clear(); u1.Clear(); u2.Clear(); i1.Clear(); i2.Clear(); if (cam == null) return; Vector3 sag = cam.transform.right, yuk = cam.transform.up, ileri = cam.transform.forward;
            for (int i = l.Count - 1; i >= 0; i--)
            {
                var p = l[i]; p.t += dt; if (p.t >= p.omur) { if (p.goz == (byte)Goz.Balon && p.havada && Random.value < .5f && l.Count < 860) l.Add(new P { p = p.p, goz = (byte)Goz.SuYildiz, boy = p.boy2 * .8f, boy2 = p.boy2 * 1.5f, omur = .16f, c = new Color(1, 1, 1, .7f), havada = true, zemin = -99 }); l[i] = l[l.Count - 1]; l.RemoveAt(l.Count - 1); continue; }
                float k = p.t / p.omur; if (p.havada) { if (p.yer > 0) p.v += new Vector3(0, -12, 0) * dt * p.yer; if (p.sur > 0) p.v *= Mathf.Max(0, 1 - p.sur * dt); if (p.goz == (byte)Goz.Balon) p.v += new Vector3(Mathf.Sin(p.t * 3 + i) * .5f, .06f, 0) * dt; p.p += p.v * dt; if (p.p.y < p.zemin && p.v.y < 0) { p.t = p.omur; if (p.goz == (byte)Goz.Damla && l.Count < 860) l.Add(new P { p = new Vector3(p.p.x, p.zemin + .06f, p.p.z), goz = (byte)Goz.Halka, boy = .05f, boy2 = p.boy * 2.6f, omur = .28f, c = new Color(1, 1, 1, .35f) }); } p.aci += p.don * dt; }
                l[i] = p; float b = Mathf.Lerp(p.boy, p.boy2, p.havada ? (p.goz == (byte)Goz.Balon ? Mathf.Clamp01(k * 3) : k) : 1 - (1 - k) * (1 - k)); var c = p.c; c.a *= p.havada ? (p.goz == (byte)Goz.Balon ? Mathf.Clamp01((1 - k) * 14) : Mathf.Clamp01((1 - k) * 3)) * Mathf.Clamp01(k * 14 + .1f) : (1 - k); float a = p.aci * Mathf.Deg2Rad, cs = Mathf.Cos(a), sn = Mathf.Sin(a);
                if (!p.havada) { Dort(v1, c1, u1, i1, p.p + Vector3.up * .02f, new Vector3(cs, 0, -sn) * b / 2, new Vector3(sn, 0, cs) * b / 2, c, p.goz); continue; }
                Vector3 x, y; if (p.uzan && p.v.sqrMagnitude > .01f) { var yy = Vector3.ProjectOnPlane(p.v, ileri); y = yy.normalized; x = Vector3.Cross(ileri, y); float uz = 1 + Mathf.Min(yy.magnitude * .16f, 1.1f); y *= uz; x *= .72f; } else { x = sag * cs + yuk * sn; y = yuk * cs - sag * sn; if (p.goz == (byte)Goz.Konfeti || p.goz == (byte)Goz.Tac) y *= Mathf.Abs(Mathf.Cos(p.t * 8 + i)) * .85f + .15f; }
                Dort(v2, c2, u2, i2, p.p - ileri * .25f, x * b / 2, y * b / 2, c, p.goz);
            }
            Yaz(yerM, v1, c1, u1, i1); Yaz(havaM, v2, c2, u2, i2);
        }
        static void Dort(List<Vector3> v, List<Color32> c, List<Vector2> u, List<int> t, Vector3 p, Vector3 x, Vector3 y, Color k, byte g)
        {
            int o = v.Count; v.Add(p - x - y); v.Add(p + x - y); v.Add(p + x + y); v.Add(p - x + y); Color32 q = k; c.Add(q); c.Add(q); c.Add(q); c.Add(q);
            float ux = (g % 4) / 4f, uy = 1 - (g / 4 + 1) / 4f; const float e = .004f, w = .25f - 2 * e; u.Add(new Vector2(ux + e, uy + e)); u.Add(new Vector2(ux + e + w, uy + e)); u.Add(new Vector2(ux + e + w, uy + e + w)); u.Add(new Vector2(ux + e, uy + e + w)); t.Add(o); t.Add(o + 3); t.Add(o + 2); t.Add(o); t.Add(o + 2); t.Add(o + 1);
        }
        static void Yaz(Mesh m, List<Vector3> v, List<Color32> c, List<Vector2> u, List<int> t) { m.Clear(true); if (v.Count == 0) return; m.SetVertices(v); m.SetColors(c); m.SetUVs(0, u); m.SetTriangles(t, 0, false); m.bounds = new Bounds(Vector3.zero, Vector3.one * 200); }
    }
}
