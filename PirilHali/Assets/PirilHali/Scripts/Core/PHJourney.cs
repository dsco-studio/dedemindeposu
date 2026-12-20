using UnityEngine;

namespace PirilHali
{
    // Piril Hali siparisleri (20 Ara 2026, Cay'in sehir yolculugunun yerine): 8 musteri x 60 bolum. Bir musterinin son
    // bolumu bitince siparis teslim edilir; odul (jeton + her guclendiriciden 1) bir kez verilir. Her 10 bolumde kucuk kese.
    // Gorseller: Resources/Art/cust_1..8 (musteri portreleri). Sinif adi eski kayitlarla uyum icin PHJourney kaldi.
    public static class PHJourney
    {
        public const int StopBonus = 600, PurseEvery = 10, PurseCoins = 60;
        public static int[] StopEnd => PHRules.StopEnd;
        public static int Count => StopEnd.Length;

        // musteri adi
        static readonly string[][] names =
        {
            new[] { "Ayşe Nine", "Granny Ayşe", "Oma Ayşe", "Ayşə nənə" },
            new[] { "Leman Hanım", "Mrs. Leman", "Frau Leman", "Ləman xanım" },
            new[] { "Hasan Hoca", "Imam Hasan", "Imam Hasan", "Həsən hoca" },
            new[] { "Otelci Kemal Bey", "Kemal the hotelier", "Hotelier Kemal", "Otelçi Kamal bəy" },
            new[] { "Gelin Zeynep", "Zeynep the bride", "Braut Zeynep", "Gəlin Zeynəb" },
            new[] { "Halıcı Rıza Usta", "Rıza the rug dealer", "Teppichhändler Rıza", "Xalçaçı Rza usta" },
            new[] { "Kafeci Deniz", "Deniz the café owner", "Café-Besitzer Deniz", "Kafeçi Dəniz" },
            new[] { "Müzeci Nur Hanım", "Curator Nur", "Kuratorin Nur", "Muzeyçi Nur xanım" },
        };

        // siparis basligi (kisa)
        static readonly string[][] orders =
        {
            new[] { "Bayram seccadeleri", "Holiday prayer rugs", "Feiertags-Gebetsteppiche", "Bayram səccadələri" },
            new[] { "Köşkün salon halıları", "Mansion salon carpets", "Salonteppiche der Villa", "Köşkün salon xalçaları" },
            new[] { "Mahalle camisinin halıları", "The neighbourhood mosque", "Teppiche der Moschee", "Məhəllə məscidinin xalçaları" },
            new[] { "Otel lobisinin kilimleri", "Hotel lobby kilims", "Kelims der Hotellobby", "Otel foyesinin kilimləri" },
            new[] { "Çeyiz halıları", "Dowry rugs", "Aussteuer-Teppiche", "Cehiz xalçaları" },
            new[] { "Dükkândaki antika halılar", "Antique shop rugs", "Antike Ladenteppiche", "Dükandakı antik xalçalar" },
            new[] { "Kafenin minder ve kilimleri", "Café cushions and kilims", "Kissen und Kelims im Café", "Kafenin döşəkçə və kilimləri" },
            new[] { "Müzenin tarihi halıları", "The museum's historic carpets", "Historische Museumsteppiche", "Muzeyin tarixi xalçaları" },
        };

