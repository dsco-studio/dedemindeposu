using UnityEditor;
using UnityEngine;

namespace PirilHali.EditorTools
{
    // v2.0: Lokum Ustasi ile ayni acilis: logolu cini zemin (Resources/Art/Acilis/acilis_tam.png, logo zemine gomulu)
    // + D&S Co. amblemi, Unity logosu yok. Oyun ilk karede ayni gorselle baslar (PHApp.BootCover), siyah kare gorunmez.
    public static class PHSplashSetup
    {
        const string Logo = "Assets/PirilHali/Marka/dsco_amblem.png";
        const string Bg = "Assets/PirilHali/Resources/Art/Acilis/acilis_tam.png", BgYatay = "Assets/PirilHali/Marka/acilis_yatay.png", BgAndroid = "Assets/PirilHali/Marka/acilis_android.png";   // uretim: genis.py
        static readonly Color Navy = new Color(0.07f, 0.09f, 0.20f);

        static Sprite AsSprite(string path, int max)
        {
            var ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti == null) return null;
            if (ti.textureType != TextureImporterType.Sprite || ti.maxTextureSize != max)
            {
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.maxTextureSize = max;
                ti.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        // Android: motor acilana kadar da (ilk ~1 sn, onceden bos koyu ekran) ayni resim dursun; ekrani kaplar, ortadan kirpilir (oyunun ilk karesiyle ayni kirpma)
        static void AndroidResmi()
        {
            var ti = AssetImporter.GetAtPath(BgAndroid) as TextureImporter; if (ti == null) { Debug.LogWarning("SplashSetup: Android acilis resmi yok"); return; }
            if (ti.textureCompression != TextureImporterCompression.Uncompressed || !ti.isReadable || ti.npotScale != TextureImporterNPOTScale.None)
            { ti.textureType = TextureImporterType.Default; ti.npotScale = TextureImporterNPOTScale.None; ti.mipmapEnabled = false; ti.isReadable = true; ti.textureCompression = TextureImporterCompression.Uncompressed; ti.maxTextureSize = 2048; ti.SaveAndReimport(); }
            var ps = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset"); if (ps.Length == 0) return;
            var so = new SerializedObject(ps[0]); var p = so.FindProperty("androidSplashScreen"); if (p == null) { Debug.LogWarning("SplashSetup: androidSplashScreen alani yok"); return; }
            p.objectReferenceValue = AssetDatabase.LoadAssetAtPath<Texture2D>(BgAndroid); so.ApplyModifiedPropertiesWithoutUndo(); PlayerSettings.Android.splashScreenScale = AndroidSplashScreenScale.ScaleToFill;
            Debug.Log("SplashSetup: Android acilis resmi " + (p.objectReferenceValue != null));
        }

        public static void Apply()
        {
            var logo = AsSprite(Logo, 1024);
            var bg = AsSprite(Bg, 2048); var by = AsSprite(BgYatay, 2048);
            if (logo == null || bg == null) { PlayerSettings.SplashScreen.show = false; Debug.LogWarning("PHSplashSetup: gorsel yok, acilis kapali"); return; }
            // iPhone: sistemin acilis resmi ilk oyun karesine kadar durur ve oyun ayni resimle baslar (PHApp.BootCover). Araya Unity acilisi girince resim bir an ters donuyordu.
            var hedef = EditorUserBuildSettings.activeBuildTarget;
            // Android: Unity acilisi amblemsizken yalniz duz renk gosteriyordu (2 sn bos ekran); yerine duragan resim (AndroidResmi) + oyunun ilk karesi (On Acilis) var.
            PlayerSettings.SplashScreen.show = hedef != BuildTarget.iOS && hedef != BuildTarget.Android;
            PlayerSettings.SplashScreen.showUnityLogo = false;
            PlayerSettings.SplashScreen.drawMode = PlayerSettings.SplashScreen.DrawMode.AllSequential;
            PlayerSettings.SplashScreen.animationMode = PlayerSettings.SplashScreen.AnimationMode.Static;
            PlayerSettings.SplashScreen.backgroundColor = Navy;
            PlayerSettings.SplashScreen.background = by != null ? by : bg;
            PlayerSettings.SplashScreen.backgroundPortrait = bg;
            PlayerSettings.SplashScreen.overlayOpacity = 0f;
            PlayerSettings.SplashScreen.blurBackgroundImage = false;
            // amblem zemine gomulu: ayrica logo eklemek ikinci (ust uste) amblem gosteriyordu
            PlayerSettings.SplashScreen.logos = new PlayerSettings.SplashScreenLogo[0];
            AndroidResmi();
        }
    }
}
