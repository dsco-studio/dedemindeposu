using UnityEngine;

namespace PirilHali
{
    // v2.0 Piril Hali yolculugu: Usak -> Istanbul Kapalicarsi. 8 durak x 60 bolum; bir duragin son bolumu bitince
    // durak odulu (jeton + her guclendiriciden 1) bir kez verilir. Her 10 bolumde kucuk kese.
    // Gorseller: Resources/Art/map_1..8 (tools/art/ikiye.py ile diptiklerden).
    public static class PHJourney
    {
        public const int StopBonus = 600, PurseEvery = 10, PurseCoins = 60;
        public static int[] StopEnd => PHRules.StopEnd;
        public static int Count => StopEnd.Length;

        static readonly string[][] names =
        {
            new[] { "Uşak", "Uşak", "Uşak", "Uşak" },
            new[] { "Kula", "Kula", "Kula", "Kula" },
            new[] { "Milas", "Milas", "Milas", "Milas" },
            new[] { "Isparta", "Isparta", "Isparta", "Isparta" },
            new[] { "Konya", "Konya", "Konya", "Konya" },
            new[] { "Kayseri", "Kayseri", "Kayseri", "Qeysəri" },
            new[] { "Hereke", "Hereke", "Hereke", "Hereke" },
            new[] { "Kapalıçarşı", "Grand Bazaar", "Großer Basar", "Qapalı Çarşı" },
        };

        static readonly string[][] facts =
        {
            new[] { "Uşak, Ege'nin halı şehridir; burada dokunan büyük madalyonlu halılar yüzyıllardır ünlüdür.",
                    "Uşak is the carpet town of the Aegean; its large medallion carpets have been famous for centuries.",
                    "Uşak ist die Teppichstadt der Ägäis; seine großen Medaillonteppiche sind seit Jahrhunderten berühmt.",
                    "Uşak Egeyin xalça şəhəridir; burada toxunan böyük medalyonlu xalçalar əsrlərdir məşhurdur." },
            new[] { "Kula, tarihi evleri ve volkanik arazisiyle bilinir; Kula-Salihli bölgesi bir UNESCO Küresel Jeoparkıdır.",
                    "Kula is known for its old houses and volcanic land; the Kula-Salihli area is a UNESCO Global Geopark.",
                    "Kula ist für alte Häuser und vulkanische Landschaft bekannt; die Region Kula-Salihli ist ein UNESCO-Geopark.",
                    "Kula tarixi evləri və vulkanik ərazisi ilə tanınır; Kula-Salihli bölgəsi UNESCO Qlobal Geoparkıdır." },
            new[] { "Milas'ın antik adı Mylasa'dır; halı dokumacılığı bu bölgede köklü bir gelenektir.",
                    "Milas was called Mylasa in ancient times; rug weaving is a deep-rooted tradition here.",
                    "Milas hieß in der Antike Mylasa; die Teppichweberei hat hier eine lange Tradition.",
                    "Milasın qədim adı Mylasadır; xalça toxuculuğu bu bölgədə köklü ənənədir." },
            new[] { "Isparta 'gül şehri' olarak bilinir; gül yağının yanı sıra halılarıyla da ünlüdür.",
                    "Isparta is known as the 'city of roses'; it is famous for rose oil and for its carpets too.",
                    "Isparta gilt als 'Stadt der Rosen'; berühmt ist sie für Rosenöl und auch für ihre Teppiche.",
                    "Isparta 'güllər şəhəri' kimi tanınır; gül yağı ilə yanaşı xalçaları ilə də məşhurdur." },
            new[] { "Konya, Anadolu Selçuklularının başkentiydi; o dönemin halıları bugün müzelerde sergileniyor.",
                    "Konya was the capital of the Anatolian Seljuks; carpets from that era are now shown in museums.",
                    "Konya war die Hauptstadt der anatolischen Seldschuken; Teppiche aus jener Zeit sind heute im Museum.",
                    "Konya Anadolu Səlcuqlularının paytaxtı idi; o dövrün xalçaları bu gün muzeylərdə sərgilənir." },
            new[] { "Kayseri, Erciyes Dağı'nın eteğindedir; şehir yüzyıllardır önemli bir ticaret ve halı merkezidir.",
                    "Kayseri lies at the foot of Mount Erciyes; for centuries it has been a hub of trade and carpets.",
                    "Kayseri liegt am Fuß des Erciyes; seit Jahrhunderten ist die Stadt ein Zentrum für Handel und Teppiche.",
                    "Qeysəri Ərciyəs dağının ətəyindədir; şəhər əsrlərdir mühüm ticarət və xalça mərkəzidir." },
            new[] { "Hereke, İzmit Körfezi kıyısında küçük bir kasabadır ama adı dünyanın en ince dokunmuş halılarıyla anılır.",
                    "Hereke is a small town on the Gulf of İzmit, yet its name stands for some of the finest carpets in the world.",
                    "Hereke ist ein kleiner Ort am Golf von İzmit, doch sein Name steht für einige der feinsten Teppiche der Welt.",
                    "Hereke İzmit körfəzinin sahilində kiçik bir qəsəbədir, amma adı dünyanın ən incə toxunmuş xalçaları ilə anılır." },
            new[] { "Kapalıçarşı'da 60'tan fazla sokak ve binlerce dükkân vardır; halı dükkânları çarşının en renkli köşelerindendir.",
                    "The Grand Bazaar has more than 60 streets and thousands of shops; the rug shops are its most colourful corners.",
                    "Der Große Basar hat über 60 Gassen und Tausende Läden; die Teppichläden sind seine buntesten Ecken.",
                    "Qapalı Çarşıda 60-dan çox küçə və minlərlə dükan var; xalça dükanları çarşının ən rəngli guşələrindəndir." },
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

        public static string Image(int stop) => "map_" + (Mathf.Clamp(stop, 0, Count - 1) + 1);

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
