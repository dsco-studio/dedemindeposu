using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PirilHali
{
    // v2.0 test: yazi tasmasi turu. Yalnizca WebGL adresinde "tasma=1" varsa (ya da editorde) calisir.
    // 4 dilde her ekrani acar, her Text'in sigdigi satir sayisini olcer, tasanlari konsola yazar:
    //   TASMA|dil|ekran|yol|satir/kapasite|punto|kutu|metin
    // Sonunda "TASMA_BITTI|adet" yazar. Oyuncu bu modu hic gormez.
    public static class PHDebugTour
    {
        // ekran turu (CI, Linux oyuncusu): -ekranTuru <klasor>  -> her dil/ekran icin PNG
        public static string ShotDir
        {
            get
            {
                var a = Environment.GetCommandLineArgs();
                for (int i = 0; i < a.Length - 1; i++) if (a[i] == "-ekranTuru") return a[i + 1];
                return null;
            }
        }

        public static bool Wanted
        {
            get
            {
#if UNITY_EDITOR
                return false;
#else
                if (ShotDir != null) return true;
                string u = Application.absoluteURL ?? "";
                return u.Contains("tasma=1");
#endif
            }
        }

        // WebGL ekran turu: ?ekran=1 -> her ekranda konsola EKRAN_CEK yazar, disaridaki Chrome goruntuyu alir
        static bool WebShots => (Application.absoluteURL ?? "").Contains("ekran=1");

        static int count;
        static readonly HashSet<string> seen = new HashSet<string>();

        public static IEnumerator Heartbeat()
        {
            while (true)
            {
                Debug.Log("EKRAN_TURU: kalp " + Time.frameCount + " kare, " + Mathf.RoundToInt(Time.realtimeSinceStartup) + " sn");
                yield return new WaitForSecondsRealtime(5f);
            }
        }

        public static IEnumerator Run()
        {
            yield return new WaitForSecondsRealtime(3f);
            var app = PHApp.I;
            string oldLang = PHSave.lang;
            var steps = new List<KeyValuePair<string, Action>>
            {
                Step("ana_sayfa", () => { }),
                Step("yolculuk", () => PHJourneyMap.Show()),
                Step("durak_karti", () => PHStopCard.Show(2, null)),
                Step("bolum_haritasi", () => PHLevelMap.Show(1, 60, PHJourney.Name(0) + " · " + PHJourney.Order(0))),
                Step("carsi", () => PHShop.Show()),
                Step("hediye", () => PHGift.Show()),
                Step("ayarlar", () => PHSettings.Show(false)),
                Step("diller", () => PHDilPanel.Show(false)),
                Step("dev_hali", () => { PHWeekRug.DebugSet(17, 17); PHWeekPanel.Show(); }),
                Step("dev_hali_yika", () => { PHWeekRug.DebugSet(24, 14); PHWeekPanel.Show(); }),
                Step("dev_hali_tam", () => { PHWeekRug.DebugSet(30, 30); PHWeekPanel.Show(); }),
                Step("ana_dev", () => { PHWeekRug.DebugSet(12, 9); app.RefreshHome(); }),
                Step("istatistik", () => PHStatsPanel.Show()),
                Step("rozetler", () => app.OpenAchievements()),
                Step("rozet_bandi", () => { var u = PHAchievements.All[0]; foreach (var x in PHAchievements.All) if (x.Title.Length > u.Title.Length) u = x; PHAchBanner.Enqueue(u); }),   // en uzun adli rozet: yazi tasmasin
                Step("dukkan", () => app.OpenCollection()),
                Step("album", () => PHBookPanel.Show()),
                Step("album_karti", () => PHBookCard.Show(0)),
                Step("nasil_oynanir", () => PHHowTo.Show()),
                Step("tanitim_temel", () => PHIntroCard.Show(PHIntroCard.Basic, null)),
                Step("tanitim_su", () => PHIntroCard.Show(PHIntroCard.Water, null)),
                Step("tanitim1", () => PHIntroCard.Show(1, null)),
                Step("tanitim4", () => PHIntroCard.Show(4, null)),
                Step("tanitim5", () => PHIntroCard.Show(5, null)),
                Step("tanitim7", () => PHIntroCard.Show(7, null)),
                Step("tanitim9", () => PHIntroCard.Show(9, null)),
                Step("tanitim10", () => PHIntroCard.Show(10, null)),
                Step("tanitim11", () => PHIntroCard.Show(11, null)),
                Step("gunun_halisi", () => PHDailyCard.Show()),
                Step("seri_kurtar", () => { PHAds.TourFake = true; int a = PHSave.dailyLast, b = PHSave.dailyStreak; PHSave.dailyLast = PHSave.DateKey(DateTime.Now.Date.AddDays(-2)); PHSave.dailyStreak = 6; PHDailyCard.Show(); PHSave.dailyLast = a; PHSave.dailyStreak = b; PHAds.TourFake = false; }),
                Step("carsi_bedava", () => { PHAds.TourFake = true; PHShop.Show(); PHAds.TourFake = false; }),
                Step("gunun_halisi_kazan", () => PHDailyWin.Show(40, 10, 3, null)),
                Step("kazandin", () => PHWin.Show(12, true, 50, 14, 5, 3, null)),
                Step("kutlama", () => PHMilestone.Show(480, null)),
                Step("oyun", () => { Clean(); app.PlayLevel(5); }),
                Step("oyun_camur", () => { Clean(); app.PlayLevel(12); }),
                Step("oyun_sakiz", () => { Clean(); app.PlayLevel(45); }),
                Step("oyun_esya", () => { Clean(); app.PlayLevel(110); }),
                Step("oyun_dugum", () => { Clean(); app.PlayLevel(170); }),
                Step("oyun_yirtik", () => { Clean(); app.PlayLevel(260); }),
                Step("oyun_buyuk", () => { Clean(); app.PlayLevel(468); }),
                Step("hikaye0", () => { PHSave.level = 22; app.PlayLevel(22); }), Step("hikaye5", () => PHStoryCard.Show(PHLevels.Get(172), null)), Step("hikaye9", () => PHStoryCard.Show(PHLevels.Get(292), null)), Step("hikaye15", () => PHStoryCard.Show(PHLevels.Get(472), null)), Step("oyun_hikaye", () => { Clean(); app.PlayLevel(472); }),
                Step("buyuk_ayarlar", () => { PHSave.big = true; PHBuyuk.Yenile(); app.OnLanguageChanged(); app.ShowHome(); PHSettings.Show(false); }), Step("buyuk_carsi", () => PHShop.Show()), Step("buyuk_hediye", () => PHGift.Show()), Step("buyuk_dev", () => PHWeekPanel.Show()), Step("buyuk_nasil", () => PHHowTo.Show()), Step("buyuk_gunun", () => PHDailyCard.Show()), Step("buyuk_kazandin", () => PHWin.Show(12, true, 50, 14, 5, 3, null)), Step("buyuk_ana", () => { Clean(); app.ShowHome(); }), Step("buyuk_oyun", () => { Clean(); app.PlayLevel(5); }), Step("buyuk_son", () => { PHSave.big = false; PHBuyuk.Yenile(); app.OnLanguageChanged(); app.ShowHome(); }),
                Step("su_bitti", () => PHOutOfMoves.Show()),
                Step("onay", () => PHConfirm.Show(PHLoc2.T("b.bomb.t"), PHLoc2.T("b.bomb.b"), "steambomb", 200, () => { }, () => { })),
                Step("ogretici", () => { PHSave.tutorialDone &= ~(1 << 21); app.PlayLevel(1); }),
                Step("ogretici2", () => { var t = UnityEngine.Object.FindAnyObjectByType<PHTutorial>(); if (t != null) t.Say("tut.2"); }),
                Step("ogretici3", () => { var t = UnityEngine.Object.FindAnyObjectByType<PHTutorial>(); if (t != null) t.Say("tut.3"); }),
                // magaza gorselleri icin temiz oyun ekranlari (tanitim kartsiz, baslangic guclendiricisiz)
                Step("magaza_oyun1", () => { Clean(); app.PlayLevel(26); app.Board.DebugShowcase(0.55f); }),
                Step("magaza_oyun2", () => { Clean(); app.PlayLevel(101); app.Board.DebugShowcase(0.5f); }),
                Step("magaza_oyun3", () => { Clean(); app.PlayLevel(41); app.Board.DebugShowcase(0.45f); }),
                Step("magaza_kazan", () => { Clean(); app.PlayLevel(26); app.Board.DebugShowcase(1.2f); PHWin.Show(26, false, 35, 14, 6, 3, null); }),
                Step("magaza_dukkan", () => { Showcase(); app.OpenCollection(); }),
                Step("avlu", () => { Showcase(); PHSave.level = 560; PHSave.coins = 4200; PHSave.decor = 0x00DFFFFF; app.OpenCollection(); }),
                Step("nadir", () => { Showcase(); PHSave.level = 560; PHSave.coins = 4200; PHSave.decor = 0x0FFFFFFF; app.OpenCollection(); }),
                Step("magaza_album", () => { Showcase(); PHBookPanel.Show(); }),
                Step("magaza_dev", () => { Showcase(); PHWeekRug.DebugSet(24, 24); PHWeekPanel.Show(); }),
                Step("magaza_hediye", () => { Showcase(); PHSave.giftDay = 12; PHGift.Show(); }),
                Step("magaza_yolculuk", () => { Showcase(); PHJourneyMap.Show(); }),
                Step("magaza_ana", () => { Showcase(); app.ShowHome(); }),
            };
            int oldTut = PHSave.tutorialDone, oldM3 = PHSave.bStartWater, oldSG = PHSave.bStartWide;
            PHSave.level = Mathf.Max(PHSave.level, 12);      // dev hali dugmesi gorunsun
            count = 0; seen.Clear(); int ortu = 0;
            // &adim=<desen> yalniz o ekranlar (magaza gorselleri), &diller=es,fr yalniz o diller
            string desen = UrlParam("adim"), dl = UrlParam("diller"); if (desen != null) steps.RemoveAll(s => !System.Text.RegularExpressions.Regex.IsMatch(s.Key, desen));
            var diller = dl != null ? dl.Split(',') : PHLoc.Langs;
            foreach (var lang in diller)
            {
                PHSave.lang = lang;
                app.OnLanguageChanged();
                app.ShowHome();
                yield return new WaitForSecondsRealtime(1.2f);
                foreach (var st in steps)
                {
                    var before = Children(app.ModalRoot);
                    try { st.Value(); } catch (Exception e) { Debug.Log("TASMA_HATA|" + lang + "|" + st.Key + "|" + e.Message); }
                    yield return new WaitForSecondsRealtime(Bekleme(st.Key));
                    Audit(lang, st.Key);
                    ortu += PHDenetim.Bak(lang, st.Key, app.ModalRoot, seen);
                    if (ShotDir != null) Debug.Log("EKRAN_TURU: " + lang + " " + st.Key);
                    if (WebShots) { Debug.Log("EKRAN_CEK|" + lang + "_" + st.Key); yield return new WaitForSecondsRealtime(2.5f); }
                    if (ShotDir != null)
                    {
                        System.IO.Directory.CreateDirectory(ShotDir);
                        ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(ShotDir, lang + "_" + st.Key + ".png"));
                        yield return new WaitForEndOfFrame();
                        yield return new WaitForSecondsRealtime(0.4f);
                    }
                    foreach (Transform c in app.ModalRoot) if (!before.Contains(c)) UnityEngine.Object.Destroy(c.gameObject);
                    yield return new WaitForSecondsRealtime(0.25f);
                }
                app.ShowHome();
                yield return new WaitForSecondsRealtime(0.8f);
            }
            PHSave.lang = oldLang;
            PHSave.tutorialDone = oldTut; PHSave.bStartWater = oldM3; PHSave.bStartWide = oldSG;
            PHSave.Save();
            app.OnLanguageChanged();
            Debug.Log("ORTU_BITTI|" + ortu);
            Debug.Log("TASMA_BITTI|" + count);
            if (ShotDir != null) { yield return new WaitForSecondsRealtime(1f); Application.Quit(); }
        }

        // ---------------- v2.0 tanitim videosu ----------------
        // ?video=1&vlang=tr : oyun 30 kare/sn sabit zamanla ilerler (Time.captureFramerate), disaridaki Chrome her kareyi alir.
        // Sahneler: camur -> sakiz/kahve -> kayip esya -> kisa bolum + kazandin -> yolculuk -> dukkan -> ana sayfa. Sonunda VIDEO_BITTI.
        public static bool VideoMode
        {
            get
            {
#if UNITY_EDITOR
                return false;
#else
                return (Application.absoluteURL ?? "").Contains("video=1");
#endif
            }
        }

        static string UrlParam(string key)
        {
            string u = Application.absoluteURL ?? "";
            int i = u.IndexOf(key + "=");
            if (i < 0) return null;
            int j = u.IndexOfAny(new[] { '&', '#' }, i);
            return j < 0 ? u.Substring(i + key.Length + 1) : u.Substring(i + key.Length + 1, j - i - key.Length - 1);
        }

        static void ClearModals()
        {
            foreach (Transform c in PHApp.I.ModalRoot) UnityEngine.Object.Destroy(c.gameObject);
        }

        public static IEnumerator VideoRun()
        {
            var app = PHApp.I;
            string lang = UrlParam("vlang") ?? "en";
            PHSave.lang = lang;
            PHSave.sfx = true;
            PHSave.level = 130;
            PHSave.coins = 2300;
            PHSave.decor = 0x3FF;
            Clean();
            app.OnLanguageChanged();
            app.ShowHome();
            PHAchievements.Check();                       // ilerlemeye gore rozet bildirimleri kayittan once gelip gecsin
            yield return new WaitForSeconds(7f);          // acilis kapagi + rozet bildirimleri gecsin
            ClearModals();
            yield return null;

            Debug.Log("VIDEO_BASLA"); int kare0 = Time.frameCount;
            void Isaret(string ad) => Debug.Log("VSAHNE|" + ad + "|" + ((Time.frameCount - kare0) / 30f).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture));   // kurgu bu saniyeleri kullanir
            // 3.0 | A: kirli hali tek S ile yikanir -> kopuk -> durulama -> ipe asilir
            Isaret("yika"); Clean(); app.PlayLevel(3); app.Board.AddSuperStrokes(60);
            yield return new WaitForSeconds(0.3f);
            yield return app.Board.VideoSerpme(4.8f, 7, .06f, .94f, .04f, .96f);
            if (!app.Board.Won) app.Board.DebugWin();
            Isaret("bitti");
            yield return new WaitForSeconds(5.7f);
            // B: camur + hortum
            Isaret("camur"); ClearModals(); yield return null; Clean(); app.PlayLevel(12); app.Board.SetTool(Tool.Hose);
            yield return new WaitForSeconds(0.3f);
            yield return app.Board.VideoSerpme(3.0f, 4, .08f, .92f, .50f, .95f);
            // C: sakiz kazima
            Isaret("sakiz"); ClearModals(); yield return null; Clean(); app.PlayLevel(45); app.Board.DebugShowcase(0.45f); app.Board.SetTool(Tool.Scraper);
            yield return new WaitForSeconds(0.5f);
            yield return app.Board.VideoKazi(4, 0.42f);
            yield return new WaitForSeconds(0.35f);
            // D: kayip esyalar: yari temiz hali + miknatis
            Isaret("hazine"); ClearModals(); yield return null; Clean(); app.PlayLevel(101); app.Board.DebugShowcase(0.45f);
            yield return new WaitForSeconds(1.1f);
            app.Board.UseMagnet();
            yield return new WaitForSeconds(1.9f);
            // E: Hikayeli Hali: musteri karti
            Isaret("hikaye"); ClearModals(); yield return null; Clean(); app.PlayLevel(172); app.Board.DebugShowcase(0.40f); ClearModals(); PHStoryCard.Show(PHLevels.Get(172), null);
            yield return new WaitForSeconds(2.5f);
            // F: avluyu dose
            Isaret("avlu"); ClearModals(); yield return null; Showcase(); PHSave.level = 560; PHSave.coins = 4200; PHSave.decor = 0x00DFFFFF; app.ShowHome(); yield return null; app.OpenCollection();
            yield return new WaitForSeconds(2.3f);
            // G: ana sayfa
            PHSave.level = 130; app.RefreshHome(); Isaret("ana"); ClearModals(); yield return null;
            yield return new WaitForSeconds(2.4f);
            Debug.Log("VIDEO_BITTI");
        }

        // magaza gorselleri icin ilerlemis oyuncu gorunumu (yalniz CI turunda; kayit tarayicida kalir)
        public static void Showcase()
        {
            PHSave.level = Mathf.Max(PHSave.level, 196); PHSave.coins = 2450; PHSave.decor = 0x1FFF; PHSave.album = 0x2F7B;
            if (PHSave.stars.Length < 195) { var sb = new System.Text.StringBuilder(); for (int i = 0; i < 195; i++) sb.Append(i % 5 == 3 ? '2' : '3'); PHSave.stars = sb.ToString(); }
            PHSave.bookSeen = PHSave.album; PHSave.InvalidateStars(); PHSave.Save(); PHApp.I.RefreshHome();
        }

        static void Clean() { PHSave.tutorialDone = 0x7FFFFFFF; PHSave.bStartWater = 0; PHSave.bStartWide = 0; }

        static KeyValuePair<string, Action> Step(string n, Action a) => new KeyValuePair<string, Action>(n, a);

        // cekim artik tam bu surenin sonunda donar: yildiz dolmasi gibi uzun canlandirmalar bitmis olsun
        static float Bekleme(string ad) => ad.Contains("kazan") || ad.Contains("kutla") ? 4.4f : 1.7f;

        static HashSet<Transform> Children(Transform t)
        {
            var h = new HashSet<Transform>();
            foreach (Transform c in t) h.Add(c);
            return h;
        }

        static void Audit(string lang, string screen)
        {
            foreach (var tx in UnityEngine.Object.FindObjectsByType<Text>(FindObjectsSortMode.None))
            {
                if (!tx.isActiveAndEnabled || string.IsNullOrEmpty(tx.text) || tx.color.a < 0.05f) continue;
                if (tx.GetComponent<PHTapThrough>() != null) continue;
                bool hidden = false;
                foreach (var cg in tx.GetComponentsInParent<CanvasGroup>()) if (cg.alpha < 0.05f) { hidden = true; break; }
                if (hidden) continue;
                var r = tx.rectTransform.rect;
                if (r.width < 4f) continue;
                if (tx.resizeTextForBestFit)
                {
                    // kucultmeli yazi: yalnizca kesilmisse (tum harfler gorunmuyorsa) tasma say
                    var cg2 = new TextGenerator();                      // cizilmemis (kaydirma disi) yazilar icin de olc
                    cg2.Populate(tx.text, tx.GetGenerationSettings(new Vector2(r.width, r.height)));
                    if (tx.verticalOverflow == VerticalWrapMode.Overflow && cg2.lineCount > 1)
                    {
                        float top = 0; foreach (var ln in cg2.lines) top += ln.height; top /= Mathf.Max(0.0001f, tx.pixelsPerUnit);
                        if (top > r.height + tx.fontSize * 0.4f && seen.Add(lang + "|D|" + Path(tx.transform) + "|" + tx.text)) { count++; Debug.Log("TASMA|" + lang + "|" + screen + "|" + Path(tx.transform) + "|dikey " + cg2.lineCount + " satir " + Mathf.RoundToInt(top) + "|" + tx.fontSize + "|" + Mathf.RoundToInt(r.width) + "x" + Mathf.RoundToInt(r.height) + "|" + tx.text.Replace("\n", "⏎")); }
                    }
                    int need = tx.text.Replace("\n", "").Replace(" ", "").Length;
                    int vis = 0;
                    for (int ci = 0; ci < cg2.characterCountVisible && ci < tx.text.Length; ci++) if (tx.text[ci] != ' ' && tx.text[ci] != '\n') vis++;
                    if (vis < need)
                    {
                        string k2 = lang + "|" + Path(tx.transform) + "|" + tx.text;
                        if (seen.Add(k2)) { count++; Debug.Log("TASMA|" + lang + "|" + screen + "|" + Path(tx.transform) + "|kesik " + vis + "/" + need + "|" + tx.fontSize + "|" + Mathf.RoundToInt(r.width) + "x" + Mathf.RoundToInt(r.height) + "|" + tx.text.Replace("\n", "⏎")); }
                    }
                    continue;
                }
                var set = tx.GetGenerationSettings(new Vector2(r.width, r.height));
                set.verticalOverflow = VerticalWrapMode.Overflow;
                set.horizontalOverflow = HorizontalWrapMode.Wrap;
                var gen = new TextGenerator();
                gen.Populate(tx.text, set);
                int lines = gen.lineCount;
                float lh = tx.fontSize * tx.lineSpacing * 1.32f;
                int cap = Mathf.Max(1, Mathf.FloorToInt((r.height + tx.fontSize * 0.45f) / lh));
                string why = null;
                if (lines > cap) why = lines + "/" + cap;
                else
                {
                    // tek bir kelime kutudan genis mi
                    var one = tx.GetGenerationSettings(new Vector2(r.width, r.height));
                    one.horizontalOverflow = HorizontalWrapMode.Overflow;
                    foreach (var w in tx.text.Split(' ', '\n'))
                    {
                        if (w.Length < 2) continue;
                        float pw = gen.GetPreferredWidth(w, one) / Mathf.Max(0.0001f, tx.pixelsPerUnit);
                        if (pw > r.width * 1.02f) { why = "kelime:" + w; break; }
                    }
                }
                if (why == null) continue;
                string key = lang + "|" + Path(tx.transform) + "|" + tx.text;
                if (!seen.Add(key)) continue;
                count++;
                Debug.Log("TASMA|" + lang + "|" + screen + "|" + Path(tx.transform) + "|" + why + "|" + tx.fontSize + "|" +
                          Mathf.RoundToInt(r.width) + "x" + Mathf.RoundToInt(r.height) + "|" + tx.text.Replace("\n", "⏎"));
            }
        }

        static string Path(Transform t)
        {
            string p = t.name;
            for (int i = 0; i < 4 && t.parent != null; i++) { t = t.parent; p = t.name + "/" + p; }
            return p;
        }
    }

    // isaretleyici: olcumden muaf tutulacak yazilar icin (su an kullanilmiyor)
    public class PHTapThrough : MonoBehaviour { }
}
