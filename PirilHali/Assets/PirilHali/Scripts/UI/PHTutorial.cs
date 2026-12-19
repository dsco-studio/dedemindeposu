using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace PirilHali
{
    // Ilk bolum ogreticisi: parmak isareti bardaktan bardaga yol gosterir.
    // Ilk iki dokme yonlendirilir, sonra oyuncu serbest birakilir.
    public class PHTutorial : MonoBehaviour
    {
        PHBoard board;
        Camera cam;
        RectTransform root, pointer, bubble;
        Image ring;
        Coroutine moveCo;
        Text bubbleText;
        string bubbleKey;                                   // v2.0: dil degisince balon yazisi yenilensin

        void ShowBubbleKey(string key) { bubbleKey = key; ShowBubble(PHLoc.T(key)); }

        public void RefreshLanguage()
        {
            if (bubbleKey != null && bubbleText != null) bubbleText.text = PHLoc.T(bubbleKey);
        }
        CanvasGroup pointerGroup, bubbleGroup;
        int guidedPours;
        int from = -1, to = -1;
        bool awaitingTarget;

        public static PHTutorial Run(RectTransform parent, PHBoard board, Camera cam)
        {
            var rt = PHUI.Rect(parent, "Ogretici");
            PHUI.Stretch(rt);
            var t = rt.gameObject.AddComponent<PHTutorial>();
            t.root = rt;
            t.board = board;
            t.cam = cam;
            t.Build();
            return t;
        }

        void Build()
        {
            // konusma balonu: solda Usta madalyonu, sagda ceviz cerceveli parsomen balon + Ustaya bakan kuyruk
            bubble = PHUI.Rect(root, "Balon");
            PHUI.Place(bubble, new Vector2(0.5f, 1), new Vector2(0, -336), new Vector2(960, 200));
            var bsh = PHUI.Img(bubble, "Golge", PHArt.Shadow, new Color(0.08f, 0.03f, 0.01f, 0.45f));
            PHUI.Place(bsh.rectTransform, new Vector2(1, 0.5f), new Vector2(-350, -10), new Vector2(760, 230));
            var bg = PHUI.Img(bubble, "Zemin", PHArt.Panel, Color.white);
            bg.pixelsPerUnitMultiplier = 1.8f;
            PHUI.Place(bg.rectTransform, new Vector2(1, 0.5f), new Vector2(-350, 0), new Vector2(700, 190));
            // kuyruk: zemin renginde dondurulmus kare, cercevenin solundan Ustaya dogru
            var tail = PHUI.Img(bubble, "Kuyruk", PHArt.Px, new Color(0.45f, 0.24f, 0.13f, 1f));
            PHUI.Place(tail.rectTransform, new Vector2(1, 0.5f), new Vector2(-700, -8), new Vector2(44, 44));
            tail.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
            tail.transform.SetSiblingIndex(bg.transform.GetSiblingIndex());
            var tailIn = PHUI.Img(bubble, "KuyrukIc", PHArt.Px, new Color(0.95f, 0.84f, 0.68f, 1f));
            PHUI.Place(tailIn.rectTransform, new Vector2(1, 0.5f), new Vector2(-694, -8), new Vector2(30, 30));
            tailIn.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
            bubbleText = PHUI.Txt(bg.transform, "", 38, PHColors.Ink, true);
            PHUI.Stretch(bubbleText.rectTransform, 40, 24, 36, 24);
            bubbleText.resizeTextForBestFit = true; bubbleText.resizeTextMinSize = 24; bubbleText.resizeTextMaxSize = 38;
            bubbleText.lineSpacing = 0.95f;
            // v1.2: Caycı Usta anlatir
            usta = PHUsta.Portrait(bubble, PHUsta.Mood.Talk, 200);
            PHUI.Place(usta, new Vector2(0, 0.5f), new Vector2(112, 0), new Vector2(200, 200));
            bubbleGroup = PHUI.Group(bubble.gameObject);
            bubbleGroup.blocksRaycasts = false;
            bubbleGroup.alpha = 0;

            // isaretci: halka + asagi ok
            pointer = PHUI.Rect(root, "Isaretci");
            pointer.sizeDelta = new Vector2(200, 200);
            ring = PHUI.Img(pointer, "Halka", PHArt.Circle, PHColors.A(PHColors.Gold, 0.35f));
            ring.rectTransform.sizeDelta = new Vector2(240, 240);
            ring.gameObject.AddComponent<PHPulse>();
            var arrowRoot = PHUI.Rect(pointer, "Ok");
            arrowRoot.anchoredPosition = new Vector2(0, 95);
            arrowRoot.gameObject.AddComponent<PHBob>().Amp = 18f;
            var arrowSh = PHUI.Icon(arrowRoot, "play", new Vector2(130, 130), new Color(0.2f, 0.08f, 0.03f, 0.55f));
            arrowSh.rectTransform.anchoredPosition = new Vector2(4, -6);
            arrowSh.rectTransform.localRotation = Quaternion.Euler(0, 0, -90);
            var arrow = PHUI.Icon(arrowRoot, "play", new Vector2(130, 130), PHColors.Gold);
            arrow.rectTransform.localRotation = Quaternion.Euler(0, 0, -90);
            pointerGroup = PHUI.Group(pointer.gameObject);
            pointerGroup.blocksRaycasts = false;
            pointerGroup.alpha = 0;

            board.Poured += OnPoured;
            board.TapFilter = Allow;
            // ogretici sirasinda bolum oncesi guclendiriciler gizlensin (balonla cakismasin)
            var hud = FindAnyObjectByType<PHHud>();
            if (hud != null) hud.Refresh();
            StartCoroutine(Begin());
        }

        void OnDestroy()
        {
            if (board != null)
            {
                board.Poured -= OnPoured;
                if (board.TapFilter == (System.Func<int, bool>)Allow) board.TapFilter = null;
            }
        }

        IEnumerator Begin()
        {
            yield return new WaitForSecondsRealtime(0.9f);
            ShowBubbleKey("tut.1");
            NextStep();
        }

        void NextStep()
        {
            if (!board.FindHint(out from, out to)) { Finish(); return; }
            awaitingTarget = false;
            MovePointer(from);
        }

        // ogretici sirasinda yalnizca gosterilen bardaga dokunulabilir
        bool Allow(int i)
        {
            if (!awaitingTarget)
            {
                if (i != from) return false;
                awaitingTarget = true;
                MovePointer(to);
                return true;
            }
            if (i == to) return true;
            return false;
        }

        void OnPoured(int f, int t)
        {
            guidedPours++;
            pointerGroup.alpha = 0;
            if (guidedPours == 1)
            {
                StartCoroutine(After(1.0f, () =>
                {
                    ShowBubbleKey("tut.2");
                    NextStep();
                }));
            }
            else
            {
                board.TapFilter = null;
                StartCoroutine(After(2.5f, Finish));
            }
        }

        IEnumerator After(float s, System.Action a)
        {
            yield return new WaitForSecondsRealtime(s);
            a();
        }

        // isaretci bardagin agzinin ustunde durur; nabiz halkasi bardagin ortasinda
        void MovePointer(int glass)
        {
            Vector2 rim = ToLocal(board.GlassTopWorld(glass));
            Vector2 center = ToLocal(board.GlassCenterWorld(glass));
            ring.rectTransform.anchoredPosition = center - rim;
            if (moveCo != null) StopCoroutine(moveCo);
            moveCo = StartCoroutine(PointerTo(rim));
        }

        Vector2 ToLocal(Vector3 world)
        {
            Vector3 screen = cam.WorldToScreenPoint(world);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(root, screen, null, out var local);
            return local;
        }

        IEnumerator PointerTo(Vector2 target)
        {
            Vector2 start = pointer.anchoredPosition;
            bool wasHidden = pointerGroup.alpha < 0.1f;
            if (wasHidden) start = target;
            pointer.anchorMin = pointer.anchorMax = new Vector2(0.5f, 0.5f);
            yield return PHAnim.Run(0.35f, t =>
            {
                pointer.anchoredPosition = Vector2.Lerp(start, target, PHAnim.InOutCubic(t));
                if (wasHidden) pointerGroup.alpha = t;
            });
            pointerGroup.alpha = 1;
        }

        RectTransform usta;

        void ShowBubble(string s)
        {
            bubbleText.text = s;
            PHUsta.Set(usta, PHUsta.Mood.Talk);
            StartCoroutine(PHAnim.Fade(bubbleGroup, 1f, 0.3f));
            StartCoroutine(PHAnim.Pop(bubble, 0.4f, 0.8f));
        }

        void Finish()
        {
            board.TapFilter = null;
            PHSave.tutorialDone |= 1;
            PHSave.Save();
            StartCoroutine(FinishRoutine());
        }

        IEnumerator FinishRoutine()
        {
            pointerGroup.alpha = 0;
            PHUsta.Set(usta, PHUsta.Mood.Proud);
            yield return new WaitForSecondsRealtime(0.5f);
            yield return PHAnim.Fade(bubbleGroup, 0f, 0.3f);
            Destroy(gameObject);
        }
    }

    // halka nabzi
    public class PHPulse : MonoBehaviour
    {
        void Update()
        {
            float t = Mathf.Repeat(Time.unscaledTime * 1.2f, 1f);
            transform.localScale = Vector3.one * Mathf.Lerp(0.55f, 1.15f, t);
            var img = GetComponent<Image>();
            if (img) { var c = img.color; c.a = 0.55f * (1f - t); img.color = c; }
        }
    }
}
