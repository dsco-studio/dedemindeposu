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
            new[] { "Ayşe Nine", "Granny Ayşe", "Oma Ayşe", "Ayşə nənə", "Abuela Ayşe", "Mamie Ayşe", "Nonna Ayşe", "Vovó Ayşe" },
            new[] { "Leman Hanım", "Mrs. Leman", "Frau Leman", "Ləman xanım", "Señora Leman", "Madame Leman", "Signora Leman", "Dona Leman" },
            new[] { "Hasan Hoca", "Imam Hasan", "Imam Hasan", "Həsən hoca", "Imán Hasan", "Imam Hasan", "Imam Hasan", "Imã Hasan" },
            new[] { "Otelci Kemal Bey", "Kemal the hotelier", "Hotelier Kemal", "Otelçi Kamal bəy", "Kemal, el hotelero", "Kemal l'hôtelier", "Kemal l'albergatore", "Kemal, o hoteleiro" },
            new[] { "Gelin Zeynep", "Zeynep the bride", "Braut Zeynep", "Gəlin Zeynəb", "Zeynep, la novia", "Zeynep la mariée", "Zeynep la sposa", "Zeynep, a noiva" },
            new[] { "Halıcı Rıza Usta", "Rıza the rug dealer", "Teppichhändler Rıza", "Xalçaçı Rza usta", "Rıza, el alfombrero", "Rıza le marchand", "Rıza il mercante", "Rıza, o tapeceiro" },
            new[] { "Kafeci Deniz", "Deniz the café owner", "Café-Besitzer Deniz", "Kafeçi Dəniz", "Deniz, del café", "Deniz du café", "Deniz del caffè", "Deniz, do café" },
            new[] { "Müzeci Nur Hanım", "Curator Nur", "Kuratorin Nur", "Muzeyçi Nur xanım", "Nur, la conservadora", "Nur la conservatrice", "Nur la curatrice", "Nur, a curadora" },
        };

        // siparis basligi (kisa)
        static readonly string[][] orders =
        {
            new[] { "Bayram seccadeleri", "Holiday prayer rugs", "Feiertags-Gebetsteppiche", "Bayram səccadələri", "Alfombras de fiesta", "Tapis de fête", "Tappeti della festa", "Tapetes de festa" },
            new[] { "Köşkün salon halıları", "Mansion salon carpets", "Salonteppiche der Villa", "Köşkün salon xalçaları", "Alfombras de la mansión", "Tapis du manoir", "Tappeti della villa", "Tapetes da mansão" },
            new[] { "Mahalle camisinin halıları", "The neighbourhood mosque", "Teppiche der Moschee", "Məhəllə məscidinin xalçaları", "Alfombras de la mezquita", "Tapis de la mosquée", "Tappeti della moschea", "Tapetes da mesquita" },
            new[] { "Otel lobisinin kilimleri", "Hotel lobby kilims", "Kelims der Hotellobby", "Otel foyesinin kilimləri", "Kilims del hotel", "Kilims de l'hôtel", "Kilim dell'hotel", "Kilims do hotel" },
            new[] { "Çeyiz halıları", "Dowry rugs", "Aussteuer-Teppiche", "Cehiz xalçaları", "Alfombras del ajuar", "Tapis du trousseau", "Tappeti del corredo", "Tapetes do enxoval" },
            new[] { "Dükkândaki antika halılar", "Antique shop rugs", "Antike Ladenteppiche", "Dükandakı antik xalçalar", "Alfombras antiguas", "Tapis anciens", "Tappeti antichi", "Tapetes antigos" },
            new[] { "Kafenin minder ve kilimleri", "Café cushions and kilims", "Kissen und Kelims im Café", "Kafenin döşəkçə və kilimləri", "Cojines y kilims del café", "Coussins et kilims du café", "Cuscini e kilim del caffè", "Almofadas e kilims do café" },
            new[] { "Müzenin tarihi halıları", "The museum's historic carpets", "Historische Museumsteppiche", "Muzeyin tarixi xalçaları", "Alfombras del museo", "Tapis du musée", "Tappeti del museo", "Tapetes do museu" },
        };

        // musterinin hikayesi (siparis defteri ve teslim kartinda)
        static readonly string[][] facts =
        {
            new[] { "Bayram gelmeden evdeki bütün seccadeler mis gibi kokmalı. Torunları gelecek!",
                    "Every prayer rug in the house must smell fresh before the holiday. Her grandchildren are coming!",
                    "Vor dem Feiertag sollen alle Gebetsteppiche frisch duften. Die Enkel kommen zu Besuch!",
                    "Bayramdan əvvəl evdəki bütün səccadələr tərtəmiz olmalıdır. Nəvələri gələcək!",
                    "Todas las alfombras de la casa deben oler a limpio antes de la fiesta. ¡Vienen sus nietos!",
                    "Tous les tapis de la maison doivent sentir bon avant la fête. Ses petits-enfants arrivent !",
                    "Tutti i tappeti di casa devono profumare prima della festa. Arrivano i nipotini!",
                    "Todos os tapetes da casa precisam cheirar bem antes da festa. Os netos estão chegando!" },
            new[] { "Köşkte büyük bir akşam yemeği var. Salonun ipek halıları ışıl ışıl parlamalı.",
                    "There's a grand dinner at the mansion. The silk salon carpets must sparkle.",
                    "In der Villa gibt es ein großes Abendessen. Die Seidenteppiche im Salon sollen glänzen.",
                    "Köşkdə böyük şam yeməyi var. Salonun ipək xalçaları parıl-parıl parlamalıdır.",
                    "Hay una gran cena en la mansión. Las alfombras de seda del salón deben brillar.",
                    "Il y a un grand dîner au manoir. Les tapis de soie du salon doivent briller.",
                    "C'è una grande cena in villa. I tappeti di seta del salone devono splendere.",
                    "Vai ter um grande jantar na mansão. Os tapetes de seda da sala precisam brilhar." },
            new[] { "Cuma'ya kadar caminin bütün halıları yıkanmalı. Bütün mahalle yardıma geldi.",
                    "All the mosque carpets must be washed by Friday. The whole neighbourhood came to help.",
                    "Bis Freitag müssen alle Moscheeteppiche gewaschen sein. Die ganze Nachbarschaft hilft mit.",
                    "Cüməyə qədər məscidin bütün xalçaları yuyulmalıdır. Bütün məhəllə köməyə gəldi.",
                    "Hay que lavar todas las alfombras de la mezquita antes del viernes. Todo el barrio vino a ayudar.",
                    "Tous les tapis de la mosquée doivent être lavés avant vendredi. Tout le quartier est venu aider.",
                    "Tutti i tappeti della moschea vanno lavati entro venerdì. È venuto ad aiutare tutto il quartiere.",
                    "Todos os tapetes da mesquita precisam ser lavados até sexta. O bairro inteiro veio ajudar." },
            new[] { "Sezon açılıyor! Lobideki kilimler misafirleri tertemiz karşılamalı.",
                    "The season is opening! The lobby kilims must welcome guests spotless.",
                    "Die Saison beginnt! Die Kelims in der Lobby sollen die Gäste blitzsauber begrüßen.",
                    "Mövsüm açılır! Foyedəki kilimlər qonaqları tərtəmiz qarşılamalıdır.",
                    "¡Empieza la temporada! Los kilims del vestíbulo deben recibir impecables a los huéspedes.",
                    "La saison commence ! Les kilims du hall doivent accueillir les clients impeccables.",
                    "Inizia la stagione! I kilim della hall devono accogliere gli ospiti immacolati.",
                    "A temporada começou! Os kilims do saguão precisam receber os hóspedes impecáveis." },
            new[] { "Düğüne bir ay var. Annesinden kalan çeyiz halıları yeni gibi olmalı.",
                    "The wedding is a month away. The dowry rugs from her mother must look brand new.",
                    "In einem Monat ist Hochzeit. Die Aussteuerteppiche ihrer Mutter sollen wie neu aussehen.",
                    "Toya bir ay qalıb. Anasından qalan cehiz xalçaları yeni kimi olmalıdır.",
                    "Falta un mes para la boda. Las alfombras de su madre deben quedar como nuevas.",
                    "Le mariage est dans un mois. Les tapis de sa mère doivent être comme neufs.",
                    "Manca un mese alle nozze. I tappeti di sua madre devono tornare come nuovi.",
                    "Falta um mês para o casamento. Os tapetes da mãe dela precisam ficar como novos." },
            new[] { "Rıza Usta çok titizdir: tek leke görürse halıyı geri yollar. Dikkatli yıka!",
                    "Rıza is very picky: one spot and he sends the rug back. Wash with care!",
                    "Rıza ist sehr pingelig: Ein Fleck und der Teppich geht zurück. Wasch sorgfältig!",
                    "Rza usta çox tələbkardır: bir ləkə görsə, xalçanı geri qaytarır. Diqqətlə yu!",
                    "Rıza es muy exigente: si ve una mancha, devuelve la alfombra. ¡Lávala con cuidado!",
                    "Rıza est très exigeant : une seule tache et il renvoie le tapis. Lave avec soin !",
                    "Rıza è molto esigente: una macchia e rimanda indietro il tappeto. Lava con cura!",
                    "Rıza é muito exigente: uma mancha e ele devolve o tapete. Lave com cuidado!" },
            new[] { "Kafenin yer minderlerine çay da kahve de dökülmüş. Deniz yarın açılış yapacak.",
                    "Tea and coffee spilled all over the café cushions. Deniz opens again tomorrow.",
                    "Auf die Café-Kissen ist Tee und Kaffee gekleckert. Deniz öffnet morgen wieder.",
                    "Kafenin döşəkçələrinə çay da, qəhvə də tökülüb. Dəniz sabah açılış edəcək.",
                    "Se derramó té y café en los cojines del café. Deniz vuelve a abrir mañana.",
                    "Du thé et du café ont coulé sur les coussins du café. Deniz rouvre demain.",
                    "Sui cuscini del caffè si sono versati tè e caffè. Deniz riapre domani.",
                    "Caiu chá e café nas almofadas do café. Deniz reabre amanhã." },
            new[] { "Yüzyıllık halılar sergiye hazırlanıyor. Bu iş ancak en iyi yıkayıcıya emanet edilir!",
                    "Century-old carpets are being prepared for an exhibition. Only the best washer gets this job!",
                    "Jahrhundertealte Teppiche werden für eine Ausstellung vorbereitet. Nur die beste Wäscherei bekommt den Auftrag!",
                    "Yüzillik xalçalar sərgiyə hazırlanır. Bu iş yalnız ən yaxşı yuyucuya etibar edilir!",
                    "Se preparan alfombras centenarias para una exposición. ¡Este trabajo es solo para el mejor!",
                    "Des tapis centenaires se préparent pour une exposition. Ce travail est réservé au meilleur !",
                    "Tappeti centenari si preparano per una mostra. Questo lavoro è solo per il migliore!",
                    "Tapetes centenários estão sendo preparados para uma exposição. Só o melhor recebe este trabalho!" },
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
