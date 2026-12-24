using System.Collections.Generic;
using UnityEngine;

namespace PirilHali
{
    // v2.0 Piril Hali: "Dukkanim" — Pamuk'un hali dukkani adim adim dosenir (jeton harcama alani). Her esya bir bolum
    // sartiyla acilir, jetonla alinir ve dukkan sahnesinde (bg_shop) sabit yerine konur. Hikaye yok, gorsel ilerleme.
    public static class PHCollection
    {
        public class Item
        {
            public int idx;
            public string id;        // Resources/Art/Shop/<id>.png
            public int price, level;
            public float x, y, w;    // sahne: alt-orta taban (0..1, alttan), genislik orani
            public int z;            // cizim sirasi
            public int room;         // 0 dukkan, 1 avlu (280-480), 2 nadir halilar (Usta modu, 500+)
            public int carpet = -1;  // room 2: PHCarpetArt sirasi
            public string NameKey => "shop." + id;
            public string DisplayName => room == 2 ? PHAlbum.Title(carpet) : PHLoc2.T(NameKey);
            public string Sprite => room == 2 ? "Carpets/" + PHCarpetArt.Name(carpet) : "Shop/" + id;
        }

        // yerlesim: tools/art yerlesim onizlemesi; fiyatlar: tools/sim/ekonomi.py (toplam ~11.900 jeton, 270. bolume kadar)
        public static readonly Item[] All =
        {
            new Item { id = "d_sign",     level = 3,   price = 100,  x = 0.50f, y = 0.80f,  w = 0.40f, z = 1 },
            new Item { id = "d_lamp",     level = 8,   price = 180,  x = 0.80f, y = 0.70f,  w = 0.13f, z = 1 },
            new Item { id = "d_counter",  level = 15,  price = 280,  x = 0.48f, y = 0.26f,  w = 0.36f, z = 3 },
            new Item { id = "d_shelf",    level = 22,  price = 350,  x = 0.17f, y = 0.30f,  w = 0.32f, z = 2 },
            new Item { id = "d_hanging",  level = 28,  price = 420,  x = 0.28f, y = 0.56f,  w = 0.27f, z = 1 },
            new Item { id = "d_samovar",  level = 36,  price = 480,  x = 0.40f, y = 0.375f, w = 0.12f, z = 4 },
            new Item { id = "d_geranium", level = 45,  price = 550,  x = 0.86f, y = 0.555f, w = 0.15f, z = 2 },
            new Item { id = "d_rack",     level = 60,  price = 650, x = 0.84f, y = 0.27f,  w = 0.32f, z = 2 },
            new Item { id = "d_stack",    level = 75,  price = 720, x = 0.66f, y = 0.13f,  w = 0.26f, z = 5 },
            new Item { id = "d_tiles",    level = 90,  price = 800, x = 0.56f, y = 0.58f,  w = 0.15f, z = 1 },
            new Item { id = "d_stool",    level = 110, price = 880, x = 0.47f, y = 0.08f,  w = 0.15f, z = 6 },
            new Item { id = "d_coffee",   level = 130, price = 1000, x = 0.30f, y = 0.02f,  w = 0.28f, z = 7 },
            new Item { id = "d_loom",     level = 160, price = 1150, x = 0.86f, y = 0.12f,  w = 0.30f, z = 4 },
            new Item { id = "d_yarn",     level = 190, price = 1300, x = 0.08f, y = 0.02f,  w = 0.17f, z = 7 },
            new Item { id = "d_door",     level = 230, price = 1450, x = 0.06f, y = 0.40f,  w = 0.20f, z = 1 },
            new Item { id = "d_cushion",  level = 270, price = 1600, x = 0.83f, y = 0.00f,  w = 0.21f, z = 8 },
            // 21 Ara 2026: jeton harcama alani genisledi. Avlu (bolum 285-475, toplam 28.500 jeton)
            new Item { room = 1, id = "y_arch",     level = 285, price = 1800, x = 0.18f, y = 0.330f, w = 0.36f, z = 1 },
            new Item { room = 1, id = "y_fountain", level = 305, price = 2100, x = 0.82f, y = 0.335f, w = 0.32f, z = 1 },
            new Item { room = 1, id = "y_lemon",    level = 325, price = 2400, x = 0.10f, y = 0.080f, w = 0.22f, z = 3 },
            new Item { room = 1, id = "y_bench",    level = 350, price = 2700, x = 0.67f, y = 0.210f, w = 0.38f, z = 2 },
            new Item { room = 1, id = "y_lanterns", level = 375, price = 3000, x = 0.24f, y = 0.210f, w = 0.36f, z = 2 },
            new Item { room = 1, id = "y_catbed",   level = 400, price = 3400, x = 0.38f, y = 0.070f, w = 0.28f, z = 4 },
            new Item { room = 1, id = "y_cauldron", level = 425, price = 3800, x = 0.88f, y = 0.070f, w = 0.26f, z = 4 },
            new Item { room = 1, id = "y_awning",   level = 450, price = 4300, x = 0.52f, y = 0.335f, w = 0.48f, z = 0 },
            new Item { room = 1, id = "y_wringer",  level = 475, price = 5000, x = 0.60f, y = 0.025f, w = 0.28f, z = 5 },
            // Usta modu: nadir halilar galerisi (her 20 bolumde bir, 3.000 jeton)
            new Item { room = 2, id = "r_hereke",   carpet = 3,  level = 500, price = 3000, x = 0.20f, y = 0.60f, w = 0.235f, z = 1 },
            new Item { room = 2, id = "r_saray",    carpet = 8,  level = 520, price = 3000, x = 0.50f, y = 0.60f, w = 0.235f, z = 1 },
            new Item { room = 2, id = "r_istanbul", carpet = 17, level = 540, price = 3000, x = 0.80f, y = 0.60f, w = 0.235f, z = 1 },
            new Item { room = 2, id = "r_hereke2",  carpet = 12, level = 560, price = 3000, x = 0.20f, y = 0.30f, w = 0.235f, z = 1 },
            new Item { room = 2, id = "r_ladik",    carpet = 16, level = 580, price = 3000, x = 0.50f, y = 0.30f, w = 0.235f, z = 1 },
            new Item { room = 2, id = "r_kayseri",  carpet = 5,  level = 600, price = 3000, x = 0.80f, y = 0.30f, w = 0.235f, z = 1 },
            new Item { room = 2, id = "r_konya",    carpet = 4,  level = 620, price = 3000, x = 0.50f, y = 0.02f, w = 0.235f, z = 1 },
        };

