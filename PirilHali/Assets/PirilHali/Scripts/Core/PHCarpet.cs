using System;
using System.Collections.Generic;

namespace PirilHali
{
    // v2.0 cekirdek kurallar (UnityEngine KULLANMAZ: tools/sim altinda dotnet ile de derlenip bot/denge testinde kosar).
    // Hali bir hucre izgarasidir (GW x GH). Her hucrede surekli kir katmanlari (0..100) ve bayraklar (islak, kopuklu) vardir.
    // Ayrik nesneler: sakiz, tas, kayip esya, sacak dugumu, yirtik. Su deposu = hamle siniri: aletle hali ustunde
    // surukledikce (hucre basina alet maliyeti) ve sakiz kazidikca azalir.

    public enum Lay { Dust, Mud, Coffee, Hair, Stubborn, Mold, Paint, Count }
    public enum Tool { Brush, Hose, Spray, Roller, Scraper, Steam, Comb, Needle, Count }
    public enum ObjKind { Gum, Stone, Item, Knot }

    public sealed class CarpetObj
    {
        public ObjKind kind;
        public float x, y;          // hucre koordinati (merkez)
        public int hp;              // sakiz 2, dugum 2, tas 1, esya 1
        public int variant;         // esya turu / sakiz rengi / tas sekli
        public bool done;           // toplandi / kazindi / cozuldu
        public bool revealed;       // kayip esya: ustundeki kir kalkti
    }

    public sealed class Tear
    {
        public float[] px, py;      // kirik cizgi (hucre koordinati)
        public bool[] sewn;         // parca basina dikildi mi
        public bool done;
    }

    // Bolum tanimi (uretilen). JSON yok: numara + tohum ile her zaman ayni.
    public sealed class LevelDef
    {
        public int n;                // bolum no (gunluk: 0)
        public int seed;
        public int tier;             // 0 kolay, 1 orta, 2 zor, 3 cok zor
        public string tag = "";      // "", "intro_X", "story", "daily"
        public int carpet;           // hali gorseli sirasi (PHCarpetArt.Names)
        public int water;            // su deposu (litre); 0 = bot ile hesaplanacak
        public int cleanPct = 92;    // temizlik hedefi
        public float[] cover = new float[(int)Lay.Count];   // katman kapsami 0..1 (0 = yok)
        public int gum, stones, items, knots, tears, stubborn;
        public int intro = -1;       // tanitilan mekanik (Mech.*)
        public int story = -1;       // hikayeli hali sirasi (PHStory)
        public bool HasTool(Tool t) => PHRules.ToolsFor(this).Contains(t);
    }

    // mekanik sirasi ve tanitildigi bolum
    public static class Mech
    {
        public const int Dust = 0, Mud = 1, Coffee = 2, Hair = 3, Gum = 4, Stubborn = 5, Stone = 6, Item = 7, Mold = 8, Knot = 9, Paint = 10, Tear = 11, Count = 12;
        public static readonly int[] IntroAt = { 1, 6, 16, 26, 41, 61, 81, 101, 131, 161, 201, 251 };
        public static int UnlockedCount(int level)
        {
            int k = 0;
            for (int i = 0; i < Count; i++) if (level >= IntroAt[i]) k = i + 1;
            return k;
        }
    }

    // 2.1.1 Hikayeli halilar: 22. bolumden sonra her 30 bolumde bir, musterisi ve kendi kir karisimi olan ozel hali (16 tane)
    public static class PHStory
    {
        public const int First = 22, Every = 30;
        public static readonly int[][] Mix =
        {
            new[] { Mech.Mud, Mech.Coffee },                                              // 22 bahcivan
            new[] { Mech.Hair, Mech.Mud, Mech.Coffee },                                   // 52 kedili ev
            new[] { Mech.Coffee, Mech.Stubborn, Mech.Gum },                               // 82 kahvehane
            new[] { Mech.Gum, Mech.Item, Mech.Mud },                                      // 112 cocuk odasi
            new[] { Mech.Mold, Mech.Stone, Mech.Hair },                                   // 142 bodrum
            new[] { Mech.Knot, Mech.Hair, Mech.Item },                                    // 172 anneanne
            new[] { Mech.Paint, Mech.Stubborn, Mech.Coffee },                             // 202 ressam
            new[] { Mech.Mold, Mech.Knot, Mech.Stubborn },                                // 232 ceyiz sandigi
            new[] { Mech.Tear, Mech.Mud, Mech.Stone },                                    // 262 kervan
            new[] { Mech.Coffee, Mech.Gum, Mech.Item, Mech.Stone },                       // 292 dugun evi
            new[] { Mech.Paint, Mech.Gum, Mech.Hair },                                    // 322 tiyatro
            new[] { Mech.Mud, Mech.Mold, Mech.Tear },                                     // 352 balikci
            new[] { Mech.Tear, Mech.Knot, Mech.Hair, Mech.Item },                         // 382 terzi
            new[] { Mech.Mud, Mech.Coffee, Mech.Stubborn, Mech.Stone },                   // 412 han
            new[] { Mech.Paint, Mech.Stubborn, Mech.Gum, Mech.Tear },                     // 442 atolye
            new[] { Mech.Mold, Mech.Tear, Mech.Knot, Mech.Item, Mech.Stubborn },          // 472 saray
        };
        // musteri portreleri: Resources/Art/cust_<no>
        static readonly int[] cust = { 7, 2, 4, 8, 6, 1, 7, 1, 6, 5, 2, 6, 7, 4, 6, 8 };
        public static int Count => Mix.Length;
        public static int Of(int n) { int k = n - First; return k >= 0 && k % Every == 0 && k / Every < Mix.Length ? k / Every : -1; }
        public static string Image(int story) => "cust_" + cust[story];
    }