        // musterinin hikayesi (siparis defteri ve teslim kartinda)
        static readonly string[][] facts =
        {
            new[] { "Bayram gelmeden evdeki bütün seccadeler mis gibi kokmalı. Torunları gelecek!",
                    "Every prayer rug in the house must smell fresh before the holiday. Her grandchildren are coming!",
                    "Vor dem Feiertag sollen alle Gebetsteppiche frisch duften. Die Enkel kommen zu Besuch!",
                    "Bayramdan əvvəl evdəki bütün səccadələr tərtəmiz olmalıdır. Nəvələri gələcək!" },
            new[] { "Köşkte büyük bir akşam yemeği var. Salonun ipek halıları ışıl ışıl parlamalı.",
                    "There's a grand dinner at the mansion. The silk salon carpets must sparkle.",
                    "In der Villa gibt es ein großes Abendessen. Die Seidenteppiche im Salon sollen glänzen.",
                    "Köşkdə böyük şam yeməyi var. Salonun ipək xalçaları parıl-parıl parlamalıdır." },
            new[] { "Cuma'ya kadar caminin bütün halıları yıkanmalı. Bütün mahalle yardıma geldi.",
                    "All the mosque carpets must be washed by Friday. The whole neighbourhood came to help.",
                    "Bis Freitag müssen alle Moscheeteppiche gewaschen sein. Die ganze Nachbarschaft hilft mit.",
                    "Cüməyə qədər məscidin bütün xalçaları yuyulmalıdır. Bütün məhəllə köməyə gəldi." },
            new[] { "Sezon açılıyor! Lobideki kilimler misafirleri tertemiz karşılamalı.",
                    "The season is opening! The lobby kilims must welcome guests spotless.",
                    "Die Saison beginnt! Die Kelims in der Lobby sollen die Gäste blitzsauber begrüßen.",
                    "Mövsüm açılır! Foyedəki kilimlər qonaqları tərtəmiz qarşılamalıdır." },
            new[] { "Düğüne bir ay var. Annesinden kalan çeyiz halıları yeni gibi olmalı.",
                    "The wedding is a month away. The dowry rugs from her mother must look brand new.",
                    "In einem Monat ist Hochzeit. Die Aussteuerteppiche ihrer Mutter sollen wie neu aussehen.",
                    "Toya bir ay qalıb. Anasından qalan cehiz xalçaları yeni kimi olmalıdır." },
            new[] { "Rıza Usta çok titizdir: tek leke görürse halıyı geri yollar. Dikkatli yıka!",
                    "Rıza is very picky: one spot and he sends the rug back. Wash with care!",
                    "Rıza ist sehr pingelig: Ein Fleck und der Teppich geht zurück. Wasch sorgfältig!",
                    "Rza usta çox tələbkardır: bir ləkə görsə, xalçanı geri qaytarır. Diqqətlə yu!" },
            new[] { "Kafenin yer minderlerine çay da kahve de dökülmüş. Deniz yarın açılış yapacak.",
                    "Tea and coffee spilled all over the café cushions. Deniz opens again tomorrow.",
                    "Auf die Café-Kissen ist Tee und Kaffee gekleckert. Deniz öffnet morgen wieder.",
                    "Kafenin döşəkçələrinə çay da, qəhvə də tökülüb. Dəniz sabah açılış edəcək." },
            new[] { "Yüzyıllık halılar sergiye hazırlanıyor. Bu iş ancak en iyi yıkayıcıya emanet edilir!",
                    "Century-old carpets are being prepared for an exhibition. Only the best washer gets this job!",
                    "Jahrhundertealte Teppiche werden für eine Ausstellung vorbereitet. Nur die beste Wäscherei bekommt den Auftrag!",
                    "Yüzillik xalçalar sərgiyə hazırlanır. Bu iş yalnız ən yaxşı yuyucuya etibar edilir!" },
        };

        static string Pick(string[] a) { int i = PHLoc.Idx; return i < a.Length ? a[i] : a[1]; }

        public static string Name(int stop) => Pick(names[Mathf.Clamp(stop, 0, Count - 1)]);
        public static string Fact(int stop) => Pick(facts[Mathf.Clamp(stop, 0, Count - 1)]);
        // "-e/-a" hal eki (TR: Samsun'a, Rize'ye; AZ: Samsuna, Rizeyə); diger dillerde ad aynen
        public static string NameTo(int stop)
        {
            string n = Name(stop);
            if (!PHLoc.Turkic || string.IsNullOrEmpty(n)) return n;
            const string vowels = "aıouAIOUeiöüEİÖÜəƏ";
            char last = '\0';
            for (int i = n.Length - 1; i >= 0; i--) if (vowels.IndexOf(n[i]) >= 0) { last = n[i]; break; }
            bool back = "aıouAIOU".IndexOf(last) >= 0;
            bool endsVowel = vowels.IndexOf(n[n.Length - 1]) >= 0;
            if (PHLoc.Idx == 0) return n + "'" + (endsVowel ? "y" : "") + (back ? "a" : "e");
            return n + (endsVowel ? "y" : "") + (back ? "a" : "ə");
        }

        public static string Image(int stop) => "cust_" + (Mathf.Clamp(stop, 0, Count - 1) + 1);
        public static string Order(int stop) => Pick(orders[Mathf.Clamp(stop, 0, Count - 1)]);

        public static int StartOf(int stop) => stop <= 0 ? 1 : StopEnd[stop - 1] + 1;
        public static int EndOf(int stop) => StopEnd[Mathf.Clamp(stop, 0, Count - 1)];

        // bolum hangi durakta (Usta modu dahil son duraga sayilir)
        public static int StopOf(int level)
        {
            for (int i = 0; i < Count; i++) if (level <= StopEnd[i]) return i;
            return Count - 1;
        }

        public static int CurrentStop => StopOf(Mathf.Max(1, PHSave.level));
        public static int CompletedLevels => Mathf.Max(0, PHSave.level - 1);

        // duraktaki ilerleme 0..1
        public static float Progress(int stop)
        {
            int a = StartOf(stop), b = EndOf(stop);
            return Mathf.Clamp01((CompletedLevels - a + 1) / (float)(b - a + 1));
        }

        public static bool Reached(int stop) => CompletedLevels >= EndOf(stop);
        public static bool Unlocked(int stop) => stop == 0 || Reached(stop - 1);
        public static bool Rewarded(int stop) => (PHSave.journey & (1 << stop)) != 0;

        // bolum kazanildiktan sonra cagrilir: odulu verilmemis, ulasilmis ilk durak (yoksa -1). Odulu kaydeder.
        public static int ClaimReached()
        {
            for (int i = 0; i < Count; i++)
            {
                if (!Reached(i) || Rewarded(i)) continue;
                PHSave.journey |= 1 << i;
                PHSave.coins += StopBonus;
                PHSave.bWide++; PHSave.bBomb++; PHSave.bWater++; PHSave.bMagnet++;
                PHSave.Save();
                return i;
            }
            return -1;
        }
    }
}
