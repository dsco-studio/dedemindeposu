namespace PirilHali
{
    // Reklam olcumu kimlikleri (gizli degil; uygulamanin icine gomulur). Cay Ocagi 2.0.1 ile ayni duzen.
    // Meta: developers.facebook.com -> "Piril Hali" uygulamasi -> Ayarlar > Temel (Uygulama Kimligi) ve Gelismis (Istemci Belirteci).
    // App Secret (Uygulama Gizli Anahtari) ASLA buraya yazilmaz. Bos birakilirsa Facebook SDK baslamaz (Firebase calisir).
    // Firebase: Editor/Olcum/GoogleService-Info.plist (iOS) ve Editor/Olcum/google-services.json (Android).
    public static class PHOlcumAyar
    {
        public const string FacebookAppId = "1021922913837722";
        public const string FacebookClientToken = "739b5e056e669a3eeb490abfa60c7ffc";
        public static bool FacebookVar => FacebookAppId.Length > 0 && FacebookClientToken.Length > 0;
    }
}