    public sealed class Carpet
    {
        public const int GW = 32, GH = 40;
        public const int Max = 100;
        public readonly LevelDef Def;
        public readonly float[][] lay = new float[(int)Lay.Count][];   // GW*GH
        public readonly bool[] wet = new bool[GW * GH], foam = new bool[GW * GH], shield = new bool[GW * GH];
        public readonly int[] stubLastStroke = new int[GW * GH];
        public readonly int[] stubBlob = new int[GW * GH];             // hangi inatci leke (-1 yok)
        public readonly List<CarpetObj> objs = new List<CarpetObj>();
        public readonly List<Tear> tears = new List<Tear>();
        public readonly double[] init = new double[(int)Lay.Count];
        public float Water, WaterMax;
        public int Stroke;            // parmak her kalktiginda artar (inatci leke: vurus basina 1 kademe)
        public int dirtyX0 = 0, dirtyY0 = 0, dirtyX1 = GW - 1, dirtyY1 = GH - 1;   // gorsel guncelleme alani
        public bool anyDirty = true;
        public float lastRemoved;     // son damgada kalkan kir (ses/parcacik)
        public int lastRemovedLayer = -1;
        public int wrongToolHits;     // yanlis alet (ipucu balonu)

        public Carpet(LevelDef d)
        {
            Def = d;
            for (int l = 0; l < (int)Lay.Count; l++) lay[l] = new float[GW * GH];
            for (int i = 0; i < stubBlob.Length; i++) { stubBlob[i] = -1; stubLastStroke[i] = -1; }
            PHRules.Fill(this);
            for (int l = 0; l < (int)Lay.Count; l++) { double s = 0; foreach (var v in lay[l]) s += v; init[l] = s; }
            RecomputeShield();
        }

        public static int Idx(int x, int y) => y * GW + x;

        // ----------- durum -----------
        double Weight(int l) => l == (int)Lay.Stubborn ? 1.0 : 1.0;

        public float CleanFrac
        {
            get
            {
                double a = 0, b = 0;
                for (int l = 0; l < (int)Lay.Count; l++)
                {
                    if (init[l] <= 0) continue;
                    double s = 0; foreach (var v in lay[l]) s += v;
                    a += s * Weight(l); b += init[l] * Weight(l);
                }
                return b <= 0 ? 1f : (float)(1.0 - a / b);
            }
        }

        public int Count(ObjKind k) { int c = 0; foreach (var o in objs) if (o.kind == k) c++; return c; }
        public int Done(ObjKind k) { int c = 0; foreach (var o in objs) if (o.kind == k && o.done) c++; return c; }
        public int StubTotal => Def.stubborn;
        public int StubDone
        {
            get
            {
                if (Def.stubborn == 0) return 0;
                var left = new bool[Def.stubborn];
                for (int i = 0; i < stubBlob.Length; i++) if (stubBlob[i] >= 0 && lay[(int)Lay.Stubborn][i] > 0.5f) left[stubBlob[i]] = true;
                int c = 0; foreach (var b in left) if (!b) c++; return c;
            }
        }
        public int TearsDone { get { int c = 0; foreach (var t in tears) if (t.done) c++; return c; } }

        public bool Won =>
            CleanFrac * 100f >= Def.cleanPct - 0.001f &&
            Done(ObjKind.Gum) == Count(ObjKind.Gum) && Done(ObjKind.Stone) == Count(ObjKind.Stone) &&
            Done(ObjKind.Item) == Count(ObjKind.Item) && Done(ObjKind.Knot) == Count(ObjKind.Knot) &&
            StubDone == StubTotal && TearsDone == tears.Count;

        // ----------- tas kalkani: tasin altindaki hucreler temizlenemez -----------
        public void RecomputeShield()
        {
            Array.Clear(shield, 0, shield.Length);
            foreach (var o in objs)
            {
                if (o.kind != ObjKind.Stone || o.done) continue;
                for (int y = (int)(o.y - 1.6f); y <= (int)(o.y + 1.6f); y++)
                    for (int x = (int)(o.x - 1.6f); x <= (int)(o.x + 1.6f); x++)
                    {
                        if (x < 0 || y < 0 || x >= GW || y >= GH) continue;
                        float dx = x + 0.5f - o.x, dy = y + 0.5f - o.y;
                        if (dx * dx + dy * dy <= 1.5f * 1.5f) shield[Idx(x, y)] = true;
                    }
            }
        }

        void MarkDirty(int x0, int y0, int x1, int y1)
        {
            if (!anyDirty) { dirtyX0 = x0; dirtyY0 = y0; dirtyX1 = x1; dirtyY1 = y1; anyDirty = true; return; }
            dirtyX0 = Math.Min(dirtyX0, x0); dirtyY0 = Math.Min(dirtyY0, y0);
            dirtyX1 = Math.Max(dirtyX1, x1); dirtyY1 = Math.Max(dirtyY1, y1);
        }

