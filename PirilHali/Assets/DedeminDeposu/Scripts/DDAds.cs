using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
#if DD_ADMOB
using GoogleMobileAds.Api;
using GoogleMobileAds.Ump.Api;
#endif

// Reklamlar: oduullu (oyuncunun sectigi) ve seyrek ara reklam.
// DD_ADMOB tanimli degilse (paket kurulmadan) "TEST REKLAMI" penceresi gosterilir, boylece oyun her durumda test edilebilir.
// Kurulum: Google Mobile Ads Unity eklentisini kur, Player Settings > Scripting Define Symbols'a DD_ADMOB ekle,
// asagidaki reklam birimi kimliklerini kendi AdMob kimliklerinle degistir.
public static class DDAds
{
    // ---------- AdMob reklam birimi kimlikleri ----------
    // D&S Co. yayinci kimligi: pub-3947173934640302
    // Uygulama kimlikleri (Google Mobile Ads > Settings'e girilecek):
    //   iOS     ca-app-pub-3947173934640302~4142705117
    //   Android ca-app-pub-3947173934640302~9360914762
    // Gelistirme (Development Build) ve Editor'de Google'in TEST kimlikleri kullanilir, boylece
    // kendi reklamlarina tiklayip hesabin askiya alinmaz. Yayin derlemesinde gercek kimlikler devreye girer.
    // Bir yayin derlemesinde de test reklami gormek istersen Scripting Define Symbols'a DD_ADS_TEST ekle.
    public const string AndroidAppId = "ca-app-pub-3947173934640302~9360914762";
    public const string IosAppId = "ca-app-pub-3947173934640302~4142705117";

#if UNITY_IOS
    const string RealRewarded = "ca-app-pub-3947173934640302/3599779631";
    const string RealInterstitial = "ca-app-pub-3947173934640302/6862743934";
    const string TestRewarded = "ca-app-pub-3940256099942544/1712485313";
    const string TestInterstitial = "ca-app-pub-3940256099942544/4411468910";
#else
    const string RealRewarded = "ca-app-pub-3947173934640302/1526656771";
    const string RealInterstitial = "ca-app-pub-3947173934640302/6778983450";
    const string TestRewarded = "ca-app-pub-3940256099942544/5224354917";
    const string TestInterstitial = "ca-app-pub-3940256099942544/1033173712";
#endif

    static bool UseTestAds
    {
        get
        {
#if DD_ADS_TEST || UNITY_EDITOR
            return true;
#else
            return Debug.isDebugBuild;
#endif
        }
    }
    static string RewardedId => UseTestAds ? TestRewarded : RealRewarded;
    static string InterstitialId => UseTestAds ? TestInterstitial : RealInterstitial;

    // ---------- Ara reklam kurallari ----------
    const int InterstitialEveryCarpets = 4;      // en az bu kadar halida bir
    const float InterstitialMinSeconds = 180f;   // en az bu kadar saniyede bir
    const int InterstitialFromCarpet = 25;       // 2. bolumden once hic yok
    const float SessionGraceSeconds = 120f;      // oyun acildiktan sonraki ilk 2 dakika yok

    public static bool Busy { get; private set; }
    public static bool RemoveAds => DDSave.noAds || DDSave.masterPack;
    static float sessionStart;

#if UNITY_IOS && !UNITY_EDITOR
    [System.Runtime.InteropServices.DllImport("__Internal")] static extern int DD_ATTStatus();
    [System.Runtime.InteropServices.DllImport("__Internal")] static extern void DD_ATTRequest();
#endif

    // iOS: once Apple izleme izni (ATT) sorulur, yanit gelince reklam izni + SDK baslar.
    // Diger platformlarda dogrudan Init().
    public static IEnumerator InitRoutine()
    {
#if UNITY_IOS && !UNITY_EDITOR
        // uygulama tam acilip etkin olsun (iOS etkin olmayan uygulamada pencereyi gostermez)
        yield return new WaitForSecondsRealtime(1.5f);
        if (DD_ATTStatus() == 0)
        {
            DD_ATTRequest();
            float waited = 0f;
            while (DD_ATTStatus() == 0 && waited < 120f)
            {
                waited += 0.25f;
                yield return new WaitForSecondsRealtime(0.25f);
            }
        }
#endif
        Init();
        yield break;
    }

    public static void Init()
    {
        sessionStart = Time.realtimeSinceStartup;
#if DD_ADMOB
        MobileAds.RaiseAdEventsOnUnityMainThread = true;
        // once izin (GDPR / KVKK), sonra reklam SDK'si
        var request = new ConsentRequestParameters();
        ConsentInformation.Update(request, (FormError updateError) =>
        {
            if (updateError != null) Debug.LogWarning("Dedemin Deposu: izin bilgisi alinamadi: " + updateError.Message);
            ConsentForm.LoadAndShowConsentFormIfRequired((FormError formError) =>
            {
                if (formError != null) Debug.LogWarning("Dedemin Deposu: izin formu: " + formError.Message);
                if (ConsentInformation.CanRequestAds()) StartSdk();
            });
        });
        if (ConsentInformation.CanRequestAds()) StartSdk();
#endif
    }

    // gizlilik ayarlari dugmesi gerekiyor mu (AB'deki oyuncular icin zorunlu)
    public static bool PrivacyOptionsRequired
    {
        get
        {
#if DD_ADMOB
            return ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;
#else
            return false;
#endif
        }
    }

    public static void ShowPrivacyOptions()
    {
#if DD_ADMOB
        ConsentForm.ShowPrivacyOptionsForm((FormError e) => { if (e != null) Debug.LogWarning(e.Message); });
#endif
    }

    // ---------- Oduullu reklam ----------

