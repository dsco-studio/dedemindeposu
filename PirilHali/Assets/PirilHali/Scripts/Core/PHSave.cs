using UnityEngine;

namespace PirilHali
{
    // Oyuncu ilerlemesi ve ayarlar (cihazda, PlayerPrefs). Piril Hali 2.0 (eski Dedemin Deposu kaydi "dd3_" ile okunur:
    // reklamsiz satin alimi korunur, eski oyuncuya hos geldin hediyesi verilir).
    public static class PHSave
    {
        const string P = "ph2_";

        public static int level = 1;          // oynanacak bolum
        public static int coins;
        public static bool sfx = true, haptics = true, music = true;
        public static bool ambience = false, colorblind = false;     // (eski arayuz alanlari; kullanilmiyor)
        public static string lang = "tr";
        public static int tutorialDone;       // bit maskesi: 1<<mekanik (tanitim karti), 1<<20 su ipucu, 1<<21 ilk ogretici
        public static int levelsPlayed;
        public static int bestStreak, streak; // guclendirici kullanmadan ust uste kazanma
        public static int dailyLast, dailyStreak, dailyBest;           // gunun halisi
        public static string stars = "";      // bolum basina en iyi yildiz ('0'..'3'), indeks = bolum-1
        public static bool remind, remindAsked;
        public static bool noAds;
        public static int interCount;
        public static int rated;
        public static int milestones;         // bit: 1=durak 1 ... (kutlamalar)
        public static string ach = "";        // kazanilan rozetler (virgullu id)
        public static long savedAt;
        public static bool reduceMotion;
        public static bool big;                // buyuk yazi
        // istatistikler
        public static int stCarpets, stGum, stItems, stStones, stKnots, stTears, stStubborn, stHints, stDaily, stSeconds, stPerfect;
        public static int bookSeen;           // okunmus album kartlari (bit)
        public static int album;              // temizlenmis hali turleri (bit, PHCarpetArt sirasi)
        public static int decor;              // dukkana yerlestirilen esyalar (bit, PHShopDecor sirasi)
        public static int itemsSeen;          // bulunan kayip esya turleri (bit)
        public static int v2;
        public static int journey;            // odulu verilen duraklar (bit)
        // guclendiriciler: oyun ici (super firca, buhar bombasi, su +, miknatis), bolum oncesi (bol su, super baslangic)
        public static int bWide, bBomb, bWater, bMagnet, bStartWater, bStartWide;
        public static int giftDay, giftLast;   // 30 gunluk hediye takvimi
        // v2.1: Haftanin Dev Halisi (PHWeekRug): hafta no, yildiz, alinan odul bitleri, gorulen parca; tam temizlenen hafta. adDay/adCount: Carsi'da bedava jeton (gunde 3)
        public static int wkKey, wkStars, wkClaim, wkSeen, stWeeks, adDay, adCount;
        public static bool Loaded;

        // eski arayuz kodunun beklediği adlar (Carsi/hediye takvimi ortak kod): ayni stoklara yonlenir
        public static int bUndo { get => bWide; set => bWide = value; }
        public static int bStrainer { get => bBomb; set => bBomb = value; }
        public static int bGlass { get => bWater; set => bWater = value; }
        public static int bHint { get => bMagnet; set => bMagnet = value; }
        public static int bMoves3 { get => bStartWater; set => bStartWater = value; }
        public static int bStartGlass { get => bStartWide; set => bStartWide = value; }

        [System.Serializable]
        class Snap
        {
            public int level, coins, tutorialDone, levelsPlayed, bestStreak, streak, dailyLast, dailyStreak, dailyBest;
            public string stars, ach;
            public int rated, milestones;
            public int stCarpets, stGum, stItems, stStones, stKnots, stTears, stStubborn, stHints, stDaily, stSeconds, stPerfect;
            public int bookSeen, album, decor, itemsSeen;
            public bool remindAsked, noAds;
            public long savedAt;
            public int v2, journey, bWide, bBomb, bWater, bMagnet, bStartWater, bStartWide, giftDay, giftLast;
            public int wkKey, wkStars, wkClaim, wkSeen, stWeeks, adDay, adCount;
        }