        // ----------- alet damgasi -----------
        // (cx,cy) hucre koordinati, guc carpani (super firca icin). Surtme yolu boyunca PHRules.StampStep araligiyla cagrilir.
        public float Stamp(Tool tool, float cx, float cy, bool super = false)
        {
            float R = PHRules.Radius(tool) * (super ? 1.6f : 1f);
            float P = PHRules.Power(tool);
            int x0 = Math.Max(0, (int)(cx - R)), x1 = Math.Min(GW - 1, (int)(cx + R));
            int y0 = Math.Max(0, (int)(cy - R)), y1 = Math.Min(GH - 1, (int)(cy + R));
            float R2 = R * R, removed = 0; int remLayer = -1; float best = 0;
            bool wrong = false;
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    float dx = x + 0.5f - cx, dy = y + 0.5f - cy, d2 = dx * dx + dy * dy;
                    if (d2 > R2) continue;
                    int i = Idx(x, y);
                    if (shield[i]) continue;
                    float k = 1f - d2 / R2;
                    float amt = P * k;
                    float r0 = 0;
                    if (super)
                    {
                        for (int l = 0; l < (int)Lay.Count; l++)
                        {
                            if (l == (int)Lay.Stubborn) { if (lay[l][i] > 0 && k > 0.3f && stubLastStroke[i] != Stroke) { stubLastStroke[i] = Stroke; lay[l][i] = Math.Max(0, lay[l][i] - 34f); r0 += 34f; } continue; }
                            r0 += Sub(l, i, amt * 1.2f);
                        }
                        wet[i] = false; foam[i] = false;
                    }
                    else switch (tool)
                    {
                        case Tool.Brush:
                            r0 += Sub((int)Lay.Dust, i, amt);
                            if (wet[i]) r0 += Sub((int)Lay.Mud, i, amt * 0.8f);
                            else if (lay[(int)Lay.Mud][i] > 0) wrong = true;
                            if (foam[i]) r0 += Sub((int)Lay.Paint, i, amt * 0.8f);
                            else if (lay[(int)Lay.Paint][i] > 0) wrong = true;
                            if (lay[(int)Lay.Hair][i] > 0 || lay[(int)Lay.Coffee][i] > 0 || lay[(int)Lay.Mold][i] > 0) r0 += Sub((int)Lay.Hair, i, amt * 0.12f);
                            break;
                        case Tool.Hose:
                            if (lay[(int)Lay.Mud][i] > 0 && k > 0.15f) wet[i] = true;
                            r0 += Sub((int)Lay.Mud, i, amt * 0.15f);
                            r0 += Sub((int)Lay.Dust, i, amt * 0.35f);
                            break;
                        case Tool.Spray:
                            r0 += Sub((int)Lay.Coffee, i, amt);
                            if (lay[(int)Lay.Paint][i] > 0 && k > 0.15f) foam[i] = true;
                            if (lay[(int)Lay.Stubborn][i] > 0 && k > 0.3f && stubLastStroke[i] != Stroke)
                            {
                                stubLastStroke[i] = Stroke;
                                float before = lay[(int)Lay.Stubborn][i];
                                lay[(int)Lay.Stubborn][i] = before > 67f ? 66f : before > 34f ? 33f : 0f;
                                r0 += before - lay[(int)Lay.Stubborn][i];
                            }
                            break;
                        case Tool.Roller:
                            r0 += Sub((int)Lay.Hair, i, amt);
                            r0 += Sub((int)Lay.Dust, i, amt * 0.25f);
                            break;
                        case Tool.Steam:
                            r0 += Sub((int)Lay.Mold, i, amt);
                            r0 += Sub((int)Lay.Coffee, i, amt * 0.25f);
                            break;
                        default: break;
                    }
                    if (r0 > 0) { removed += r0; if (r0 > best) { best = r0; remLayer = TopLayer(i); } }
                }
            // tarak: sacak dugumleri (kenar), igne: yirtik
            if (tool == Tool.Comb || super) CombAt(cx, cy, R);
            if (tool == Tool.Needle) SewAt(cx, cy);
            if (removed > 0) MarkDirty(x0, y0, x1, y1);
            else if (wrong) wrongToolHits++;
            RevealItems(x0, y0, x1, y1);
            lastRemoved = removed; lastRemovedLayer = remLayer;
            return removed;
        }

        int TopLayer(int i)
        {
            int[] order = { (int)Lay.Hair, (int)Lay.Dust, (int)Lay.Mud, (int)Lay.Coffee, (int)Lay.Mold, (int)Lay.Paint, (int)Lay.Stubborn };
            foreach (var l in order) if (lay[l][i] > 0) return l;
            return (int)Lay.Dust;
        }

        float Sub(int l, int i, float a)
        {
            float v = lay[l][i];
            if (v <= 0 || a <= 0) return 0;
            float n = v - a;
            if (n < 6f) n = 0;      // kirintilar kalmasin
            lay[l][i] = n;
            if (n == 0 && l == (int)Lay.Mud) wet[i] = false;
            if (n == 0 && l == (int)Lay.Paint) foam[i] = false;
            return v - n;
        }

        public event Action<CarpetObj> ObjDone;     // sakiz kazindi, tas toplandi, esya bulundu, dugum cozuldu
        public event Action<Tear> TearDone;

        void CombAt(float cx, float cy, float R)
        {
            foreach (var o in objs)
            {
                if (o.kind != ObjKind.Knot || o.done) continue;
                float dx = o.x - cx, dy = o.y - cy;
                if (dx * dx + dy * dy > (R + 0.8f) * (R + 0.8f)) continue;
                if (o.variant == Stroke) continue;          // vurus basina 1
                o.variant = Stroke;
                o.hp--;
                if (o.hp <= 0) { o.done = true; ObjDone?.Invoke(o); }
            }
        }

        void SewAt(float cx, float cy)
        {
            foreach (var t in tears)
            {
                if (t.done) continue;
                bool all = true;
                for (int s = 0; s < t.sewn.Length; s++)
                {
                    if (!t.sewn[s])
                    {
                        float mx = (t.px[s] + t.px[s + 1]) * 0.5f, my = (t.py[s] + t.py[s + 1]) * 0.5f;
                        float dx = mx - cx, dy = my - cy;
                        if (dx * dx + dy * dy <= 1.3f * 1.3f) { t.sewn[s] = true; MarkDirty(0, 0, GW - 1, GH - 1); }
                    }
                    all &= t.sewn[s];
                }
                if (all) { t.done = true; TearDone?.Invoke(t); }
            }
        }

        public float DirtOver(float x, float y)
        {
            int ix = Math.Max(0, Math.Min(GW - 1, (int)x)), iy = Math.Max(0, Math.Min(GH - 1, (int)y));
            float s = 0;
            for (int l = 0; l < (int)Lay.Count; l++) s += lay[l][Idx(ix, iy)];
            return s;
        }

        void RevealItems(int x0, int y0, int x1, int y1)
        {
            foreach (var o in objs)
            {
                if (o.kind != ObjKind.Item || o.revealed) continue;
                if (o.x < x0 - 1 || o.x > x1 + 2 || o.y < y0 - 1 || o.y > y1 + 2) continue;
                if (DirtOver(o.x, o.y) < 12f && DirtOver(o.x - 0.7f, o.y) < 30f && DirtOver(o.x + 0.7f, o.y) < 30f)
                {
                    o.revealed = true; o.done = true; ObjDone?.Invoke(o);
                }
            }
        }

        // dokunma: sakiz (kaziyici ile), tas (her aletle). Dokunulan nesneyi dondurur (yoksa null).
        public CarpetObj Tap(Tool tool, float cx, float cy, bool anyTool = false)
        {
            CarpetObj hit = null; float bd = 1.9f * 1.9f;
            foreach (var o in objs)
            {
                if (o.done || (o.kind != ObjKind.Gum && o.kind != ObjKind.Stone)) continue;
                float dx = o.x - cx, dy = o.y - cy, d = dx * dx + dy * dy;
                if (d < bd) { bd = d; hit = o; }
            }
            if (hit == null) return null;
            if (hit.kind == ObjKind.Gum && tool != Tool.Scraper && !anyTool) { wrongToolHits++; return hit; }
            hit.hp--;
            if (hit.hp <= 0)
            {
                hit.done = true;
                if (hit.kind == ObjKind.Stone) RecomputeShield();
                ObjDone?.Invoke(hit);
            }
            return hit;
        }

