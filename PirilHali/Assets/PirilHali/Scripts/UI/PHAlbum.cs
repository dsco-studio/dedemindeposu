using System;
using UnityEngine;
using UnityEngine.UI;

namespace PirilHali
{
    // v2.0: Hali Albumu. Her hali turu (18) ilk temizlendiginde albume girer: gorseli, adi ve kisa, dogru bir bilgi.
    public static class PHAlbum
    {
        public static int Count => PHCarpetArt.Count;
        public static bool Unlocked(int i) => (PHSave.album & (1 << i)) != 0;
        public static bool Seen(int i) => (PHSave.bookSeen & (1 << i)) != 0;

        static readonly string[][] names =
        {
            new[] { "Uşak Halısı", "Uşak Rug", "Uşak-Teppich", "Uşak xalçası" },
            new[] { "Milas Halısı", "Milas Rug", "Milas-Teppich", "Milas xalçası" },
            new[] { "Kula Halısı", "Kula Rug", "Kula-Teppich", "Kula xalçası" },
            new[] { "Hereke Halısı", "Hereke Rug", "Hereke-Teppich", "Hereke xalçası" },
            new[] { "Konya Halısı", "Konya Rug", "Konya-Teppich", "Konya xalçası" },
            new[] { "Kayseri Halısı", "Kayseri Rug", "Kayseri-Teppich", "Kayseri xalçası" },
            new[] { "Isparta Halısı", "Isparta Rug", "Isparta-Teppich", "Isparta xalçası" },
            new[] { "Yörük Halısı", "Yörük Rug", "Yörük-Teppich", "Yörük xalçası" },
            new[] { "Saray Halısı", "Palace Rug", "Palastteppich", "Saray xalçası" },
            new[] { "Bergama Halısı", "Bergama Rug", "Bergama-Teppich", "Berqama xalçası" },
            new[] { "Kars Halısı", "Kars Rug", "Kars-Teppich", "Qars xalçası" },
            new[] { "Döşemealtı Halısı", "Döşemealtı Rug", "Döşemealtı-Teppich", "Döşemealtı xalçası" },
            new[] { "Hereke İpek Halısı", "Hereke Silk Rug", "Hereke-Seidenteppich", "Hereke ipək xalçası" },
            new[] { "Çanakkale Halısı", "Çanakkale Rug", "Çanakkale-Teppich", "Çanaqqala xalçası" },
            new[] { "Sivas Halısı", "Sivas Rug", "Sivas-Teppich", "Sivas xalçası" },
            new[] { "Kilim", "Kilim", "Kelim", "Kilim" },
            new[] { "Ladik Seccadesi", "Ladik Prayer Rug", "Ladik-Gebetsteppich", "Ladik səccadəsi" },
            new[] { "Kapalıçarşı Halısı", "Grand Bazaar Rug", "Basar-Teppich", "Qapalı Çarşı xalçası" },
        };

