using UnityEngine;

// Oyuncunun ilerlemesi. Cihazda saklanir (PlayerPrefs).
public static class DDSave
{
    public static int coins;
    public static int carpetsCleaned;
    public static int brushWidthLvl, brushPowerLvl, valueLvl;
    public static int ownedTools;                    // bit maskesi: 1 << (int)DDTool
    public static int[] toolLevels = new int[6];     // alet guc seviyeleri
    public static bool introSeen;
    public static int tutorialStep;
    public static int tipsSeen;                      // bit maskesi: hangi katman/alet ipucu gosterildi
    public static bool soundOn = true;
    public static int notesFound;
    public static string lang = "tr";

    // ayarlar ve para kazanma (4. asama)
    public static float musicVol = 1f, sfxVol = 1f;
    public static bool vibrateOn = true, analyticsOn = true, noAds, masterPack;
    public static long lastAdTicks, allowanceTicks;   // son ara reklam / son dede harcligi
    public static int carpetsSinceAd;
    public static long saveStamp;                     // bulut kaydinda hangisi yeni

    // atolye (2. asama)
    public static bool apprenticeOwned, autoLine, finaleSeen;
    public static int apprenticeLvl, ropeLvl;
    public static float apprenticeProgress;         // 0..1 su an yikanan hali
    public static string rope = "";                 // ipteki halilar: "tur:kalanKuruma;tur:kalan"
    public static long lastSeenTicks;               // cevrimdisi kazanc icin son gorulme (UTC)
    public static int[] carpetTypeCounts = new int[9];
    public static int apprenticeWashed;             // cirak toplam kac hali yikadi

    const string P = "dd3_";

    public static void Load()
    {
        coins = PlayerPrefs.GetInt(P + "coins", 0);
        carpetsCleaned = PlayerPrefs.GetInt(P + "carpets", 0);
        brushWidthLvl = PlayerPrefs.GetInt(P + "bw", 0);
        brushPowerLvl = PlayerPrefs.GetInt(P + "bp", 0);
        valueLvl = PlayerPrefs.GetInt(P + "val", 0);
        ownedTools = PlayerPrefs.GetInt(P + "tools", 1);
        for (int i = 0; i < toolLevels.Length; i++) toolLevels[i] = PlayerPrefs.GetInt(P + "tl" + i, 0);
        introSeen = PlayerPrefs.GetInt(P + "intro", 0) == 1;
        tutorialStep = PlayerPrefs.GetInt(P + "tut", 0);
        tipsSeen = PlayerPrefs.GetInt(P + "tips", 0);
        soundOn = PlayerPrefs.GetInt(P + "sound", 1) == 1;
        notesFound = PlayerPrefs.GetInt(P + "notes", 0);
        lang = PlayerPrefs.GetString(P + "lang", DDLoc.DefaultLang());
        musicVol = PlayerPrefs.GetFloat(P + "musicVol", 1f);
        sfxVol = PlayerPrefs.GetFloat(P + "sfxVol", 1f);
        vibrateOn = PlayerPrefs.GetInt(P + "vib", 1) == 1;
        analyticsOn = PlayerPrefs.GetInt(P + "analytics", 1) == 1;
        noAds = PlayerPrefs.GetInt(P + "noAds", 0) == 1;
        masterPack = PlayerPrefs.GetInt(P + "master", 0) == 1;
        long.TryParse(PlayerPrefs.GetString(P + "lastAd", "0"), out lastAdTicks);
        long.TryParse(PlayerPrefs.GetString(P + "allow", "0"), out allowanceTicks);
        long.TryParse(PlayerPrefs.GetString(P + "stamp", "0"), out saveStamp);
        carpetsSinceAd = PlayerPrefs.GetInt(P + "sinceAd", 0);
        apprenticeOwned = PlayerPrefs.GetInt(P + "app", 0) == 1;
        autoLine = PlayerPrefs.GetInt(P + "auto", 0) == 1;
        finaleSeen = PlayerPrefs.GetInt(P + "final", 0) == 1;
        apprenticeLvl = PlayerPrefs.GetInt(P + "appLvl", 0);
        ropeLvl = PlayerPrefs.GetInt(P + "rope", 0);
        apprenticeProgress = PlayerPrefs.GetFloat(P + "appProg", 0f);
        rope = PlayerPrefs.GetString(P + "ropeData", "");
        long.TryParse(PlayerPrefs.GetString(P + "seen", "0"), out lastSeenTicks);
        for (int i = 0; i < carpetTypeCounts.Length; i++) carpetTypeCounts[i] = PlayerPrefs.GetInt(P + "ct" + i, 0);
        apprenticeWashed = PlayerPrefs.GetInt(P + "appWashed", 0);
    }