        static Snap ToSnap() => new Snap
        {
            level = level, coins = coins, tutorialDone = tutorialDone, levelsPlayed = levelsPlayed, bestStreak = bestStreak, streak = streak,
            dailyLast = dailyLast, dailyStreak = dailyStreak, dailyBest = dailyBest, stars = stars, ach = ach, rated = rated, milestones = milestones,
            stCarpets = stCarpets, stGum = stGum, stItems = stItems, stStones = stStones, stKnots = stKnots, stTears = stTears, stStubborn = stStubborn,
            stHints = stHints, stDaily = stDaily, stSeconds = stSeconds, stPerfect = stPerfect,
            bookSeen = bookSeen, album = album, decor = decor, itemsSeen = itemsSeen, remindAsked = remindAsked, noAds = noAds, savedAt = savedAt,
            v2 = v2, journey = journey, bWide = bWide, bBomb = bBomb, bWater = bWater, bMagnet = bMagnet, bStartWater = bStartWater, bStartWide = bStartWide,
            giftDay = giftDay, giftLast = giftLast,
            wkKey = wkKey, wkStars = wkStars, wkClaim = wkClaim, wkSeen = wkSeen, stWeeks = stWeeks, adDay = adDay, adCount = adCount,
        };

        static void FromSnap(Snap n)
        {
            level = Mathf.Max(1, n.level); coins = n.coins; tutorialDone = n.tutorialDone; levelsPlayed = n.levelsPlayed; bestStreak = n.bestStreak;
            streak = n.streak; dailyLast = n.dailyLast; dailyStreak = n.dailyStreak; dailyBest = n.dailyBest;
            stars = n.stars ?? ""; ach = n.ach ?? ""; rated = n.rated; milestones = n.milestones; remindAsked = n.remindAsked; savedAt = n.savedAt;
            noAds = noAds || n.noAds;
            stCarpets = n.stCarpets; stGum = n.stGum; stItems = n.stItems; stStones = n.stStones; stKnots = n.stKnots; stTears = n.stTears;
            stStubborn = n.stStubborn; stHints = n.stHints; stDaily = n.stDaily; stSeconds = n.stSeconds; stPerfect = n.stPerfect;
            bookSeen = n.bookSeen; album = n.album; decor = n.decor; itemsSeen = n.itemsSeen;
            v2 = n.v2; journey = n.journey; bWide = n.bWide; bBomb = n.bBomb; bWater = n.bWater; bMagnet = n.bMagnet;
            bStartWater = n.bStartWater; bStartWide = n.bStartWide; giftDay = n.giftDay; giftLast = n.giftLast;
            wkKey = n.wkKey; wkStars = n.wkStars; wkClaim = n.wkClaim; wkSeen = n.wkSeen; stWeeks = n.stWeeks; adDay = n.adDay; adCount = n.adCount;
            totalStarsCache = -1;
        }

        public const int StartCoins = 300;
        public const int OldPlayerGift = 500;

        // ilk acilis: baslangic jetonu + her guclendiriciden biraz; eski Dedemin Deposu oyuncusu: reklamsiz korunur + hediye
        static void FirstRun()
        {
            if (v2 != 0) return;
            coins = StartCoins;
            bWide += 2; bBomb += 1; bWater += 2; bMagnet += 1; bStartWater += 1; bStartWide += 1;
            if (PlayerPrefs.GetInt("dd3_noAds", 0) == 1) noAds = true;
            if (PlayerPrefs.GetInt("dd3_carpets", 0) > 0) coins += OldPlayerGift;
            v2 = 1;
        }
        public static bool OldPlayer => PlayerPrefs.GetInt("dd3_carpets", 0) > 0;

        static long Score(Snap n)
        {
            int st = 0;
            if (n.stars != null) foreach (var c in n.stars) st += c - '0';
            return (long)n.level * 100000 + st * 10 + (string.IsNullOrEmpty(n.ach) ? 0 : n.ach.Split(',').Length);
        }

