using UnityEngine;

// Kir katmanlari (ustten alta) ve aletlerin tanimlari.
public enum DDLayer { Hair = 0, Dust = 1, Mud = 2, Spot = 3, Grime = 4, Stain = 5 }
public enum DDTool { Brush = 0, Hose = 1, Roller = 2, Remover = 3, Pressure = 4, Steam = 5 }

public class DDToolDef
{
    public DDTool id;
    public string key;            // ceviri anahtari: tool.brush ...
    public string icon;           // Icons/...
    public int unlockChapter;     // dukkanda gorunmeye basladigi bolum
    public int price;             // satin alma fiyati (el fircasi icin 0)
    public float radiusPx;        // kir dokusu pikseli (75 piksel = 1 dunya birimi)
    public float[] power;         // katman basina, her damgada silinen oran (DDLayer sirasiyla)
    public string cursor;         // imlec gorseli
    public float cursorWidth;     // dunya birimi
    public Vector2 cursorPivot;   // aletin temizleyen ucu
    public string loop;           // calisirken calan ses dongusu
    public float loopVolume;
    public int[] upgradeCosts;    // guc gelistirmeleri (el fircasinda ayri sistem var)
    public float upgradeStep;     // her seviyede guc artisi
    public bool damagesSilk;
    public Color particle;        // efekt rengi
}

public static class DDTools
{
    public const int LayerCount = 6;
    public static readonly string[] LayerKeys = { "layer.hair", "layer.dust", "layer.mud", "layer.spot", "layer.grime", "layer.stain" };

    //                                   tuy   toz    camur  kahve  kuf    leke
    public static readonly DDToolDef[] All =
    {
        new DDToolDef {
            id = DDTool.Brush, key = "tool.brush", icon = "Icons/ikon_el_fircasi", unlockChapter = 1, price = 0,
            radiusPx = 12f, power = new[] { 0.012f, 0.09f, 0.035f, 0.006f, 0.01f, 0.008f },
            cursor = "Characters/torun_eller_firca", cursorWidth = 1.6f, cursorPivot = new Vector2(0.39f, 0.12f),
            loop = null, loopVolume = 0f, upgradeCosts = new int[0], upgradeStep = 0f, particle = new Color(0.78f, 0.72f, 0.6f) },
        new DDToolDef {
            id = DDTool.Hose, key = "tool.hose", icon = "Icons/ikon_hortum", unlockChapter = 2, price = 250,
            radiusPx = 30f, power = new[] { 0.01f, 0.05f, 0.02f, 0.01f, 0.02f, 0.16f },
            cursor = "Icons/ikon_hortum", cursorWidth = 0.95f, cursorPivot = new Vector2(0.89f, 0.75f),
            loop = "sfx_hortum", loopVolume = 0.32f, upgradeCosts = new[] { 150, 300, 500, 800 }, upgradeStep = 0.2f,
            particle = new Color(0.82f, 0.9f, 1f) },
        new DDToolDef {
            id = DDTool.Roller, key = "tool.roller", icon = "Icons/ikon_tuy_rulosu", unlockChapter = 3, price = 600,
            radiusPx = 26f, power = new[] { 0.35f, 0.03f, 0f, 0f, 0f, 0f },
            cursor = "Icons/ikon_tuy_rulosu", cursorWidth = 1.05f, cursorPivot = new Vector2(0.3f, 0.28f),
            loop = "sfx_rulo", loopVolume = 0.5f, upgradeCosts = new[] { 300, 600, 1000 }, upgradeStep = 0.25f,
            particle = new Color(0.85f, 0.82f, 0.78f) },
        new DDToolDef {
            id = DDTool.Remover, key = "tool.remover", icon = "Icons/ikon_leke_sokucu", unlockChapter = 4, price = 1200,
            radiusPx = 22f, power = new[] { 0f, 0f, 0f, 0.12f, 0.02f, 0.05f },
            cursor = "Icons/ikon_leke_sokucu", cursorWidth = 0.9f, cursorPivot = new Vector2(0.72f, 0.92f),
            loop = "sfx_sprey", loopVolume = 0.4f, upgradeCosts = new[] { 500, 1000, 1700 }, upgradeStep = 0.25f,
            particle = new Color(0.55f, 0.92f, 0.88f) },
        new DDToolDef {
            id = DDTool.Pressure, key = "tool.pressure", icon = "Icons/ikon_basincli", unlockChapter = 6, price = 2500,
            radiusPx = 24f, power = new[] { 0.05f, 0.12f, 0.12f, 0.03f, 0.05f, 0.3f },
            cursor = "Icons/ikon_basincli", cursorWidth = 1.2f, cursorPivot = new Vector2(0.95f, 0.74f),
            loop = "sfx_basinc", loopVolume = 0.4f, upgradeCosts = new[] { 1000, 1800, 3000 }, upgradeStep = 0.2f,
            damagesSilk = true, particle = new Color(0.85f, 0.93f, 1f) },
        new DDToolDef {
            id = DDTool.Steam, key = "tool.steam", icon = "Icons/ikon_buhar", unlockChapter = 8, price = 4500,
            radiusPx = 34f, power = new[] { 0f, 0.02f, 0.03f, 0.04f, 0.14f, 0.08f },
            cursor = "Icons/ikon_buhar", cursorWidth = 1.1f, cursorPivot = new Vector2(0.8f, 0.2f),
            loop = "sfx_buhar", loopVolume = 0.42f, upgradeCosts = new[] { 1500, 2500, 4000 }, upgradeStep = 0.2f,
            particle = new Color(1f, 1f, 1f) },
    };

    public static DDToolDef Get(DDTool t) => All[(int)t];

    public static bool Owned(DDTool t) => t == DDTool.Brush || (DDSave.ownedTools & (1 << (int)t)) != 0;
    public static void SetOwned(DDTool t) => DDSave.ownedTools |= 1 << (int)t;
    public static bool Available(DDTool t) => DDRules.Chapter >= Get(t).unlockChapter;
    public static bool AvailableChapter(int chapter) => DDRules.Chapter >= chapter;
    public static int Level(DDTool t) => DDSave.toolLevels[(int)t];

    // aletin bu kare icin gecerli yaricapi ve gucu (gelistirmeler dahil)
    public static float Radius(DDTool t) => t == DDTool.Brush ? DDRules.BrushRadiusPx : Get(t).radiusPx;
    public static float Mult(DDTool t) => t == DDTool.Brush ? DDRules.BrushMult : 1f + Get(t).upgradeStep * Level(t);

    // bu katman icin en uygun alet
    public static DDTool BestFor(DDLayer l)
    {
        switch (l)
        {
            case DDLayer.Hair: return DDTool.Roller;
            case DDLayer.Spot: return DDTool.Remover;
            case DDLayer.Grime: return DDTool.Steam;
            case DDLayer.Stain: return DDTool.Hose;
            default: return DDTool.Brush;
        }
    }
}
