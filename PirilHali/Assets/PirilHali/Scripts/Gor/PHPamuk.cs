using System.Collections;
using UnityEngine;

namespace PirilHali
{
    // Pamuk (3.0): avluda oturur; basi aleti izler, goz kirpar, kuyrugu sallanir, sevinince ziplar, islaninca silkelenir.
    public class PHPamuk : MonoBehaviour
    {
        public static PHPamuk I; Transform govde, bas, kuyruk; MeshRenderer goz, kapali; Vector3 yer; float yon, boy = 1, kirp = 2, mutlu, by, bp, hy, hp, egB, rast; public Vector3? Bak; Coroutine is_; float kuyG = 1;
        public static PHPamuk Kur(Transform ust)
        {
            var g = new GameObject("Pamuk3"); g.transform.SetParent(ust, false); I = g.AddComponent<PHPamuk>(); var t = g.transform; I.govde = PHModel.Koy(t, "pamuk_govde", Vector3.zero).transform; I.kuyruk = PHModel.Koy(t, "pamuk_kuyruk", new Vector3(.18f, .14f, .38f), 0, 1, PHModel.Malzeme(Color.white, 1.4f)).transform;
            var b = new GameObject("Bas"); b.transform.SetParent(t, false); b.transform.localPosition = new Vector3(0, 1.0f, -.02f); I.bas = b.transform; PHModel.Koy(I.bas, "pamuk_bas", Vector3.zero); I.goz = PHModel.Koy(I.bas, "pamuk_goz", Vector3.zero, 0, 1, null, false); I.kapali = PHModel.Koy(I.bas, "pamuk_kapali", Vector3.zero, 0, 1, null, false); I.kapali.enabled = false; return I;
        }
        // yer: avludaki noktasi, yon: 0 = oyuncuya bakar
        public void Otur(Vector3 p, float a, float olcek) { if (is_ != null) { StopCoroutine(is_); is_ = null; } yer = p; yon = a; boy = olcek; transform.localPosition = p; transform.localRotation = Quaternion.Euler(0, a, 0); transform.localScale = Vector3.one * olcek; }
        public void Mutlu(float sure) => mutlu = Mathf.Max(mutlu, sure);
        void Is(IEnumerator e) { if (!isActiveAndEnabled) return; if (is_ != null) StopCoroutine(is_); transform.localPosition = yer; transform.localRotation = Quaternion.Euler(0, yon, 0); transform.localScale = Vector3.one * boy; is_ = StartCoroutine(e); }
        public void Zipla(int kac = 2) { Mutlu(1.8f); if (!PHSave.reduceMotion) Is(Zip(kac)); }
        IEnumerator Zip(int kac)
        {
            for (int i = 0; i < kac; i++)
            {
                yield return PHAnim.Run(.10f, t => transform.localScale = new Vector3(boy * (1 + .10f * t), boy * (1 - .14f * t), boy * (1 + .10f * t))); PHEfekt.Toz(yer + Vector3.up * .05f, 3, new Color(.85f, .78f, .66f, .5f), .3f, .8f);
                yield return PHAnim.Run(.36f, t => { float h = 4 * t * (1 - t); transform.localPosition = yer + Vector3.up * h * .95f * boy; float s = 1 + .10f * (1 - h); transform.localScale = new Vector3(boy * (2 - s), boy * s, boy * (2 - s)); transform.localRotation = Quaternion.Euler(-10 * h, yon, Mathf.Sin(t * 6.28f) * 5); });
                yield return PHAnim.Run(.14f, t => { float k = Mathf.Sin(t * Mathf.PI) * .16f; transform.localPosition = yer; transform.localScale = new Vector3(boy * (1 + k * .7f), boy * (1 - k), boy * (1 + k * .7f)); });
            }
            transform.localScale = Vector3.one * boy; transform.localRotation = Quaternion.Euler(0, yon, 0); is_ = null;
        }
        // su sicradi: hizli silkelenme
        public void Silkelen() { if (is_ != null || PHSave.reduceMotion) return; Is(Silk()); }
        IEnumerator Silk() { Mutlu(.9f); PHAudio.Play("sfx_silkin", .55f, .06f); PHEfekt.Damla(yer + Vector3.up * 1.1f * boy, 12, new Color(.93f, .98f, 1, .9f), .4f, 2.0f, .11f); yield return PHAnim.Run(.75f, t => { float k = Mathf.Sin(t * Mathf.PI); transform.localRotation = Quaternion.Euler(0, yon + Mathf.Sin(t * 62) * 9 * k, Mathf.Sin(t * 58) * 6 * k); }); transform.localRotation = Quaternion.Euler(0, yon, 0); is_ = null; }

        void Update()
        {
            float dt = PHTime.Dt, T = PHTime.T; mutlu -= dt; kirp -= dt; rast -= dt;
            // bakis hedefi
            float yh = Mathf.Sin(T * .37f) * 16, ph = 2; if (Bak.HasValue) { var d = transform.InverseTransformDirection(Bak.Value - (transform.position + Vector3.up * 1.3f * boy)); yh = Mathf.Clamp(Mathf.Atan2(-d.x, -d.z) * Mathf.Rad2Deg, -58, 58); ph = Mathf.Clamp(Mathf.Atan2(d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg, -26, 24); }
            by = Mathf.SmoothDampAngle(by, yh, ref hy, .22f, 400, dt); bp = Mathf.SmoothDampAngle(bp, ph, ref hp, .22f, 400, dt); if (rast <= 0) { rast = Random.Range(2.5f, 6f); egB = Random.Range(-9f, 9f); }
            float n = Mathf.Sin(T * 2.1f); bas.localRotation = Quaternion.Euler(bp + n * .8f, by, Mathf.LerpAngle(bas.localEulerAngles.z, egB, 1 - Mathf.Exp(-dt * 3))); bas.localPosition = new Vector3(0, 1.0f + n * .010f, -.02f); govde.localScale = new Vector3(1 + n * .006f, 1 + n * .012f, 1 + n * .008f);
            kuyG = Mathf.MoveTowards(kuyG, mutlu > 0 ? 2.4f : 1, dt * 3); kuyruk.localRotation = Quaternion.Euler(0, Mathf.Sin(T * 1.35f) * 13 * kuyG + (mutlu > 0 ? Mathf.Sin(T * 7) * 6 : 0), Mathf.Sin(T * .9f) * 5);
            if (kirp < -.11f) kirp = Random.Range(1.6f, 4.8f); bool kap = kirp < 0 || mutlu > 0; if (goz.enabled == kap) { goz.enabled = !kap; kapali.enabled = kap; }
        }
    }
}