        // guclendiriciler
        public void Bomb(float cx, float cy, float R = 6.5f)
        {
            int x0 = Math.Max(0, (int)(cx - R)), x1 = Math.Min(GW - 1, (int)(cx + R));
            int y0 = Math.Max(0, (int)(cy - R)), y1 = Math.Min(GH - 1, (int)(cy + R));
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    float dx = x + 0.5f - cx, dy = y + 0.5f - cy;
                    if (dx * dx + dy * dy > R * R) continue;
                    int i = Idx(x, y);
                    for (int l = 0; l < (int)Lay.Count; l++) lay[l][i] = 0;
                    wet[i] = foam[i] = false;
                }
            foreach (var o in objs)
            {
                if (o.done) continue;
                float dx = o.x - cx, dy = o.y - cy;
                if (dx * dx + dy * dy > R * R) continue;
                if (o.kind == ObjKind.Gum || o.kind == ObjKind.Stone) { o.hp = 0; o.done = true; ObjDone?.Invoke(o); }
            }
            RecomputeShield();
            MarkDirty(x0, y0, x1, y1);
            RevealItems(x0, y0, x1, y1);
        }

        public int Magnet()
        {
            int k = 0;
            foreach (var o in objs)
                if (!o.done && (o.kind == ObjKind.Item || o.kind == ObjKind.Stone)) { o.done = true; o.revealed = true; k++; ObjDone?.Invoke(o); }
            RecomputeShield();
            return k;
        }

        // ipucu: en kirli bolgenin merkezi ve o bolge icin dogru alet
        public bool Hint(out float hx, out float hy, out Tool tool)
        {
            hx = hy = 0; tool = Tool.Brush;
            foreach (var o in objs)
                if (!o.done && (o.kind == ObjKind.Gum || o.kind == ObjKind.Stone)) { hx = o.x; hy = o.y; tool = o.kind == ObjKind.Gum ? Tool.Scraper : Tool.Brush; return true; }
            foreach (var t in tears)
                if (!t.done) for (int s = 0; s < t.sewn.Length; s++) if (!t.sewn[s]) { hx = (t.px[s] + t.px[s + 1]) / 2; hy = (t.py[s] + t.py[s + 1]) / 2; tool = Tool.Needle; return true; }
            foreach (var o in objs)
                if (!o.done && o.kind == ObjKind.Knot) { hx = o.x; hy = o.y; tool = Tool.Comb; return true; }
            float bs = 0; int bx = -1, by = -1;
            for (int y = 1; y < GH - 1; y += 2)
                for (int x = 1; x < GW - 1; x += 2)
                {
                    float s = 0;
                    for (int yy = y - 1; yy <= y + 1; yy++) for (int xx = x - 1; xx <= x + 1; xx++) { int i = Idx(xx, yy); if (!shield[i]) for (int l = 0; l < (int)Lay.Count; l++) s += lay[l][i]; }
                    if (s > bs) { bs = s; bx = x; by = y; }
                }
            if (bx < 0) return false;
            hx = bx + 0.5f; hy = by + 0.5f;
            tool = PHRules.BestToolAt(this, Idx(bx, by));
            return true;
        }
    }

    // ---------------------------------------------------------------------------------------------
    public static class PHRules
    {
        public const float StampStep = 0.35f;       // surtmede damga araligi (hucre)
        public const int TotalLevels = 480;

        public static float Radius(Tool t)
        {
            switch (t)
            {
                case Tool.Brush: return 2.1f;
                case Tool.Hose: return 2.4f;
                case Tool.Spray: return 2.0f;
                case Tool.Roller: return 2.7f;
                case Tool.Steam: return 2.0f;
                case Tool.Comb: return 1.8f;
                case Tool.Needle: return 1.0f;
                default: return 1.2f;
            }
        }

        public static float Power(Tool t)
        {
            switch (t)
            {
                case Tool.Brush: return 15f;
                case Tool.Hose: return 15f;
                case Tool.Spray: return 13f;
                case Tool.Roller: return 15f;
                case Tool.Steam: return 9f;
                default: return 0f;
            }
        }

        // hali ustunde 1 hucre surtmenin su maliyeti (litre); kaziyici dokunusu ayri
        public static float Cost(Tool t)
        {
            switch (t)
            {
                case Tool.Brush: return 0.10f;
                case Tool.Hose: return 0.20f;
                case Tool.Spray: return 0.16f;
                case Tool.Roller: return 0.08f;
                case Tool.Steam: return 0.20f;
                case Tool.Comb: return 0.06f;
                case Tool.Needle: return 0.06f;
                default: return 0f;
            }
        }
        public const float ScrapeCost = 1.0f;

        public static bool TapTool(Tool t) => t == Tool.Scraper;

        public static List<Tool> ToolsFor(LevelDef d)
        {
            var r = new List<Tool> { Tool.Brush };
            if (d.cover[(int)Lay.Mud] > 0) r.Add(Tool.Hose);
            if (d.cover[(int)Lay.Coffee] > 0 || d.stubborn > 0 || d.cover[(int)Lay.Paint] > 0) r.Add(Tool.Spray);
            if (d.cover[(int)Lay.Hair] > 0) r.Add(Tool.Roller);
            if (d.gum > 0) r.Add(Tool.Scraper);
            if (d.cover[(int)Lay.Mold] > 0) r.Add(Tool.Steam);
            if (d.knots > 0) r.Add(Tool.Comb);
            if (d.tears > 0) r.Add(Tool.Needle);
            return r;
        }

        public static Tool BestToolAt(Carpet c, int i)
        {
            var L = c.lay;
            if (L[(int)Lay.Hair][i] > 0) return Tool.Roller;
            if (L[(int)Lay.Mud][i] > 0) return c.wet[i] ? Tool.Brush : Tool.Hose;
            if (L[(int)Lay.Paint][i] > 0) return c.foam[i] ? Tool.Brush : Tool.Spray;
            if (L[(int)Lay.Coffee][i] > 0 || L[(int)Lay.Stubborn][i] > 0) return Tool.Spray;
            if (L[(int)Lay.Mold][i] > 0) return Tool.Steam;
            return Tool.Brush;
        }

        // ------------------- bolum uretimi -------------------
        // 12'lik dalga: kolay/orta/zor/cok zor dagilimi (Cay/Lokum ile ayni ritim)
        static readonly int[] Wave = { 0, 1, 0, 1, 2, 1, 0, 1, 2, 1, 2, 3 };

        public static int TierOf(int n)
        {
            if (n <= 5) return 0;
            return Wave[(n - 1) % 12];
        }

        public static LevelDef Generate(int n, int seed, bool daily = false)
        {
            var rng = new Random(seed);
            var d = new LevelDef { n = n, seed = seed };
            int lv = daily ? 60 + rng.Next(120) : Math.Min(n, TotalLevels + 60);
            bool master = !daily && n > TotalLevels;
            d.tier = daily ? 1 : master ? Math.Max(1, TierOf(n)) : TierOf(n);
            if (daily) d.tag = "daily";
            int unlocked = Mech.UnlockedCount(lv);
            // tanitim bolumu?
            int intro = -1;
            if (!daily && !master) for (int m = 0; m < Mech.Count; m++) if (Mech.IntroAt[m] == n) intro = m;
            d.intro = intro;
            if (intro >= 0) { d.tier = 0; d.tag = "intro_" + intro; }

            // ilerleme 0..1 (zorluk tirmanisi)
            float prog = Math.Min(1f, lv / (float)TotalLevels);
            var mechs = new List<int>();
            if (intro >= 0)
            {
                mechs.Add(Mech.Dust);
                if (intro != Mech.Dust) mechs.Add(intro);
            }
            else
            {
                mechs.Add(Mech.Dust);
                // son tanitilan mekanik bir sure sik gelsin; digerleri rastgele 1-3 tane
                int extra = Math.Min(unlocked - 1, 1 + (d.tier >= 2 ? 1 : 0) + (prog > 0.35f && rng.NextDouble() < 0.5 ? 1 : 0) + (prog > 0.7f && d.tier == 3 ? 1 : 0));
                int newest = unlocked - 1;
                if (newest >= 1 && lv - Mech.IntroAt[newest] < 14 && rng.NextDouble() < 0.75) mechs.Add(newest);
                int guard = 0;
                while (mechs.Count < 1 + extra && guard++ < 40)
                {
                    int m = 1 + rng.Next(Math.Max(1, unlocked - 1));
                    if (m >= unlocked) continue;
                    if (!mechs.Contains(m)) mechs.Add(m);
                }
            }

            // hikayeli hali: karisim musterinin hikayesinden gelir
            int st = daily || master || intro >= 0 ? -1 : PHStory.Of(n);
            if (st >= 0) { d.story = st; d.tag = "story"; d.tier = Math.Max(1, d.tier); mechs.Clear(); mechs.Add(Mech.Dust); mechs.AddRange(PHStory.Mix[st]); }

            float amt = 0.45f + 0.25f * prog + 0.08f * d.tier;      // kapsam
            if (intro >= 0) amt = Math.Min(amt, 0.5f);
            if (n <= 3 && !daily) amt = 0.28f + 0.1f * n;
            foreach (var m in mechs)
            {
                bool isIntro = m == intro && m != Mech.Dust;
                switch (m)
                {
                    case Mech.Dust: d.cover[(int)Lay.Dust] = Math.Min(0.95f, amt + 0.15f); break;
                    case Mech.Mud: d.cover[(int)Lay.Mud] = isIntro ? 0.35f : 0.25f + 0.25f * prog * (float)rng.NextDouble() + 0.05f * d.tier; break;
                    case Mech.Coffee: d.cover[(int)Lay.Coffee] = isIntro ? 0.25f : 0.18f + 0.2f * (float)rng.NextDouble() * (0.5f + prog); break;
                    case Mech.Hair: d.cover[(int)Lay.Hair] = isIntro ? 0.35f : 0.25f + 0.3f * (float)rng.NextDouble() * (0.5f + prog); break;
                    case Mech.Gum: d.gum = isIntro ? 3 : 2 + rng.Next(2 + d.tier); break;
                    case Mech.Stubborn: d.stubborn = isIntro ? 2 : 1 + rng.Next(2 + (d.tier >= 2 ? 1 : 0)); d.cover[(int)Lay.Stubborn] = 1; break;
                    case Mech.Stone: d.stones = isIntro ? 4 : 3 + rng.Next(3 + d.tier); break;
                    case Mech.Item: d.items = isIntro ? 3 : 2 + rng.Next(2 + d.tier / 2); break;
                    case Mech.Mold: d.cover[(int)Lay.Mold] = isIntro ? 0.25f : 0.18f + 0.22f * (float)rng.NextDouble() * (0.5f + prog); break;
                    case Mech.Knot: d.knots = isIntro ? 4 : 3 + rng.Next(3 + d.tier); break;
                    case Mech.Paint: d.cover[(int)Lay.Paint] = isIntro ? 0.2f : 0.14f + 0.16f * (float)rng.NextDouble() * (0.5f + prog); break;
                    case Mech.Tear: d.tears = isIntro ? 1 : 1 + (d.tier >= 2 && rng.NextDouble() < 0.5 ? 1 : 0); break;
                }
            }
            // kayip esyalar ozellikle sakli: kir yoksa olmaz -> en az toz
            d.cleanPct = intro >= 0 || n <= 5 ? 93 : d.tier <= 1 ? 95 : 97;   // 20 Ara 2026: 90/92/94 -> 93/95/97 (kullanici: daha tam temizlik)
            d.carpet = CarpetFor(n, rng, daily);
            return d;
        }

        // her duragin kendi hali ailesi (PHCarpetArt.Names sirasi)
        public static readonly int[][] StopCarpets =
        {
            new[] { 0, 7, 10 },      // Usak: usak, yoruk, kars
            new[] { 2, 9, 17 },      // Kula: kula, bergama, istanbul
            new[] { 1, 15, 14 },     // Milas: milas, kilim, sivas
            new[] { 6, 11, 16 },     // Isparta: isparta, dosemealti, ladik
            new[] { 4, 13, 15 },     // Konya: konya, canakkale, kilim
            new[] { 5, 14, 10 },     // Kayseri: kayseri, sivas, kars
            new[] { 3, 12, 8 },      // Hereke: hereke, hereke2, saray
            new[] { 17, 8, 3 },      // Istanbul: istanbul, saray, hereke
        };
        public static readonly int[] StopEnd = { 60, 120, 180, 240, 300, 360, 420, 480 };
        public static int StopOf(int n) { for (int i = 0; i < StopEnd.Length; i++) if (n <= StopEnd[i]) return i; return StopEnd.Length - 1; }

        static int CarpetFor(int n, Random rng, bool daily)
        {
            if (daily) return rng.Next(18);
            var fam = StopCarpets[StopOf(n)];
            return fam[(n * 7 + rng.Next(3)) % fam.Length];
        }

        // --------------- kir haritasi ---------------
        public static void Fill(Carpet c)
        {
            var d = c.Def;
            var rng = new Random(d.seed * 31 + 7);
            int GW = Carpet.GW, GH = Carpet.GH;
            float[] off = new float[16];
            for (int k = 0; k < off.Length; k++) off[k] = (float)rng.NextDouble() * 100f;

            for (int y = 0; y < GH; y++)
                for (int x = 0; x < GW; x++)
                {
                    int i = Carpet.Idx(x, y);
                    // toz: genis, yumusak; kapsam esigi
                    Field(c, Lay.Dust, i, Noise.Fbm(x * 0.11f + off[0], y * 0.11f + off[1]), d.cover[(int)Lay.Dust], 55, 100);
                    Field(c, Lay.Mud, i, Noise.Fbm(x * 0.13f + off[2], y * 0.13f + off[3]), d.cover[(int)Lay.Mud], 60, 100);
                    Field(c, Lay.Hair, i, Noise.Fbm(x * 0.09f + off[4], y * 0.09f + off[5]), d.cover[(int)Lay.Hair], 50, 95);
                    Field(c, Lay.Mold, i, Noise.Fbm(x * 0.17f + off[6], y * 0.17f + off[7]), d.cover[(int)Lay.Mold], 55, 100);
                }
            // kahve lekeleri ve boya: yuvarlak, duzensiz kenarli lekeler
            Blobs(c, Lay.Coffee, d.cover[(int)Lay.Coffee], 1.8f, 3.6f, rng, -1);
            Blobs(c, Lay.Paint, d.cover[(int)Lay.Paint], 1.4f, 3.0f, rng, -1);
            // inatci lekeler: tam d.stubborn tane, 3 kademe (100)
            for (int b = 0; b < d.stubborn; b++)
            {
                float r = 2.0f + (float)rng.NextDouble() * 0.9f;
                float cx, cy; PlaceFree(c, rng, r + 1.5f, out cx, out cy);
                Stamp(c, Lay.Stubborn, cx, cy, r, rng, 100f, b);
            }
            // nesneler
            for (int k = 0; k < d.stones; k++) { PlaceFree(c, rng, 2.2f, out var x, out var y); c.objs.Add(new CarpetObj { kind = ObjKind.Stone, x = x, y = y, hp = 1, variant = rng.Next(3) }); }
            for (int k = 0; k < d.gum; k++) { PlaceFree(c, rng, 2.2f, out var x, out var y); c.objs.Add(new CarpetObj { kind = ObjKind.Gum, x = x, y = y, hp = 2, variant = rng.Next(2) }); }
            for (int k = 0; k < d.items; k++)
            {
                PlaceFree(c, rng, 2.4f, out var x, out var y);
                c.objs.Add(new CarpetObj { kind = ObjKind.Item, x = x, y = y, hp = 1, variant = rng.Next(6) });
                // esyanin ustu mutlaka kirli olsun (sakli)
                float r = 2.4f;
                for (int yy = (int)(y - r); yy <= (int)(y + r); yy++)
                    for (int xx = (int)(x - r); xx <= (int)(x + r); xx++)
                    {
                        if (xx < 0 || yy < 0 || xx >= GW || yy >= GH) continue;
                        float dx = xx + 0.5f - x, dy = yy + 0.5f - y; float q = 1f - (dx * dx + dy * dy) / (r * r);
                        if (q <= 0) continue;
                        int i = Carpet.Idx(xx, yy);
                        c.lay[(int)Lay.Dust][i] = Math.Max(c.lay[(int)Lay.Dust][i], 70f + 30f * q);
                    }
            }
            for (int k = 0; k < d.knots; k++)
            {
                // sacak: ust ya da alt kenar boyunca, esit aralikli + biraz kayma
                bool top = k % 2 == 0;
                int perSide = (d.knots + (top ? 1 : 0)) / 2;
                int slot = k / 2;
                float x = (slot + 0.5f) * GW / Math.Max(1, perSide) + ((float)rng.NextDouble() - 0.5f) * 2f;
                c.objs.Add(new CarpetObj { kind = ObjKind.Knot, x = Math.Max(1.5f, Math.Min(GW - 1.5f, x)), y = top ? GH - 0.4f : 0.4f, hp = 2, variant = -1 });
            }
            for (int k = 0; k < d.tears; k++)
            {
                PlaceFree(c, rng, 4f, out var x, out var y);
                int seg = 4 + rng.Next(3);
                float ang = (float)(rng.NextDouble() * Math.PI);
                var t = new Tear { px = new float[seg + 1], py = new float[seg + 1], sewn = new bool[seg] };
                float sx = x - (float)Math.Cos(ang) * seg * 0.5f, sy = y - (float)Math.Sin(ang) * seg * 0.5f;
                for (int s = 0; s <= seg; s++)
                {
                    float j = s == 0 || s == seg ? 0 : ((float)rng.NextDouble() - 0.5f) * 0.9f;
                    t.px[s] = Clamp(sx + (float)Math.Cos(ang) * s - (float)Math.Sin(ang) * j, 1.5f, GW - 1.5f);
                    t.py[s] = Clamp(sy + (float)Math.Sin(ang) * s + (float)Math.Cos(ang) * j, 1.5f, GH - 1.5f);
                }
                c.tears.Add(t);
            }
            // ilk bolumlerde kenarlar biraz daha temiz (oyuncu ortaya odaklansin)
        }

        static float Clamp(float v, float a, float b) => v < a ? a : v > b ? b : v;

        static void Field(Carpet c, Lay l, int i, float noise, float cover, float lo, float hi)
        {
            if (cover <= 0) return;
            float th = 1f - cover;          // noise ~ 0..1
            if (noise <= th) return;
            float t = (noise - th) / Math.Max(0.05f, cover);
            c.lay[(int)l][i] = lo + (hi - lo) * Math.Min(1f, t * 1.6f);
        }

        static void Blobs(Carpet c, Lay l, float cover, float rmin, float rmax, Random rng, int blob)
        {
            if (cover <= 0) return;
            double area = 0, want = cover * Carpet.GW * Carpet.GH * 0.55;
            int guard = 0;
            while (area < want && guard++ < 60)
            {
                float r = rmin + (float)rng.NextDouble() * (rmax - rmin);
                float cx = 2 + (float)rng.NextDouble() * (Carpet.GW - 4), cy = 2 + (float)rng.NextDouble() * (Carpet.GH - 4);
                Stamp(c, l, cx, cy, r, rng, 85f + 15f * (float)rng.NextDouble(), blob);
                area += Math.PI * r * r;
            }
        }

        static void Stamp(Carpet c, Lay l, float cx, float cy, float r, Random rng, float v, int blob)
        {
            float ph = (float)rng.NextDouble() * 10f;
            for (int y = (int)(cy - r * 1.4f); y <= (int)(cy + r * 1.4f); y++)
                for (int x = (int)(cx - r * 1.4f); x <= (int)(cx + r * 1.4f); x++)
                {
                    if (x < 0 || y < 0 || x >= Carpet.GW || y >= Carpet.GH) continue;
                    float dx = x + 0.5f - cx, dy = y + 0.5f - cy;
                    float ang = (float)Math.Atan2(dy, dx);
                    float wob = 1f + 0.25f * (float)Math.Sin(ang * 3 + ph) + 0.12f * (float)Math.Sin(ang * 5 + ph * 2);
                    if (dx * dx + dy * dy > r * r * wob * wob) continue;
                    int i = Carpet.Idx(x, y);
                    c.lay[(int)l][i] = Math.Max(c.lay[(int)l][i], v);
                    if (blob >= 0) c.stubBlob[i] = blob;
                }
        }

        static void PlaceFree(Carpet c, Random rng, float minDist, out float x, out float y)
        {
            x = y = 0;
            for (int t = 0; t < 80; t++)
            {
                x = 2.5f + (float)rng.NextDouble() * (Carpet.GW - 5f);
                y = 2.5f + (float)rng.NextDouble() * (Carpet.GH - 5f);
                bool ok = true;
                foreach (var o in c.objs) { float dx = o.x - x, dy = o.y - y; if (dx * dx + dy * dy < minDist * minDist * 2.2f) { ok = false; break; } }
                if (ok) for (int i = 0; i < c.stubBlob.Length && ok; i++)
                    if (c.stubBlob[i] >= 0) { float dx = i % Carpet.GW + 0.5f - x, dy = i / Carpet.GW + 0.5f - y; if (dx * dx + dy * dy < minDist * minDist) ok = false; }
                if (ok) return;
            }
        }

        // ------------------- su siniri (bot) -------------------
        // Zorluk sinifina gore katsayi: bot (verimli serit taramasi) x katsayi. Dusuk katsayi = sikisik su.
        public static readonly float[] TierFactor = { 2.1f, 1.62f, 1.52f, 1.5f };

        // 25 Ara 2026: 60. bolumden sonra depo yavas yavas daralir (300'de tam); kolay bolumler %12, digerleri %8
        static float Daralma(LevelDef d)
        {
            float k = d.n <= 60 ? 0 : Math.Min(1f, (d.n - 60) / 240f);
            return 1f - k * (d.tier == 0 ? 0.12f : 0.08f);
        }

        public static int WaterFor(LevelDef d)
        {
            if (d.water > 0) return d.water;
            float need = PHBot.Solve(d, false);
            float f = TierFactor[d.tier] * Daralma(d);
            if (d.n > 0 && d.n <= 5) f = 3.0f;
            else if (d.intro >= 0) f = 2.4f;
            // daralan bolumlerde duvar olmasin: dikkatli oyuncunun harcadigi sudan az verilmez
            if (d.n > 60 && d.intro < 0) need = Math.Max(need, Math.Min(PHBot.Solve(d, true, 1, 14, 0.4f), need * TierFactor[d.tier]) / f);
            int w = (int)Math.Ceiling(need * f / 5f) * 5;
            return Math.Max(15, w);
        }

        // yildiz: kalan su orani
        public static int Stars(float waterLeftFrac) => waterLeftFrac >= 0.32f ? 3 : waterLeftFrac >= 0.14f ? 2 : 1;
    }

    // ---------------------------------------------------------------------------------------------
    // Bot: her alet icin serit serit (bustrofedon) tarar, yalnizca o aletin isi olan bolumleri surter.
    // Insan benzeri mod (human=true): seritler daha sik, kenarlarda tasma ve rastgele sapma (kazanma orani tahmini).
    public static class PHBot
    {
        public static float Solve(LevelDef d, bool human, int seed = 1, int maxRounds = 14, float sloppy = 0f)
        {
            var c = new Carpet(d);
            float used = 0;
            var rng = new Random(seed);
            // once dokunmalik nesneler
            foreach (var o in c.objs.ToArray())
            {
                if (o.done) continue;
                if (o.kind == ObjKind.Stone) { c.Tap(Tool.Brush, o.x, o.y); if (human && rng.NextDouble() < 0.15) used += 0; }
                if (o.kind == ObjKind.Gum) { while (!o.done) { c.Tap(Tool.Scraper, o.x, o.y); used += PHRules.ScrapeCost; } if (human && rng.NextDouble() < 0.3) used += PHRules.ScrapeCost; }
            }
            // yirtik: igne ile cizgi boyunca
            foreach (var t in c.tears)
            {
                for (int s = 0; s < t.sewn.Length; s++)
                {
                    float len = Dist(t.px[s], t.py[s], t.px[s + 1], t.py[s + 1]);
                    StrokeLine(c, Tool.Needle, t.px[s], t.py[s], t.px[s + 1], t.py[s + 1], ref used, human, rng);
                }
                c.Stroke++;
            }
            // dugumler: her biri 2 vurus (kisa tarak cizgisi)
            foreach (var o in c.objs)
                if (o.kind == ObjKind.Knot) for (int k = 0; k < 3 && !o.done; k++) { StrokeLine(c, Tool.Comb, o.x - 1.2f, o.y, o.x + 1.2f, o.y, ref used, human, rng); c.Stroke++; }

            // surekli katmanlar: hedefe ulasana kadar turlar
            for (int round = 0; round < maxRounds; round++)
            {
                if (c.Won) break;
                bool did = false;
                // sira: tuy (rulo) -> islat (hortum) -> kopuk (sprey) -> buhar -> firca
                did |= Sweep(c, Tool.Roller, i => c.lay[(int)Lay.Hair][i] > 0, ref used, human, rng, sloppy);
                did |= Sweep(c, Tool.Hose, i => c.lay[(int)Lay.Mud][i] > 0 && !c.wet[i], ref used, human, rng, sloppy);
                did |= Sweep(c, Tool.Spray, i => c.lay[(int)Lay.Coffee][i] > 0 || c.lay[(int)Lay.Stubborn][i] > 0 || (c.lay[(int)Lay.Paint][i] > 0 && !c.foam[i]), ref used, human, rng, sloppy);
                did |= Sweep(c, Tool.Steam, i => c.lay[(int)Lay.Mold][i] > 0, ref used, human, rng, sloppy);
                did |= Sweep(c, Tool.Brush, i => c.lay[(int)Lay.Dust][i] > 0 || (c.wet[i] && c.lay[(int)Lay.Mud][i] > 0) || (c.foam[i] && c.lay[(int)Lay.Paint][i] > 0), ref used, human, rng, sloppy);
                if (!did) break;
                // hedef temizlik yuzdesine ulasildiysa ve nesneler tamamsa bitir
            }
            if (!c.Won) used += 9999f;   // bot cozemedi (uretimde olmamali)
            return used;
        }

        static float Dist(float ax, float ay, float bx, float by) => (float)Math.Sqrt((ax - bx) * (ax - bx) + (ay - by) * (ay - by));

        static bool Sweep(Carpet c, Tool tool, Func<int, bool> need, ref float used, bool human, Random rng, float sloppy = 0f)
        {
            int GW = Carpet.GW, GH = Carpet.GH;
            float lane = PHRules.Radius(tool) * (human ? 0.95f - 0.2f * sloppy : 1.25f);
            bool did = false, dir = true;
            for (float y = lane * 0.5f; y < GH + lane * 0.4f; y += lane)
            {
                float yy = Math.Min(GH - 0.5f, y);
                int y0 = Math.Max(0, (int)(yy - lane * 0.5f)), y1 = Math.Min(GH - 1, (int)(yy + lane * 0.5f));
                int xmin = GW, xmax = -1;
                for (int gy = y0; gy <= y1; gy++)
                    for (int gx = 0; gx < GW; gx++)
                        if (!c.shield[Carpet.Idx(gx, gy)] && need(Carpet.Idx(gx, gy))) { if (gx < xmin) xmin = gx; if (gx > xmax) xmax = gx; }
                if (xmax < 0) continue;
                float a = xmin - 0.2f, b = xmax + 1.2f;
                if (human) { a -= 1.0f + (float)rng.NextDouble() * (1.5f + 3f * sloppy); b += 1.0f + (float)rng.NextDouble() * (1.5f + 3f * sloppy); }
                a = Math.Max(0, a); b = Math.Min(GW, b);
                float jy = human ? ((float)rng.NextDouble() - 0.5f) * 0.8f : 0f;
                if (dir) StrokeLine(c, tool, a, yy + jy, b, yy - jy, ref used, human, rng);
                else StrokeLine(c, tool, b, yy + jy, a, yy - jy, ref used, human, rng);
                dir = !dir;
                c.Stroke++;
                did = true;
                // dikkatsiz oyuncu: ara sira yanlis yere/alete harcanan surtme
                if (sloppy > 0 && rng.NextDouble() < 0.25 * sloppy) used += (b - a) * PHRules.Cost(tool) * 0.6f;
            }
            return did;
        }

        static void StrokeLine(Carpet c, Tool tool, float ax, float ay, float bx, float by, ref float used, bool human, Random rng)
        {
            float len = Dist(ax, ay, bx, by);
            int steps = Math.Max(1, (int)Math.Ceiling(len / PHRules.StampStep));
            for (int s = 0; s <= steps; s++)
            {
                float t = s / (float)steps;
                c.Stamp(tool, ax + (bx - ax) * t, ay + (by - ay) * t);
            }
            used += len * PHRules.Cost(tool);
        }
    }

    // deterministik deger gurultusu (Mathf.PerlinNoise yerine: dotnet bot testinde de ayni sonuc)
    public static class Noise
    {
        static float Hash(int x, int y)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263);
                h = (h ^ (h >> 13)) * 1274126177u;
                return ((h ^ (h >> 16)) & 0xffffff) / (float)0xffffff;
            }
        }
        static float Smooth(float t) => t * t * (3 - 2 * t);
        public static float Value(float x, float y)
        {
            int ix = (int)Math.Floor(x), iy = (int)Math.Floor(y);
            float fx = Smooth(x - ix), fy = Smooth(y - iy);
            float a = Hash(ix, iy), b = Hash(ix + 1, iy), c = Hash(ix, iy + 1), d = Hash(ix + 1, iy + 1);
            return a + (b - a) * fx + (c - a) * fy + (a - b - c + d) * fx * fy;
        }
        // 0..1 civarinda, orta deger ~0.5
        public static float Fbm(float x, float y)
        {
            float v = Value(x, y) * 0.55f + Value(x * 2.1f + 13.7f, y * 2.1f + 7.3f) * 0.3f + Value(x * 4.3f + 3.1f, y * 4.3f + 21.9f) * 0.15f;
            // dagilimi gerg: esik = 1-kapsam yaklasik dogru alan versin
            float s = (v - 0.5f) * 2.2f + 0.5f;
            return s < 0 ? 0 : s > 1 ? 1 : s;
        }
    }
}
