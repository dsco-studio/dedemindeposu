using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace PirilHali
{
    // Ilk bolum ogreticisi (Pamuk anlatir): firca halinin ustunde gidip gelerek nasil surtulecegini gosterir.
    // Ilk surtmeden sonra yazi degisir; temizlik ilerledikce cesaretlendirir. Bolum bitince bir daha cikmaz.
    public class PHTutorial : MonoBehaviour
    {
        PHBoard board;
        Camera cam;
        RectTransform root, bubble, ghost;
        Text bubbleText;
        CanvasGroup bubbleGroup, ghostGroup;
        string bubbleKey;
        int step;

        public static PHTutorial Run(RectTransform parent, PHBoard board, Camera cam)
        {
            var rt = PHUI.Rect(parent, "Ogretici");
            PHUI.Stretch(rt);
            var t = rt.gameObject.AddComponent<PHTutorial>();
            t.root = rt; t.board = board; t.cam = cam;
            t.Build();
            return t;
        }

        public void RefreshLanguage()
        {
            if (bubbleKey != null && bubbleText != null) bubbleText.text = PHLoc2.T(bubbleKey);
        }

        void Build()
        {
            // konusma balonu (alt cubugun ustunde), solda Pamuk
            bubble = PHUI.Rect(root, "Balon");
            PHUI.Place(bubble, new Vector2(0.5f, 0), new Vector2(0, 360), new Vector2(960, 226));
            var bsh = PHUI.Img(bubble, "Golge", PHArt.Shadow, new Color(0.08f, 0.03f, 0.01f, 0.45f));
            PHUI.Place(bsh.rectTransform, new Vector2(1, 0.5f), new Vector2(-350, -10), new Vector2(760, 258));
            var bg = PHUI.Img(bubble, "Zemin", PHArt.Panel, Color.white);
            bg.pixelsPerUnitMultiplier = 1.8f;
            PHUI.Place(bg.rectTransform, new Vector2(1, 0.5f), new Vector2(-350, 0), new Vector2(700, 218));
            var tail = PHUI.Img(bubble, "Kuyruk", PHArt.Px, new Color(0.11f, 0.31f, 0.40f, 1f));
            PHUI.Place(tail.rectTransform, new Vector2(1, 0.5f), new Vector2(-700, -8), new Vector2(44, 44));
            tail.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
            tail.transform.SetSiblingIndex(bg.transform.GetSiblingIndex());
            var tailIn = PHUI.Img(bubble, "KuyrukIc", PHArt.Px, new Color(0.84f, 0.94f, 0.95f, 1f));
            PHUI.Place(tailIn.rectTransform, new Vector2(1, 0.5f), new Vector2(-694, -8), new Vector2(30, 30));
            tailIn.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
            bubbleText = PHUI.Txt(bg.transform, "", 36, PHColors.Ink, true);
            PHUI.Stretch(bubbleText.rectTransform, 40, 24, 36, 24);
            PHUI.Fit(bubbleText, 26);                                            // uzun dillerde balondan tasmasin
            bubbleText.lineSpacing = 0.95f;
            var pam = PHUsta.Portrait(bubble, PHUsta.Mood.Talk, 200);
            PHUI.Place(pam, new Vector2(0, 0.5f), new Vector2(112, 0), new Vector2(200, 200));
            bubbleGroup = PHUI.Group(bubble.gameObject);
            bubbleGroup.blocksRaycasts = false;
            bubbleGroup.alpha = 0;

            // parmak isareti: halinin ortasinda gidip gelir, 3B firca da onunla yurur; oyuncu dokununca cekilir
            ghost = PHUI.Rect(root, "Hayalet");
            ghost.sizeDelta = new Vector2(220, 220);
            var ring = PHUI.Img(ghost, "Halka", PHArt.Circle, PHColors.A(PHColors.Gold, 0.35f));
            ring.rectTransform.sizeDelta = new Vector2(220, 220);
            ring.gameObject.AddComponent<PHPulse>();
            var br = PHUI.Icon(ghost, "el", new Vector2(230, 230), Color.white);
            br.rectTransform.anchoredPosition = new Vector2(40, -84);      // parmak ucu halkanin ortasinda
            ghostGroup = PHUI.Group(ghost.gameObject);
            ghostGroup.blocksRaycasts = false;
            ghostGroup.alpha = 0;

            board.TutorialMode = true;
            board.FirstStroke += OnFirst;
            board.Changed += OnChanged;
            var hud = FindAnyObjectByType<PHHud>();
            if (hud != null) { hud.Refresh(); hud.AletGizle(true); }
            StartCoroutine(Begin());
        }

        void OnDestroy()
        {
            if (board == null) return;
            board.FirstStroke -= OnFirst;
            board.Changed -= OnChanged;
            board.TutorialMode = false; board.Gosterim = null; var hud = FindAnyObjectByType<PHHud>(); if (hud != null) hud.AletGizle(false);
        }

        IEnumerator Begin()
        {
            yield return PHTime.Wait(1.3f);
            Say("tut.1");
            StartCoroutine(Ghost());
        }

        public void Say(string key)
        {
            bubbleKey = key;
            bubbleText.text = PHLoc2.T(key);
            StartCoroutine(PHAnim.Run(0.3f, t => bubbleGroup.alpha = Mathf.Max(bubbleGroup.alpha, t)));
            StartCoroutine(PHAnim.Pop(bubble, 0.35f, 0.85f));
        }

        IEnumerator Ghost()
        {
            float t = 0, gor = 0;
            while (step == 0)
            {
                bool gizle = board.Suruyor; t += gizle ? 0 : PHTime.Dt; gor = Mathf.MoveTowards(gor, gizle ? 0 : 1, PHTime.Dt * (gizle ? 8f : 3f)); ghostGroup.alpha = gor;
                float k = 0.5f - 0.5f * Mathf.Cos(t * 2.4f); Vector3 w = Vector3.Lerp(board.Nokta(.2f, .5f), board.Nokta(.8f, .5f), k), a = cam.WorldToScreenPoint(w);
                board.Gosterim = gizle ? (Vector3?)null : w; ghost.position = new Vector3(a.x, a.y, 0); ghost.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * 2.4f) * 7f);
                yield return null;
            }
            board.Gosterim = null; float son = gor;
            yield return PHAnim.Run(0.25f, x => ghostGroup.alpha = son * (1f - x));
        }

        void OnFirst()
        {
            if (step != 0) return;
            step = 1;
            Say("tut.2");
        }

        void OnChanged()
        {
            if (board.C == null) return;
            if (step == 1 && board.C.CleanFrac > 0.55f) { step = 2; Say("tut.3"); }
            if (board.Won && step < 3)
            {
                step = 3;
                PHSave.tutorialDone |= 1 << 21;
                PHSave.Save();
                StartCoroutine(PHAnim.Run(0.3f, t => bubbleGroup.alpha = 1f - t));
            }
        }
    }

    public class PHPulse : MonoBehaviour
    {
        void Update()
        {
            float t = Mathf.Repeat(PHTime.T * 1.2f, 1f);
            transform.localScale = Vector3.one * Mathf.Lerp(0.55f, 1.15f, t);
            var img = GetComponent<Image>();
            if (img) { var c = img.color; c.a = 0.55f * (1f - t); img.color = c; }
        }
    }
}
