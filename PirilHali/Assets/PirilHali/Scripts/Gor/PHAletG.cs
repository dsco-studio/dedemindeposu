using System.Collections.Generic;
using UnityEngine;

namespace PirilHali
{
    // 3.0 aletler: parmagi izler, harekete gore egilir/doner, killar ters yone yatar; hortumdan su fiskirir. Bosta yerde bekler.
    public class PHAletG : MonoBehaviour
    {
        Transform kok, donen; readonly Dictionary<string, Transform> hazir = new Dictionary<string, Transform>(); Transform simdi; string ad; Material kil; MeshRenderer jet; float jetG;
        Vector3 yer, hiz, sonYer, kilY; float aci, egX, egZ, bastir, bos = 9, zip = 1; public bool Gizli; public Vector3 Yer => yer; public Vector3 Hiz => hiz; static Vector3 dinlenme => new Vector3(-.35f, 0, -6.80f + Mathf.Min(.35f, PHKenar.Ust * 7.2f));     // centikli telefonda sahne iner: firca dugmelerin arkasinda kalmasin
        public static PHAletG Kur(Transform ust) { var g = new GameObject("Alet3"); g.transform.SetParent(ust, false); var a = g.AddComponent<PHAletG>(); a.kok = g.transform; a.yer = a.sonYer = dinlenme; a.jet = PHDunya.SuJeti(ust, Vector3.zero, Vector3.down, .07f, .20f, 6f); a.jet.gameObject.SetActive(false); return a; }

        Transform Yap(string a)
        {
            if (hazir.TryGetValue(a, out var t)) return t; var g = new GameObject(a); g.transform.SetParent(kok, false); t = g.transform; float o = 1;
            switch (a)
            {
                case "firca": PHModel.Koy(t, "firca_g", Vector3.zero); PHModel.Koy(t, "firca_k", Vector3.zero, 0, 1, Kil()); o = 1.12f; break;
                case "sfirca": PHModel.Koy(t, "sfirca_g", Vector3.zero); PHModel.Koy(t, "sfirca_k", Vector3.zero, 0, 1, Kil()); o = 1.18f; break;
                case "rulo": PHModel.Koy(t, "rulo_s", Vector3.zero); donen = PHModel.Koy(t, "rulo_c", new Vector3(0, .27f, 0)).transform; o = 1.15f; break;
                case "hortum": PHModel.Koy(t, "hortum_uc", Vector3.zero); o = 1.0f; break;
                case "sprey": PHModel.Koy(t, "sise", Vector3.zero); o = 1.0f; break;
                case "kazi": PHModel.Koy(t, "spatula", Vector3.zero); o = 1.25f; break;
                case "buhar": PHModel.Koy(t, "buhar", Vector3.zero); o = 1.1f; break;
                case "tarak": PHModel.Koy(t, "tarak", Vector3.zero); o = 1.1f; break;
                case "igne": PHModel.Koy(t, "igne", Vector3.zero); o = 1.1f; break;
                case "bomba": PHModel.Koy(t, "bomba", Vector3.zero); o = 1.15f; break;
            }
            t.localScale = Vector3.one * o; g.SetActive(false); return hazir[a] = t;
        }
        Material Kil() => kil != null ? kil : kil = PHModel.Ozel(Color.white);
        public static string Ad(Tool t, bool super, bool bomba) => bomba ? "bomba" : super ? "sfirca" : t switch { Tool.Hose => "hortum", Tool.Spray => "sprey", Tool.Roller => "rulo", Tool.Scraper => "kazi", Tool.Steam => "buhar", Tool.Comb => "tarak", Tool.Needle => "igne", _ => "firca" };

