using System;
using System.Runtime.InteropServices;
using UnityEngine;
#if UNITY_ANDROID && !UNITY_EDITOR
using Unity.Notifications.Android;
#endif

namespace PirilHali
{
    // Gunun cayi hatirlatmasi (yerel bildirim, saat 20:00). Izin ilk gunluk cay bittiginde, oyuncuya sorularak istenir.
    // Ayarlar'dan acilip kapatilir. Bildirim cihazda zamanlanir; veri toplanmaz.
    public static class PHPush
    {
#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void _COPushRequest();
        [DllImport("__Internal")] static extern void _COPushSchedule(int slot, double seconds, string title, string body);
        [DllImport("__Internal")] static extern void _COPushCancel();
#elif UNITY_ANDROID && !UNITY_EDITOR
        // v1.2 Android: Unity Mobile Notifications paketi (com.unity.mobile.notifications)
        const string Channel = "gunun_cayi";
        static bool channelReady;
        static void EnsureChannel()
        {
            if (channelReady) return;
            channelReady = true;
            AndroidNotificationCenter.RegisterNotificationChannel(new AndroidNotificationChannel(Channel, PHLoc.T("daily.title"), PHLoc.T("push.body"), Importance.Default));
        }
        static void _COPushRequest()
        {
            EnsureChannel();
            // Android 13+: bildirim izni (diger surumlerde hemen "izinli" doner)
            if (AndroidNotificationCenter.UserPermissionToPost != PermissionStatus.Allowed) new PermissionRequest();
        }
        static void _COPushSchedule(int slot, double seconds, string title, string body)
        {
            EnsureChannel();
            if (slot == 0) AndroidNotificationCenter.CancelAllScheduledNotifications();
            var n = new AndroidNotification { Title = title, Text = body, FireTime = DateTime.Now.AddSeconds(seconds) };
            AndroidNotificationCenter.SendNotification(n, Channel);
        }
        static void _COPushCancel()
        {
            AndroidNotificationCenter.CancelAllScheduledNotifications();
        }
#else
        static void _COPushRequest() { }
        static void _COPushSchedule(int slot, double seconds, string title, string body) { Debug.Log("Piril Hali hatirlatma (editor) " + slot + ": " + Mathf.RoundToInt((float)(seconds / 60)) + " dk sonra: " + body); }
        static void _COPushCancel() { }
#endif
        public const int Hour = 20;

        public static void OnSettingChanged(bool on)
        {
            if (on) { _COPushRequest(); Reschedule(); }
            else _COPushCancel();
        }

        // bugunun cayi bittiyse yarin 20:00, bitmediyse bugun 20:00 (gectiyse yarin)
        public static void Reschedule()
        {
            if (!PHSave.remind) { _COPushCancel(); return; }
            var now = DateTime.Now;
            var at = now.Date.AddHours(Hour);
            if (PHSave.DailyDoneToday || at <= now.AddMinutes(5)) at = at.AddDays(1);
            // v2.1: metin oyuncunun kaldigi yere gore; donmezse 3. ve 7. gun birer kez daha (sonra susar)
            int streak = PHSave.DailyStreakNow;
            _COPushSchedule(0, (at - now).TotalSeconds, PHLoc.T("push.title"), streak > 0 ? PHLoc.F("push.bodyStreak", streak) : Durum());
            _COPushSchedule(1, (at.AddDays(2) - now).TotalSeconds, PHLoc.T("push.t2"), Durum());
            _COPushSchedule(2, (at.AddDays(6) - now).TotalSeconds, PHLoc.T("push.t3"), PHLoc.F("push.b3", PHLevels.IsMaster(PHSave.level) ? PHSave.level - PHLevels.Count : PHSave.level));
        }

        // dev halida az kaldiysa onu, musterinin siparisi bitmek uzereyse onu, degilse genel metni soyler
        static string Durum()
        {
            int kalanYildiz = PHWeekRug.Need - PHWeekRug.Clean;
            if (kalanYildiz > 0 && kalanYildiz <= 15) return PHLoc.F("push.rug", kalanYildiz);
            int stop = PHJourney.CurrentStop, kalan = PHJourney.EndOf(stop) - PHSave.level + 1;
            if (kalan > 0 && kalan <= 15) return PHLoc.F("push.order", PHJourney.Name(stop), kalan);
            return PHLoc.T("push.body");
        }

        // ilk gunluk cay bitince bir kez sorulur
        public static void AskOnce()
        {
            if (PHSave.remindAsked) return;
            PHSave.remindAsked = true;
            PHSave.Save();
            PHAsk.Show(PHLoc.T("push.askT"), PHLoc.T("push.askB"), PHLoc.T("push.yes"), () =>
            {
                PHSave.remind = true;
                PHSave.Save();
                OnSettingChanged(true);
            });
        }
    }

    // iCloud anahtar-deger yedegi: PHSave tum ilerlemeyi JSON olarak yazar; acilista iCloud'daki kayit daha ilerideyse o alinir.
    public static class PHCloud
    {
#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void _COCloudSet(string json);
        [DllImport("__Internal")] static extern string _COCloudGet();
        public static void Push(string json) { try { _COCloudSet(json); } catch (Exception) { } }
        public static string Pull() { try { return _COCloudGet(); } catch (Exception) { return null; } }
#else
        public static void Push(string json) { }
        public static string Pull() => null;
#endif
    }
}
