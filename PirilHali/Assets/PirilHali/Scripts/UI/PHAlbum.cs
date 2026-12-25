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
            new[] { "Uşak Halısı", "Uşak Rug", "Uşak-Teppich", "Uşak xalçası", "Alfombra de Uşak", "Tapis d'Uşak", "Tappeto di Uşak", "Tapete de Uşak" },
            new[] { "Milas Halısı", "Milas Rug", "Milas-Teppich", "Milas xalçası", "Alfombra de Milas", "Tapis de Milas", "Tappeto di Milas", "Tapete de Milas" },
            new[] { "Kula Halısı", "Kula Rug", "Kula-Teppich", "Kula xalçası", "Alfombra de Kula", "Tapis de Kula", "Tappeto di Kula", "Tapete de Kula" },
            new[] { "Hereke Halısı", "Hereke Rug", "Hereke-Teppich", "Hereke xalçası", "Alfombra de Hereke", "Tapis d'Hereke", "Tappeto di Hereke", "Tapete de Hereke" },
            new[] { "Konya Halısı", "Konya Rug", "Konya-Teppich", "Konya xalçası", "Alfombra de Konya", "Tapis de Konya", "Tappeto di Konya", "Tapete de Konya" },
            new[] { "Kayseri Halısı", "Kayseri Rug", "Kayseri-Teppich", "Kayseri xalçası", "Alfombra de Kayseri", "Tapis de Kayseri", "Tappeto di Kayseri", "Tapete de Kayseri" },
            new[] { "Isparta Halısı", "Isparta Rug", "Isparta-Teppich", "Isparta xalçası", "Alfombra de Isparta", "Tapis d'Isparta", "Tappeto di Isparta", "Tapete de Isparta" },
            new[] { "Yörük Halısı", "Yörük Rug", "Yörük-Teppich", "Yörük xalçası", "Alfombra Yörük", "Tapis yörük", "Tappeto Yörük", "Tapete Yörük" },
            new[] { "Saray Halısı", "Palace Rug", "Palastteppich", "Saray xalçası", "Alfombra de palacio", "Tapis de palais", "Tappeto di palazzo", "Tapete de palácio" },
            new[] { "Bergama Halısı", "Bergama Rug", "Bergama-Teppich", "Berqama xalçası", "Alfombra de Bergama", "Tapis de Bergama", "Tappeto di Bergama", "Tapete de Bergama" },
            new[] { "Kars Halısı", "Kars Rug", "Kars-Teppich", "Qars xalçası", "Alfombra de Kars", "Tapis de Kars", "Tappeto di Kars", "Tapete de Kars" },
            new[] { "Döşemealtı Halısı", "Döşemealtı Rug", "Döşemealtı-Teppich", "Döşemealtı xalçası", "Alfombra de Döşemealtı", "Tapis de Döşemealtı", "Tappeto di Döşemealtı", "Tapete de Döşemealtı" },
            new[] { "Hereke İpek Halısı", "Hereke Silk Rug", "Hereke-Seidenteppich", "Hereke ipək xalçası", "Seda de Hereke", "Soie d'Hereke", "Seta di Hereke", "Seda de Hereke" },
            new[] { "Çanakkale Halısı", "Çanakkale Rug", "Çanakkale-Teppich", "Çanaqqala xalçası", "Alfombra de Çanakkale", "Tapis de Çanakkale", "Tappeto di Çanakkale", "Tapete de Çanakkale" },
            new[] { "Sivas Halısı", "Sivas Rug", "Sivas-Teppich", "Sivas xalçası", "Alfombra de Sivas", "Tapis de Sivas", "Tappeto di Sivas", "Tapete de Sivas" },
            new[] { "Kilim", "Kilim", "Kelim", "Kilim", "Kilim", "Kilim", "Kilim", "Kilim" },
            new[] { "Ladik Seccadesi", "Ladik Prayer Rug", "Ladik-Gebetsteppich", "Ladik səccadəsi", "Alfombra de rezo de Ladik", "Tapis de prière de Ladik", "Tappeto da preghiera di Ladik", "Tapete de oração de Ladik" },
            new[] { "Kapalıçarşı Halısı", "Grand Bazaar Rug", "Basar-Teppich", "Qapalı Çarşı xalçası", "Alfombra del Gran Bazar", "Tapis du Grand Bazar", "Tappeto del Gran Bazar", "Tapete do Grande Bazar" },
        };

        static readonly string[][] facts =
        {
            new[] { "Uşak halıları 16. yüzyılda Avrupa'ya kadar ulaştı; bu halıları Rönesans ressamlarının tablolarında görmek mümkündür.",
                    "Uşak rugs reached Europe in the 16th century; you can spot them in paintings by Renaissance artists.",
                    "Uşak-Teppiche gelangten im 16. Jahrhundert bis nach Europa; man sieht sie auf Gemälden der Renaissance.",
                    "Uşak xalçaları 16-cı əsrdə Avropaya qədər çatdı; onları İntibah dövrü rəssamlarının tablolarında görmək olar.",
                    "Las alfombras de Uşak llegaron a Europa en el siglo XVI; aparecen en cuadros de pintores del Renacimiento.",
                    "Les tapis d'Uşak sont arrivés en Europe au XVIe siècle ; on en voit dans des tableaux de la Renaissance.",
                    "I tappeti di Uşak arrivarono in Europa nel XVI secolo; si vedono nei quadri del Rinascimento.",
                    "Os tapetes de Uşak chegaram à Europa no século XVI; eles aparecem em quadros do Renascimento." },
            new[] { "Milas halılarında sıcak sarı ve kiremit tonları çok sevilir; dar ve uzun mihrap desenleri bu bölgenin işaretidir.",
                    "Milas rugs love warm yellows and brick reds; narrow, tall prayer-niche designs are a sign of the region.",
                    "Milas-Teppiche lieben warmes Gelb und Ziegelrot; schmale, hohe Gebetsnischen sind typisch für die Region.",
                    "Milas xalçalarında isti sarı və kərpic çalarları sevilir; dar və uzun mehrab naxışları bu bölgənin nişanıdır.",
                    "En Milas gustan los amarillos cálidos y los rojos ladrillo; los nichos altos y estrechos son su sello.",
                    "À Milas, on aime les jaunes chauds et les rouges brique ; les niches hautes et étroites en sont la signature.",
                    "A Milas si amano i gialli caldi e i rossi mattone; le nicchie alte e strette sono il suo segno.",
                    "Em Milas preferem amarelos quentes e vermelhos tijolo; os nichos altos e estreitos são sua marca." },
            new[] { "Kula, Manisa'nın bir ilçesidir; Kula seccadeleri 18. ve 19. yüzyılda çok tanındı.",
                    "Kula is a town in Manisa; Kula prayer rugs became famous in the 18th and 19th centuries.",
                    "Kula ist eine Stadt in Manisa; Kula-Gebetsteppiche wurden im 18. und 19. Jahrhundert berühmt.",
                    "Kula Manisanın bir rayonudur; Kula səccadələri 18-19-cu əsrlərdə çox tanındı.",
                    "Kula es una ciudad de Manisa; sus alfombras de rezo se hicieron famosas en los siglos XVIII y XIX.",
                    "Kula est une ville de Manisa ; ses tapis de prière sont devenus célèbres aux XVIIIe et XIXe siècles.",
                    "Kula è una città di Manisa; i suoi tappeti da preghiera divennero famosi tra Settecento e Ottocento.",
                    "Kula é uma cidade de Manisa; seus tapetes de oração ficaram famosos nos séculos XVIII e XIX." },
            new[] { "Hereke'deki dokuma fabrikası 1843'te kuruldu; burada dokunan halılar Osmanlı saraylarını süsledi.",
                    "The weaving factory in Hereke was founded in 1843; its carpets decorated the Ottoman palaces.",
                    "Die Weberei in Hereke wurde 1843 gegründet; ihre Teppiche schmückten die osmanischen Paläste.",
                    "Herekedəki toxuculuq fabriki 1843-cü ildə quruldu; burada toxunan xalçalar Osmanlı saraylarını bəzədi.",
                    "La fábrica de tejidos de Hereke se fundó en 1843; sus alfombras adornaron los palacios otomanos.",
                    "La manufacture d'Hereke a été fondée en 1843 ; ses tapis ornaient les palais ottomans.",
                    "La manifattura di Hereke fu fondata nel 1843; i suoi tappeti ornavano i palazzi ottomani.",
                    "A tecelagem de Hereke foi fundada em 1843; seus tapetes enfeitaram os palácios otomanos." },
            new[] { "Konya'daki Alâeddin Camii'nde bulunan Selçuklu halıları, bilinen en eski Türk halıları arasındadır.",
                    "The Seljuk carpets found in Konya's Alâeddin Mosque are among the oldest known Turkish carpets.",
                    "Die in der Alâeddin-Moschee von Konya gefundenen Seldschuken-Teppiche gehören zu den ältesten bekannten türkischen Teppichen.",
                    "Konyadakı Ələddin məscidində tapılan Səlcuq xalçaları məlum ən qədim türk xalçaları arasındadır.",
                    "Las alfombras selyúcidas halladas en la mezquita Alâeddin de Konya están entre las turcas más antiguas que se conocen.",
                    "Les tapis seldjoukides trouvés dans la mosquée Alâeddin de Konya comptent parmi les plus anciens tapis turcs connus.",
                    "I tappeti selgiuchidi trovati nella moschea Alâeddin di Konya sono tra i più antichi tappeti turchi noti.",
                    "Os tapetes seljúcidas achados na mesquita Alâeddin de Konya estão entre os mais antigos tapetes turcos conhecidos." },
            new[] { "Kayseri, halı ticaretinin köklü merkezlerinden biridir; burada yün, pamuk ve ipek halılar dokunur.",
                    "Kayseri is a long-standing centre of the rug trade; wool, cotton and silk rugs are woven there.",
                    "Kayseri ist ein traditionsreiches Zentrum des Teppichhandels; dort werden Teppiche aus Wolle, Baumwolle und Seide geknüpft.",
                    "Qeysəri xalça ticarətinin köklü mərkəzlərindəndir; burada yun, pambıq və ipək xalçalar toxunur.",
                    "Kayseri es un centro histórico del comercio de alfombras; allí se tejen en lana, algodón y seda.",
                    "Kayseri est un vieux centre du commerce du tapis ; on y tisse la laine, le coton et la soie.",
                    "Kayseri è un antico centro del commercio dei tappeti; lì si tessono in lana, cotone e seta.",
                    "Kayseri é um centro antigo do comércio de tapetes; lá eles são tecidos em lã, algodão e seda." },
            new[] { "Isparta'da halıcılık 19. yüzyılın sonlarında hızla gelişti; yumuşak renkler ve madalyonlu desenler yaygındır.",
                    "Rug weaving boomed in Isparta in the late 19th century; soft colours and medallion designs are common.",
                    "In Isparta erlebte die Teppichknüpferei Ende des 19. Jahrhunderts einen Aufschwung; sanfte Farben und Medaillons sind typisch.",
                    "Ispartada xalçaçılıq 19-cu əsrin sonlarında sürətlə inkişaf etdi; yumşaq rənglər və medalyonlu naxışlar geniş yayılıb.",
                    "En Isparta, el tejido de alfombras creció mucho a fines del siglo XIX; abundan los colores suaves y los medallones.",
                    "À Isparta, le tissage a pris son essor à la fin du XIXe siècle ; couleurs douces et médaillons y sont courants.",
                    "A Isparta la tessitura fiorì a fine Ottocento; colori tenui e medaglioni sono comuni.",
                    "Em Isparta, a tecelagem cresceu muito no fim do século XIX; cores suaves e medalhões são comuns." },
            new[] { "Yörük halıları göçebe dokumacıların tezgâhında doğdu; geometrik motifler ve doğal boyalar onların imzasıdır.",
                    "Yörük rugs were born on the looms of nomadic weavers; geometric motifs and natural dyes are their signature.",
                    "Yörük-Teppiche entstanden auf den Webstühlen nomadischer Weberinnen; geometrische Muster und Naturfarben sind ihr Markenzeichen.",
                    "Yörük xalçaları köçəri toxucuların dəzgahında yarandı; həndəsi naxışlar və təbii boyalar onların imzasıdır.",
                    "Las alfombras Yörük nacieron en telares nómadas; los motivos geométricos y los tintes naturales son su firma.",
                    "Les tapis yörük sont nés sur les métiers des nomades ; motifs géométriques et teintures naturelles en sont la signature.",
                    "I tappeti Yörük nacquero sui telai dei nomadi; motivi geometrici e tinte naturali sono la loro firma.",
                    "Os tapetes Yörük nasceram em teares nômades; motivos geométricos e tintas naturais são sua assinatura." },
            new[] { "Osmanlı saray halılarının desenlerini sarayın nakkaşları çizerdi; lale ve karanfil en sevilen motiflerdi.",
                    "Ottoman palace carpets were designed by the court artists; tulips and carnations were favourite motifs.",
                    "Die Muster osmanischer Palastteppiche entwarfen die Hofkünstler; Tulpen und Nelken waren beliebte Motive.",
                    "Osmanlı saray xalçalarının naxışlarını sarayın nəqqaşları çəkərdi; lalə və qərənfil ən sevilən motivlər idi.",
                    "Los artistas de la corte diseñaban las alfombras de palacio otomanas; tulipanes y claveles eran los motivos favoritos.",
                    "Les artistes de la cour dessinaient les tapis des palais ottomans ; tulipes et œillets étaient les motifs préférés.",
                    "Gli artisti di corte disegnavano i tappeti dei palazzi ottomani; tulipani e garofani erano i motivi preferiti.",
                    "Os artistas da corte desenhavam os tapetes dos palácios otomanos; tulipas e cravos eram os motivos favoritos." },
            new[] { "Bergama halıları kalın yünleri ve kırmızı-lacivert ağırlıklı geometrik desenleriyle bilinir.",
                    "Bergama rugs are known for their thick wool and geometric designs in reds and deep blues.",
                    "Bergama-Teppiche sind für dicke Wolle und geometrische Muster in Rot und Dunkelblau bekannt.",
                    "Berqama xalçaları qalın yunu və qırmızı-tünd göy həndəsi naxışları ilə tanınır.",
                    "Las alfombras de Bergama se conocen por su lana gruesa y sus dibujos geométricos en rojo y azul oscuro.",
                    "Les tapis de Bergama sont connus pour leur laine épaisse et leurs motifs géométriques rouges et bleu nuit.",
                    "I tappeti di Bergama sono noti per la lana spessa e i disegni geometrici in rosso e blu scuro.",
                    "Os tapetes de Bergama são conhecidos pela lã grossa e pelos desenhos geométricos em vermelho e azul-escuro." },
            new[] { "Kars halıları soğuk kışlara uygun, kalın ve sık dokunur; büyük geometrik göbekler sık görülür.",
                    "Kars rugs are woven thick and dense for cold winters; large geometric medallions are common.",
                    "Kars-Teppiche werden für kalte Winter dick und dicht geknüpft; große geometrische Medaillons sind häufig.",
                    "Qars xalçaları soyuq qışlara uyğun qalın və sıx toxunur; böyük həndəsi göbələr tez-tez görünür.",
                    "Las alfombras de Kars se tejen gruesas y densas para los inviernos fríos; abundan los grandes medallones geométricos.",
                    "Les tapis de Kars sont épais et denses pour les hivers froids ; on y voit souvent de grands médaillons géométriques.",
                    "I tappeti di Kars sono spessi e fitti per gli inverni freddi; sono comuni i grandi medaglioni geometrici.",
                    "Os tapetes de Kars são grossos e densos para os invernos frios; grandes medalhões geométricos são comuns." },
            new[] { "Döşemealtı, Antalya'ya bağlıdır; bu halılar canlı renkleri ve tekrar eden göbekleriyle tanınır.",
                    "Döşemealtı is in Antalya; these rugs are known for their lively colours and repeating medallions.",
                    "Döşemealtı liegt bei Antalya; die Teppiche sind für kräftige Farben und wiederholte Medaillons bekannt.",
                    "Döşemealtı Antalyaya bağlıdır; bu xalçalar canlı rəngləri və təkrarlanan göbələri ilə tanınır.",
                    "Döşemealtı está en Antalya; estas alfombras destacan por sus colores vivos y sus medallones repetidos.",
                    "Döşemealtı se trouve à Antalya ; ces tapis se distinguent par leurs couleurs vives et leurs médaillons répétés.",
                    "Döşemealtı si trova ad Antalya; questi tappeti hanno colori vivaci e medaglioni ripetuti.",
                    "Döşemealtı fica em Antália; esses tapetes têm cores vivas e medalhões repetidos." },
            new[] { "İpek Hereke halılarında her santimetrekareye 100'den fazla düğüm atılabilir.",
                    "Silk Hereke rugs can have more than 100 knots in every square centimetre.",
                    "Seidene Hereke-Teppiche können mehr als 100 Knoten pro Quadratzentimeter haben.",
                    "İpək Hereke xalçalarında hər kvadrat santimetrə 100-dən çox düyün vurula bilər.",
                    "Las alfombras de seda de Hereke pueden tener más de 100 nudos por centímetro cuadrado.",
                    "Les tapis de soie d'Hereke peuvent compter plus de 100 nœuds par centimètre carré.",
                    "I tappeti di seta di Hereke possono avere più di 100 nodi per centimetro quadrato.",
                    "Os tapetes de seda de Hereke podem ter mais de 100 nós por centímetro quadrado." },
            new[] { "Çanakkale yöresinin halıları iri geometrik desenleri ve parlak kırmızılarıyla dikkat çeker.",
                    "Rugs from the Çanakkale region stand out with bold geometric designs and bright reds.",
                    "Teppiche aus der Region Çanakkale fallen durch große geometrische Muster und leuchtendes Rot auf.",
                    "Çanaqqala bölgəsinin xalçaları iri həndəsi naxışları və parlaq qırmızısı ilə diqqət çəkir.",
                    "Las alfombras de la zona de Çanakkale destacan por sus grandes dibujos geométricos y sus rojos vivos.",
                    "Les tapis de la région de Çanakkale se remarquent à leurs grands motifs géométriques et leurs rouges vifs.",
                    "I tappeti della zona di Çanakkale spiccano per i grandi disegni geometrici e i rossi accesi.",
                    "Os tapetes da região de Çanakkale se destacam pelos grandes desenhos geométricos e vermelhos vivos." },
            new[] { "Sivas'ta halıcılık köklü bir gelenektir; Sivas halıları ince dokusu ve çiçekli bordürleriyle bilinir.",
                    "Rug weaving is a long tradition in Sivas; Sivas rugs are known for their fine weave and floral borders.",
                    "In Sivas hat die Knüpfkunst eine lange Tradition; Sivas-Teppiche sind fein geknüpft und haben florale Bordüren.",
                    "Sivasda xalçaçılıq köklü ənənədir; Sivas xalçaları incə toxuması və güllü haşiyələri ilə tanınır.",
                    "En Sivas tejer alfombras es una larga tradición; se conocen por su tejido fino y sus bordes florales.",
                    "À Sivas, le tissage est une longue tradition ; ses tapis sont connus pour leur finesse et leurs bordures fleuries.",
                    "A Sivas la tessitura è una lunga tradizione; i suoi tappeti hanno trama fine e bordi fioriti.",
                    "Em Sivas, tecer tapetes é uma longa tradição; eles têm trama fina e bordas floridas." },
            new[] { "Kilim düğümsüz dokunur: renkli atkı iplikleri çözgülerin arasından geçirilerek desen oluşturulur.",
                    "A kilim has no knots: coloured weft threads are passed between the warps to form the pattern.",
                    "Ein Kelim hat keine Knoten: Farbige Schussfäden werden zwischen den Kettfäden hindurchgeführt.",
                    "Kilim düyünsüz toxunur: rəngli arğac sapları əriş saplarının arasından keçirilərək naxış yaranır.",
                    "Un kilim no tiene nudos: los hilos de color pasan entre la urdimbre y forman el dibujo.",
                    "Un kilim n'a pas de nœuds : les fils de couleur passent entre les fils de chaîne et forment le motif.",
                    "Un kilim non ha nodi: i fili colorati passano tra l'ordito e formano il disegno.",
                    "Um kilim não tem nós: os fios coloridos passam pela urdidura e formam o desenho." },
            new[] { "Ladik, Konya'ya bağlıdır; Ladik seccadelerinde mihrabın üstünde ya da altında sıra sıra laleler görülür.",
                    "Ladik is near Konya; Ladik prayer rugs show rows of tulips above or below the prayer niche.",
                    "Ladik liegt bei Konya; Ladik-Gebetsteppiche zeigen Tulpenreihen über oder unter der Gebetsnische.",
                    "Ladik Konyaya bağlıdır; Ladik səccadələrində mehrabın üstündə və ya altında sıra-sıra lalələr görünür.",
                    "Ladik está cerca de Konya; sus alfombras de rezo muestran hileras de tulipanes sobre o bajo el nicho.",
                    "Ladik est près de Konya ; ses tapis de prière montrent des rangées de tulipes au-dessus ou au-dessous de la niche.",
                    "Ladik è vicino a Konya; i suoi tappeti da preghiera hanno file di tulipani sopra o sotto la nicchia.",
                    "Ladik fica perto de Konya; seus tapetes de oração têm fileiras de tulipas acima ou abaixo do nicho." },
            new[] { "Kapalıçarşı'nın yapımına 15. yüzyılda başlandı; halıcılar burada yüzyıllardır alışveriş yapıyor.",
                    "Work on the Grand Bazaar began in the 15th century; rug dealers have traded there for centuries.",
                    "Der Bau des Großen Basars begann im 15. Jahrhundert; Teppichhändler handeln dort seit Jahrhunderten.",
                    "Qapalı Çarşının tikintisinə 15-ci əsrdə başlanıb; xalçaçılar burada əsrlərdir ticarət edir.",
                    "La construcción del Gran Bazar empezó en el siglo XV; los vendedores de alfombras llevan siglos allí.",
                    "La construction du Grand Bazar a débuté au XVe siècle ; les marchands de tapis y sont depuis des siècles.",
                    "La costruzione del Gran Bazar iniziò nel XV secolo; i mercanti di tappeti sono lì da secoli.",
                    "A construção do Grande Bazar começou no século XV; os vendedores de tapetes estão lá há séculos." },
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
            BuildBase(new Vector2(860, 1310), onDone == null);
            var head = Body(fresh ? PHLoc2.T("album.new") : PHLoc2.F("album.page", i + 1, PHAlbum.Count), -46, 44, 30);
            head.alignment = TextAnchor.MiddleCenter;
            head.color = PHColors.TeaDark;
            var t = Title(PHAlbum.Title(i), -166, 56);   // serit ust yaziyi kapatmasin
            PHUI.Ribbon(cardBg.transform, t, true);
            // hali gorseli (hafif golgeli)
            var sh = PHUI.Img(cardBg.transform, "Golge", PHArt.Shadow, new Color(0, 0, 0, 0.4f));
            PHUI.Place(sh.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -283), new Vector2(470, 560), new Vector2(0.5f, 1));
            var img = PHUI.Img(cardBg.transform, "Hali", PHArt.Get("Carpets/" + PHCarpetArt.Name(i)), Color.white);
            img.preserveAspect = true;
            PHUI.Place(img.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -268), new Vector2(420, 525), new Vector2(0.5f, 1));
            if (fresh && !PHSave.reduceMotion) StartCoroutine(PHAnim.Pop(img.transform, 0.5f, 0.6f));
            var body = Body(PHAlbum.Text(i), -822, 250, 34);
            body.alignment = TextAnchor.UpperCenter;
            body.lineSpacing = 1.08f;
            body.resizeTextForBestFit = true; body.resizeTextMinSize = 22; body.resizeTextMaxSize = 34; body.verticalOverflow = VerticalWrapMode.Truncate;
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