        static void CloudMerge()
        {
            string json = PHCloud.Pull();
            if (string.IsNullOrEmpty(json)) return;
            Snap c;
            try { c = JsonUtility.FromJson<Snap>(json); } catch (System.Exception) { return; }
            if (c == null) return;
            var local = ToSnap();
            long sc = Score(c), sl = Score(local);
            if (sc > sl || (sc == sl && c.savedAt > local.savedAt)) { FromSnap(c); SavePrefs(); }
        }

        public static void PushCloud()
        {
            if (Loaded) PHCloud.Push(JsonUtility.ToJson(ToSnap()));
        }

        public static int StarsOf(int level)
        {
            int i = level - 1;
            return i >= 0 && i < stars.Length ? stars[i] - '0' : 0;
        }

        public static bool SetStars(int level, int n)
        {
            if (level < 1 || n <= StarsOf(level)) return false;
            var sb = new System.Text.StringBuilder(stars);
            while (sb.Length < level) sb.Append('0');
            sb[level - 1] = (char)('0' + Mathf.Clamp(n, 0, 3));
            stars = sb.ToString();
            totalStarsCache = -1;
            return true;
        }

        static int totalStarsCache = -1;
        public static void InvalidateStars() => totalStarsCache = -1;
        public static int TotalStars()
        {
            if (totalStarsCache >= 0) return totalStarsCache;
            int t = 0;
            foreach (var c in stars) t += c - '0';
            totalStarsCache = t;
            return t;
        }

        public static int DateKey(System.DateTime d) => d.Year * 10000 + d.Month * 100 + d.Day;
        public static int Today => DateKey(System.DateTime.Now);
        public static int Yesterday => DateKey(System.DateTime.Now.Date.AddDays(-1));
        public static bool DailyDoneToday => dailyLast == Today;
        // seri kurtarma: en az 3 gunluk seri, yalniz 1 gun kacirildiysa (reklamla) geri alinabilir
        public static int LostStreak => dailyStreak >= 3 && dailyLast == DateKey(System.DateTime.Now.Date.AddDays(-2)) ? dailyStreak : 0;
        public static void SaveStreak() { if (LostStreak <= 0) return; dailyLast = Yesterday; Save(); }
        // Carsi'da reklamla bedava jeton
        public const int FreeCoins = 60, FreePerDay = 3;
        public static int FreeLeft => adDay == Today ? Mathf.Max(0, FreePerDay - adCount) : FreePerDay;
        public static void TakeFree() { if (adDay != Today) { adDay = Today; adCount = 0; } adCount++; coins += FreeCoins; Save(); }
        public static int DailyStreakNow => (dailyLast == Today || dailyLast == Yesterday) ? dailyStreak : 0;

        static int I(string k, int d = 0) => PlayerPrefs.GetInt(P + k, d);
        static void S(string k, int v) => PlayerPrefs.SetInt(P + k, v);

        public static void Load(bool cloud = true)
        {
            level = Mathf.Max(1, I("level", 1));
            coins = I("coins", 0);
            sfx = I("sfx", 1) == 1;
            music = I("mus", 1) == 1;
            haptics = I("hap", 1) == 1;
            reduceMotion = I("rm", PHPlatform.SystemReduceMotion() ? 1 : 0) == 1; big = I("big") == 1;
            lang = PlayerPrefs.GetString(P + "lang", PHLoc.SystemLang());
            tutorialDone = I("tut"); levelsPlayed = I("played"); bestStreak = I("best"); streak = I("streak");
            dailyLast = I("dLast"); dailyStreak = I("dStreak"); dailyBest = I("dBest");
            stars = PlayerPrefs.GetString(P + "stars", "");
            remind = I("remind") == 1; remindAsked = I("remindAsked") == 1;
            rated = I("rated"); milestones = I("miles"); noAds = I("noAds") == 1; interCount = I("inter");
            ach = PlayerPrefs.GetString(P + "ach", "");
            long.TryParse(PlayerPrefs.GetString(P + "savedAt", "0"), out savedAt);
            stCarpets = I("sCarp"); stGum = I("sGum"); stItems = I("sItem"); stStones = I("sStone"); stKnots = I("sKnot"); stTears = I("sTear");
            stStubborn = I("sStub"); stHints = I("sHint"); stDaily = I("sDaily"); stSeconds = I("sSec"); stPerfect = I("sPerf");
            bookSeen = I("book"); album = I("album"); decor = I("decor"); itemsSeen = I("items");
            v2 = I("v2"); journey = I("jrny");
            bWide = I("bWide"); bBomb = I("bBomb"); bWater = I("bWater"); bMagnet = I("bMag"); bStartWater = I("bSWat"); bStartWide = I("bSWid");
            giftDay = I("gDay"); giftLast = I("gLast");
            wkKey = I("wkKey"); wkStars = I("wkStars"); wkClaim = I("wkClaim"); wkSeen = I("wkSeen"); stWeeks = I("sWeek"); adDay = I("adDay"); adCount = I("adCnt");
            FirstRun();
            totalStarsCache = -1;
            Loaded = true;
            if (cloud) CloudMerge();
        }

