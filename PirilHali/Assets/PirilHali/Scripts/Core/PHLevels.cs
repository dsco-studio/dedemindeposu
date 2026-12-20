using System.Collections.Generic;
using UnityEngine;

namespace PirilHali
{
    // v2.0 Piril Hali: bolumler koddan uretilir (PHRules.Generate, deterministik). 480 bolum (8 durak x 60),
    // sonrasi Usta modu (ayni ureteci daha zor karisimlarla). Su siniri bot ile hesaplanir ve onbellege alinir.
    public static class PHLevels
    {
        public static int Count => PHRules.TotalLevels;
        public static bool IsMaster(int number) => number > Count;

        static readonly Dictionary<int, LevelDef> cache = new Dictionary<int, LevelDef>();

        public static int SeedOf(int n) => n * 7919 + 13;

        public static LevelDef Get(int number)
        {
            number = Mathf.Max(1, number);
            if (cache.TryGetValue(number, out var d)) return d;
            d = PHRules.Generate(number, SeedOf(number));
            d.water = PHRules.WaterFor(d);
            if (cache.Count > 64) cache.Clear();
            cache[number] = d;
            return d;
        }

        // harita icin hafif bilgi (su hesaplanmaz)
        public static LevelDef Meta(int n) => PHRules.Generate(Mathf.Max(1, n), SeedOf(Mathf.Max(1, n)));

        // gunun halisi: tarihe gore (herkes ayni gun ayni haliyi temizler)
        public static LevelDef GetDaily(int dateKey)
        {
            var d = PHRules.Generate(0, dateKey * 31 + 977, true);
            d.water = PHRules.WaterFor(d);
            return d;
        }

        public static bool IsDaily(LevelDef d) => d != null && d.tag == "daily";

        public static string Title(LevelDef d, int number)
        {
            if (IsDaily(d)) return PHLoc.T("daily.title");
            return IsMaster(number) ? PHLoc.F("master", number - Count) : PHLoc.F("level", number);
        }

        public static bool IsHard(LevelDef d) => d != null && !IsDaily(d) && d.tier >= 2;
        public static bool IsVeryHard(LevelDef d) => d != null && !IsDaily(d) && d.tier >= 3;
        // odul sinifi: 0 normal, 1 zor, 2 cok zor
        public static int TierOf(LevelDef d) => d == null || IsDaily(d) ? 0 : d.tier >= 3 ? 2 : d.tier >= 2 ? 1 : 0;

        public static int StarsFor(float waterLeftFrac, bool assisted)
        {
            int s = PHRules.Stars(waterLeftFrac);
            return assisted ? Mathf.Min(s, 2) : s;
        }
    }
}
