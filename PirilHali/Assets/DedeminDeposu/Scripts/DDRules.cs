using UnityEngine;

// Oyunun kurallari ve dengesi: 10 bolum x 25 hali, oduller, fiyatlar, hangi halida hangi kir, hikaye notlari.
// Rakamlari degistirmek icin burasi tek yer.
public static class DDRules
{
    // ---------- Bolumler ----------
    public const int CarpetsPerChapter = 25;
    public const int ChapterCount = 10;
    public const int TotalCarpets = CarpetsPerChapter * ChapterCount;   // 250
    public static int CarpetNo => DDSave.carpetsCleaned + 1;
    public static int Chapter => Mathf.Min(ChapterCount, (CarpetNo - 1) / CarpetsPerChapter + 1);
    public static int InChapter => (CarpetNo - 1) % CarpetsPerChapter + 1;
    public static int ChapterOf(int carpetNo) => Mathf.Min(ChapterCount, (carpetNo - 1) / CarpetsPerChapter + 1);
    public static bool IsFinalCarpet(int carpetNo) => carpetNo == TotalCarpets;
    public static bool Endless => CarpetNo > TotalCarpets;
    public static int EndlessLevel => Mathf.Max(0, (DDSave.carpetsCleaned - TotalCarpets) / CarpetsPerChapter);

    // ---------- Hali turleri (albüm sirasi) ----------
    public static readonly string[] CarpetTypes =
    {
        "hali_01_madalyon", "hali_02_kilim", "hali_03_yolluk", "hali_04_yildiz", "hali_05_ipek",
        "hali_06_antika", "hali_07_saray", "hali_08_ucan"
    };
    public static int TypeIndex(string image) => System.Array.IndexOf(CarpetTypes, image);

    // ---------- Atolye: cirak, kurutma ipi, otomatik hat ----------
    public const int ApprenticeChapter = 5;
    public const int ApprenticePrice = 1500;
    public const int AutoLineChapter = 7;
    public const int AutoLinePrice = 6000;
    public static readonly int[] ApprenticeSpeedCosts = { 800, 1400, 2200, 3200, 4500 };
    public static readonly int[] RopeCosts = { 600, 1100, 1800, 2800 };
    public const float DryTime = 40f;                  // saniye
    public const float OfflineCapHours = 4f;
    public const float OfflineRate = 0.35f;            // Riza sen yokken daha yavas calisir (cay molasi)

    public static int RopeCapacity => 3 + 2 * DDSave.ropeLvl;   // 3..11
    // bir halinin yikanma suresi (saniye)
    public static float ApprenticeWashTime => 120f * Mathf.Pow(0.85f, DDSave.apprenticeLvl) * (DDSave.autoLine ? 0.75f : 1f);
    // ciragin yikadigi bir halinin satis degeri (oyuncunun elle yikadigindan dusuk)
    public static int ApprenticeValue
    {
        get
        {
            int c = Mathf.Min(Chapter, ChapterCount);
            return Mathf.Max(5, Mathf.RoundToInt((15 + 6 * (c - 1) + 8) * 0.6f * ValueMult));
        }
    }

    // ---------- Ekonomi ----------
    public static float RareChance => CarpetNo > TotalCarpets ? 0.12f : 0.08f;
    public static readonly int[] BrushWidthCosts = { 20, 35, 55, 80, 110, 150, 200, 260 };
    public static readonly int[] BrushPowerCosts = { 25, 40, 60, 90, 125, 170, 225, 290 };
    public static readonly int[] ValueCosts = { 100, 250, 500, 900, 1500 };

    public static float BrushRadiusPx => 12f + 1.5f * DDSave.brushWidthLvl;
    public static float BrushMult => 1f + 0.1f * DDSave.brushPowerLvl;
    public static float ValueMult => 1f + 0.15f * DDSave.valueLvl;

    // ---------- Bir halinin ozellikleri ----------
    public class CarpetSpec
    {
        public int no, chapter;
        public string image;
        public bool rare, silk, final;
        public float mudCover, stainCover;    // 0 = her yer kapli, 2 = hic yok (gurultu esigi)
        public bool hair, spots, grime;
        public int reward;
    }

