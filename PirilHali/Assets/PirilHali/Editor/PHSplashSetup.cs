using UnityEditor;
using UnityEngine;

namespace PirilHali.EditorTools
{
    // v2.0: Lokum Ustasi ile ayni acilis: logolu cini zemin (Resources/Art/Acilis/acilis_tam.png, logo zemine gomulu)
    // + D&S Co. amblemi, Unity logosu yok. Oyun ilk karede ayni gorselle baslar (PHApp.BootCover), siyah kare gorunmez.
    public static class PHSplashSetup
    {
        const string Logo = "Assets/PirilHali/Marka/dsco_amblem.png";
        const string Bg = "Assets/PirilHali/Resources/Art/Acilis/acilis_tam.png", BgYatay = "Assets/PirilHali/Marka/acilis_yatay.png";   // uretim: genis.py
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

        public static void Apply()
        {
            var logo = AsSprite(Logo, 1024);
            var bg = AsSprite(Bg, 2048); var by = AsSprite(BgYatay, 2048);
            if (logo == null || bg == null) { PlayerSettings.SplashScreen.show = false; Debug.LogWarning("PHSplashSetup: gorsel yok, acilis kapali"); return; }
            // iPhone: sistemin acilis resmi ilk oyun karesine kadar durur ve oyun ayni resimle baslar (PHApp.BootCover). Araya Unity acilisi girince resim bir an ters donuyordu.
            PlayerSettings.SplashScreen.show = EditorUserBuildSettings.activeBuildTarget != BuildTarget.iOS;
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
        }
    }
}
