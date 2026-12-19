using System;
using System.IO;
using UnityEditor;
using UnityEngine;

// Magaza ekran goruntuleri: Play modunda F12 (ya da menu: Dedemin Deposu > Ekran Goruntusu Al).
// Goruntu, Game penceresinde secili cozunurlukte kaydedilir.
// Kayit yeri: proje klasorunun icindeki "Screenshots" klasoru (Assets'in yaninda).
public static class DDScreenshot
{
    [MenuItem("Dedemin Deposu/Ekran Goruntusu Al _F12")]
    public static void Take()
    {
        if (!Application.isPlaying)
        {
            EditorUtility.DisplayDialog("Ekran goruntusu", "Once Play'e bas, sonra F12.", "Tamam");
            return;
        }
        string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Screenshots"));
        Directory.CreateDirectory(dir);
        string lang = DDSave.lang == "en" ? "EN" : "TR";
        string file = Path.Combine(dir, $"DD_{lang}_{DateTime.Now:yyyyMMdd_HHmmss}.png");
        ScreenCapture.CaptureScreenshot(file);
        Debug.Log("Dedemin Deposu: ekran goruntusu kaydedildi -> " + file);
    }
}
