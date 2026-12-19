using System;
using System.Collections.Generic;
using UnityEngine;
#if DD_UGS || DD_IAP
using Unity.Services.Core;
#endif
#if DD_UGS
using Unity.Services.Authentication;
using Unity.Services.CloudSave;
using Unity.Services.Analytics;
using UnityEngine.UnityConsent;
#endif

// Unity Gaming Services: baslatma, bulut kaydi ve analitik.
// DD_UGS tanimli degilse hicbiri calismaz, oyun yerel kayitla devam eder.
// Kurulum: Unity Dashboard'da projeyi bagla; Package Manager'dan Authentication, Cloud Save ve Analytics paketlerini kur;
// Scripting Define Symbols'a DD_UGS ekle.
public static class DDCloud
{
    const string Key = "save";
    public static bool SignedIn { get; private set; }

    // ayarlarda gosterilir; veri silme taleplerinde oyuncuyu bulmak icin
    public static string PlayerId
    {
        get
        {
#if DD_UGS
            try { return SignedIn ? AuthenticationService.Instance.PlayerId : null; } catch { return null; }
#else
            return null;
#endif
        }
    }
    static float saveAt = -1f;
#if DD_UGS
    static bool saving;
#endif

    // oyun acilisinda bir kez
    public static async void Init()
    {
#if DD_UGS || DD_IAP
        try
        {
            await UnityServices.InitializeAsync();
        }
        catch (Exception e)
        {
            Debug.LogWarning("Dedemin Deposu: Unity Services baslatilamadi: " + e.Message);
            return;
        }
#endif
#if DD_UGS
        DDAnalytics.ApplyConsent();
        try
        {
            if (!AuthenticationService.Instance.IsSignedIn) await AuthenticationService.Instance.SignInAnonymouslyAsync();
            SignedIn = true;
            await Sync();
        }
        catch (Exception e)
        {
            Debug.LogWarning("Dedemin Deposu: bulut kaydi kullanilamiyor: " + e.Message);
        }
#endif
#if !DD_UGS && !DD_IAP
        await System.Threading.Tasks.Task.CompletedTask;   // servis paketleri yokken CS1998 uyarisini onler
#endif
        DDIAP.Init();   // satin alma, servisler hazir olduktan sonra
    }

#if DD_UGS
    // buluttaki kayit daha ilerideyse onu yukle, degilse yereli buluta yaz
    static async System.Threading.Tasks.Task Sync()
    {
        var data = await CloudSaveService.Instance.Data.Player.LoadAsync(new HashSet<string> { Key });
        string cloud = null;
        if (data.TryGetValue(Key, out var item)) cloud = item.Value.GetAs<string>();
        if (!string.IsNullOrEmpty(cloud) && DDSave.ProgressOf(cloud) > DDSave.carpetsCleaned)
        {
            if (DDSave.FromJson(cloud))
            {
                DDWorkshop.Load();
                DDApp.I.ShownCoins = DDSave.coins;
                DDApp.I.Toast(DDLoc.T("cloud.loaded"), 3f);
                DDApp.I.OnSaveReplaced();
            }
        }
        else await Upload();
    }

    static async System.Threading.Tasks.Task Upload()
    {
        if (!SignedIn || saving) return;
        saving = true;
        try
        {
            DDWorkshop.Store();
            await CloudSaveService.Instance.Data.Player.SaveAsync(new Dictionary<string, object> { { Key, DDSave.ToJson() } });
        }
        catch (Exception e) { Debug.LogWarning("Dedemin Deposu: buluta yazilamadi: " + e.Message); }
        saving = false;
    }
#endif

    // birkac saniye icinde buluta yaz (ust uste cagrilar birlesir)
    public static void SaveSoon(float delay = 15f)
    {
        float t = Time.realtimeSinceStartup + delay;
        if (saveAt < 0f || t < saveAt) saveAt = t;
    }

    // DDApp her kare cagirir
    public static void Tick()
    {
        if (saveAt < 0f || Time.realtimeSinceStartup < saveAt) return;
        saveAt = -1f;
#if DD_UGS
        _ = Upload();
#endif
    }

    // arka plana alinirken hemen yaz
    public static void SaveNow()
    {
        saveAt = -1f;
#if DD_UGS
        _ = Upload();
#endif
    }
}

// Analitik: oyuncunun nerede zorlandigini, nerede biraktigini gormek icin.
public static class DDAnalytics
{
    public static void ApplyConsent()
    {
#if DD_UGS
        try
        {
            EndUserConsent.SetConsentState(new ConsentState
            {
                AnalyticsIntent = DDSave.analyticsOn ? ConsentStatus.Granted : ConsentStatus.Denied,
                AdsIntent = ConsentStatus.Denied
            });
        }
        catch (Exception e) { Debug.LogWarning("Dedemin Deposu: analitik izni: " + e.Message); }
#endif
    }

    public static void Event(string name, string key = null, object value = null)
    {
#if DD_UGS
        if (!DDSave.analyticsOn || UnityServices.State != ServicesInitializationState.Initialized) return;
        try
        {
            var e = new CustomEvent(name);
            if (key != null) e[key] = value;
            AnalyticsService.Instance.RecordEvent(e);
        }
        catch (Exception ex) { Debug.LogWarning("Dedemin Deposu: analitik: " + ex.Message); }
#endif
    }

    public static void Event(string name, Dictionary<string, object> values)
    {
#if DD_UGS
        if (!DDSave.analyticsOn || UnityServices.State != ServicesInitializationState.Initialized) return;
        try
        {
            var e = new CustomEvent(name);
            foreach (var kv in values) e[kv.Key] = kv.Value;
            AnalyticsService.Instance.RecordEvent(e);
        }
        catch (Exception ex) { Debug.LogWarning("Dedemin Deposu: analitik: " + ex.Message); }
#endif
    }
}