        public static void Save()
        {
            if (!Loaded) return;
            savedAt = System.DateTime.UtcNow.Ticks;
            SavePrefs();
        }

        static void SavePrefs()
        {
            S("level", level); S("coins", coins); S("sfx", sfx ? 1 : 0); S("mus", music ? 1 : 0); S("hap", haptics ? 1 : 0);
            PlayerPrefs.SetString(P + "lang", lang);
            S("tut", tutorialDone); S("played", levelsPlayed); S("best", bestStreak); S("streak", streak);
            S("dLast", dailyLast); S("dStreak", dailyStreak); S("dBest", dailyBest);
            PlayerPrefs.SetString(P + "stars", stars);
            S("remind", remind ? 1 : 0); S("remindAsked", remindAsked ? 1 : 0);
            S("rated", rated); S("miles", milestones); S("noAds", noAds ? 1 : 0); S("inter", interCount);
            PlayerPrefs.SetString(P + "ach", ach);
            PlayerPrefs.SetString(P + "savedAt", savedAt.ToString());
            S("rm", reduceMotion ? 1 : 0); S("big", big ? 1 : 0);
            S("sCarp", stCarpets); S("sGum", stGum); S("sItem", stItems); S("sStone", stStones); S("sKnot", stKnots); S("sTear", stTears);
            S("sStub", stStubborn); S("sHint", stHints); S("sDaily", stDaily); S("sSec", stSeconds); S("sPerf", stPerfect);
            S("book", bookSeen); S("album", album); S("decor", decor); S("items", itemsSeen);
            S("v2", v2); S("jrny", journey);
            S("bWide", bWide); S("bBomb", bBomb); S("bWater", bWater); S("bMag", bMagnet); S("bSWat", bStartWater); S("bSWid", bStartWide);
            S("gDay", giftDay); S("gLast", giftLast);
            S("wkKey", wkKey); S("wkStars", wkStars); S("wkClaim", wkClaim); S("wkSeen", wkSeen); S("sWeek", stWeeks); S("adDay", adDay); S("adCnt", adCount);
            PlayerPrefs.Save();
        }

        public static void ResetProgress()
        {
            string keepLang = lang;
            bool s = sfx, h = haptics, m = music, rm = reduceMotion, na = noAds, bg = big;
            foreach (var k in new[] { "level", "coins", "tut", "played", "best", "streak", "dLast", "dStreak", "dBest", "stars", "rated", "miles", "inter", "ach",
                                      "sCarp", "sGum", "sItem", "sStone", "sKnot", "sTear", "sStub", "sHint", "sDaily", "sSec", "sPerf",
                                      "book", "album", "decor", "items", "v2", "jrny", "bWide", "bBomb", "bWater", "bMag", "bSWat", "bSWid", "gDay", "gLast", "wkKey", "wkStars", "wkClaim", "wkSeen", "sWeek", "adDay", "adCnt" })
                PlayerPrefs.DeleteKey(P + k);
            Load(false);
            totalStarsCache = -1;
            lang = keepLang; sfx = s; haptics = h; music = m; reduceMotion = rm; noAds = na; big = bg;
            Save();
            PushCloud();
        }
    }
}
