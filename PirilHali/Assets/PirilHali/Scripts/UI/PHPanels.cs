using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace PirilHali
{
    // Tum modal pencereler icin ortak taban: karartma + kart + acilis/kapanis animasyonu
    public abstract class PHModal : MonoBehaviour
    {
        protected RectTransform card;
        protected Image cardBg;
        protected CanvasGroup group;
        bool closing;

        // geri tusuyla kapatilabilir mi (arka plana dokununca kapanan pencereler)
        public bool BackClosable { get; private set; }

        protected void BuildBase(Vector2 size, bool dimClose)
        {
            BackClosable = dimClose;
            var rt = (RectTransform)transform;
            PHUI.Stretch(rt);
            PHUI.Dim(rt, 0.72f, dimClose ? (Action)(() => Close()) : () => { });
            cardBg = PHUI.Panel(rt, "Kart", size);
            card = (RectTransform)cardBg.transform.parent;
            PHUI.Place(card, new Vector2(0.5f, 0.5f), new Vector2(0, 20), size);
            group = PHUI.Group(gameObject);
            PHApp.I.Board.InputLocked = true;
            PHApp.Wake();
            StartCoroutine(PHUI.ShowModal(card, group));
        }

        // tam ekran pencere (cerceve yok): cardBg ekrani kaplayan zemindir
        protected void BuildFull(Color bg)
        {
            BackClosable = true;
            var rt = (RectTransform)transform;
            PHUI.Stretch(rt);
            card = PHUI.Rect(rt, "Tam");
            PHUI.Stretch(card);
            cardBg = PHUI.Img(card, "Zemin", PHArt.Px, bg, true);
            PHUI.Stretch(cardBg.rectTransform);
            group = PHUI.Group(gameObject);
            PHApp.I.Board.InputLocked = true;
            PHApp.Wake();
            StartCoroutine(PHUI.ShowModal(card, group));
        }

        protected Text Title(string s, float y, int size = 58)
        {
            var t = PHUI.Txt(cardBg.transform, s, size, PHColors.Ink, true);
            PHUI.Place(t.rectTransform, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(card.sizeDelta.x - 80, 80));
            return t;
        }

        protected Text Body(string s, float y, float h, int size = 36)
        {
            var t = PHUI.Txt(cardBg.transform, s, size, PHColors.InkSoft);
            PHUI.Place(t.rectTransform, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(card.sizeDelta.x - 110, h), new Vector2(0.5f, 1));
            return t;
        }

        protected Button MainButton(string label, Color c, Color tc, float y, float w, Action a)
        {
            var b = PHUI.Btn(cardBg.transform, "Buton", new Vector2(w, 128), c, a);
            if (y < 100) y += 14;   // alt cerceveye binmesin
            PHUI.Place((RectTransform)b.transform, new Vector2(0.5f, 0), new Vector2(0, y), new Vector2(w, 128));
            PHUI.Label(b, label, 44, tc);
            return b;
        }

        public virtual void Close(Action after = null)
        {
            if (closing) return;
            closing = true;
            StartCoroutine(PHUI.HideModal(card, group, () =>
            {
                if (PHApp.I.ModalCount() <= 1) PHApp.I.Board.InputLocked = PHApp.I.HomeOpen;
                Destroy(gameObject);
                after?.Invoke();
            }));
        }

        protected static T Spawn<T>(string name) where T : PHModal
        {
            var rt = PHUI.Rect(PHApp.I.ModalRoot, name);
            return rt.gameObject.AddComponent<T>();
        }
    }

    // Seker harcama onayi
    public class PHConfirm : PHModal
    {
        // onAd verilirse "Reklam izle, ucretsiz al" secenegi de cikar (v1.3)
        public static void Show(string title, string body, string icon, int price, Action onBuy, Action onAd = null)
        {
            var m = Spawn<PHConfirm>("Onay");
            bool hasBody = !string.IsNullOrEmpty(body);
            bool afford = PHSave.coins >= price;
            float extra = onAd != null ? 150 : 0;
            m.BuildBase(new Vector2(820, (hasBody ? 700 : 620) + (afford ? 0 : 60) + extra), true);
            var circle = PHUI.Img(m.cardBg.transform, "IkonZemin", PHArt.Circle, PHColors.CreamDark);
            PHUI.Place(circle.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -130), new Vector2(170, 170));
            var ic = PHUI.Icon(circle.transform, icon, new Vector2(96, 96), PHColors.Ink);
            ic.rectTransform.anchoredPosition = Vector2.zero;
            m.Title(title, -270);
            if (hasBody) PHUI.Fit(m.Body(body, -320, 90, 32), 22);

            var buy = m.MainButton("", afford ? PHColors.Green : PHColors.CreamDark, PHColors.Cream, 190 + extra, 560, () =>
            {
                if (PHSave.coins < price) { PHToast.Show(PHLoc.T("buy.short")); PHAudio.Error(); return; }
                m.Close(onBuy);
            });
            var face = buy.transform.Find("Yuz");
            var sg = PHUI.Icon(face, "coin", new Vector2(70, 70), Color.white);
            PHUI.Place(sg.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-70, 2), new Vector2(70, 70));
            var pt = PHUI.Txt(face, price.ToString(), 50, afford ? PHColors.Cream : PHColors.InkSoft, true, TextAnchor.MiddleLeft);
            PHUI.Place(pt.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(60, 2), new Vector2(160, 80));

            if (onAd != null)
            {
                var ad = m.MainButton("", PHColors.Gold, PHColors.Ink, 190, 560, () => m.Close(onAd));
                AdLabel(ad.transform.Find("Yuz"), PHLoc.T("ad.free"));
            }

            var cancel = PHUI.Btn(m.cardBg.transform, "Vazgec", new Vector2(360, 80), new Color(0, 0, 0, 0), () => m.Close(), null, false);
            PHUI.Place((RectTransform)cancel.transform, new Vector2(0.5f, 0), new Vector2(0, 80), new Vector2(360, 80));
            PHUI.Label(cancel, PHLoc.T("buy.cancel"), 36, PHColors.InkSoft, false);
            if (!afford)
            {
                var s = PHUI.Txt(m.cardBg.transform, PHLoc.T("buy.short"), 32, PHColors.TeaDark, true);
                PHUI.Place(s.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 290 + extra), new Vector2(700, 50));
            }
        }

        // video simgesi + yazi (odullu reklam butonlari)
        public static void AdLabel(Transform face, string text, int size = 40)
        {
            // reklam: klaket ikonu (yazi yerine gorsel) + kisa yazi
            var vi = PHUI.Icon(face, "adfilm", new Vector2(78, 78), Color.white);
            PHUI.Place(vi.rectTransform, new Vector2(0, 0.5f), new Vector2(66, 6), new Vector2(78, 78));
            var t = PHUI.Txt(face, text, size, PHColors.Ink, true, TextAnchor.MiddleLeft);
            PHUI.Stretch(t.rectTransform, 118, 12, 20, 0);
            t.resizeTextForBestFit = true; t.resizeTextMinSize = 22; t.resizeTextMaxSize = size;
        }
    }

    // Bolum sonu
    public class PHWin : PHModal
    {
        protected Text rewardText;
        protected RectTransform rewardIcon;

        public static void Show(int level, bool hard, int baseReward, int bonus, int streak, int stars, Action onNext)
        {
            var m = Spawn<PHWin>("Kazandin");
            m.Build(level, hard, baseReward, bonus, streak, stars, onNext);
        }

        void Build(int level, bool hard, int baseReward, int bonus, int streak, int stars, Action onNext)
        {
            // Piril Hali (20 Ara 2026): ustte ipe asili yikanmis halinin "fotografi" + murekkep damgasi; serit/rozet yok
            BuildBase(new Vector2(860, 1560), false);
            var rays = PHUI.Img(cardBg.transform, "Isinlar", PHArt.Get("fx_rays"), new Color(0.75f, 0.95f, 1f, 0.55f));
            PHUI.Place(rays.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -300), new Vector2(760, 760));
            if (!PHSave.reduceMotion) rays.gameObject.AddComponent<PHSpin>();
            var photo = PHUI.Rect(cardBg.transform, "Fotograf");
            PHUI.Place(photo, new Vector2(0.5f, 1), new Vector2(-40, -36), new Vector2(430, 530), new Vector2(0.5f, 1));
            photo.localRotation = Quaternion.Euler(0, 0, -3f);
            var psh = PHUI.Img(photo, "Golge", PHArt.Shadow, new Color(0, 0, 0, 0.35f));
            PHUI.Stretch(psh.rectTransform, -30, -46, -30, -16);
            var frame = PHUI.Img(photo, "Cerceve", PHArt.CardBg, Color.white);
            PHUI.Stretch(frame.rectTransform);
            Sprite rugSpr = null;
            try { rugSpr = PHArt.Get("Carpets/" + PHCarpetArt.Name(PHLevels.Meta(level).carpet)); } catch { }
            var rug = PHUI.Img(photo, "Hali", rugSpr ?? PHArt.Px, Color.white);
            PHUI.Stretch(rug.rectTransform, 20, 20, 20, 20);
            for (int k = -1; k <= 1; k += 2)
            {
                var pin = PHUI.Img(photo, "Mandal", PHArt.Round, PHColors.Tea);
                pin.pixelsPerUnitMultiplier = 3f;
                PHUI.Place(pin.rectTransform, new Vector2(0.5f, 1), new Vector2(k * 130, 22), new Vector2(34, 64), new Vector2(0.5f, 1));
            }
            StartCoroutine(PHAnim.Pop(photo, 0.45f, 0.1f));
            // damga: halinin sag altina "basilir"
            var stamp = PHUI.Img(cardBg.transform, "Damga", PHArt.Ring, PHColors.A(hard ? PHColors.TeaDark : PHColors.Tea, 0.92f));
            PHUI.Place(stamp.rectTransform, new Vector2(0.5f, 1), new Vector2(220, -450), new Vector2(250, 250));
            stamp.rectTransform.localRotation = Quaternion.Euler(0, 0, 14f);
            var inner = PHUI.Img(stamp.transform, "Ic", PHArt.Ring, PHColors.A(hard ? PHColors.TeaDark : PHColors.Tea, 0.6f));
            PHUI.Stretch(inner.rectTransform, 22, 22, 22, 22);
            var stt = PHUI.Txt(stamp.transform, PHLoc2.T("win.stamp"), 38, hard ? PHColors.TeaDark : PHColors.Tea, true);
            PHUI.Stretch(stt.rectTransform, 30, 0, 30, 0); PHUI.Fit(stt, 20);
            StartCoroutine(StampIn(stamp.rectTransform));

            var title = Title(PHLoc.T(hard ? "win.hard" : "win.title"), -620, 70);
            title.color = hard ? PHColors.TeaDark : PHColors.GreenDark;
            var sub = Body(PHLevels.Title(null, level), -692, 50, 34);
            sub.alignment = TextAnchor.MiddleCenter;

            StarRow(-812, stars);
            RewardRow(-912, -1024);

            PHUsta.Mood mood; string say;
            if (hard) { mood = PHUsta.Mood.Proud; say = "usta.hard"; }
            else if (stars >= 3) { mood = PHUsta.Mood.Proud; say = "usta.win2"; }
            else
            {
                int r = UnityEngine.Random.Range(0, 3);
                mood = r == 1 ? PHUsta.Mood.Wink : PHUsta.Mood.Smile;
                say = r == 0 ? "usta.win1" : r == 1 ? "usta.win3" : "usta.win4";
            }
            UstaSays(-1170, mood, PHLoc.T(say));

            float y = -1262;
            if (bonus > 0)
            {
                var b = Body(PHLoc2.F("win.water", bonus), y, 44, 30);
                b.alignment = TextAnchor.MiddleCenter;
                b.color = PHColors.GreenDark;
                y -= 44;
            }
            if (streak >= 3)
            {
                var s = Body(PHLoc.F("win.streak", streak), y, 44, 28);
                s.alignment = TextAnchor.MiddleCenter;
            }

            Button next = null;
            next = MainButton(PHLoc.T("win.next"), PHColors.Green, PHColors.Cream, 90, 600, () =>
            {
                next.interactable = false;
                StartCoroutine(FlyCoins(() => Close(onNext)));
            });
            StartCoroutine(CountUp(baseReward + bonus));
            AdDouble(-1024, baseReward + bonus);
        }

        // damga: buyukten kucuge carparak oturur
        IEnumerator StampIn(RectTransform st)
        {
            st.localScale = Vector3.zero;
            yield return PHTime.Wait(0.55f);
            PHAudio.Play("sfx_found", 0.8f);
            PHHaptics.Play(PHHaptics.Kind.Light);
            yield return PHAnim.Run(0.3f, t =>
            {
                float s = t < 0.6f ? Mathf.Lerp(2.2f, 0.92f, t / 0.6f) : Mathf.Lerp(0.92f, 1f, (t - 0.6f) / 0.4f);
                st.localScale = Vector3.one * s;
            });
            st.localScale = Vector3.one;
        }

        // v1.3: odul satirinin saginda "2× (reklam)" butonu: izlenirse ayni odul bir kez daha eklenir
        protected void AdDouble(float rowY, int amount)
        {
            if (amount <= 0 || !PHAds.RewardedReady) return;
            var row = cardBg.transform.Find("OdulSatiri") as RectTransform;
            if (row != null) row.anchoredPosition = new Vector2(-110, rowY);
            Button b = null;
            b = PHUI.Btn(cardBg.transform, "ReklamIkiKat", new Vector2(220, 110), PHColors.Gold, () =>
            {
                b.interactable = false;
                PHAds.ShowRewarded(ok =>
                {
                    if (!ok) { b.interactable = true; return; }
                    PHSave.coins += amount;
                    PHSave.Save();
                    OrtalaOdul(amount * 2);
                    rewardText.text = "+" + (amount * 2);
                    StartCoroutine(PHAnim.Punch(rewardText.transform.parent, 0.18f, 0.35f));
                    PHAudio.Play("sfx_buy", 0.8f);
                    b.gameObject.SetActive(false);
                    if (row != null) row.anchoredPosition = new Vector2(0, rowY);
                }, "double_win");
            });
            PHUI.Place((RectTransform)b.transform, new Vector2(0.5f, 1), new Vector2(200, rowY), new Vector2(220, 110));
            PHConfirm.AdLabel(b.transform.Find("Yuz"), "2×", 46);
        }

        // Caycı Usta portresi + konusma balonu (tek satir)
        protected void UstaSays(float y, PHUsta.Mood mood, string text)
        {
            var row = PHUI.Rect(cardBg.transform, "UstaSatiri");
            PHUI.Place(row, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(720, 124));
            // konusma balonu: ince ceviz cerceveli parsomen + Ustaya bakan kuyruk
            var tail = PHUI.Img(row, "Kuyruk", PHArt.Px, new Color(0.45f, 0.22f, 0.14f, 1f));
            PHUI.Place(tail.rectTransform, new Vector2(0, 0.5f), new Vector2(140, -6), new Vector2(30, 30));
            tail.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
            var bub = PHUI.Img(row, "Balon", PHArt.Panel, Color.white);
            bub.pixelsPerUnitMultiplier = 2.4f;
            PHUI.Place(bub.rectTransform, new Vector2(0, 0.5f), new Vector2(140, 0), new Vector2(580, 118), new Vector2(0, 0.5f));
            var tailIn = PHUI.Img(row, "KuyrukIc", PHArt.Px, new Color(0.84f, 0.94f, 0.95f, 1f));
            PHUI.Place(tailIn.rectTransform, new Vector2(0, 0.5f), new Vector2(144, -6), new Vector2(20, 20));
            tailIn.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
            var t = PHUI.Txt(bub.transform, text, 32, PHColors.Ink, true, TextAnchor.MiddleCenter);
            PHUI.Stretch(t.rectTransform, 28, 12, 24, 10);
            t.resizeTextForBestFit = true; t.resizeTextMinSize = 22; t.resizeTextMaxSize = 32;
            t.lineSpacing = 0.92f;
            var p = PHUsta.Portrait(row, mood, 124);
            PHUI.Place(p, new Vector2(0, 0.5f), new Vector2(62, 0), new Vector2(124, 124));
            if (!PHSave.reduceMotion) StartCoroutine(PHAnim.Pop(p, 0.45f, 0.5f));
        }

        // uc yildiz: ortadaki buyuk ve yukarida; kazanilanlar sirayla parlayarak dolar
        void StarRow(float y, int stars)
        {
            var row = PHUI.Rect(cardBg.transform, "Yildizlar");
            PHUI.Place(row, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(520, 160));
            for (int i = 0; i < 3; i++)
            {
                float sz = i == 1 ? 150 : 118;
                var pos = new Vector2((i - 1) * 150, i == 1 ? 14 : -6);
                var empty = PHUI.Icon(row, "star", new Vector2(sz, sz), PHColors.A(PHColors.InkSoft, 0.18f));
                PHUI.Place(empty.rectTransform, new Vector2(0.5f, 0.5f), pos, new Vector2(sz, sz));
                empty.transform.localRotation = Quaternion.Euler(0, 0, (i - 1) * -10f);
                if (i < stars) StartCoroutine(FillStar(row, pos, sz, (i - 1) * -10f, 0.45f + i * 0.28f, i));
            }
        }

        IEnumerator FillStar(RectTransform row, Vector2 pos, float sz, float rot, float delay, int i)
        {
            var glow = PHUI.Img(row, "Isik", PHArt.Get("fx_glow"), new Color(1f, 0.8f, 0.35f, 0f));
            PHUI.Place(glow.rectTransform, new Vector2(0.5f, 0.5f), pos, new Vector2(sz * 2.4f, sz * 2.4f));
            var sh = PHUI.Icon(row, "star", new Vector2(sz, sz), PHColors.A(PHColors.GoldDark, 0.9f));
            PHUI.Place(sh.rectTransform, new Vector2(0.5f, 0.5f), pos + new Vector2(0, -6), new Vector2(sz, sz));
            var st = PHUI.Icon(row, "star", new Vector2(sz, sz), PHColors.Gold);
            PHUI.Place(st.rectTransform, new Vector2(0.5f, 0.5f), pos, new Vector2(sz, sz));
            var hi = PHUI.Icon(st.transform, "star", new Vector2(sz * 0.55f, sz * 0.55f), new Color(1f, 0.93f, 0.7f, 0.85f));
            hi.rectTransform.anchoredPosition = new Vector2(-sz * 0.04f, sz * 0.05f);
            sh.transform.localRotation = st.transform.localRotation = Quaternion.Euler(0, 0, rot);
            sh.transform.localScale = st.transform.localScale = Vector3.zero;
            yield return PHTime.Wait(delay);
            PHAudio.Play("sfx_star", 0.8f, 0f, 1f + 0.12f * i);
            PHHaptics.Play(PHHaptics.Kind.Light);
            yield return PHAnim.Run(0.42f, t =>
            {
                float s = Mathf.LerpUnclamped(1.7f, 1f, PHAnim.OutBack(t, 2.2f));
                if (t < 0.15f) s = Mathf.Lerp(0f, 1.7f, t / 0.15f);
                st.transform.localScale = sh.transform.localScale = Vector3.one * s;
                glow.color = new Color(1f, 0.8f, 0.35f, Mathf.Sin(t * Mathf.PI) * 0.9f);
            });
            st.transform.localScale = sh.transform.localScale = Vector3.one;
            Destroy(glow.gameObject);
        }

        // ust: koyu daire, altin halka, icinde gorsel (karttan tasar)
        protected Image Badge(Color bg, Sprite icon, float iconSize, Color? iconColor = null)
        {
            // arkada yavasca donen altin isinlar (kutlama hissi)
            var rays = PHUI.Img(cardBg.transform, "Isinlar", PHArt.Get("fx_rays"), new Color(1f, 0.85f, 0.45f, 0.55f));
            PHUI.Place(rays.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -110), new Vector2(640, 640));
            if (!PHSave.reduceMotion) rays.gameObject.AddComponent<PHSpin>();
            var badge = PHUI.Img(cardBg.transform, "Rozet", PHArt.Circle, bg);
            PHUI.Place(badge.rectTransform, new Vector2(0.5f, 1), new Vector2(0, 10), new Vector2(240, 240));
            PHUI.GoldRing(badge.transform);
            {
                var cup = PHUI.Img(badge.transform, "Gorsel", icon, iconColor ?? Color.white);
                cup.preserveAspect = true;
                PHUI.Place(cup.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 8), new Vector2(iconSize, iconSize));
            }
            StartCoroutine(PHAnim.Pop(badge.transform, 0.5f, 0.3f));
            return badge;
        }

        protected void RewardRow(float labelY, float rowY)
        {
            var lbl = Body(PHLoc.T("win.reward"), labelY, 46, 32);
            lbl.alignment = TextAnchor.MiddleCenter;
            var row = PHUI.Img(cardBg.transform, "OdulSatiri", PHArt.Get("ui_plaque", 56f), Color.white, true);
            PHUI.Place(row.rectTransform, new Vector2(0.5f, 1), new Vector2(0, rowY), new Vector2(400, 136));
            var sg = PHUI.Icon(row.transform, "coin", new Vector2(96, 96), Color.white);
            PHUI.Place(sg.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-92, 4), new Vector2(96, 96));
            rewardIcon = sg.rectTransform;
            rewardText = PHUI.Txt(row.transform, "+0", 60, PHColors.Cream, true, TextAnchor.MiddleLeft);
            PHUI.Place(rewardText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(56, 4), new Vector2(200, 90));
            var rto = rewardText.gameObject.AddComponent<Shadow>();
            rto.effectColor = new Color(0, 0, 0, 0.55f); rto.effectDistance = new Vector2(0, -3);
        }

        // jeton + sayi birlikte kutunun ortasinda durur (sayi kac haneli olursa olsun)
        protected void OrtalaOdul(int total)
        {
            if (rewardText == null || rewardIcon == null) return;
            var rt = rewardText.rectTransform; string eski = rewardText.text;
            rewardText.text = "+" + total; float w = Mathf.Min(rewardText.preferredWidth, rt.sizeDelta.x), ik = rewardIcon.sizeDelta.x, sol = -(ik + w) * 0.5f; rewardText.text = eski;
            rewardIcon.anchoredPosition = new Vector2(sol + ik * 0.5f, rewardIcon.anchoredPosition.y);
            rt.anchoredPosition = new Vector2(sol + ik + rt.sizeDelta.x * 0.5f, rt.anchoredPosition.y);
        }

        protected IEnumerator CountUp(int total)
        {
            OrtalaOdul(total);
            yield return PHTime.Wait(0.35f);
            int last = 0;
            yield return PHAnim.Run(0.6f, t =>
            {
                int v = Mathf.RoundToInt(total * PHAnim.OutCubic(t));
                if (v != last && v % 3 == 0) PHAudio.Coin();
                last = v;
                rewardText.text = "+" + v;
            });
            StartCoroutine(PHAnim.Punch(rewardText.transform.parent, 0.12f, 0.3f));
        }

        // seker ikonlari sayaca ucar
        protected IEnumerator FlyCoins(Action done)
        {
            var target = PHApp.I.Hud.CoinTarget;
            int n = 8;
            for (int i = 0; i < n; i++)
            {
                var c = PHUI.Icon(PHApp.I.ModalRoot, "coin", new Vector2(80, 80), Color.white);
                c.transform.position = rewardIcon.position;
                PHApp.I.StartCoroutine(Fly(c.rectTransform, target, i == n - 1));
                yield return PHTime.Wait(0.04f);
            }
            PHApp.I.Hud.AnimateCoinsTo(PHSave.coins, 0.4f);
            yield return PHTime.Wait(0.25f);
            done?.Invoke();
        }

        static IEnumerator Fly(RectTransform c, RectTransform target, bool last)
        {
            Vector3 a = c.position;
            Vector3 mid = Vector3.Lerp(a, target.position, 0.5f) + new Vector3(UnityEngine.Random.Range(-220f, 220f), UnityEngine.Random.Range(60f, 220f), 0) * (Screen.height / 1920f);
            yield return PHAnim.Run(0.55f, t =>
            {
                float e = PHAnim.InCubic(t) * 0.6f + t * 0.4f;
                Vector3 p1 = Vector3.Lerp(a, mid, e);
                Vector3 p2 = Vector3.Lerp(mid, target.position, e);
                c.position = Vector3.Lerp(p1, p2, e);
                c.localScale = Vector3.one * Mathf.Lerp(1.1f, 0.6f, t);
            });
            Destroy(c.gameObject);
            PHApp.I.Hud.PunchCoins();
        }
    }

    // 50 / 100 / 150. bolum kutlamasi: hediye seker + konfeti; 150'de Usta modu duyurusu
    public class PHMilestone : PHWin
    {
        public static void Show(int n, Action onDone)
        {
            var m = Spawn<PHMilestone>("KilometreTasi");
            m.Build(n, onDone);
        }

        void Build(int n, Action onDone)
        {
            int reward = PHApp.MileReward(n);
            PHSave.coins += reward;
            PHSave.milestones |= PHApp.MileBit(n);
            PHSave.Save();
            BuildBase(new Vector2(860, n >= 150 ? 980 : 900), false);
            Badge(PHColors.TeaDark, PHArt.Icon("trophy"), 130, PHColors.Gold);
            var title = PHUI.Fit(Title(PHLoc2.T("mile.t" + n), -178, 60), 34);
            PHUI.Ribbon(cardBg.transform, title);
            Body(PHLoc2.T("mile.b" + n), -270, n >= 150 ? 180 : 110, 32).alignment = TextAnchor.UpperCenter;
            float y0 = n >= 150 ? -460 : -390;
            var row = PHUI.Img(cardBg.transform, "OdulSatiri", PHArt.Pill, PHColors.CreamDark);
            PHUI.Place(row.rectTransform, new Vector2(0.5f, 1), new Vector2(0, y0 - 60), new Vector2(360, 120));
            var sg = PHUI.Icon(row.transform, "coin", new Vector2(96, 96), Color.white);
            PHUI.Place(sg.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-82, 2), new Vector2(96, 96));
            rewardIcon = sg.rectTransform;
            rewardText = PHUI.Txt(row.transform, "+0", 60, PHColors.Ink, true, TextAnchor.MiddleLeft);
            PHUI.Place(rewardText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(64, 2), new Vector2(190, 90));
            StartCoroutine(CountUp(reward));
            PHAudio.Win();
            PHHaptics.Play(PHHaptics.Kind.Success);
            var b = PHApp.I.Board;
            PHFx.I.Confetti(new Vector3(0, b.ViewTop - b.ViewH * 0.95f, 0), b.ViewW, 140);
            Button btn = null;
            btn = MainButton(PHLoc.T("mile.take"), PHColors.Green, PHColors.Cream, 90, 560, () =>
            {
                btn.interactable = false;
                StartCoroutine(FlyCoins(() => Close(onDone)));
            });
        }
    }

    // Gunun cayi: seri gostergesi (7 bardak). Dolu olanlar cay kirmizisi, 7. gun altin.
    public static class PHStreakRow
    {
        public const int Slots = 7;

        // returns: son dolan yuva (yoksa null)
        public static RectTransform Build(Transform parent, float y, int streak)
        {
            var row = PHUI.Rect(parent, "Seri");
            PHUI.Place(row, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(Slots * 100, 96));
            int filled = streak <= 0 ? 0 : ((streak - 1) % Slots) + 1;
            RectTransform last = null;
            for (int i = 0; i < Slots; i++)
            {
                bool on = i < filled;
                bool gold = i == Slots - 1;
                var c = PHUI.Img(row, "Gun" + (i + 1), PHArt.Circle, on ? (gold ? PHColors.Gold : PHColors.Tea) : PHColors.CreamDark);
                PHUI.Place(c.rectTransform, new Vector2(0.5f, 0.5f), new Vector2((i - (Slots - 1) * 0.5f) * 100, 0), new Vector2(84, 84));
                var ic = PHUI.Icon(c.transform, "sponge", new Vector2(56, 56), on ? PHColors.Cream : PHColors.A(PHColors.InkSoft, 0.35f));
                ic.rectTransform.anchoredPosition = new Vector2(0, 2);
                if (on && gold) PHUI.Img(c.transform, "Halka", PHArt.Ring, PHColors.GoldDark).rectTransform.sizeDelta = new Vector2(84, 84);
                if (on) last = c.rectTransform;
            }
            return last;
        }

        // son kazanilan gunu vurgula: buyuyerek gelir, arkasinda altin isik
        public static IEnumerator Celebrate(RectTransform slot, float delay)
        {
            if (slot == null) yield break;
            slot.localScale = Vector3.zero;
            var glow = PHUI.Img(slot.parent, "Isik", PHArt.Get("fx_glow"), new Color(1f, 0.8f, 0.4f, 0f));
            glow.rectTransform.anchoredPosition = slot.anchoredPosition;
            glow.rectTransform.sizeDelta = new Vector2(220, 220);
            glow.transform.SetSiblingIndex(slot.GetSiblingIndex());
            yield return PHTime.Wait(delay);
            PHAudio.Play("sfx_found", 0.7f, 0f, 1.2f);
            PHHaptics.Play(PHHaptics.Kind.Light);
            yield return PHAnim.Run(0.45f, t =>
            {
                if (slot == null) return;
                slot.localScale = Vector3.one * PHAnim.OutBack(t, 2.4f);
                if (glow) glow.color = new Color(1f, 0.8f, 0.4f, Mathf.Sin(t * Mathf.PI) * 0.9f);
            });
            if (glow) UnityEngine.Object.Destroy(glow.gameObject);
        }
    }

    // Ana sayfadan acilan "Gunun Cayi" karti: seri, odul, Demle (ya da yeni caya kalan sure)
    public class PHDailyCard : PHModal
    {
        Text countdown;

        public static void Show()
        {
            var m = Spawn<PHDailyCard>("GununCayi");
            m.Build();
        }

        void Build()
        {
            BuildBase(new Vector2(860, 960), true);
            // v1.2: Caycı Usta gunun cayini sunar
            var usta = PHUsta.Portrait(cardBg.transform, PHSave.DailyDoneToday ? PHUsta.Mood.Smile : PHUsta.Mood.Talk, 240);
            PHUI.Place(usta, new Vector2(0.5f, 1), new Vector2(0, 10), new Vector2(240, 240));
            StartCoroutine(PHAnim.Pop(usta, 0.5f, 0.3f));

            var close = PHUI.RoundButton(cardBg.transform, "Kapat", "close", 92, PHColors.CreamDark, PHColors.Ink, () => Close());
            PHUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-70, -70), new Vector2(92, 92));

            Title(PHLoc.T("daily.title"), -170, 62);
            Body(PHLoc.Date(DateTime.Now), -222, 50, 34).alignment = TextAnchor.MiddleCenter;
            var say = Body("\u201C" + PHLoc.T(PHSave.DailyDoneToday ? "usta.dailyDone" : "usta.daily") + "\u201D", -290, 110, 32);
            say.alignment = TextAnchor.UpperCenter;

            int streak = PHSave.DailyStreakNow, kayip = PHSave.LostStreak;
            PHStreakRow.Build(cardBg.transform, -470, kayip > 0 ? kayip : streak);
            string st = kayip > 0 ? PHLoc.F("daily.lost", kayip) : streak > 0 ? PHLoc.F("daily.streak", streak) : PHLoc.T("daily.streak0");
            if (PHSave.dailyBest > 1 && kayip <= 0) st += "   ·   " + PHLoc.F("daily.best", PHSave.dailyBest);
            var stt = PHUI.Fit(Body(st, -540, 50, 32), 20);
            stt.alignment = TextAnchor.MiddleCenter;
            stt.color = PHColors.Ink;

            // odul: 25 + seri bonusu (yarin/bugun kazanilacak)
            bool done = PHSave.DailyDoneToday;
            int bonus = PHApp.DailyBonus(streak + 1);          // bir sonraki demlemenin bonusu
            var row = PHUI.Img(cardBg.transform, "Odul", PHArt.Pill, PHColors.CreamDark);
            PHUI.Place(row.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -650), new Vector2(540, 104));
            var lbl = PHUI.Txt(row.transform, PHLoc.T("daily.reward"), 32, PHColors.InkSoft, true);
            var sg = PHUI.Icon(row.transform, "coin", new Vector2(76, 76), Color.white);
            var val = PHUI.Txt(row.transform, PHApp.DailyBase + (bonus > 0 ? "  +" + bonus : ""), 46, PHColors.Ink, true);
            // "Odul  [seker] 25 +5" tek grup halinde ortada
            PHUI.CenterRow(sg, val, 10);
            lbl.horizontalOverflow = HorizontalWrapMode.Overflow;
            float lw = Mathf.Min(lbl.preferredWidth, 170);
            if (lbl.preferredWidth > 170) lbl.fontSize = Mathf.FloorToInt(lbl.fontSize * 170f / lbl.preferredWidth);
            float shift = (lw + 18) / 2f;
            sg.rectTransform.anchoredPosition += new Vector2(shift, 0);
            val.rectTransform.anchoredPosition += new Vector2(shift, 0);
            PHUI.Place(lbl.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(sg.rectTransform.anchoredPosition.x - 38 - 18 - lw / 2f, 2), new Vector2(lw + 6, 60));

            // kopmak uzere olan seri: kisa reklamla kurtar (reklam yoksa dugme cikmaz)
            if (!done && kayip > 0 && PHAds.RewardedReady)
            {
                card.sizeDelta += new Vector2(0, 150);
                var kb = MainButton("", PHColors.Gold, PHColors.Ink, 240, 560, () => PHAds.ShowRewarded(ok => { if (!ok) return; PHSave.SaveStreak(); PHOlay.Gonder("streak_saved", "days", PHSave.dailyStreak); PHApp.I.RefreshHome(); Close(() => Show()); }, "streak"));
                PHConfirm.AdLabel(kb.transform.Find("Yuz"), PHLoc.T("daily.save"));
            }
            if (!done)
            {
                MainButton(PHLoc.T("daily.play"), PHColors.Green, PHColors.Cream, 90, 560, () => Close(() => PHApp.I.PlayDaily()));
            }
            else
            {
                var b = MainButton("", PHColors.CreamDark, PHColors.InkSoft, 90, 600, () => PHAudio.Error());
                var face = b.transform.Find("Yuz");
                var ck = PHUI.Icon(face, "check", new Vector2(56, 56), PHColors.GreenDark);
                PHUI.Place(ck.rectTransform, new Vector2(0, 0.5f), new Vector2(70, 6), new Vector2(56, 56));
                countdown = PHUI.Txt(face, "", 40, PHColors.Ink, true);
                PHUI.Stretch(countdown.rectTransform, 90, 12, 24, 0);
                UpdateCountdown();
            }
        }

        float tick;
        void Update()
        {
            if (countdown == null) return;
            tick -= PHTime.Dt;
            if (tick <= 0f) { tick = 0.5f; UpdateCountdown(); }
        }

        void UpdateCountdown()
        {
            var left = DateTime.Now.Date.AddDays(1) - DateTime.Now;
            if (left.TotalSeconds < 0) left = TimeSpan.Zero;
            countdown.text = PHLoc.F("daily.next", string.Format("{0:00}:{1:00}:{2:00}", (int)left.TotalHours, left.Minutes, left.Seconds));
        }
    }

    // Gunun cayi kazanma penceresi
    public class PHDailyWin : PHWin
    {
        public static void Show(int baseReward, int bonus, int streak, Action onNext)
        {
            var m = Spawn<PHDailyWin>("GununCayiKazandin");
            m.Build(baseReward, bonus, streak, onNext);
        }

        void Build(int baseReward, int bonus, int streak, Action onNext)
        {
            BuildBase(new Vector2(860, 940), false);
            var usta = PHUsta.Portrait(cardBg.transform, PHUsta.Mood.Proud, 240);
            PHUI.Place(usta, new Vector2(0.5f, 1), new Vector2(0, 10), new Vector2(240, 240));
            StartCoroutine(PHAnim.Pop(usta, 0.5f, 0.3f));
            var title = PHUI.Fit(Title(PHLoc.T("daily.win"), -170, 58), 34);
            title.color = PHColors.TeaDark;
            Body(PHLoc.Date(DateTime.Now), -222, 50, 34).alignment = TextAnchor.MiddleCenter;

            RewardRow(-310, -420);
            if (bonus > 0)
            {
                var b = Body(PHLoc.F("daily.bonus", bonus), -500, 46, 32);
                b.alignment = TextAnchor.MiddleCenter;
                b.color = PHColors.GreenDark;
            }
            var last = PHStreakRow.Build(cardBg.transform, -620, streak);
            var stt = Body(PHLoc.F("daily.streak", streak), -690, 50, 34);
            stt.alignment = TextAnchor.MiddleCenter;
            stt.color = PHColors.Ink;
            StartCoroutine(PHStreakRow.Celebrate(last, 1.1f));

            Button next = null;
            next = MainButton(PHLoc.T("win.continue"), PHColors.Green, PHColors.Cream, 90, 450, () =>
            {
                next.interactable = false;
                StartCoroutine(FlyCoins(() => Close(onNext)));
            });
            ((RectTransform)next.transform).anchoredPosition = new Vector2(-105, 90);

            // v1.2: Gunun Cayi sonucunu paylas (ekran goruntusu + kisa metin)
            var bd = PHApp.I.Board;
            int stars = PHLevels.StarsFor(bd.WaterFrac, false);
            string text = PHShare.DailyText(stars, bd.Strokes, streak);
            var share = PHUI.Btn(cardBg.transform, "Paylas", new Vector2(240, 128), PHColors.CreamDark, null);
            PHUI.Place((RectTransform)share.transform, new Vector2(0.5f, 0), new Vector2(270, 90), new Vector2(240, 128));
            var sf = share.transform.Find("Yuz");
            var sic = PHUI.Icon(sf, "share", new Vector2(54, 54), PHColors.TeaDark);
            PHUI.Place(sic.rectTransform, new Vector2(0, 0.5f), new Vector2(50, 8), new Vector2(50, 50));
            var stx = PHUI.Txt(sf, PHLoc.T("share.btn"), 34, PHColors.TeaDark, true, TextAnchor.MiddleLeft);
            PHUI.Place(stx.rectTransform, new Vector2(0, 0.5f), new Vector2(86, 8), new Vector2(140, 56), new Vector2(0, 0.5f));
            stx.resizeTextForBestFit = true; stx.resizeTextMinSize = 22; stx.resizeTextMaxSize = 34;
            share.onClick.AddListener(() => PHApp.I.StartCoroutine(PHShare.ShareScreen(text)));
            StartCoroutine(CountUp(baseReward + bonus));
            AdDouble(-420, baseReward + bonus);
        }
    }

    // Ayarlar
    public class PHSettings : PHModal
    {
        bool fromGame;

        public static void Show(bool fromGame)
        {
            var m = Spawn<PHSettings>("Ayarlar");
            m.fromGame = fromGame;
            m.Build();
        }

        RectTransform rows;     // kaydirilabilir satir listesi

        void Build()
        {
            float h = fromGame ? 1500 : 1350;
            // uzun ekranli telefonlarda tum satirlar kaydirmadan sigsin
            float refH = Screen.width > 0 && (float)Screen.width / Screen.height <= 0.6f ? 1080f * Screen.height / Screen.width : 1920f;
            h += Mathf.Clamp(refH - 300 - h, 0, 260);
            BuildBase(new Vector2(880, h), true);
            Title(PHLoc.T("set.title"), -80, 60);
            var close = PHUI.RoundButton(cardBg.transform, "Kapat", "close", 92, PHColors.CreamDark, PHColors.Ink, () => Close());
            PHUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-70, -70), new Vector2(92, 92));

            // alt sabit alan: (oyundaysa) ana sayfa, sifirla, surum
            float bottom = fromGame ? 330 : 180;
            var view = PHUI.Img(cardBg.transform, "Gorunum", PHArt.Px, new Color(0, 0, 0, 0), true);
            var vrt = view.rectTransform;
            vrt.anchorMin = Vector2.zero; vrt.anchorMax = Vector2.one;
            vrt.offsetMin = new Vector2(0, bottom); vrt.offsetMax = new Vector2(0, -150);
            view.gameObject.AddComponent<RectMask2D>();
            rows = PHUI.Rect(vrt, "Satirlar");
            rows.anchorMin = new Vector2(0, 1); rows.anchorMax = new Vector2(1, 1);
            rows.pivot = new Vector2(0.5f, 1);
            rows.anchoredPosition = Vector2.zero;
            var sr = view.gameObject.AddComponent<ScrollRect>();
            sr.content = rows; sr.viewport = vrt; sr.horizontal = false;
            sr.movementType = ScrollRect.MovementType.Elastic; sr.scrollSensitivity = 30;

            const float step = 120;
            float y = -60;
            Toggle(PHLoc.T("set.sfx"), "sound_on", y, () => PHSave.sfx, v => { PHSave.sfx = v; });
            y -= step;
            Toggle(PHLoc.T("set.music"), "music", y, () => PHSave.music, v => { PHSave.music = v; PHAudio.ApplyAmbience(); });
            y -= step;
            Toggle(PHLoc.T("set.haptics"), "vibrate", y, () => PHSave.haptics, v => { PHSave.haptics = v; if (v) PHHaptics.Play(PHHaptics.Kind.Medium); });
            y -= step;
            Toggle(PHLoc.T("set.motion"), "motion", y, () => PHSave.reduceMotion, v => { PHSave.reduceMotion = v; });
            y -= step;
            Toggle(PHLoc.T("set.big"), "book", y, () => PHSave.big, v => { PHSave.big = v; PHSave.Save(); PHBuyuk.Yenile(); PHApp.I.OnLanguageChanged(); Close(() => Show(fromGame)); });
            y -= step;
            Toggle(PHLoc.T("set.remind"), "daily", y, () => PHSave.remind, v => { PHSave.remind = v; PHPush.OnSettingChanged(v); });
            y -= step;
            Row(PHLoc.T("set.lang"), "globe", y, PHLoc.T("set.langName"), () =>
            {
                Close(() => PHDilPanel.Show(fromGame));
            });
            y -= step;
            Row(PHLoc.T("set.stats"), "stats", y, "›", () => Close(() => PHStatsPanel.Show()));
            y -= step;
            if (PHGameCenter.Supported)
            {
                Row(PHLoc.T("set.gc"), "trophy", y, "›", () => PHGameCenter.Show(0));
                y -= step;
            }
            Row(PHLoc.T("set.howto"), "question", y, "›", () => Close(() => PHHowTo.Show()));
            y -= step;
            // v1.3: reklamlar ve satin alma
            // v2.0: satin almalar (reklamsiz, geri yukleme, paketler) Carsi'da toplandi
            Row(PHLoc2.T("shop.title"), "shop", y, "›", () => Close(() => PHShop.Show()));
            y -= step;
            if (PHAds.PrivacyOptionsRequired)
            {
                Row(PHLoc.T("set.adPrivacy"), "eye", y, "›", () => PHAds.ShowPrivacyOptions());
                y -= step;
            }
            Row(PHLoc.T("set.privacy"), "lock", y, "›", () => Application.OpenURL(PHApp.PrivacyUrl));
            y -= 70;
            rows.sizeDelta = new Vector2(0, -y);

            float by = -(h - bottom) - 20;
            if (fromGame)
            {
                var home = PHUI.Btn(cardBg.transform, "AnaSayfa", new Vector2(560, 120), PHColors.Tea, () => Close(() => PHApp.I.ShowHome()));
                PHUI.Place((RectTransform)home.transform, new Vector2(0.5f, 1), new Vector2(0, by - 60), new Vector2(560, 120));
                PHUI.Label(home, PHLoc.T("set.home"), 42, PHColors.Cream);
                by -= 150;
            }

            var reset = PHUI.Btn(cardBg.transform, "Sifirla", new Vector2(520, 76), new Color(0, 0, 0, 0), ConfirmReset, null, false);
            PHUI.Place((RectTransform)reset.transform, new Vector2(0.5f, 1), new Vector2(0, by - 40), new Vector2(520, 76));
            PHUI.Label(reset, PHLoc.T("set.reset"), 30, PHColors.TeaDark, false);

            var ver = PHUI.Txt(cardBg.transform, PHLoc.F("set.version", Application.version), 26, PHColors.InkSoft);
            PHUI.Place(ver.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 64), new Vector2(700, 40));
        }

        RectTransform RowBase(string label, string icon, float y, float labelW = 330)
        {
            var row = PHUI.Img(rows, "Satir", PHArt.Round, PHColors.A(PHColors.CreamDark, 0.6f));
            PHUI.Place(row.rectTransform, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(760, 110));
            var ic = PHUI.Icon(row.transform, icon, new Vector2(58, 58), PHColors.InkSoft);
            PHUI.Place(ic.rectTransform, new Vector2(0, 0.5f), new Vector2(60, 0), new Vector2(58, 58));
            var t = PHUI.Txt(row.transform, label, 36, PHColors.Ink, true, TextAnchor.MiddleLeft);
            PHUI.Place(t.rectTransform, new Vector2(0, 0.5f), new Vector2(110, 2), new Vector2(labelW, 70), new Vector2(0, 0.5f));
            // uzun etiket (DE/AZ): tek satirda kalsin, gerekirse yazi kuculsun
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            float pw = t.preferredWidth;
            if (pw > labelW) t.fontSize = Mathf.Max(20, Mathf.FloorToInt(t.fontSize * labelW / pw));   // buyuk yazi acikken de ayni kutu
            return row.rectTransform;
        }

        void Toggle(string label, string icon, float y, Func<bool> get, Action<bool> set)
        {
            var row = RowBase(label, icon, y);
            Image track = null, knob = null;
            Text state = null;
            Button b = null;
            b = PHUI.Btn(row, "Anahtar", new Vector2(150, 76), PHColors.Green, () =>
            {
                bool v = !get();
                set(v);
                PHSave.Save();
                Apply(v, track, knob, state, true);
            }, null, false);
            PHUI.Place((RectTransform)b.transform, new Vector2(1, 0.5f), new Vector2(-100, 0), new Vector2(150, 76));
            track = b.transform.Find("Yuz").GetComponent<Image>();
            knob = PHUI.Img(track.transform, "Topuz", PHArt.Circle, Color.white);
            knob.rectTransform.sizeDelta = new Vector2(62, 62);
            state = PHUI.Txt(row, "", 26, PHColors.InkSoft, true, TextAnchor.MiddleRight);
            PHUI.Place(state.rectTransform, new Vector2(1, 0.5f), new Vector2(-190, 0), new Vector2(120, 50), new Vector2(1, 0.5f));
            Apply(get(), track, knob, state, false);
        }

        void Apply(bool v, Image track, Image knob, Text state, bool animate)
        {
            track.color = v ? PHColors.Green : new Color(0.58f, 0.70f, 0.74f);
            state.text = PHLoc.T(v ? "set.on" : "set.off");
            float to = v ? 37 : -37;
            if (!animate) { knob.rectTransform.anchoredPosition = new Vector2(to, 0); return; }
            float from = knob.rectTransform.anchoredPosition.x;
            StartCoroutine(PHAnim.Run(0.18f, t => knob.rectTransform.anchoredPosition = new Vector2(Mathf.LerpUnclamped(from, to, PHAnim.OutBack(t)), 0)));
        }

        void Row(string label, string icon, float y, string value, Action onClick)
        {
            var row = RowBase(label, icon, y, 270);
            var b = PHUI.Btn(row, "Deger", new Vector2(230, 76), PHColors.Cream, onClick, null, false);
            PHUI.Place((RectTransform)b.transform, new Vector2(1, 0.5f), new Vector2(-140, 0), new Vector2(230, 76));
            PHUI.Label(b, value, value.Length <= 2 ? 52 : value.Length > 10 ? 26 : 32, PHColors.Ink);
        }

        void ConfirmReset()
        {
            Close(() => PHAsk.Show(PHLoc.T("set.reset"), PHLoc.T("set.resetQ"), PHLoc.T("set.resetYes"), () => PHApp.I.ResetProgress()));
        }
    }

    // Evet/hayir sorusu
    public class PHAsk : PHModal
    {
        public static void Show(string title, string body, string yes, Action onYes, bool info = false)
        {
            var m = Spawn<PHAsk>("Soru");
            m.BuildBase(new Vector2(820, info ? 560 : 620), true);
            m.Title(title, -90);
            m.Body(body, -150, 200, 34).alignment = TextAnchor.UpperCenter;
            m.MainButton(yes, PHColors.Tea, PHColors.Cream, info ? 120 : 190, 560, () => m.Close(onYes));
            if (info) return;                                    // v2.0: bilgi karti (vazgec yok)
            var cancel = PHUI.Btn(m.cardBg.transform, "Vazgec", new Vector2(360, 80), new Color(0, 0, 0, 0), () => m.Close(), null, false);
            PHUI.Place((RectTransform)cancel.transform, new Vector2(0.5f, 0), new Vector2(0, 80), new Vector2(360, 80));
            PHUI.Label(cancel, PHLoc.T("buy.cancel"), 36, PHColors.InkSoft, false);
        }
    }

    // Yeni mekanik tanitimi (Pamuk anlatir): engel gorseli -> dogru alet(ler) -> temiz. kind = Mech.* ; Basic = ilk bolum, Water = su deposu
    public class PHIntroCard : PHModal
    {
        public const int Basic = 100, Water = 101;

        public static string Key(int kind) => kind == Basic ? "intro.basic" : kind == Water ? "intro.water" : "intro.m" + kind;

        public static void Show(int kind, Action done)
        {
            var m = Spawn<PHIntroCard>("Tanitim");
            m.BuildBase(new Vector2(860, 900), false);
            m.Title(PHLoc2.T(Key(kind) + ".t"), -90, 60);
            var pam = PHUsta.Portrait(m.cardBg.transform, PHUsta.Mood.Talk, 140);
            PHUI.Place(pam, new Vector2(0, 1), new Vector2(36, 6), new Vector2(140, 140));
            var stage = PHUI.Rect(m.cardBg.transform, "Gorsel");
            PHUI.Place(stage, new Vector2(0.5f, 1), new Vector2(0, -290), new Vector2(720, 230));
            BuildStage(stage, kind);
            m.Body(PHLoc2.T(Key(kind) + ".b"), -440, 240, 34).alignment = TextAnchor.UpperCenter;
            m.MainButton(PHLoc.T("intro.ok"), PHColors.Green, PHColors.Cream, 80, 520, () => m.Close(done));
        }

        // engel/kir ornegi (kucuk hali parcasi uzerinde) + ok + alet ikonlari
        public static string ObstacleSprite(int kind) => kind switch
        {
            Mech.Dust => "Obj/ob_sand", Mech.Mud => "Obj/ob_sand", Mech.Coffee => "Obj/ob_paint_red", Mech.Hair => "Obj/ob_hair_white",
            Mech.Gum => "Obj/ob_gum_green", Mech.Stubborn => "Obj/ob_paint_red", Mech.Stone => "Obj/ob_stones", Mech.Item => "Obj/it_ring",
            Mech.Mold => "Obj/ob_mold", Mech.Knot => "Obj/ob_knot", Mech.Paint => "Obj/ob_paint_blue", _ => "Obj/ob_sand",
        };

        public static string[] ToolsOf(int kind) => kind switch
        {
            Mech.Dust => new[] { "brush" }, Mech.Mud => new[] { "hose", "brush" }, Mech.Coffee => new[] { "spray" }, Mech.Hair => new[] { "roller" },
            Mech.Gum => new[] { "scraper" }, Mech.Stubborn => new[] { "spray" }, Mech.Stone => new[] { "brush" }, Mech.Item => new[] { "brush" },
            Mech.Mold => new[] { "steam" }, Mech.Knot => new[] { "comb" }, Mech.Paint => new[] { "spray", "brush" }, Mech.Tear => new[] { "needle" },
            _ => new[] { "brush" },
        };

        public static void BuildStage(RectTransform stage, int kind)
        {
            if (kind == Water)
            {
                var tank = PHUI.Icon(stage, "tank", new Vector2(190, 190), Color.white);
                tank.rectTransform.anchoredPosition = new Vector2(-150, 0);
                tank.gameObject.AddComponent<PHBob>();
                Arrow(stage, 20);
                var st = PHUI.Icon(stage, "star", new Vector2(150, 150), Color.white);
                st.rectTransform.anchoredPosition = new Vector2(170, 0);
                return;
            }
            // sol: hali parcasi + kir
            var patch = PHUI.Img(stage, "Hali", PHArt.Get("Carpets/hali_usak"), Color.white);
            patch.preserveAspect = true;
            PHUI.Place(patch.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-220, 0), new Vector2(190, 230));
            if (kind != Basic && kind != Mech.Dust && kind != Mech.Tear)
            {
                var ob = PHUI.Img(patch.transform, "Kir", PHArt.Get(ObstacleSprite(kind)), Color.white);
                ob.preserveAspect = true;
                PHUI.Place(ob.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(150, 150));
                ob.gameObject.AddComponent<PHBob>();
            }
            else
            {
                var dust = PHUI.Img(patch.transform, "Toz", PHArt.Circle, new Color(0.62f, 0.54f, 0.42f, kind == Mech.Tear ? 0f : 0.78f));
                PHUI.Place(dust.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(150, 150));
                if (kind == Mech.Tear)
                {
                    var tear = PHUI.Img(patch.transform, "Yirtik", PHArt.Px, new Color(0.05f, 0.14f, 0.19f, 0.95f));
                    PHUI.Place(tear.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(130, 14));
                    tear.rectTransform.localRotation = Quaternion.Euler(0, 0, 25);
                }
            }
            Arrow(stage, -95);
            var tools = ToolsOf(kind == Basic ? Mech.Dust : kind);
            float x0 = tools.Length == 1 ? 40 : -10;
            for (int i = 0; i < tools.Length; i++)
            {
                var ring = PHUI.Img(stage, "Alet", PHArt.Circle, PHColors.Cream);
                PHUI.Place(ring.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(x0 + i * 110, 0), new Vector2(118, 118));
                PHUI.GoldRing(ring.transform);
                var ic = PHUI.Icon(ring.transform, tools[i], new Vector2(92, 92), Color.white);
                ic.rectTransform.anchoredPosition = Vector2.zero;
                if (i == 0) ring.gameObject.AddComponent<PHBob>();
            }
            Arrow(stage, tools.Length == 1 ? 140 : 190);
            var clean = PHUI.Img(stage, "Temiz", PHArt.Get("Carpets/hali_usak"), Color.white);
            clean.preserveAspect = true;
            PHUI.Place(clean.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(tools.Length == 1 ? 250 : 290, 0), new Vector2(150, 190));
            var ck = PHUI.Img(clean.transform, "Onay", PHArt.Circle, PHColors.Green);
            PHUI.Place(ck.rectTransform, new Vector2(1, 1), new Vector2(-10, -10), new Vector2(56, 56));
            var cki = PHUI.Icon(ck.transform, "check", new Vector2(38, 38), PHColors.Cream);
            cki.rectTransform.anchoredPosition = Vector2.zero;
        }

        static void Arrow(RectTransform stage, float x)
        {
            var arrow = PHUI.Icon(stage, "play", new Vector2(56, 56), PHColors.InkSoft);
            arrow.rectTransform.anchoredPosition = new Vector2(x, 0);
        }
    }

    // 2.1.1 Hikayeli hali: musteri, kirli halisi ve kisa hikayesi (bolum basinda)
    public class PHStoryCard : PHModal
    {
        public static void Show(LevelDef d, Action done)
        {
            var m = Spawn<PHStoryCard>("HikayeKarti");
            m.Build(d, done);
            PHAudio.Play("sfx_door", 0.75f, 0f);
        }

        // kir ornekleri halinin ustunde: konum (hali boyuna oran), buyukluk
        static readonly Vector3[] Yer = { new Vector3(-0.22f, 0.25f, 132), new Vector3(0.22f, 0.06f, 126), new Vector3(-0.2f, -0.2f, 120), new Vector3(0.2f, -0.31f, 116), new Vector3(0.24f, 0.33f, 96) };

        void Build(LevelDef d, Action done)
        {
            int k = d.story;
            BuildBase(new Vector2(880, 1130), false);
            var t = Title(PHLoc.T("story." + k + ".t"), -96, 50);
            PHUI.Ribbon(cardBg.transform, t, true);
            // sol: kirli hali
            const float W = 330, H = 412;
            var sh = PHUI.Img(cardBg.transform, "Golge", PHArt.Shadow, new Color(0, 0, 0, 0.35f));
            PHUI.Place(sh.rectTransform, new Vector2(0.5f, 1), new Vector2(-196, -402), new Vector2(W + 50, H + 50));
            var rug = PHUI.Img(cardBg.transform, "Hali", PHArt.Get("Carpets/" + PHCarpetArt.Name(d.carpet)), new Color(0.80f, 0.76f, 0.70f));
            rug.preserveAspect = true;
            PHUI.Place(rug.rectTransform, new Vector2(0.5f, 1), new Vector2(-196, -394), new Vector2(W, H));
            var mix = PHStory.Mix[k];
            for (int i = 0; i < mix.Length && i < Yer.Length; i++)
            {
                var y = Yer[i];
                if (mix[i] == Mech.Tear)
                {
                    var tear = PHUI.Img(rug.transform, "Yirtik", PHArt.Px, new Color(0.10f, 0.08f, 0.08f, 0.92f));
                    PHUI.Place(tear.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(y.x * W, y.y * H), new Vector2(130, 12));
                    tear.rectTransform.localRotation = Quaternion.Euler(0, 0, 28);
                    continue;
                }
                var ob = PHUI.Img(rug.transform, "Kir", PHArt.Get(PHIntroCard.ObstacleSprite(mix[i])), Color.white);
                ob.preserveAspect = true;
                PHUI.Place(ob.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(y.x * W, y.y * H), new Vector2(y.z, y.z));
            }
            // sag: musteri
            var face = PHUI.Img(cardBg.transform, "Portre", PHArt.Circle, PHColors.CreamDark);
            PHUI.Place(face.rectTransform, new Vector2(0.5f, 1), new Vector2(196, -384), new Vector2(286, 286));
            face.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            var img = PHUI.Img(face.transform, "Musteri", PHArt.Get(PHStory.Image(k)), Color.white);
            img.preserveAspect = true;
            PHUI.Place(img.rectTransform, new Vector2(0.5f, 0), new Vector2(0, -5), new Vector2(302, 302), new Vector2(0.5f, 0));
            var ring = PHUI.Img(cardBg.transform, "Halka", PHArt.Get("portrait_ring"), Color.white);
            ring.preserveAspect = true;
            PHUI.Place(ring.rectTransform, new Vector2(0.5f, 1), new Vector2(196, -384), new Vector2(374, 374));
            if (!PHSave.reduceMotion) StartCoroutine(PHAnim.Pop(face.transform, 0.5f, 0.3f));
            // hikaye + bahsis
            var b = Body(PHLoc.T("story." + k + ".b"), -640, 170, 36);
            b.alignment = TextAnchor.MiddleCenter;
            PHUI.Fit(b, 26);
            var hap = PHUI.Img(cardBg.transform, "Odul", PHArt.Pill, PHColors.CreamDark);
            PHUI.Place(hap.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -872), new Vector2(250, 84));
            var c = PHUI.Icon(hap.transform, "coin", new Vector2(76, 76), Color.white);
            PHUI.Place(c.rectTransform, new Vector2(0, 0.5f), new Vector2(56, 2), new Vector2(76, 76));
            var amt = PHUI.Txt(hap.transform, "+" + PHApp.TierReward[1], 46, PHColors.Ink, true);
            PHUI.Stretch(amt.rectTransform, 92, 2, 22, 0);
            MainButton(PHLoc.T("home.play"), PHColors.Green, PHColors.Cream, 80, 520, () => Close(done));
        }
    }

    // Ayarlar -> "Nasil oynanir": temel + su + acilmis mekanikler sayfa sayfa
    public class PHHowTo : PHModal
    {
        int[] pages;
        int page;
        Text title, body;
        RectTransform stage;
        Image[] dots;
        CanvasGroup content;

        public static void Show()
        {
            var m = Spawn<PHHowTo>("NasilOynanir");
            m.Build();
        }

        void Build()
        {
            var l = new System.Collections.Generic.List<int> { PHIntroCard.Basic, PHIntroCard.Water };
            int unlocked = Mech.UnlockedCount(Mathf.Max(1, PHSave.level));
            for (int k = 1; k < unlocked; k++) l.Add(k);
            pages = l.ToArray();
            BuildBase(new Vector2(880, 1000), true);
            var close = PHUI.RoundButton(cardBg.transform, "Kapat", "close", 92, PHColors.CreamDark, PHColors.Ink, () => Close());
            PHUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-70, -70), new Vector2(92, 92));
            var head = Body(PHLoc.T("howto.title"), -56, 44, 30);
            head.alignment = TextAnchor.MiddleCenter;
            var holder = PHUI.Rect(cardBg.transform, "Icerik");
            PHUI.Stretch(holder);
            content = PHUI.Group(holder.gameObject);
            title = PHUI.Txt(holder, "", 56, PHColors.Ink, true);
            PHUI.Place(title.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -140), new Vector2(760, 80));
            PHUI.Fit(title, 34);
            stage = PHUI.Rect(holder, "Gorsel");
            PHUI.Place(stage, new Vector2(0.5f, 1), new Vector2(0, -330), new Vector2(720, 230));
            body = PHUI.Txt(holder, "", 34, PHColors.InkSoft);
            PHUI.Place(body.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -470), new Vector2(760, 240), new Vector2(0.5f, 1));
            body.alignment = TextAnchor.UpperCenter;

            var prev = PHUI.RoundButton(cardBg.transform, "Onceki", "play", 104, PHColors.Cream, PHColors.TeaDark, () => Go(-1));
            PHUI.Place((RectTransform)prev.transform, new Vector2(0.5f, 0), new Vector2(-330, 110), new Vector2(104, 104));
            prev.transform.Find("Yuz/Ikon").localScale = new Vector3(-1, 1, 1);
            var next = PHUI.RoundButton(cardBg.transform, "Sonraki", "play", 104, PHColors.Green, PHColors.Cream, () => Go(1));
            PHUI.Place((RectTransform)next.transform, new Vector2(0.5f, 0), new Vector2(330, 110), new Vector2(104, 104));
            dots = new Image[pages.Length];
            float gap = Mathf.Min(44, 480f / Mathf.Max(1, pages.Length));
            for (int i = 0; i < pages.Length; i++)
            {
                dots[i] = PHUI.Img(cardBg.transform, "Nokta", PHArt.Circle, PHColors.CreamDark);
                PHUI.Place(dots[i].rectTransform, new Vector2(0.5f, 0), new Vector2((i - (pages.Length - 1) * 0.5f) * gap, 110), new Vector2(22, 22));
            }
            Fill();
        }

        void Go(int d)
        {
            page = (page + d + pages.Length) % pages.Length;
            StopAllCoroutines();
            StartCoroutine(Swap(d));
        }

        IEnumerator Swap(int d)
        {
            yield return PHAnim.Run(0.12f, t => { content.alpha = 1f - t; ((RectTransform)content.transform).anchoredPosition = new Vector2(-60f * d * t, 0); });
            Fill();
            yield return PHAnim.Run(0.18f, t => { content.alpha = t; ((RectTransform)content.transform).anchoredPosition = new Vector2(60f * d * (1f - PHAnim.OutCubic(t)), 0); });
        }

        void Fill()
        {
            int kind = pages[page];
            title.text = PHLoc2.T(PHIntroCard.Key(kind) + ".t");
            body.text = PHLoc2.T(PHIntroCard.Key(kind) + ".b");
            foreach (Transform c in stage) Destroy(c.gameObject);
            PHIntroCard.BuildStage(stage, kind);
            for (int i = 0; i < dots.Length; i++)
            {
                dots[i].color = i == page ? PHColors.Tea : PHColors.CreamDark;
                dots[i].rectTransform.sizeDelta = i == page ? new Vector2(28, 28) : new Vector2(20, 20);
            }
        }
    }

    // hafif yukari asagi sallanma
    public class PHBob : MonoBehaviour
    {
        public float Amp = 10f, Speed = 2.2f;
        RectTransform rt;
        Vector2 basePos;
        void Start() { rt = (RectTransform)transform; basePos = rt.anchoredPosition; }
        void Update() { if (rt) rt.anchoredPosition = basePos + new Vector2(0, Mathf.Sin(PHTime.T * Speed) * Amp); }
    }
}
