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
            public string NameKey => "shop." + id;
            public string Sprite => "Shop/" + id;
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
        };

        static PHCollection() { for (int i = 0; i < All.Length; i++) All[i].idx = i; }

        public static int CompletedLevels => PHSave.level - 1;
        public static bool Unlocked(Item it) => CompletedLevels >= it.level;
        public static bool Owned(Item it) => (PHSave.decor & (1 << it.idx)) != 0;
        public static int OwnedCount { get { int n = 0; foreach (var it in All) if (Owned(it)) n++; return n; } }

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