        static readonly string[][] facts =
        {
            new[] { "Uşak halıları 16. yüzyılda Avrupa'ya kadar ulaştı; bu halıları Rönesans ressamlarının tablolarında görmek mümkündür.",
                    "Uşak rugs reached Europe in the 16th century; you can spot them in paintings by Renaissance artists.",
                    "Uşak-Teppiche gelangten im 16. Jahrhundert bis nach Europa; man sieht sie auf Gemälden der Renaissance.",
                    "Uşak xalçaları 16-cı əsrdə Avropaya qədər çatdı; onları İntibah dövrü rəssamlarının tablolarında görmək olar." },
            new[] { "Milas halılarında sıcak sarı ve kiremit tonları çok sevilir; dar ve uzun mihrap desenleri bu bölgenin işaretidir.",
                    "Milas rugs love warm yellows and brick reds; narrow, tall prayer-niche designs are a sign of the region.",
                    "Milas-Teppiche lieben warmes Gelb und Ziegelrot; schmale, hohe Gebetsnischen sind typisch für die Region.",
                    "Milas xalçalarında isti sarı və kərpic çalarları sevilir; dar və uzun mehrab naxışları bu bölgənin nişanıdır." },
            new[] { "Kula, Manisa'nın bir ilçesidir; Kula seccadeleri 18. ve 19. yüzyılda çok tanındı.",
                    "Kula is a town in Manisa; Kula prayer rugs became famous in the 18th and 19th centuries.",
                    "Kula ist eine Stadt in Manisa; Kula-Gebetsteppiche wurden im 18. und 19. Jahrhundert berühmt.",
                    "Kula Manisanın bir rayonudur; Kula səccadələri 18-19-cu əsrlərdə çox tanındı." },
            new[] { "Hereke'deki dokuma fabrikası 1843'te kuruldu; burada dokunan halılar Osmanlı saraylarını süsledi.",
                    "The weaving factory in Hereke was founded in 1843; its carpets decorated the Ottoman palaces.",
                    "Die Weberei in Hereke wurde 1843 gegründet; ihre Teppiche schmückten die osmanischen Paläste.",
                    "Herekedəki toxuculuq fabriki 1843-cü ildə quruldu; burada toxunan xalçalar Osmanlı saraylarını bəzədi." },
            new[] { "Konya'daki Alâeddin Camii'nde bulunan Selçuklu halıları, bilinen en eski Türk halıları arasındadır.",
                    "The Seljuk carpets found in Konya's Alâeddin Mosque are among the oldest known Turkish carpets.",
                    "Die in der Alâeddin-Moschee von Konya gefundenen Seldschuken-Teppiche gehören zu den ältesten bekannten türkischen Teppichen.",
                    "Konyadakı Ələddin məscidində tapılan Səlcuq xalçaları məlum ən qədim türk xalçaları arasındadır." },
            new[] { "Kayseri, halı ticaretinin köklü merkezlerinden biridir; burada yün, pamuk ve ipek halılar dokunur.",
                    "Kayseri is a long-standing centre of the rug trade; wool, cotton and silk rugs are woven there.",
                    "Kayseri ist ein traditionsreiches Zentrum des Teppichhandels; dort werden Teppiche aus Wolle, Baumwolle und Seide geknüpft.",
                    "Qeysəri xalça ticarətinin köklü mərkəzlərindəndir; burada yun, pambıq və ipək xalçalar toxunur." },
            new[] { "Isparta'da halıcılık 19. yüzyılın sonlarında hızla gelişti; yumuşak renkler ve madalyonlu desenler yaygındır.",
                    "Rug weaving boomed in Isparta in the late 19th century; soft colours and medallion designs are common.",
                    "In Isparta erlebte die Teppichknüpferei Ende des 19. Jahrhunderts einen Aufschwung; sanfte Farben und Medaillons sind typisch.",
                    "Ispartada xalçaçılıq 19-cu əsrin sonlarında sürətlə inkişaf etdi; yumşaq rənglər və medalyonlu naxışlar geniş yayılıb." },
            new[] { "Yörük halıları göçebe dokumacıların tezgâhında doğdu; geometrik motifler ve doğal boyalar onların imzasıdır.",
                    "Yörük rugs were born on the looms of nomadic weavers; geometric motifs and natural dyes are their signature.",
                    "Yörük-Teppiche entstanden auf den Webstühlen nomadischer Weberinnen; geometrische Muster und Naturfarben sind ihr Markenzeichen.",
                    "Yörük xalçaları köçəri toxucuların dəzgahında yarandı; həndəsi naxışlar və təbii boyalar onların imzasıdır." },
            new[] { "Osmanlı saray halılarının desenlerini sarayın nakkaşları çizerdi; lale ve karanfil en sevilen motiflerdi.",
                    "Ottoman palace carpets were designed by the court artists; tulips and carnations were favourite motifs.",
                    "Die Muster osmanischer Palastteppiche entwarfen die Hofkünstler; Tulpen und Nelken waren beliebte Motive.",
                    "Osmanlı saray xalçalarının naxışlarını sarayın nəqqaşları çəkərdi; lalə və qərənfil ən sevilən motivlər idi." },
            new[] { "Bergama halıları kalın yünleri ve kırmızı-lacivert ağırlıklı geometrik desenleriyle bilinir.",
                    "Bergama rugs are known for their thick wool and geometric designs in reds and deep blues.",
                    "Bergama-Teppiche sind für dicke Wolle und geometrische Muster in Rot und Dunkelblau bekannt.",
                    "Berqama xalçaları qalın yunu və qırmızı-tünd göy həndəsi naxışları ilə tanınır." },
            new[] { "Kars halıları soğuk kışlara uygun, kalın ve sık dokunur; büyük geometrik göbekler sık görülür.",
                    "Kars rugs are woven thick and dense for cold winters; large geometric medallions are common.",
                    "Kars-Teppiche werden für kalte Winter dick und dicht geknüpft; große geometrische Medaillons sind häufig.",
                    "Qars xalçaları soyuq qışlara uyğun qalın və sıx toxunur; böyük həndəsi göbələr tez-tez görünür." },
            new[] { "Döşemealtı, Antalya'ya bağlıdır; bu halılar canlı renkleri ve tekrar eden göbekleriyle tanınır.",
                    "Döşemealtı is in Antalya; these rugs are known for their lively colours and repeating medallions.",
                    "Döşemealtı liegt bei Antalya; die Teppiche sind für kräftige Farben und wiederholte Medaillons bekannt.",
                    "Döşemealtı Antalyaya bağlıdır; bu xalçalar canlı rəngləri və təkrarlanan göbələri ilə tanınır." },
            new[] { "İpek Hereke halılarında her santimetrekareye 100'den fazla düğüm atılabilir.",
                    "Silk Hereke rugs can have more than 100 knots in every square centimetre.",
                    "Seidene Hereke-Teppiche können mehr als 100 Knoten pro Quadratzentimeter haben.",
                    "İpək Hereke xalçalarında hər kvadrat santimetrə 100-dən çox düyün vurula bilər." },
            new[] { "Çanakkale yöresinin halıları iri geometrik desenleri ve parlak kırmızılarıyla dikkat çeker.",
                    "Rugs from the Çanakkale region stand out with bold geometric designs and bright reds.",
                    "Teppiche aus der Region Çanakkale fallen durch große geometrische Muster und leuchtendes Rot auf.",
                    "Çanaqqala bölgəsinin xalçaları iri həndəsi naxışları və parlaq qırmızısı ilə diqqət çəkir." },
            new[] { "Sivas'ta halıcılık köklü bir gelenektir; Sivas halıları ince dokusu ve çiçekli bordürleriyle bilinir.",
                    "Rug weaving is a long tradition in Sivas; Sivas rugs are known for their fine weave and floral borders.",
                    "In Sivas hat die Knüpfkunst eine lange Tradition; Sivas-Teppiche sind fein geknüpft und haben florale Bordüren.",
                    "Sivasda xalçaçılıq köklü ənənədir; Sivas xalçaları incə toxuması və güllü haşiyələri ilə tanınır." },
            new[] { "Kilim düğümsüz dokunur: renkli atkı iplikleri çözgülerin arasından geçirilerek desen oluşturulur.",
                    "A kilim has no knots: coloured weft threads are passed between the warps to form the pattern.",
                    "Ein Kelim hat keine Knoten: Farbige Schussfäden werden zwischen den Kettfäden hindurchgeführt.",
                    "Kilim düyünsüz toxunur: rəngli arğac sapları əriş saplarının arasından keçirilərək naxış yaranır." },
            new[] { "Ladik, Konya'ya bağlıdır; Ladik seccadelerinde mihrabın üstünde ya da altında sıra sıra laleler görülür.",
                    "Ladik is near Konya; Ladik prayer rugs show rows of tulips above or below the prayer niche.",
                    "Ladik liegt bei Konya; Ladik-Gebetsteppiche zeigen Tulpenreihen über oder unter der Gebetsnische.",
                    "Ladik Konyaya bağlıdır; Ladik səccadələrində mehrabın üstündə və ya altında sıra-sıra lalələr görünür." },
            new[] { "Kapalıçarşı'nın yapımına 15. yüzyılda başlandı; halıcılar burada yüzyıllardır alışveriş yapıyor.",
                    "Work on the Grand Bazaar began in the 15th century; rug dealers have traded there for centuries.",
                    "Der Bau des Großen Basars begann im 15. Jahrhundert; Teppichhändler handeln dort seit Jahrhunderten.",
                    "Qapalı Çarşının tikintisinə 15-ci əsrdə başlanıb; xalçaçılar burada əsrlərdir ticarət edir." },
        };