        static PHCollection() { for (int i = 0; i < All.Length; i++) All[i].idx = i; }

        public static int CompletedLevels => PHSave.level - 1;
        public static bool Unlocked(Item it) => CompletedLevels >= it.level;
        public static bool Owned(Item it) => (PHSave.decor & (1 << it.idx)) != 0;   // 32 bit: en fazla 32 esya
        public static int OwnedCount { get { int n = 0; foreach (var it in All) if (Owned(it)) n++; return n; } }
        public static int RoomCount(int room) { int n = 0; foreach (var it in All) if (it.room == room) n++; return n; }
        public static int RoomOwned(int room) { int n = 0; foreach (var it in All) if (it.room == room && Owned(it)) n++; return n; }

        public static void Own(Item it)
        {
            PHSave.decor |= 1 << it.idx;
            PHSave.Save();
        }

        public static IEnumerable<Item> ByZ()
        {
            var l = new List<Item>(All);
            l.Sort((a, b) => a.z != b.z ? a.z.CompareTo(b.z) : a.idx.CompareTo(b.idx));
            return l;
        }

        // acilmis, alinmamis ve jetonu yeten esya sayisi (ana sayfa rozeti)
        public static int NewCount()
        {
            int n = 0;
            foreach (var it in All) if (Unlocked(it) && !Owned(it) && PHSave.coins >= it.price) n++;
            return n;
        }

        // bu bolumu bitirince yeni acilan esya
        public static Item UnlockedAt(int completedLevel)
        {
            foreach (var it in All) if (it.level == completedLevel) return it;
            return null;
        }
    }
}