    public static CarpetSpec Spec(int no, bool rare)
    {
        var s = new CarpetSpec { no = no, chapter = ChapterOf(no), rare = rare };
        int c = s.chapter;
        int i = (no - 1) % CarpetsPerChapter + 1;  // bolum icindeki sira
        // her hali icin sabit tohum: ayni hali hep ayni ozellikleri alir
        var r = new System.Random(no * 7919 + 13);

        // ---- hangi hali ----
        s.final = IsFinalCarpet(no);
        if (s.final) s.image = "hali_08_ucan";
        else if (rare) s.image = no > TotalCarpets && r.NextDouble() < 0.25 ? "hali_08_ucan" : "hali_07_saray";
        else if (no == 1) s.image = "hali_01_madalyon";
        else
        {
            string[] pool;
            if (c <= 1) pool = new[] { "hali_01_madalyon", "hali_02_kilim", "hali_04_yildiz" };
            else if (c <= 5) pool = new[] { "hali_01_madalyon", "hali_02_kilim", "hali_03_yolluk", "hali_04_yildiz" };
            else if (c <= 7) pool = new[] { "hali_01_madalyon", "hali_02_kilim", "hali_03_yolluk", "hali_04_yildiz", "hali_05_ipek" };
            else pool = new[] { "hali_01_madalyon", "hali_02_kilim", "hali_03_yolluk", "hali_04_yildiz", "hali_05_ipek", "hali_06_antika", "hali_06_antika" };
            s.image = pool[r.Next(pool.Length)];
            if (c >= 9 && r.NextDouble() < 0.12) s.image = "hali_07_saray";
        }
        s.silk = s.image == "hali_05_ipek";

        // ---- camur: 1. bolumde yavas yavas gelir ----
        if (c == 1) s.mudCover = i == 1 ? 0.62f : (i == 2 ? 0.45f : (i == 3 ? 0.3f : 0f));
        else s.mudCover = (float)(r.NextDouble() * 0.25);

        // ---- leke: 2. bolumde hortumla birlikte gelir ----
        if (c == 1) s.stainCover = 2f;
        else if (c == 2) s.stainCover = i == 1 ? 0.55f : (i == 2 ? 0.4f : (i == 3 ? 0.25f : (float)(r.NextDouble() * 0.3)));
        else s.stainCover = r.NextDouble() < 0.75 ? (float)(r.NextDouble() * 0.35) : 2f;

        // ---- ozel katmanlar ----
        s.hair = c == 3 ? i >= 2 && r.NextDouble() < 0.8 : (c > 3 && r.NextDouble() < 0.35);
        s.spots = c == 4 ? i >= 2 && r.NextDouble() < 0.8 : (c > 4 && r.NextDouble() < 0.4);
        s.grime = s.image == "hali_06_antika" || (c >= 9 && r.NextDouble() < 0.3);

        // ---- final halisi: her sey var ----
        if (s.final) { s.mudCover = 0f; s.stainCover = 0.1f; s.hair = true; s.spots = true; s.grime = true; }

        s.reward = Reward(s);
        return s;
    }

    public static int Reward(CarpetSpec s)
    {
        int c = s.chapter;
        float raw = 15 + 6 * (c - 1);
        if (s.mudCover < 1f) raw += 8;
        if (s.stainCover < 1f) raw += 10 + 3 * c;
        if (s.hair) raw += 10;
        if (s.spots) raw += 12;
        if (s.grime) raw += 15;
        if (s.silk) raw *= 1.5f;
        int r = Mathf.RoundToInt(raw * ValueMult);
        if (s.rare) r *= 3;
        if (s.final) r *= 5;
        return r;
    }

    // ---------- Halilarin arasindan cikan hikaye parcalari (bolum basina 2) ----------
    public struct Note
    {
        public string icon, titleKey, textKey;
        public Note(string i, string t, string x) { icon = i; titleKey = t; textKey = x; }
    }

    static readonly (int carpet, string icon, string title)[] NoteTable =
    {
        (5, "ikon_not", "note.t.note"), (18, "ikon_fotograf", "note.t.photo"),
        (30, "ikon_not", "note.t.note"), (43, "ikon_not", "note.t.letter"),
        (55, "ikon_fotograf", "note.t.photo"), (68, "ikon_not", "note.t.note"),
        (80, "ikon_not", "note.t.receipt"), (93, "ikon_not", "note.t.note"),
        (105, "ikon_not", "note.t.letter"), (118, "ikon_anahtar", "note.t.key"),
        (130, "ikon_not", "note.t.note"), (143, "ikon_not", "note.t.clipping"),
        (155, "ikon_fotograf", "note.t.photo"), (168, "ikon_not", "note.t.note"),
        (180, "ikon_not", "note.t.letter"), (193, "ikon_not", "note.t.note"),
        (205, "ikon_not", "note.t.map"), (218, "ikon_not", "note.t.note"),
        (230, "ikon_not", "note.t.letter"), (243, "ikon_not", "note.t.note"),
    };

    public static int NoteCount => NoteTable.Length;
    public static int NoteCarpet(int k) => NoteTable[k].carpet;
    public static Note NoteByIndex(int k) => new Note(NoteTable[k].icon, NoteTable[k].title, "note." + (k + 1));

    public static bool NoteFor(int carpetNo, out Note note)
    {
        for (int k = 0; k < NoteTable.Length; k++)
        {
            if (NoteTable[k].carpet != carpetNo) continue;
            note = new Note(NoteTable[k].icon, NoteTable[k].title, "note." + (k + 1));
            return true;
        }
        note = default;
        return false;
    }

    // ---------- Depo gorseli: yigin bolumler ilerledikce kuculur ----------
    public static string DepotFor(int chaptersDone)
    {
        if (chaptersDone <= 2) return "Backgrounds/depo_1";
        if (chaptersDone <= 6) return "Backgrounds/depo_2";
        return "Backgrounds/depo_3";
    }

    public static string ChapterQuote(int chapter) => "ch.q" + Mathf.Clamp(chapter, 1, 10);
}