        static string Pick(string[] a) { int i = PHLoc.Idx; return i < a.Length ? a[i] : a[1]; }
        public static string Title(int i) => Pick(names[Mathf.Clamp(i, 0, names.Length - 1)]);
        public static string Text(int i) => Pick(facts[Mathf.Clamp(i, 0, facts.Length - 1)]);

        public static int UnlockedCount() { int n = 0; for (int i = 0; i < Count; i++) if (Unlocked(i)) n++; return n; }
        public static int UnseenCount() { int n = 0; for (int i = 0; i < Count; i++) if (Unlocked(i) && !Seen(i)) n++; return n; }

        public static void MarkSeen(int i)
        {
            if (Seen(i)) return;
            PHSave.bookSeen |= 1 << i;
            PHSave.Save();
            PHApp.I?.RefreshHome();
        }

        // kazanilan halinin turu albumde yoksa ekler ve indeksini dondurur (yoksa -1)
        public static int Collect(int carpet)
        {
            if (carpet < 0 || carpet >= Count || Unlocked(carpet)) return -1;
            PHSave.album |= 1 << carpet;
            PHSave.Save();
            return carpet;
        }
    }

    // Album karti: yeni hali girince ve albumden secilince
    public class PHBookCard : PHModal
    {
        public static void Show(int i, Action onDone = null)
        {
            var m = Spawn<PHBookCard>("AlbumKarti");
            m.Build(i, onDone);
        }