    public static void Save()
    {
        PlayerPrefs.SetInt(P + "coins", coins);
        PlayerPrefs.SetInt(P + "carpets", carpetsCleaned);
        PlayerPrefs.SetInt(P + "bw", brushWidthLvl);
        PlayerPrefs.SetInt(P + "bp", brushPowerLvl);
        PlayerPrefs.SetInt(P + "val", valueLvl);
        PlayerPrefs.SetInt(P + "tools", ownedTools);
        for (int i = 0; i < toolLevels.Length; i++) PlayerPrefs.SetInt(P + "tl" + i, toolLevels[i]);
        PlayerPrefs.SetInt(P + "intro", introSeen ? 1 : 0);
        PlayerPrefs.SetInt(P + "tut", tutorialStep);
        PlayerPrefs.SetInt(P + "tips", tipsSeen);
        PlayerPrefs.SetInt(P + "sound", soundOn ? 1 : 0);
        PlayerPrefs.SetInt(P + "notes", notesFound);
        PlayerPrefs.SetString(P + "lang", lang);
        PlayerPrefs.SetFloat(P + "musicVol", musicVol);
        PlayerPrefs.SetFloat(P + "sfxVol", sfxVol);
        PlayerPrefs.SetInt(P + "vib", vibrateOn ? 1 : 0);
        PlayerPrefs.SetInt(P + "analytics", analyticsOn ? 1 : 0);
        PlayerPrefs.SetInt(P + "noAds", noAds ? 1 : 0);
        PlayerPrefs.SetInt(P + "master", masterPack ? 1 : 0);
        PlayerPrefs.SetString(P + "lastAd", lastAdTicks.ToString());
        PlayerPrefs.SetString(P + "allow", allowanceTicks.ToString());
        saveStamp = System.DateTime.UtcNow.Ticks;
        PlayerPrefs.SetString(P + "stamp", saveStamp.ToString());
        PlayerPrefs.SetInt(P + "sinceAd", carpetsSinceAd);
        PlayerPrefs.SetInt(P + "app", apprenticeOwned ? 1 : 0);
        PlayerPrefs.SetInt(P + "auto", autoLine ? 1 : 0);
        PlayerPrefs.SetInt(P + "final", finaleSeen ? 1 : 0);
        PlayerPrefs.SetInt(P + "appLvl", apprenticeLvl);
        PlayerPrefs.SetInt(P + "rope", ropeLvl);
        PlayerPrefs.SetFloat(P + "appProg", apprenticeProgress);
        PlayerPrefs.SetString(P + "ropeData", rope);
        PlayerPrefs.SetString(P + "seen", System.DateTime.UtcNow.Ticks.ToString());
        for (int i = 0; i < carpetTypeCounts.Length; i++) PlayerPrefs.SetInt(P + "ct" + i, carpetTypeCounts[i]);
        PlayerPrefs.SetInt(P + "appWashed", apprenticeWashed);
        PlayerPrefs.Save();
    }

