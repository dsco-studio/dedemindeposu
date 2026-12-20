namespace PirilHali
{
    // Reklam olcumu kimlikleri (gizli degil; uygulamanin icine gomulur). Cay Ocagi 2.0.1 ile ayni duzen.
    // Meta: developers.facebook.com -> "Piril Hali" uygulamasi -> Ayarlar > Temel (Uygulama Kimligi) ve Gelismis (Istemci Belirteci).
    // App Secret (Uygulama Gizli Anahtari) ASLA buraya yazilmaz. Bos birakilirsa Facebook SDK baslamaz (Firebase calisir).
    // Firebase: Editor/Olcum/GoogleService-Info.plist (iOS) ve Editor/Olcum/google-services.json (Android).
    public static class PHOlcumAyar
    {
        public const string FacebookAppId = "";
        public const string FacebookClientToken = "";
        public static bool FacebookVar => FacebookAppId.Length > 0 && FacebookClientToken.Length > 0;
    }
}