        void Build(int i, Action onDone)
        {
            bool fresh = !PHAlbum.Seen(i);
            PHAlbum.MarkSeen(i);
            BuildBase(new Vector2(860, 1260), onDone == null);
            var head = Body(fresh ? PHLoc2.T("album.new") : PHLoc2.F("album.page", i + 1, PHAlbum.Count), -60, 44, 30);
            head.alignment = TextAnchor.MiddleCenter;
            head.color = PHColors.TeaDark;
            var t = Title(PHAlbum.Title(i), -130, 56);
            PHUI.Ribbon(cardBg.transform, t, true);
            // hali gorseli (hafif golgeli)
            var sh = PHUI.Img(cardBg.transform, "Golge", PHArt.Shadow, new Color(0, 0, 0, 0.4f));
            PHUI.Place(sh.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -235), new Vector2(470, 560), new Vector2(0.5f, 1));
            var img = PHUI.Img(cardBg.transform, "Hali", PHArt.Get("Carpets/" + PHCarpetArt.Name(i)), Color.white);
            img.preserveAspect = true;
            PHUI.Place(img.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -220), new Vector2(420, 525), new Vector2(0.5f, 1));
            if (fresh && !PHSave.reduceMotion) StartCoroutine(PHAnim.Pop(img.transform, 0.5f, 0.6f));
            var body = Body(PHAlbum.Text(i), -775, 250, 34);
            body.alignment = TextAnchor.UpperCenter;
            body.lineSpacing = 1.08f;
            body.resizeTextForBestFit = true; body.resizeTextMinSize = 24; body.resizeTextMaxSize = 34;
            var pam = PHUsta.Portrait(cardBg.transform, fresh ? PHUsta.Mood.Cheer : PHUsta.Mood.Wink, 150);
            PHUI.Place(pam, new Vector2(0, 1), new Vector2(40, 0), new Vector2(150, 150));
            if (fresh) { PHAudio.Found(); PHHaptics.Play(PHHaptics.Kind.Light); }
            MainButton(PHLoc.T(onDone != null ? "win.continue" : "set.close"), PHColors.Green, PHColors.Cream, 80, 520, () => Close(onDone));
        }
    }

    // Album: 3 sutunlu hali izgarasi (kilitliler golge)
    public class PHBookPanel : PHModal
    {
        public static void Show()
        {
            var m = Spawn<PHBookPanel>("HaliAlbumu");
            m.Build();
        }

        void Build()
        {
            BuildBase(new Vector2(900, 1560), true);
            var pam = PHUsta.Portrait(cardBg.transform, PHUsta.Mood.Smile, 220);
            PHUI.Place(pam, new Vector2(0.5f, 1), new Vector2(0, 26), new Vector2(220, 220));
            var close = PHUI.RoundButton(cardBg.transform, "Kapat", "close", 92, PHColors.CreamDark, PHColors.Ink, () => Close());
            PHUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-70, -70), new Vector2(92, 92));
            Title(PHLoc2.T("album.title"), -216, 60);
            Body(PHLoc2.F("album.sub", PHAlbum.UnlockedCount(), PHAlbum.Count), -264, 46, 30).alignment = TextAnchor.MiddleCenter;

            var view = PHUI.Img(cardBg.transform, "Gorunum", PHArt.Px, new Color(0, 0, 0, 0), true);
            var vrt = view.rectTransform;
            vrt.anchorMin = Vector2.zero; vrt.anchorMax = Vector2.one;
            vrt.offsetMin = new Vector2(30, 40); vrt.offsetMax = new Vector2(-30, -330);
            view.gameObject.AddComponent<RectMask2D>();
            var content = PHUI.Rect(vrt, "Icerik");
            content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0.5f, 1);
            var sr = view.gameObject.AddComponent<ScrollRect>();
            sr.content = content; sr.viewport = vrt; sr.horizontal = false; sr.scrollSensitivity = 30;

            const float W = 252, H = 360, G = 20;
            for (int i = 0; i < PHAlbum.Count; i++)
            {
                int idx = i, col = i % 3, row = i / 3;
                bool open = PHAlbum.Unlocked(i), unseen = open && !PHAlbum.Seen(i);
                var b = PHUI.Btn(content, "Hali" + (i + 1), new Vector2(W, H), open ? PHColors.Cream : PHColors.CreamDark,
                                 open ? (Action)(() => Close(() => PHBookCard.Show(idx))) : () => BuyEarly(idx), PHArt.CardBg, true);
                PHUI.Place((RectTransform)b.transform, new Vector2(0.5f, 1), new Vector2((col - 1) * (W + G), -10 - row * (H + G)), new Vector2(W, H), new Vector2(0.5f, 1));
                var face = b.transform.Find("Yuz");
                var img = PHUI.Img(face, "Gorsel", PHArt.Get("Carpets/" + PHCarpetArt.Name(i)), open ? Color.white : new Color(0.18f, 0.14f, 0.12f, 0.55f));
                img.preserveAspect = true;
                PHUI.Place(img.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -16), new Vector2(W - 40, H - 90), new Vector2(0.5f, 1));
                var t = PHUI.Txt(face, open ? PHAlbum.Title(i) : "?", 24, open ? PHColors.Ink : PHColors.InkSoft, true);
                PHUI.Place(t.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 34), new Vector2(W - 20, 44));
                PHUI.Fit(t, 16);
                if (!open)
                {
                    var lk = PHUI.Icon(face, "lock", new Vector2(64, 64), PHColors.Cream);
                    lk.rectTransform.anchoredPosition = new Vector2(0, 30);
                }
                if (unseen)
                {
                    var nb = PHUI.Img(face, "Yeni", PHArt.Pill, PHColors.Green);
                    PHUI.Place(nb.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -8), new Vector2(150, 40));
                    var nt = PHUI.Txt(nb.transform, PHLoc2.T("album.newShort"), 22, PHColors.Cream, true);
                    PHUI.Stretch(nt.rectTransform, 6, 1, 6, 0);
                    PHUI.Fit(nt, 14);
                    b.gameObject.AddComponent<PHMapPulse>();
                }
            }
            content.sizeDelta = new Vector2(0, 20 + ((PHAlbum.Count + 2) / 3) * (H + G));
        }

        // 21 Ara 2026: kilitli halı kartı jetonla erken açılabilir (jeton harcama alanı)
        public const int EarlyPrice = 500;
        void BuyEarly(int idx)
        {
            PHConfirm.Show(PHLoc2.T("album.earlyT"), PHLoc2.T("album.earlyB"), "book", EarlyPrice, () =>
            {
                if (!PHApp.I.Spend(EarlyPrice, "album_early")) return;
                PHAlbum.Collect(idx);
                PHAudio.Play("sfx_buy", 0.85f, 0f);
                PHAchievements.Check();
                Close(() => PHBookCard.Show(idx));
            });
        }
    }
}