        // calis: parmak basili ve suruyor; hedef: temas noktasi (dunya)
        public void Guncelle(string istenen, Vector3 hedef, bool tut, bool calis, float dt)
        {
            if (ad != istenen) { if (simdi != null) simdi.gameObject.SetActive(false); ad = istenen; simdi = Yap(ad); simdi.gameObject.SetActive(true); zip = 0; }
            zip = Mathf.MoveTowards(zip, 1, dt * 4.5f); bos = tut ? 0 : bos + dt; var h = tut || bos < .9f ? (tut ? hedef : yer) : dinlenme; if (tut || bos >= .9f) { float hk = tut ? 26 : 5.5f; yer = Vector3.Lerp(yer, h, 1 - Mathf.Exp(-dt * hk)); }
            var v = (yer - sonYer) / Mathf.Max(dt, .001f); sonYer = yer; hiz = Vector3.Lerp(hiz, v, 1 - Mathf.Exp(-dt * 16)); float sp = new Vector2(hiz.x, hiz.z).magnitude; bool firca = ad == "firca" || ad == "sfirca"; bastir = Mathf.MoveTowards(bastir, calis ? 1 : 0, dt * 9);
            // yon: uzun eksen harekete dik; 180 derece simetrik
            float hA = aci; if (ad == "firca" || ad == "sfirca" || ad == "rulo" || ad == "buhar") { if (calis && sp > .8f) { hA = Mathf.Atan2(hiz.x, hiz.z) * Mathf.Rad2Deg; float f = Mathf.DeltaAngle(aci, hA); if (firca || ad == "rulo") { if (f > 90) hA -= 180; else if (f < -90) hA += 180; } hA = Mathf.Clamp(Mathf.DeltaAngle(0, hA), -78, 78); } else if (!tut && bos > .9f) hA = 24; } else hA = ad == "sprey" ? 0 : Mathf.Clamp(hiz.x * 3f, -22, 22);
            aci = Mathf.LerpAngle(aci, hA, 1 - Mathf.Exp(-dt * (firca ? 9 : 6))); egX = Mathf.Lerp(egX, Mathf.Clamp(hiz.z * 1.2f, -13, 13), 1 - Mathf.Exp(-dt * 12)); egZ = Mathf.Lerp(egZ, Mathf.Clamp(-hiz.x * 1.2f, -13, 13), 1 - Mathf.Exp(-dt * 12));
            float yuk = tut || bos < .9f ? PHHaliG.Ust : Mathf.Lerp(PHHaliG.Ust, .02f, Mathf.Clamp01((bos - .9f) * 3)); float zipla = Mathf.Sin(Mathf.Clamp01(zip) * Mathf.PI) * .55f, T = PHTime.T; float hav = 0; Vector3 kay = Vector3.zero; Quaternion ek = Quaternion.identity;
            switch (ad)
            {
                case "hortum": hav = tut ? 1.25f : 0; kay = new Vector3(0, 0, tut ? -.95f : 0); if (!tut) { ek = Quaternion.Euler(-50, 0, 0); hav = .15f; } else ek = Quaternion.Euler(Mathf.Sin(T * 31) * (calis ? 1.4f : 0), Mathf.Sin(T * 27) * (calis ? 1.8f : 0), 0); break;
                case "sprey": hav = tut ? .55f + Mathf.Sin(T * 9) * (calis ? .03f : 0) : 0; kay = new Vector3(0, 0, tut ? -1.2f : 0); if (tut) ek = Quaternion.Euler(24, 0, 0) * Quaternion.Euler(0, 180, 0); break;
                case "kazi": ek = Quaternion.Euler(tut ? 0 : -34, 0, 0); hav = tut ? .02f : .06f; break;
                case "tarak": case "igne": hav = tut ? .02f : .05f; if (!tut) ek = Quaternion.Euler(-40, 0, 0); break;
                case "bomba": hav = tut ? .5f + Mathf.Sin(T * 4) * .08f : 0; break;
                default: hav = tut && !calis ? .10f : -.02f * bastir + (calis ? Mathf.Abs(Mathf.Sin(T * 22)) * .015f : 0); break;
            }
            kok.position = new Vector3(yer.x, yuk + hav + zipla, yer.z) + kay; bool eg = firca || ad == "rulo" || ad == "buhar" || ad == "tarak"; simdi.localRotation = (eg ? Quaternion.Euler(egX, 0, egZ) : Quaternion.identity) * Quaternion.Euler(0, aci, 0) * ek; kok.localScale = Vector3.one * (Gizli ? 0 : Mathf.LerpUnclamped(.55f, 1, PHAnim.OutBack(zip, 2.2f)));
            if (firca && kil != null) { var d = -new Vector3(hiz.x, 0, hiz.z) * .030f; d = Vector3.ClampMagnitude(d, .22f); kilY = Vector3.Lerp(kilY, calis ? d : Vector3.zero, 1 - Mathf.Exp(-dt * 14)); kil.SetVector(PHModel.iYat, new Vector4(kilY.x, 0, kilY.z, 0)); }
            if (ad == "rulo" && donen != null && calis) { var y = simdi.localRotation * Vector3.forward; donen.Rotate(Vector3.Dot(hiz, y) * dt / .262f * Mathf.Rad2Deg, 0, 0, Space.Self); }
            // su jeti
            bool su = ad == "hortum" && calis && !Gizli; jetG = Mathf.MoveTowards(jetG, su ? 1 : 0, dt * 7); if (jetG > .01f && ad == "hortum") { jet.gameObject.SetActive(true); PHDunya.JetYer(jet.transform, kok.position, new Vector3(yer.x, PHHaliG.Ust, yer.z)); jet.transform.localScale = Vector3.Scale(jet.transform.localScale, new Vector3(jetG, jetG, 1)); jet.sharedMaterial.SetFloat("_Guc", jetG); } else if (jet.gameObject.activeSelf) jet.gameObject.SetActive(false);
        }
        public void Birak(Vector3 p) { yer = sonYer = p; hiz = Vector3.zero; bos = 0; }
        public void Dinlen() { yer = sonYer = dinlenme; hiz = Vector3.zero; bos = 9; }
        public void Goster(bool v) { Gizli = !v; if (!v) { kok.localScale = Vector3.zero; jet.gameObject.SetActive(false); } }
    }
}
