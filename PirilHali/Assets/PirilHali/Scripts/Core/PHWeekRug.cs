using System;
using UnityEngine;

namespace PirilHali
{
    // v2.1 Haftanin Dev Halisi: her hafta (pazartesi baslar) kirli dev bir hali gelir. Kazanilan her yildiz halinin bir
    // parcasini temizler; 10, 20 ve 30. parcada odul verilir, 30'da hali tertemizdir.
    public static class PHWeekRug
    {
        public const int Cols = 5, Rows = 6, Need = Cols * Rows;
        public static readonly int[] Steps = { 10, 20, Need };
        public static readonly int[] Coins = { 60, 120, 260 };           // sonuncuda ayrica 1 buhar bombasi + 1 miknatis

        // 1 Ocak 2024 pazartesi: o gunden bugune gecen hafta
        public static int WeekKey(DateTime d) => (int)((d.Date - new DateTime(2024, 1, 1)).TotalDays / 7.0);
        public static int DaysLeft { get { int dw = ((int)DateTime.Now.DayOfWeek + 6) % 7; return 7 - dw; } }      // pazartesi 7 ... pazar 1

        static void Ensure()
        {
            int k = WeekKey(DateTime.Now);
            if (PHSave.wkKey == k) return;
            PHSave.wkKey = k; PHSave.wkStars = 0; PHSave.wkClaim = 0; PHSave.wkSeen = 0;
            PHSave.Save();
        }

        public static int Rug { get { Ensure(); return (PHSave.wkKey * 7 + 3) % PHCarpetArt.Count; } }
        public static int Clean { get { Ensure(); return Mathf.Min(Need, PHSave.wkStars); } }
        public static int Seen { get { Ensure(); return Mathf.Min(PHSave.wkSeen, Clean); } }
        public static void MarkSeen() { Ensure(); if (PHSave.wkSeen == PHSave.wkStars) return; PHSave.wkSeen = PHSave.wkStars; PHSave.Save(); }
        public static bool Claimed(int i) { Ensure(); return (PHSave.wkClaim & (1 << i)) != 0; }
        public static bool Ready(int i) => Clean >= Steps[i] && !Claimed(i);
        public static bool AnyReady { get { for (int i = 0; i < Steps.Length; i++) if (Ready(i)) return true; return false; } }

        // parcalarin temizlenme sirasi (haftaya gore karisik, herkeste ayni)
        public static int[] Order()
        {
            Ensure();
            var o = new int[Need];
            for (int i = 0; i < Need; i++) o[i] = i;
            var rng = new System.Random(PHSave.wkKey * 104729 + 7);
            for (int i = Need - 1; i > 0; i--) { int j = rng.Next(i + 1); (o[i], o[j]) = (o[j], o[i]); }
            return o;
        }

        // yeni bir odul acildiysa true
        public static bool AddStars(int n)
        {
            if (n <= 0) return false;
            Ensure();
            int once = Clean;
            PHSave.wkStars = Mathf.Min(Need, PHSave.wkStars + n);
            PHSave.Save();
            foreach (int s in Steps) if (once < s && Clean >= s) return true;
            return false;
        }

        public static int Claim(int i)
        {
            if (!Ready(i)) return 0;
            PHSave.wkClaim |= 1 << i;
            PHSave.coins += Coins[i];
            if (i == Steps.Length - 1) { PHSave.bBomb++; PHSave.bMagnet++; PHSave.stWeeks++; }
            PHSave.Save();
            PHOlay.Gonder("weekly_claim", "step", i + 1);
            return Coins[i];
        }

        // yalniz ekran turu
        public static void DebugSet(int stars, int seen) { Ensure(); PHSave.wkStars = stars; PHSave.wkSeen = seen; PHSave.wkClaim = 0; PHSave.Save(); }
    }
}