    // dil ve ses tercihi korunur, oyun ilerlemesi silinir
    public static void ResetAll()
    {
        string keepLang = lang;
        bool keepSound = soundOn;
        // satin alinanlar ve ayarlar silinmez (bunlar 'P + k' listesinde yok)
        foreach (var k in new[] { "coins", "carpets", "bw", "bp", "val", "tools", "intro", "tut", "tips", "notes",
                                  "app", "auto", "final", "appLvl", "rope", "appProg", "ropeData", "seen", "appWashed",
                                  "lastAd", "allow", "sinceAd" })
            PlayerPrefs.DeleteKey(P + k);
        for (int i = 0; i < carpetTypeCounts.Length; i++) PlayerPrefs.DeleteKey(P + "ct" + i);
        for (int i = 0; i < toolLevels.Length; i++) PlayerPrefs.DeleteKey(P + "tl" + i);
        PlayerPrefs.Save();
        Load();
        lang = keepLang;
        soundOn = keepSound;
        Save();
    }

    // ---------- Bulut kaydi icin tek parca anlik goruntu ----------
    [System.Serializable]
    class Snapshot
    {
        public int v = 1, coins, carpets, bw, bp, val, tools, tut, tips, notes, appLvl, rope, appWashed;
        public int[] toolLevels, typeCounts;
        public bool intro, app, auto, final, noAds, master;
        public float appProg;
        public string ropeData, stamp;
    }

    public static string ToJson()
    {
        var s = new Snapshot
        {
            coins = coins, carpets = carpetsCleaned, bw = brushWidthLvl, bp = brushPowerLvl, val = valueLvl, tools = ownedTools,
            tut = tutorialStep, tips = tipsSeen, notes = notesFound, appLvl = apprenticeLvl, rope = ropeLvl, appWashed = apprenticeWashed,
            toolLevels = toolLevels, typeCounts = carpetTypeCounts, intro = introSeen, app = apprenticeOwned, auto = autoLine,
            final = finaleSeen, noAds = noAds, master = masterPack, appProg = apprenticeProgress, ropeData = DDSave.rope,
            stamp = saveStamp.ToString()
        };
        return JsonUtility.ToJson(s);
    }

    // buluttaki kayit; false = gecersiz
    public static bool FromJson(string json)
    {
        Snapshot s;
        try { s = JsonUtility.FromJson<Snapshot>(json); } catch { return false; }
        if (s == null || s.v < 1) return false;
        coins = s.coins; carpetsCleaned = s.carpets; brushWidthLvl = s.bw; brushPowerLvl = s.bp; valueLvl = s.val; ownedTools = s.tools;
        tutorialStep = s.tut; tipsSeen = s.tips; notesFound = s.notes; apprenticeLvl = s.appLvl; ropeLvl = s.rope; apprenticeWashed = s.appWashed;
        if (s.toolLevels != null) for (int i = 0; i < toolLevels.Length && i < s.toolLevels.Length; i++) toolLevels[i] = s.toolLevels[i];
        if (s.typeCounts != null) for (int i = 0; i < carpetTypeCounts.Length && i < s.typeCounts.Length; i++) carpetTypeCounts[i] = s.typeCounts[i];
        introSeen = s.intro; apprenticeOwned = s.app; autoLine = s.auto; finaleSeen = s.final;
        noAds |= s.noAds; masterPack |= s.master;   // satin alinanlar asla geri alinmaz
        apprenticeProgress = s.appProg; rope = s.ropeData ?? "";
        Save();
        return true;
    }

    // bir kayitta ne kadar ilerleme var (hangisi daha ileri karsilastirmak icin)
    public static int ProgressOf(string json)
    {
        try { var s = JsonUtility.FromJson<Snapshot>(json); return s == null ? -1 : s.carpets; } catch { return -1; }
    }

    public static bool TipSeen(int bit) => (tipsSeen & (1 << bit)) != 0;
    public static void MarkTip(int bit) { tipsSeen |= 1 << bit; Save(); }
}
