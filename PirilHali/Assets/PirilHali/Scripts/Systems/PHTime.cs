using UnityEngine;

namespace PirilHali
{
    // Gercek zaman yerine kullanilan saat. Tanitim videosu kaydinda (?video=1) oyun kare kare ilerler (30 kare/sn);
    // unscaledDeltaTime orada gercek gecen sureyi (her kare saniyelerce) verdigi icin animasyonlar 2-3 kat hizli gorunuyordu.
    public static class PHTime
    {
        static int vm = -1;
        static bool Video { get { if (vm < 0) vm = PHDebugTour.VideoMode ? 1 : 0; return vm == 1; } }
        public static float Dt => Video ? 1f / 30f : Time.unscaledDeltaTime;
        public static float T => Video ? Time.frameCount / 30f : Time.unscaledTime;
        public static object Wait(float s) => Video ? (object)new WaitForSeconds(s) : new WaitForSecondsRealtime(s);
    }
}
