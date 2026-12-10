using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// AdMob ayarlari ve Unity 6.6 Android manifest duzeltmeleri (Cay Ocagi COAdsSetup.cs'den uyarlandi).
// Kimlikler DDAds.AndroidAppId / DDAds.IosAppId'den gelir.
[InitializeOnLoad]
public static class DDAdsSetup
{
    const string AttText = "Sana daha uygun reklamlar gösterebilmek için. / To show you more relevant ads.";

    static DDAdsSetup()
    {
        EditorApplication.delayCall += () => Apply(false);
    }

    [MenuItem("Dedemin Deposu/Reklam kimliklerini uygula (AdMob)")]
    public static void ApplyMenu() => Apply(true);

    // GoogleMobileAdsSettings'e uygulama kimliklerini ve iOS izleme izni metnini yazar.
    // Eklentinin ayar sinifi "internal" oldugu icin SerializedObject ile yapilir.
    static void Apply(bool verbose)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        var type = TypeCache.GetTypesDerivedFrom<ScriptableObject>()
            .FirstOrDefault(t => t.FullName == "GoogleMobileAds.Editor.GoogleMobileAdsSettings");
        if (type == null) { if (verbose) Debug.LogWarning("Dedemin Deposu: Google Mobile Ads paketi bulunamadi"); return; }
        Object inst = null;
        var load = type.GetMethod("LoadInstance", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
        if (load != null) inst = load.Invoke(null, null) as Object;
        if (inst == null)
        {
            var guid = AssetDatabase.FindAssets("t:GoogleMobileAdsSettings").FirstOrDefault();
            if (guid != null) inst = AssetDatabase.LoadAssetAtPath<Object>(AssetDatabase.GUIDToAssetPath(guid));
        }
        if (inst == null) { if (verbose) Debug.LogWarning("Dedemin Deposu: GoogleMobileAdsSettings bulunamadi"); return; }
        var so = new SerializedObject(inst);
        bool changed = false;
        changed |= Set(so, "adMobAndroidAppId", DDAds.AndroidAppId);
        changed |= Set(so, "adMobIOSAppId", DDAds.IosAppId);
        changed |= Set(so, "userTrackingUsageDescription", AttText, true);
        if (changed)
        {
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(inst);
            AssetDatabase.SaveAssets();
        }
        if (verbose || changed) Debug.Log("Dedemin Deposu: AdMob ayarlari uygulandi (Android " + DDAds.AndroidAppId + ", iOS " + DDAds.IosAppId + ")");
    }

    static bool Set(SerializedObject so, string field, string value, bool onlyIfEmpty = false)
    {
        var p = so.FindProperty(field);
        if (p == null || p.propertyType != SerializedPropertyType.String) return false;
        if (p.stringValue == value || (onlyIfEmpty && !string.IsNullOrEmpty(p.stringValue))) return false;
        p.stringValue = value;
        return true;
    }
}

// Unity 6.6'da AdMob eklentisinin manifest eklemesi AAB'ye girmiyor (APPLICATION_ID yok -> acilista cokme).
// Cozum: kendi androidlib'imiz; her Android derlemesinden once DDAds sabitinden yeniden yazilir.
public class DDAndroidManifest : IPreprocessBuildWithReport
{
    public int callbackOrder => 10;
    const string Dir = "Assets/Plugins/Android/DedeminDeposuAyar.androidlib";

    public void OnPreprocessBuild(BuildReport report)
    {
        if (report.summary.platform != BuildTarget.Android) return;
        System.IO.Directory.CreateDirectory(Dir);
        string xml =
"<?xml version=\"1.0\" encoding=\"utf-8\"?>\n" +
"<!-- Dedemin Deposu: derleme oncesi Editor/DDAdsSetup.cs (DDAndroidManifest) tarafindan yazilir; elle degistirme. -->\n" +
"<manifest xmlns:android=\"http://schemas.android.com/apk/res/android\" package=\"com.dsco.dedemindeposu.ayar\">\n" +
"  <application>\n" +
"    <meta-data android:name=\"com.google.android.gms.ads.APPLICATION_ID\" android:value=\"" + DDAds.AndroidAppId + "\" />\n" +
"  </application>\n" +
"</manifest>\n";
        WriteIfChanged(Dir + "/AndroidManifest.xml", xml);
        WriteIfChanged(Dir + "/project.properties", "android.library=true\n");
        Debug.Log("Dedemin Deposu: Android manifest eklemesi yazildi (AdMob " + DDAds.AndroidAppId + ")");
    }

    static void WriteIfChanged(string path, string text)
    {
        if (!System.IO.File.Exists(path) || System.IO.File.ReadAllText(path) != text)
            System.IO.File.WriteAllText(path, text);
    }
}

// Google eklentisinin kendi androidlib'i Gradle projesine eski kimlikle kopyalanabiliyor ->
// "Colliding Attributes" hatasi. Gradle projesi uretildikten sonra tum APPLICATION_ID degerleri esitlenir.
public class DDAdMobGradleFix : UnityEditor.Android.IPostGenerateGradleAndroidProject
{
    public int callbackOrder => 999;

    public void OnPostGenerateGradleAndroidProject(string path)
    {
        string id = DDAds.AndroidAppId;
        var rx = new System.Text.RegularExpressions.Regex(
            "(android:name=\"com\\.google\\.android\\.gms\\.ads\\.APPLICATION_ID\"\\s+android:value=\")[^\"]*(\")");
        int n = 0;
        foreach (var f in System.IO.Directory.GetFiles(path, "AndroidManifest.xml", System.IO.SearchOption.AllDirectories))
        {
            if (f.Replace('\\', '/').Contains("/build/")) continue;
            string t = System.IO.File.ReadAllText(f);
            if (!t.Contains("gms.ads.APPLICATION_ID")) continue;
            string u = rx.Replace(t, "${1}" + id + "${2}");
            if (u != t) { System.IO.File.WriteAllText(f, u); n++; }
        }
        Debug.Log("Dedemin Deposu: Gradle manifestlerinde AdMob kimligi esitlendi (" + n + " dosya) -> " + id);
    }
}