    public static bool RewardedReady
    {
        get
        {
#if DD_ADMOB
            return rewarded != null && rewarded.CanShowAd();
#else
            return true;
#endif
        }
    }

    // izlenirse onRewarded(true), kapatilir ya da yuklenemezse onRewarded(false)
    public static void ShowRewarded(string placement, Action<bool> onDone)
    {
        if (Busy) return;
        DDAnalytics.Event("ad_rewarded_start", "placement", placement);
        Action<bool> finish = ok =>
        {
            Busy = false;
            DDAudio.Resume();
            if (ok) DDAnalytics.Event("ad_rewarded_done", "placement", placement);
            onDone?.Invoke(ok);
        };
        Busy = true;
        DDAudio.Pause();
#if DD_ADMOB
        if (!RewardedReady) { finish(false); DDApp.I.Toast(DDLoc.T("ads.notReady")); LoadRewarded(); return; }
        bool earned = false;
        var ad = rewarded;
        rewarded = null;
        ad.OnAdFullScreenContentClosed += () => { ad.Destroy(); finish(earned); LoadRewarded(); };
        ad.OnAdFullScreenContentFailed += (AdError e) => { ad.Destroy(); finish(false); LoadRewarded(); };
        ad.Show((Reward r) => earned = true);
#else
        DDApp.I.StartCoroutine(FakeAd(true, finish));
#endif
    }

    // ---------- Ara reklam ----------

    // "Sonraki hali"ya basinca cagrilir; uygunsa reklami gosterir, sonra devam eder
    public static void MaybeInterstitial(Action then)
    {
        DDSave.carpetsSinceAd++;
        bool due = !RemoveAds
                   && DDSave.carpetsCleaned >= InterstitialFromCarpet
                   && DDSave.carpetsSinceAd >= InterstitialEveryCarpets
                   && Time.realtimeSinceStartup - sessionStart > SessionGraceSeconds
                   && (DateTime.UtcNow.Ticks - DDSave.lastAdTicks) / (double)TimeSpan.TicksPerSecond > InterstitialMinSeconds;
        if (!due || Busy) { then(); return; }

        Action finish = () =>
        {
            Busy = false;
            DDAudio.Resume();
            DDSave.carpetsSinceAd = 0;
            DDSave.lastAdTicks = DateTime.UtcNow.Ticks;
            DDSave.Save();
            then();
        };
#if DD_ADMOB
        if (interstitial == null || !interstitial.CanShowAd()) { LoadInterstitial(); then(); return; }
        Busy = true;
        DDAudio.Pause();
        DDAnalytics.Event("ad_interstitial", "carpet", DDSave.carpetsCleaned);
        var ad = interstitial;
        interstitial = null;
        ad.OnAdFullScreenContentClosed += () => { ad.Destroy(); finish(); LoadInterstitial(); };
        ad.OnAdFullScreenContentFailed += (AdError e) => { ad.Destroy(); finish(); LoadInterstitial(); };
        ad.Show();
#else
        Busy = true;
        DDAudio.Pause();
        DDApp.I.StartCoroutine(FakeAd(false, ok => finish()));
#endif
    }

    // satin alindiginda hazirdaki ara reklam birakilir
    public static void OnRemoveAdsPurchased()
    {
#if DD_ADMOB
        interstitial?.Destroy();
        interstitial = null;
#endif
    }

#if DD_ADMOB
    static RewardedAd rewarded;
    static InterstitialAd interstitial;
    static bool started;

    static void StartSdk()
    {
        if (started) return;
        started = true;
        MobileAds.Initialize(status =>
        {
            LoadRewarded();
            if (!RemoveAds) LoadInterstitial();
        });
    }

    static void LoadRewarded()
    {
        if (!started || rewarded != null) return;
        RewardedAd.Load(RewardedId, new AdRequest(), (RewardedAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null) { DDApp.I.StartCoroutine(Retry(LoadRewarded)); return; }
            rewarded = ad;
        });
    }

    static void LoadInterstitial()
    {
        if (!started || interstitial != null || RemoveAds) return;
        InterstitialAd.Load(InterstitialId, new AdRequest(), (InterstitialAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null) { DDApp.I.StartCoroutine(Retry(LoadInterstitial)); return; }
            interstitial = ad;
        });
    }

    static IEnumerator Retry(Action load)
    {
        yield return new WaitForSecondsRealtime(30f);
        load();
    }
#else
    // ---------- Test reklami: paket kurulmadan oyunu denemek icin ----------
    static IEnumerator FakeAd(bool rewardedAd, Action<bool> done)
    {
        var root = DDApp.I.UIRoot;
        var panel = DDUI.Img(root, "TestReklami", null, new Color(0.08f, 0.08f, 0.1f, 0.96f), true);
        DDUI.Stretch(panel.rectTransform);
        panel.transform.SetAsLastSibling();
        var t = DDUI.Txt(panel.rectTransform, "Yazi", "", 54, Color.white, true);
        DDUI.Stretch(t.rectTransform, 80, 0, 80, 0);
        bool closed = false;
        var close = DDUI.Btn(panel.rectTransform, "Kapat", "X", DDUI.WalnutPanel, DDUI.DarkPill, Color.white, 60, () => closed = true, 40, 6);
        DDUI.Place(close.root, new Vector2(1, 1), new Vector2(-40, -80), new Vector2(120, 120));
        float dur = rewardedAd ? 3f : 2f;
        for (float e = 0; e < dur && !closed; e += Time.unscaledDeltaTime)
        {
            t.text = DDLoc.T(rewardedAd ? "ads.testRewarded" : "ads.testInterstitial") + "\n\n" + Mathf.CeilToInt(dur - e);
            yield return null;
        }
        UnityEngine.Object.Destroy(panel.gameObject);
        done(!closed);
    }
#endif
}
