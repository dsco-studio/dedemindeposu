using System.Collections.Generic;
using UnityEngine;

namespace PirilHali
{
    // Metinler: Turkce, Ingilizce, Almanca, Azerice (v1.2).
    // URETILMIS TABLO: tools/loc/ph_metinler.py (Piril Hali). Yeni metni oraya 4 dilli ekleyip betigi calistir.
    public static class PHLoc
    {
        public static readonly string[] Langs = { "tr", "en", "de", "az", "es", "fr", "it", "pt" };
        // dil seciminde gorunen adlar (dilin kendi yaziminda)
        public static readonly string[] LangNames = { "Türkçe", "English", "Deutsch", "Azərbaycanca", "Español", "Français", "Italiano", "Português" };

        static string cachedLang;
        static int cachedIdx;
        public static int Idx
        {
            get
            {
                if (cachedLang != PHSave.lang)
                {
                    cachedLang = PHSave.lang;
                    cachedIdx = System.Array.IndexOf(Langs, cachedLang);
                    if (cachedIdx < 0) cachedIdx = 1;
                }
                return cachedIdx;
            }
        }

        public static bool En => Idx == 1;
        // Turkce ve Azerice: i/İ ve ı/I ayrimi
        public static bool Turkic => Idx == 0 || Idx == 3;

        public static string NextLang(string l)
        {
            int i = System.Array.IndexOf(Langs, l);
            return Langs[(i + 1 + Langs.Length) % Langs.Length];
        }

        // ilk acilis: cihaz dili (Azerice Unity'nin dil listesinde yok, kultur adindan okunur)
        public static string SystemLang()
        {
            switch (Application.systemLanguage)
            {
                case SystemLanguage.Turkish: return "tr";
                case SystemLanguage.German: return "de";
                case SystemLanguage.Spanish: return "es";
                case SystemLanguage.French: return "fr";
                case SystemLanguage.Italian: return "it";
                case SystemLanguage.Portuguese: return "pt";
            }
            try
            {
                var c = System.Globalization.CultureInfo.CurrentUICulture;
                if (c != null && c.TwoLetterISOLanguageName == "az") return "az";
            }
            catch { }
            return "en";
        }

        static readonly Dictionary<string, string[]> t = new Dictionary<string, string[]>
        {
            { "app.title", new[] { "Pırıl Halı", "Rug Shine", "Rug Shine", "Rug Shine" } },
            { "app.sub", new[] { "Halı Yıkama", "Carpet Cleaning", "Teppichreinigung", "Xalça Yuma" } },
            { "home.play", new[] { "Yıka", "Wash", "Waschen", "Yu" } },
            { "home.gift", new[] { "Hediye", "Gift", "Geschenk", "Hədiyyə" } },
            { "home.shop", new[] { "Çarşı", "Bazaar", "Basar", "Bazar" } },
            { "home.stop", new[] { "{0}. SİPARİŞ / {1}", "ORDER {0} OF {1}", "AUFTRAG {0} VON {1}", "{0}. SİFARİŞ / {1}" } },
            { "level", new[] { "Bölüm {0}", "Level {0}", "Level {0}", "Bölmə {0}" } },
            { "master", new[] { "Usta {0}", "Master {0}", "Meister {0}", "Usta {0}" } },
            { "btn.great", new[] { "Harika!", "Great!", "Super!", "Əla!" } },
            { "intro.ok", new[] { "Anladım", "Got it", "Verstanden", "Anladım" } },
            { "buy.cancel", new[] { "Vazgeç", "Cancel", "Abbrechen", "İmtina" } },
            { "buy.short", new[] { "Yeterli jetonun yok", "Not enough coins", "Nicht genug Münzen", "Kifayət qədər jetonun yoxdur" } },
            { "ad.fail", new[] { "Reklam şu an hazır değil, birazdan tekrar dene.", "No ad available right now, try again soon.", "Gerade keine Werbung verfügbar, versuch es gleich nochmal.", "Reklam hazırda yoxdur, bir azdan yenidən sına." } },
            { "ad.free", new[] { "Reklamla ücretsiz al", "Free with an ad", "Gratis mit Werbung", "Reklamla pulsuz al" } },
            { "ad.notReady", new[] { "Reklam şu an hazır değil, biraz sonra dene", "No ad available right now, try again soon", "Gerade keine Werbung verfügbar, versuch es gleich nochmal", "Reklam hazırda yoxdur, bir azdan yoxla" } },
            { "ad.watch", new[] { "Reklam izle", "Watch an ad", "Werbung ansehen", "Reklama bax" } },
            { "ad.hintB", new[] { "Kısa bir reklam izle, ipucu senden.", "Watch a short ad for a free hint.", "Sieh dir kurz Werbung an und erhalte einen Tipp.", "Qısa reklama bax, ipucu səndən." } },
            { "hud.hard", new[] { "ZOR", "HARD", "SCHWER", "ÇƏTİN" } },
            { "hud.vhard", new[] { "ÇOK ZOR", "SUPER HARD", "SEHR SCHWER", "ÇOX ÇƏTİN" } },
            { "hud.story", new[] { "ÖZEL HALI", "SPECIAL RUG", "SPEZIAL", "XÜSUSİ XALÇA" } },
            { "story.0.t", new[] { "Bahçıvanın Halısı", "The Gardener's Rug", "Teppich des Gärtners", "Bağbanın xalçası" } },
            { "story.0.b", new[] { "Çizmeler çamurlu, kahve de devrilmiş. Bahçıvan utandı, halısını bize emanet etti.", "Muddy boots and a spilled coffee. The gardener blushed and left his rug with us.", "Schlammige Stiefel und verschütteter Kaffee. Der Gärtner wurde rot und brachte ihn zu uns.", "Çəkmələr palçıqlı, qəhvə də dağılıb. Bağban utandı, xalçasını bizə əmanət etdi." } },
            { "story.1.t", new[] { "Kedili Evin Halısı", "The Cat House Rug", "Teppich im Katzenhaus", "Pişikli evin xalçası" } },
            { "story.1.b", new[] { "Üç kedi, çamurlu bir bahçe ve devrilen bir fincan. Her yer tüy içinde!", "Three cats, one muddy garden, one tipped cup. There is fur everywhere!", "Drei Katzen, ein matschiger Garten, eine umgekippte Tasse. Überall Haare!", "Üç pişik, palçıqlı bir bağ və aşmış bir fincan. Hər yer tük içindədir!" } },
            { "story.2.t", new[] { "Kahvehanenin Halısı", "The Coffeehouse Rug", "Teppich im Kaffeehaus", "Qəhvəxananın xalçası" } },
            { "story.2.b", new[] { "Yirmi yılın kahve lekesi, bir de yapışmış sakızlar. Kahveci söz verdi: bir daha olmayacak.", "Twenty years of coffee stains and stuck-on gum. The owner promised: never again.", "Zwanzig Jahre Kaffeeflecken und festgetretener Kaugummi. Der Wirt verspricht: nie wieder.", "İyirmi ilin qəhvə ləkəsi, bir də yapışmış saqqızlar. Qəhvəçi söz verdi: bir daha olmayacaq." } },
            { "story.3.t", new[] { "Çocuk Odasının Halısı", "The Playroom Rug", "Teppich im Kinderzimmer", "Uşaq otağının xalçası" } },
            { "story.3.b", new[] { "Kaybolan oyuncaklar tozun altında saklı. Sakızlara da dikkat!", "The lost toys are hiding under the dust. And mind the gum!", "Das verlorene Spielzeug liegt unter dem Staub. Und Vorsicht, Kaugummi!", "İtən oyuncaqlar tozun altında gizlənib. Saqqızlara da diqqət!" } },
            { "story.4.t", new[] { "Bodrumdan Çıkan Halı", "The Cellar Rug", "Der Kellerteppich", "Zirzəmidən çıxan xalça" } },
            { "story.4.b", new[] { "On yıldır rulo hâlinde bekliyordu. Küf sardı, içine çakıl doldu.", "It sat rolled up for ten years. Mold crept in and pebbles filled the folds.", "Zehn Jahre lang zusammengerollt. Schimmel und Steinchen sind eingezogen.", "On il bükülü qalmışdı. Kif basıb, içinə çınqıl dolub." } },
            { "story.5.t", new[] { "Anneannenin Halısı", "Grandma's Rug", "Omas Teppich", "Nənənin xalçası" } },
            { "story.5.b", new[] { "Saçakları dolaşmış, ufak tefek eşyaları kaybolmuş. Anneanne hepsini geri istiyor.", "Tangled fringes and missing trinkets. Grandma wants every one of them back.", "Verknotete Fransen, verlorene Kleinigkeiten. Oma möchte alles zurück.", "Saçaqları dolaşıb, xırda əşyaları itib. Nənə hamısını geri istəyir." } },
            { "story.6.t", new[] { "Ressamın Halısı", "The Painter's Rug", "Teppich des Malers", "Rəssamın xalçası" } },
            { "story.6.b", new[] { "Fırçadan damlayan boyalar, kahve molaları... Bu halı neredeyse bir tablo!", "Dripping brushes and coffee breaks. This rug is almost a painting!", "Tropfende Pinsel und Kaffeepausen. Dieser Teppich ist fast ein Gemälde!", "Fırçadan damlayan boyalar, qəhvə fasilələri... Bu xalça az qala tablodur!" } },
            { "story.7.t", new[] { "Çeyiz Sandığının Halısı", "The Dowry Chest Rug", "Teppich aus der Truhe", "Cehiz sandığının xalçası" } },
            { "story.7.b", new[] { "Yıllarca sandıkta saklanmış. Küfü buharla, saçağı tarakla açılır.", "Kept in a chest for years. Steam the mold away and comb the fringes.", "Jahrelang in der Truhe. Den Schimmel löst Dampf, die Fransen der Kamm.", "İllərlə sandıqda saxlanıb. Kifi buxar, saçağı daraq açar." } },
            { "story.8.t", new[] { "Kervanın Halısı", "The Caravan Rug", "Der Karawanenteppich", "Karvanın xalçası" } },
            { "story.8.b", new[] { "Uzun yoldan geldi: çamurlu, taşlı, üstelik bir de yırtığı var.", "It came a long way: muddy, stony and torn.", "Er hat einen weiten Weg hinter sich: Schlamm, Steine und ein Riss.", "Uzaq yoldan gəlib: palçıqlı, daşlı, üstəlik bir də cırığı var." } },
            { "story.9.t", new[] { "Düğün Evinin Halısı", "The Wedding Rug", "Der Hochzeitsteppich", "Toy evinin xalçası" } },
            { "story.9.b", new[] { "Kahveler döküldü, takılar kayboldu, pabuçlardan taş düştü. Ama düğün çok güzeldi!", "Spilled coffee, lost jewelry, stones from the shoes. But what a wedding!", "Verschütteter Kaffee, verlorener Schmuck, Steinchen aus den Schuhen. Aber schön war's!", "Qəhvələr dağıldı, zinət əşyaları itdi, ayaqqabılardan daş düşdü. Amma toy çox gözəl idi!" } },
            { "story.10.t", new[] { "Tiyatronun Halısı", "The Theater Rug", "Der Theaterteppich", "Teatrın xalçası" } },
            { "story.10.b", new[] { "Dekor boyası, peruk tüyü, seyirci sakızı. Perde bu akşam açılıyor!", "Set paint, wig hair and chewing gum. The curtain rises tonight!", "Kulissenfarbe, Perückenhaare, Kaugummi. Heute Abend hebt sich der Vorhang!", "Dekor boyası, parik tükü, tamaşaçı saqqızı. Pərdə bu axşam açılır!" } },
            { "story.11.t", new[] { "Balıkçının Halısı", "The Fisherman's Rug", "Teppich des Fischers", "Balıqçının xalçası" } },
            { "story.11.b", new[] { "Kulübe nemli, çizmeler çamurlu, olta iğnesi de halıyı yırtmış.", "A damp cabin, muddy boots, and a fishhook that tore the rug.", "Eine feuchte Hütte, schlammige Stiefel und ein Haken, der ihn zerriss.", "Daxma nəmdir, çəkmələr palçıqlı, tilov da xalçanı cırıb." } },
            { "story.12.t", new[] { "Terzinin Halısı", "The Tailor's Rug", "Teppich des Schneiders", "Dərzinin xalçası" } },
            { "story.12.b", new[] { "Düğmeler kaybolmuş, saçaklar dolaşmış, makas da halıya değmiş.", "Lost buttons, tangled fringes, and the scissors slipped too.", "Verlorene Knöpfe, verknotete Fransen, und die Schere ist auch abgerutscht.", "Düymələr itib, saçaqlar dolaşıb, qayçı da xalçaya dəyib." } },
            { "story.13.t", new[] { "Hanın Halısı", "The Inn Rug", "Der Gasthofteppich", "Karvansaranın xalçası" } },
            { "story.13.b", new[] { "Her yolcu bir iz bırakmış: çamur, kahve, taş... Hancı yarın misafir bekliyor.", "Every traveler left a mark: mud, coffee, stones. New guests arrive tomorrow.", "Jeder Reisende ließ etwas da: Schlamm, Kaffee, Steine. Morgen kommen neue Gäste.", "Hər yolçu bir iz qoyub: palçıq, qəhvə, daş... Sabah yeni qonaqlar gəlir." } },
            { "story.14.t", new[] { "Atölyenin Halısı", "The Workshop Rug", "Der Werkstattteppich", "Emalatxananın xalçası" } },
            { "story.14.b", new[] { "Boya, tutkal, sakız ve bir yırtık. “Atalım” dediler, biz “yıkarız” dedik.", "Paint, glue, gum and a tear. They said throw it out. We said we'll wash it.", "Farbe, Leim, Kaugummi und ein Riss. Wegwerfen? Nein, den waschen wir!", "Boya, yapışqan, saqqız və bir cırıq. “Ataq” dedilər, biz “yuyarıq” dedik." } },
            { "story.15.t", new[] { "Sarayın Kayıp Halısı", "The Palace's Lost Rug", "Der verlorene Palastteppich", "Sarayın itmiş xalçası" } },
            { "story.15.b", new[] { "Yüz yıl sonra bulundu. Küfü, yırtığı, saçağı... Hepsi sabır istiyor.", "Found after a hundred years. Mold, a tear, fringes: it all takes patience.", "Nach hundert Jahren gefunden. Schimmel, Riss, Fransen: Das braucht Geduld.", "Yüz ildən sonra tapıldı. Kifi, cırığı, saçağı... Hamısı səbir istəyir." } },
            { "hud.hint", new[] { "Pamuk", "Pamuk", "Pamuk", "Pamuk" } },
            { "hud.water", new[] { "{0} L su", "{0} L water", "{0} L Wasser", "{0} L su" } },
            { "hud.useTool", new[] { "Bunun için: {0}", "Use the {0}", "Dafür: {0}", "Bunun üçün: {0}" } },
            { "hint.none", new[] { "Halı neredeyse pırıl pırıl!", "The rug is almost spotless!", "Der Teppich ist fast blitzblank!", "Xalça az qala parıldayır!" } },
            { "hint.wait", new[] { "Pamuk dinleniyor… {0} sn", "Pamuk is resting… {0}s", "Pamuk ruht sich aus… {0} s", "Pamuk dincəlir… {0} san" } },
            { "tool.0", new[] { "Fırça", "Brush", "Bürste", "Fırça" } },
            { "tool.1", new[] { "Hortum", "Hose", "Schlauch", "Şlanq" } },
            { "tool.2", new[] { "Sprey", "Spray", "Spray", "Sprey" } },
            { "tool.3", new[] { "Rulo", "Roller", "Fusselrolle", "Rulon" } },
            { "tool.4", new[] { "Kazıyıcı", "Scraper", "Schaber", "Qaşov" } },
            { "tool.5", new[] { "Buhar", "Steamer", "Dampfer", "Buxar" } },
            { "tool.6", new[] { "Tarak", "Comb", "Kamm", "Daraq" } },
            { "tool.7", new[] { "İğne", "Needle", "Nadel", "İynə" } },
            { "b.wide", new[] { "Süper Fırça", "Super Brush", "Superbürste", "Super Fırça" } },
            { "b.bomb", new[] { "Buhar Bombası", "Steam Bomb", "Dampfbombe", "Buxar Bombası" } },
            { "hud.bomb", new[] { "Bomba", "Bomb", "Bombe", "Bomba" } },
            { "hud.wide", new[] { "Süper Fırça", "Super Brush", "Superbürste", "Super Fırça" } },
            { "b.water", new[] { "Su +", "Water +", "Wasser +", "Su +" } },
            { "b.magnet", new[] { "Mıknatıs", "Magnet", "Magnet", "Maqnit" } },
            { "b.startWater", new[] { "Bol Su", "Extra Water", "Extra Wasser", "Bol Su" } },
            { "b.startWide", new[] { "Süper Başlangıç", "Super Start", "Superstart", "Super Başlanğıc" } },
            { "b.wide.t", new[] { "Süper Fırça", "Super Brush", "Superbürste", "Super Fırça" } },
            { "b.wide.b", new[] { "3 vuruş boyunca geniş fırça her kiri tek geçişte alır, yarı su harcar.", "For 3 strokes a wide brush lifts every stain in one pass and uses half the water.", "3 Striche lang entfernt eine breite Bürste jeden Schmutz auf einmal und braucht halb so viel Wasser.", "3 vuruş boyu geniş fırça hər çirki bir keçiddə götürür, yarı su xərcləyir." } },
            { "b.bomb.t", new[] { "Buhar Bombası", "Steam Bomb", "Dampfbombe", "Buxar Bombası" } },
            { "b.bomb.b", new[] { "Halıya dokun: geniş bir alan bir anda tertemiz olur, sakız ve taşlar da gider.", "Tap the rug: a wide area turns spotless at once, gum and stones included.", "Tipp auf den Teppich: Eine große Fläche wird sofort sauber, auch Kaugummi und Steine.", "Xalçaya toxun: geniş sahə bir anda tərtəmiz olur, saqqız və daşlar da gedir." } },
            { "b.bomb.tap", new[] { "Bombayı atmak için halıya dokun", "Tap the rug to drop the bomb", "Tipp auf den Teppich, um die Bombe zu werfen", "Bombanı atmaq üçün xalçaya toxun" } },
            { "b.water.t", new[] { "Su +", "Water +", "Wasser +", "Su +" } },
            { "b.water.b", new[] { "Su deposuna dörtte bir depo su eklenir.", "Adds a quarter tank of water.", "Füllt ein Viertel Tank Wasser nach.", "Su çəninə dörddə bir çən su əlavə olunur." } },
            { "b.magnet.t", new[] { "Mıknatıs", "Magnet", "Magnet", "Maqnit" } },
            { "b.magnet.b", new[] { "Halıdaki tüm kayıp eşyaları ve taşları bir anda toplar.", "Instantly collects every lost item and stone on the rug.", "Sammelt sofort alle verlorenen Dinge und Steine auf dem Teppich ein.", "Xalçadakı bütün itmiş əşyaları və daşları bir anda toplayır." } },
            { "b.magnet.none", new[] { "Bu halıda toplanacak eşya yok.", "Nothing to collect on this rug.", "Auf diesem Teppich gibt es nichts einzusammeln.", "Bu xalçada toplanacaq əşya yoxdur." } },
            { "intro.basic.t", new[] { "Halıyı temizle!", "Clean the rug!", "Teppich putzen!", "Xalçanı təmizlə!" } },
            { "intro.basic.b", new[] { "Parmağını halının üzerinde gezdir; fırça tozu alır. Yüzde göstergesi hedefe ulaşınca halı pırıl pırıl!", "Drag your finger over the rug; the brush lifts the dust. Reach the target percentage and the rug shines!", "Zieh den Finger über den Teppich; die Bürste nimmt den Staub auf. Erreiche das Ziel und der Teppich glänzt!", "Barmağını xalçanın üzərində gəzdir; fırça tozu götürür. Faiz hədəfə çatanda xalça parıldayır!" } },
            { "intro.water.t", new[] { "Su deposu", "Water tank", "Wassertank", "Su çəni" } },
            { "intro.water.b", new[] { "Her sürtme biraz su harcar. Halıyı az suyla bitir; ne kadar çok su artarsa o kadar çok yıldız ve jeton!", "Every stroke uses a little water. Finish with water to spare: more water left means more stars and coins!", "Jeder Strich kostet etwas Wasser. Bleibt viel übrig, gibt es mehr Sterne und Münzen!", "Hər sürtmə bir az su xərcləyir. Xalçanı az su ilə bitir: çox su qalsa, çox ulduz və jeton!" } },
            { "intro.m1.t", new[] { "Çamur", "Mud", "Schlamm", "Palçıq" } },
            { "intro.m1.b", new[] { "Kuru çamur fırçayla çıkmaz. Önce hortumla ıslat, sonra fırçayla temizle.", "Dry mud won't brush off. Wet it with the hose first, then brush it away.", "Trockener Schlamm geht nicht ab. Erst mit dem Schlauch nass machen, dann wegbürsten.", "Quru palçıq fırça ilə çıxmır. Əvvəlcə şlanqla islat, sonra fırça ilə təmizlə." } },
            { "intro.m2.t", new[] { "Kahve lekesi", "Coffee stains", "Kaffeeflecken", "Qəhvə ləkəsi" } },
            { "intro.m2.b", new[] { "Kahve ve çay lekelerini köpüklü sprey çözer. Spreyi seç ve lekenin üstünde gezdir.", "Foamy spray dissolves coffee and tea stains. Pick the spray and sweep it over the stain.", "Schaumspray löst Kaffee- und Teeflecken. Wähle das Spray und fahre über den Fleck.", "Qəhvə və çay ləkələrini köpüklü sprey həll edir. Spreyi seç və ləkənin üstündə gəzdir." } },
            { "intro.m3.t", new[] { "Kedi tüyü", "Cat hair", "Katzenhaare", "Pişik tükü" } },
            { "intro.m3.b", new[] { "Tüyler fırçaya inat eder! Yapışkan rulo hepsini tek geçişte toplar.", "Hair laughs at the brush! The sticky roller picks it all up in one pass.", "Haare trotzen der Bürste! Die Fusselrolle nimmt alles in einem Zug auf.", "Tüklər fırçaya inad edir! Yapışqan rulon hamısını bir keçiddə toplayır." } },
            { "intro.m4.t", new[] { "Sakız", "Chewing gum", "Kaugummi", "Saqqız" } },
            { "intro.m4.b", new[] { "Sakızı kazıyıcıyla kaldır: kazıyıcıyı seç ve sakıza iki kez dokun.", "Lift gum with the scraper: pick it and tap the gum twice.", "Kaugummi mit dem Schaber entfernen: Schaber wählen und zweimal auf den Kaugummi tippen.", "Saqqızı qaşovla qaldır: qaşovu seç və saqqıza iki dəfə toxun." } },
            { "intro.m5.t", new[] { "İnatçı leke", "Stubborn stain", "Hartnäckiger Fleck", "İnadkar ləkə" } },
            { "intro.m5.b", new[] { "Bu leke üç katlıdır! Spreyle üç ayrı kez üzerinden geç; her geçişte biraz daha açılır.", "This stain has three layers! Spray over it in three separate strokes; it fades a bit each time.", "Dieser Fleck hat drei Schichten! Sprüh in drei Strichen darüber; er wird jedes Mal heller.", "Bu ləkə üç qatlıdır! Spreylə üç ayrı dəfə üstündən keç; hər dəfə bir az açılır." } },
            { "intro.m6.t", new[] { "Taşlar", "Stones", "Steine", "Daşlar" } },
            { "intro.m6.b", new[] { "Taşların altı temizlenemez. Önce taşlara dokunup topla, sonra altını temizle.", "You can't clean under stones. Tap them to pick them up, then clean beneath.", "Unter Steinen kann man nicht putzen. Tipp sie an, um sie aufzuheben, dann putz darunter.", "Daşların altı təmizlənmir. Əvvəlcə daşlara toxunub topla, sonra altını təmizlə." } },
            { "intro.m7.t", new[] { "Kayıp eşyalar", "Lost treasures", "Verlorene Schätze", "İtmiş əşyalar" } },
            { "intro.m7.b", new[] { "Kirin altında yüzük, düğme, bilye saklı! Üstünü temizle, eşya parlayıp kendiliğinden toplanır.", "Rings, buttons and marbles hide under the dirt! Clean on top and they pop out by themselves.", "Ringe, Knöpfe und Murmeln verstecken sich im Schmutz! Putz darüber und sie springen heraus.", "Kirin altında üzük, düymə, şüşə top gizlənib! Üstünü təmizlə, əşya parlayıb özü toplanır." } },
            { "intro.m8.t", new[] { "Küf", "Mold", "Schimmel", "Kif" } },
            { "intro.m8.b", new[] { "Nemli halıda küf olur. Buhar makinesiyle üzerinden geç; küf birkaç geçişte kaybolur.", "Damp rugs grow mold. Run the steamer over it; it vanishes after a few passes.", "Feuchte Teppiche schimmeln. Fahr mit dem Dampfer darüber; nach ein paar Strichen ist er weg.", "Nəm xalçada kif olur. Buxar maşını ilə üstündən keç; kif bir neçə keçiddə yox olur." } },
            { "intro.m9.t", new[] { "Saçak düğümü", "Fringe knots", "Fransenknoten", "Saçaq düyünü" } },
            { "intro.m9.b", new[] { "Halının saçakları düğüm olmuş! Tarakla düğümün üzerinden iki kez geçerek çöz.", "The fringes are knotted! Run the comb over each knot twice to untangle it.", "Die Fransen sind verknotet! Fahr zweimal mit dem Kamm über jeden Knoten.", "Xalçanın saçaqları düyün olub! Daraqla düyünün üstündən iki dəfə keçərək aç." } },
            { "intro.m10.t", new[] { "Boya sıçraması", "Paint splashes", "Farbspritzer", "Boya sıçrayışı" } },
            { "intro.m10.b", new[] { "Boya iki adımda çıkar: önce spreyle yumuşat, sonra fırçayla al.", "Paint comes off in two steps: soften it with spray, then brush it away.", "Farbe geht in zwei Schritten ab: mit Spray anlösen, dann wegbürsten.", "Boya iki addımda çıxır: əvvəlcə spreylə yumşalt, sonra fırça ilə götür." } },
            { "intro.m11.t", new[] { "Yırtık", "Tears", "Risse", "Cırıq" } },
            { "intro.m11.b", new[] { "Halı yırtılmış! İğneyi seç ve yırtığın boyunca parmağını gezdirerek dik.", "The rug is torn! Pick the needle and trace along the tear to sew it up.", "Der Teppich ist gerissen! Wähle die Nadel und fahr den Riss entlang, um ihn zu nähen.", "Xalça cırılıb! İynəni seç və cırığın boyunca barmağını gəzdirərək tik." } },
            { "tut.1", new[] { "Merhaba, ben Pamuk! Parmağını halının üzerinde sağa sola gezdir, tozu fırçala.", "Hi, I'm Pamuk! Drag your finger left and right over the rug to brush off the dust.", "Hallo, ich bin Pamuk! Zieh den Finger über den Teppich hin und her und bürste den Staub weg.", "Salam, mən Pamukam! Barmağını xalçanın üzərində sağa-sola gəzdir, tozu fırçala." } },
            { "tut.2", new[] { "Harika! Yukarıdaki yüzde hedefe ulaşana kadar devam et.", "Great! Keep going until the percentage at the top reaches the goal.", "Super! Mach weiter, bis die Prozentzahl oben das Ziel erreicht.", "Əla! Yuxarıdakı faiz hədəfə çatana qədər davam et." } },
            { "tut.3", new[] { "Az kaldı! Köşeleri de unutma.", "Almost there! Don't forget the corners.", "Fast geschafft! Vergiss die Ecken nicht.", "Az qaldı! Küncləri də unutma." } },
            { "oom.title", new[] { "Su bitti!", "Out of water!", "Kein Wasser mehr!", "Su bitdi!" } },
            { "oom.body", new[] { "Halı neredeyse temiz. Biraz su ekle, kaldığın yerden devam et.", "The rug is nearly clean. Add some water and pick up where you left off.", "Der Teppich ist fast sauber. Füll Wasser nach und mach weiter.", "Xalça az qala təmizdir. Bir az su əlavə et, qaldığın yerdən davam et." } },
            { "oom.shop", new[] { "Çarşı'dan jeton al", "Get coins in the Bazaar", "Münzen im Basar holen", "Bazardan jeton al" } },
            { "oom.short", new[] { "{0} jeton eksik", "You need {0} more coins", "Dir fehlen {0} Münzen", "{0} jeton çatmır" } },
            { "oom.adLimit", new[] { "Bu denemede reklam hakkın bitti.", "No more ad boosts for this try.", "Keine Werbe-Boosts mehr für diesen Versuch.", "Bu cəhddə reklam haqqın bitdi." } },
            { "oom.retry", new[] { "Tekrar dene", "Try again", "Nochmal", "Yenidən sına" } },
            { "oom.home", new[] { "Ana sayfa", "Home", "Startseite", "Ana səhifə" } },
            { "win.title", new[] { "Pırıl pırıl!", "Spotless!", "Blitzblank!", "Parıl-parıl!" } },
            { "win.hard", new[] { "Lekesiz!", "Flawless!", "Makellos!", "Ləkəsiz!" } },
            { "win.next", new[] { "Sonraki halı", "Next rug", "Nächster Teppich", "Növbəti xalça" } },
            { "win.continue", new[] { "Devam", "Continue", "Weiter", "Davam" } },
            { "win.reward", new[] { "Kazanılan jeton", "Coins earned", "Verdiente Münzen", "Qazanılan jeton" } },
            { "win.water", new[] { "Kalan su bonusu  +{0}", "Water left bonus  +{0}", "Bonus für übriges Wasser  +{0}", "Qalan su bonusu  +{0}" } },
            { "win.streak", new[] { "Üst üste {0} güçlendiricisiz halı", "{0} rugs in a row without boosters", "{0} Teppiche in Folge ohne Booster", "Ardıcıl {0} gücləndiricisiz xalça" } },
            { "usta.win1", new[] { "Bak nasıl parlıyor!", "Look how it shines!", "Sieh nur, wie er glänzt!", "Bax necə parıldayır!" } },
            { "usta.win2", new[] { "Mükemmel! Tek damla su israf etmedin.", "Perfect! Not a drop of water wasted.", "Perfekt! Kein Tropfen Wasser verschwendet.", "Mükəmməl! Bir damla su da israf etmədin." } },
            { "usta.win3", new[] { "Bu halıya yatıp bir uyku çekerim!", "I could nap on this rug!", "Auf dem Teppich mache ich gleich ein Nickerchen!", "Bu xalçada bir yuxu alaram!" } },
            { "usta.win4", new[] { "Tertemiz oldu, eline sağlık!", "Squeaky clean, nice work!", "Picobello, gut gemacht!", "Tərtəmiz oldu, əlinə sağlıq!" } },
            { "usta.hard", new[] { "Zor bir halıydı ama tek leke kalmadı!", "That was a tough rug, but not a single spot is left!", "Das war ein harter Teppich, aber kein Fleck ist übrig!", "Çətin xalça idi, amma bir ləkə də qalmadı!" } },
            { "usta.daily", new[] { "Bugünün halısı seni bekliyor, hadi başlayalım!", "Today's rug is waiting, let's get started!", "Der Teppich des Tages wartet, los geht's!", "Bugünün xalçası səni gözləyir, gəl başlayaq!" } },
            { "usta.dailyDone", new[] { "Bugünün halısı tertemiz! Yarın yenisi gelecek.", "Today's rug is spotless! A new one comes tomorrow.", "Der heutige Teppich ist blitzsauber! Morgen kommt ein neuer.", "Bugünün xalçası tərtəmizdir! Sabah yenisi gələcək." } },
            { "mile.take", new[] { "Teşekkürler!", "Thanks!", "Danke!", "Təşəkkürlər!" } },
            { "mile.t100", new[] { "100 halı!", "100 rugs!", "100 Teppiche!", "100 xalça!" } },
            { "mile.b100", new[] { "Yüz halıyı pırıl pırıl yaptın. Pamuk sana bir kese jeton hazırladı!", "You've made a hundred rugs shine. Pamuk has a purse of coins for you!", "Du hast hundert Teppiche zum Glänzen gebracht. Pamuk hat einen Münzbeutel für dich!", "Yüz xalçanı parıldatdın. Pamuk sənə bir kisə jeton hazırladı!" } },
            { "mile.t240", new[] { "Yolun yarısı!", "Halfway there!", "Halbzeit!", "Yolun yarısı!" } },
            { "mile.b240", new[] { "Dört müşterinin siparişini tertemiz teslim ettin. Sıradakiler kapıda bekliyor!", "You've delivered four customers' orders spotless. The next ones are already at the door!", "Du hast die Aufträge von vier Kunden blitzsauber geliefert. Die nächsten warten schon an der Tür!", "Dörd müştərinin sifarişini tərtəmiz təhvil verdin. Növbətilər qapıda gözləyir!" } },
            { "mile.t480", new[] { "Halı Ustası oldun!", "You're a Rug Master!", "Du bist Teppichmeister!", "Xalça ustası oldun!" } },
            { "mile.b480", new[] { "Sekiz siparişin hepsini teslim ettin, müzenin halıları bile sana emanet! Usta modu açıldı: yeni halılar ve daha zor karışımlar seni bekliyor.", "You've delivered all eight orders, even the museum trusts you with its carpets! Master mode is open: new rugs and tougher mixes await.", "Du hast alle acht Aufträge geliefert, sogar das Museum vertraut dir seine Teppiche an! Der Meistermodus ist offen: neue Teppiche und schwerere Mischungen warten.", "Səkkiz sifarişin hamısını təhvil verdin, hətta muzey xalçalarını sənə etibar edir! Usta rejimi açıldı: yeni xalçalar və daha çətin qarışıqlar səni gözləyir." } },
            { "daily.title", new[] { "Günün Halısı", "Daily Rug", "Teppich des Tages", "Günün Xalçası" } },
            { "daily.btn", new[] { "Günün Halısı", "Daily Rug", "Tagesteppich", "Günün Xalçası" } },
            { "daily.ready", new[] { "Hazır", "Ready", "Bereit", "Hazır" } },
            { "daily.play", new[] { "Temizle", "Clean", "Putzen", "Təmizlə" } },
            { "daily.reward", new[] { "Ödül", "Reward", "Belohnung", "Mükafat" } },
            { "daily.streak", new[] { "{0} günlük seri", "{0}-day streak", "{0}-Tage-Serie", "{0} günlük seriya" } },
            { "daily.streak0", new[] { "Seri başlat: bugün temizle", "Start a streak: clean today", "Starte eine Serie: putz heute", "Seriya başlat: bu gün təmizlə" } },
            { "daily.best", new[] { "En iyi: {0}", "Best: {0}", "Bestwert: {0}", "Ən yaxşı: {0}" } },
            { "daily.bonus", new[] { "Seri bonusu  +{0}", "Streak bonus  +{0}", "Serienbonus  +{0}", "Seriya bonusu  +{0}" } },
            { "daily.next", new[] { "Yeni halı  {0}", "Next rug in {0}", "Neuer Teppich in {0}", "Yeni xalça  {0}" } },
            { "daily.win", new[] { "Günün halısı pırıl pırıl!", "Today's rug is spotless!", "Tagesteppich glänzt!", "Günün xalçası parıl-parıl!" } },
            { "gift.title", new[] { "Günlük Hediye", "Daily Gift", "Tagesgeschenk", "Gündəlik Hədiyyə" } },
            { "gift.body", new[] { "Her gün uğra, 30. günde büyük hediye seni bekliyor!", "Drop by every day, a big gift waits on day 30!", "Schau jeden Tag vorbei, an Tag 30 wartet ein großes Geschenk!", "Hər gün gəl, 30-cu gündə böyük hədiyyə səni gözləyir!" } },
            { "gift.chest", new[] { "+ her güçlendiriciden 1", "+ 1 of each booster", "+ 1 von jedem Booster", "+ hər gücləndiricidən 1" } },
            { "gift.double2", new[] { "İzle: {0}", "Watch: {0}", "Ansehen: {0}", "İzlə: {0}" } },
            { "gift.sugar", new[] { "{0} jeton", "{0} coins", "{0} Münzen", "{0} jeton" } },
            { "gift.take", new[] { "Al: {0}", "Claim: {0}", "Holen: {0}", "Al: {0}" } },
            { "gift.tomorrow", new[] { "Yarın yeni hediye seni bekliyor.", "A new gift is waiting tomorrow.", "Morgen wartet ein neues Geschenk.", "Sabah yeni hədiyyə səni gözləyir." } },
            { "shop.title", new[] { "Çarşı", "Bazaar", "Basar", "Bazar" } },
            { "shop.boosters", new[] { "Güçlendiriciler (3'lü)", "Boosters (pack of 3)", "Booster (3er-Pack)", "Gücləndiricilər (3-lü)" } },
            { "shop.got", new[] { "Eklendi!", "Added!", "Hinzugefügt!", "Əlavə olundu!" } },
            { "shop.master", new[] { "Usta Paketi", "Master Bundle", "Meisterpaket", "Usta Paketi" } },
            { "shop.masterB", new[] { "Reklamlar kalkar + {0} jeton + her güçlendiriciden {1} tane", "No ads + {0} coins + {1} of every booster", "Keine Werbung + {0} Münzen + je {1} Booster", "Reklamlar götürülür + {0} jeton + hər gücləndiricidən {1} ədəd" } },
            { "shop.sugar", new[] { "{0} jeton", "{0} coins", "{0} Münzen", "{0} jeton" } },
            { "iap.buy", new[] { "Satın al", "Buy", "Kaufen", "Satın al" } },
            { "iap.done", new[] { "Teşekkürler! Reklamlar kaldırıldı.", "Thank you! Ads removed.", "Danke! Werbung entfernt.", "Təşəkkürlər! Reklamlar götürüldü." } },
            { "iap.fail", new[] { "Satın alma tamamlanamadı", "Purchase could not be completed", "Kauf konnte nicht abgeschlossen werden", "Alış tamamlanmadı" } },
            { "iap.noads", new[] { "Reklamları kaldır", "Remove ads", "Werbung entfernen", "Reklamları götür" } },
            { "iap.noadsB", new[] { "Bölüm aralarındaki reklamlar bir daha çıkmaz. Ödüllü reklamlar yalnızca sen istersen.", "No more ads between levels. Rewarded ads stay optional.", "Keine Werbung mehr zwischen den Leveln. Belohnungswerbung bleibt freiwillig.", "Bölmələr arasındakı reklamlar bir daha çıxmır. Mükafatlı reklamlar yalnız sən istəsən." } },
            { "iap.restore", new[] { "Alımları geri yükle", "Restore purchases", "Käufe wiederherstellen", "Alışları bərpa et" } },
            { "iap.restored", new[] { "Alımlar geri yüklendi", "Purchases restored", "Käufe wiederhergestellt", "Alışlar bərpa olundu" } },
            { "iap.none", new[] { "Geri yüklenecek alım bulunamadı", "No purchases to restore", "Keine Käufe zum Wiederherstellen", "Bərpa olunacaq alış tapılmadı" } },
            { "iap.unavailable", new[] { "Mağazaya şu an bağlanılamıyor", "Store is unavailable right now", "Store gerade nicht erreichbar", "Mağazaya hazırda qoşulmaq olmur" } },
            { "purse", new[] { "Jeton kesesi +{0}", "Coin purse +{0}", "Münzbeutel +{0}", "Jeton kisəsi +{0}" } },
            { "col.btn", new[] { "Dükkânım", "My Shop", "Mein Laden", "Dükanım" } },
            { "shopd.title", new[] { "Pamuk'un Dükkânı", "Pamuk's Rug Shop", "Pamuks Teppichladen", "Pamukun Dükanı" } },
            { "shopd.sign", new[] { "Pırıl Halı", "Rug Shine", "Rug Shine", "Rug Shine" } },
            { "shopd.buyQ", new[] { "Dükkâna yerleştirilsin mi?", "Place it in the shop?", "Im Laden aufstellen?", "Dükana qoyulsun?" } },
            { "shopd.prog", new[] { "{0} / {1} eşya", "{0} / {1} items", "{0} / {1} Dinge", "{0} / {1} əşya" } },
            { "shopd.next", new[] { "Sıradaki: Bölüm {0}", "Next: level {0}", "Nächstes: Level {0}", "Növbəti: Bölmə {0}" } },
            { "shopd.unlocked", new[] { "Dükkân için yeni eşya: {0}", "New for your shop: {0}", "Neu für deinen Laden: {0}", "Dükan üçün yeni əşya: {0}" } },
            { "shop.d_sign", new[] { "Dükkân Tabelası", "Shop Sign", "Ladenschild", "Dükan Lövhəsi" } },
            { "shop.d_lamp", new[] { "Mozaik Lamba", "Mosaic Lamp", "Mosaiklampe", "Mozaika Lampa" } },
            { "shop.d_counter", new[] { "Ceviz Tezgâh", "Walnut Counter", "Walnusstheke", "Qoz Piştaxta" } },
            { "shop.d_shelf", new[] { "Rulo Halı Rafı", "Rolled Rug Shelf", "Rollteppich-Regal", "Rulon Xalça Rəfi" } },
            { "shop.d_hanging", new[] { "Duvar Halısı", "Wall Rug", "Wandteppich", "Divar Xalçası" } },
            { "shop.d_samovar", new[] { "Bakır Semaver", "Copper Samovar", "Kupfersamowar", "Mis Samovar" } },
            { "shop.d_geranium", new[] { "Sardunya", "Geranium", "Geranie", "Ətirşah" } },
            { "shop.d_rack", new[] { "Kilim Askısı", "Kilim Rack", "Kelim-Ständer", "Kilim Asılqanı" } },
            { "shop.d_stack", new[] { "Katlı Halılar", "Folded Rugs", "Gefaltete Teppiche", "Qatlanmış Xalçalar" } },
            { "shop.d_tiles", new[] { "İznik Çini", "İznik Tile", "İznik-Fliese", "İznik Kaşısı" } },
            { "shop.d_stool", new[] { "Kadife Tabure", "Velvet Stool", "Samthocker", "Məxmər Kətil" } },
            { "shop.d_coffee", new[] { "Kahve Takımı", "Coffee Set", "Kaffeeservice", "Qəhvə Dəsti" } },
            { "shop.d_loom", new[] { "Dokuma Tezgâhı", "Weaving Loom", "Webstuhl", "Toxuculuq Dəzgahı" } },
            { "shop.d_yarn", new[] { "Yün Sepeti", "Yarn Basket", "Wollkorb", "Yun Səbəti" } },
            { "shop.d_door", new[] { "Ahşap Kapı", "Wooden Door", "Holztür", "Taxta Qapı" } },
            { "shop.d_cushion", new[] { "Kilim Minder", "Kilim Cushion", "Kelim-Kissen", "Kilim Döşəkçə" } },
            { "album.title", new[] { "Halı Albümü", "Rug Album", "Teppichalbum", "Xalça Albomu" } },
            { "album.sub", new[] { "{0} / {1} halı türü", "{0} / {1} rug types", "{0} / {1} Teppicharten", "{0} / {1} xalça növü" } },
            { "album.new", new[] { "ALBÜME YENİ HALI!", "NEW RUG IN THE ALBUM!", "NEUER TEPPICH IM ALBUM!", "ALBOMA YENİ XALÇA!" } },
            { "album.newShort", new[] { "Yeni", "New", "Neu", "Yeni" } },
            { "album.page", new[] { "Sayfa {0} / {1}", "Page {0} / {1}", "Seite {0} / {1}", "Səhifə {0} / {1}" } },
            { "album.locked", new[] { "Bu halıyı yolculukta temizleyince açılır.", "Clean this rug on your journey to unlock it.", "Reinige diesen Teppich auf deiner Reise, um ihn freizuschalten.", "Bu xalçanı səyahətdə təmizləyəndə açılır." } },
            { "map.title", new[] { "Çamaşır İpi", "Washing Line", "Wäscheleine", "Paltar İpi" } },
            { "map.sub", new[] { "Yıkadığın halılara dokun, tekrar yıka ve yıldız topla", "Tap washed rugs to wash again and collect stars", "Tippe gewaschene Teppiche an, um sie erneut zu waschen und Sterne zu sammeln", "Yuduğun xalçalara toxun, yenidən yu və ulduz topla" } },
            { "map.journey", new[] { "Sipariş Defteri", "Order Book", "Auftragsbuch", "Sifariş Dəftəri" } },
            { "map.journeySub", new[] { "Teslim edilen halı: {0}/{1}", "Rugs delivered: {0}/{1}", "Gelieferte Teppiche: {0}/{1}", "Təhvil verilən xalça: {0}/{1}" } },
            { "map.range", new[] { "Bölüm {0}–{1}", "Levels {0}–{1}", "Level {0}–{1}", "Bölmə {0}–{1}" } },
            { "map.here", new[] { "Şimdi yıkanıyor", "In the wash", "Wird gewaschen", "İndi yuyulur" } },
            { "map.locked", new[] { "Bölüm {0}'e gelince açılır", "Opens at level {0}", "Öffnet bei Level {0}", "{0}-ci bölmədə açılır" } },
            { "map.master", new[] { "480'den sonra Usta modu: yeni halılar, daha zor karışımlar", "After 480, Master mode: new rugs, tougher mixes", "Nach Level 480: Meistermodus mit neuen Teppichen", "480-dən sonra Usta rejimi: yeni xalçalar, daha çətin qarışıqlar" } },
            { "stop.title", new[] { "{0} çok mutlu!", "{0} is delighted!", "{0} ist begeistert!", "{0} çox sevindi!" } },
            { "ach.title", new[] { "Rozetler", "Badges", "Abzeichen", "Nişanlar" } },
            { "ach.sub", new[] { "{0} / {1} rozet kazanıldı", "{0} of {1} badges earned", "{0} von {1} Abzeichen", "{0} / {1} nişan qazanıldı" } },
            { "ach.new", new[] { "Yeni rozet: {0}", "New badge: {0}", "Neues Abzeichen: {0}", "Yeni nişan: {0}" } },
            { "ach.first.t", new[] { "İlk Halı", "First Rug", "Erster Teppich", "İlk Xalça" } },
            { "ach.first.d", new[] { "İlk halını temizle", "Clean your first rug", "Reinige deinen ersten Teppich", "İlk xalçanı təmizlə" } },
            { "ach.l60.t", new[] { "İlk Teslimat", "First Delivery", "Erste Lieferung", "İlk Təhvil" } },
            { "ach.l60.d", new[] { "60 bölüm bitir", "Finish 60 levels", "Schließe 60 Level ab", "60 bölmə bitir" } },
            { "ach.l120.t", new[] { "Mahallenin Gözdesi", "Neighbourhood Favourite", "Liebling der Nachbarschaft", "Məhəllənin Sevimlisi" } },
            { "ach.l120.d", new[] { "120 bölüm bitir", "Finish 120 levels", "Schließe 120 Level ab", "120 bölmə bitir" } },
            { "ach.l240.t", new[] { "Yarı Yol", "Halfway", "Halbzeit", "Yarı Yol" } },
            { "ach.l240.d", new[] { "240 bölüm bitir", "Finish 240 levels", "Schließe 240 Level ab", "240 bölmə bitir" } },
            { "ach.l480.t", new[] { "Halı Ustası", "Rug Master", "Teppichmeister", "Xalça Ustası" } },
            { "ach.l480.d", new[] { "480 bölümün hepsini bitir", "Finish all 480 levels", "Schließe alle 480 Level ab", "480 bölmənin hamısını bitir" } },
            { "ach.s100.t", new[] { "Yıldız Toplayıcı", "Star Collector", "Sternesammler", "Ulduz Toplayan" } },
            { "ach.s100.d", new[] { "100 yıldız kazan", "Earn 100 stars", "Sammle 100 Sterne", "100 ulduz qazan" } },
            { "ach.s500.t", new[] { "Yıldız Yağmuru", "Star Shower", "Sternenregen", "Ulduz Yağışı" } },
            { "ach.s500.d", new[] { "500 yıldız kazan", "Earn 500 stars", "Sammle 500 Sterne", "500 ulduz qazan" } },
            { "ach.p25.t", new[] { "Su Tasarrufu", "Water Saver", "Wassersparer", "Su Qənaəti" } },
            { "ach.p25.d", new[] { "25 bölümü 3 yıldızla bitir", "Finish 25 levels with 3 stars", "Schließe 25 Level mit 3 Sternen ab", "25 bölməni 3 ulduzla bitir" } },
            { "ach.d7.t", new[] { "Haftanın Halısı", "Rug of the Week", "Teppich der Woche", "Həftənin Xalçası" } },
            { "ach.d7.d", new[] { "7 gün üst üste günün halısını temizle", "Clean the daily rug 7 days in a row", "Reinige 7 Tage in Folge den Tagesteppich", "7 gün ardıcıl günün xalçasını təmizlə" } },
            { "ach.clean20.t", new[] { "Yardımsız", "No Help Needed", "Ohne Hilfe", "Köməksiz" } },
            { "ach.clean20.d", new[] { "Güçlendirici kullanmadan üst üste 20 halı", "20 rugs in a row without boosters", "20 Teppiche in Folge ohne Booster", "Gücləndiricisiz ardıcıl 20 xalça" } },
            { "ach.shop8.t", new[] { "Dükkân Açıldı", "Open for Business", "Laden eröffnet", "Dükan Açıldı" } },
            { "ach.shop8.d", new[] { "Dükkâna 8 eşya yerleştir", "Place 8 items in the shop", "Stelle 8 Dinge im Laden auf", "Dükana 8 əşya qoy" } },
            { "ach.album.t", new[] { "Koleksiyoncu", "Collector", "Sammler", "Kolleksiyaçı" } },
            { "ach.album.d", new[] { "Albümde 12 halı türü topla", "Collect 12 rug types in the album", "Sammle 12 Teppicharten im Album", "Albomda 12 xalça növü topla" } },
            { "ach.gum.t", new[] { "Sakız Avcısı", "Gum Hunter", "Kaugummijäger", "Saqqız Ovçusu" } },
            { "ach.gum.d", new[] { "50 sakız kazı", "Scrape off 50 pieces of gum", "Kratze 50 Kaugummis ab", "50 saqqız qaşı" } },
            { "ach.items.t", new[] { "Hazine Avcısı", "Treasure Hunter", "Schatzsucher", "Xəzinə Ovçusu" } },
            { "ach.items.d", new[] { "40 kayıp eşya bul", "Find 40 lost treasures", "Finde 40 verlorene Schätze", "40 itmiş əşya tap" } },
            { "ach.knots.t", new[] { "Tarakçı", "Fringe Fixer", "Fransen-Profi", "Daraqçı" } },
            { "ach.knots.d", new[] { "30 saçak düğümü çöz", "Untangle 30 fringe knots", "Löse 30 Fransenknoten", "30 saçaq düyünü aç" } },
            { "ach.tears.t", new[] { "Terzi", "Tailor", "Schneider", "Dərzi" } },
            { "ach.tears.d", new[] { "20 yırtık dik", "Sew up 20 tears", "Nähe 20 Risse", "20 cırıq tik" } },
            { "set.title", new[] { "Ayarlar", "Settings", "Einstellungen", "Parametrlər" } },
            { "set.sfx", new[] { "Ses efektleri", "Sound effects", "Soundeffekte", "Səs effektləri" } },
            { "set.music", new[] { "Müzik", "Music", "Musik", "Musiqi" } },
            { "set.haptics", new[] { "Titreşim", "Haptics", "Vibration", "Vibrasiya" } },
            { "set.motion", new[] { "Hareketi azalt", "Reduce motion", "Bewegung reduzieren", "Hərəkəti azalt" } },
            { "set.big", new[] { "Büyük yazı", "Larger text", "Größere Schrift", "Böyük yazı" } },
            { "set.remind", new[] { "Günlük hatırlatma", "Daily reminder", "Tägliche Erinnerung", "Gündəlik xatırlatma" } },
            { "set.lang", new[] { "Dil", "Language", "Sprache", "Dil" } },
            { "set.langName", new[] { "Türkçe", "English", "Deutsch", "Azərbaycan" } },
            { "set.stats", new[] { "İstatistikler", "Statistics", "Statistik", "Statistika" } },
            { "set.gc", new[] { "Game Center", "Game Center", "Game Center", "Game Center" } },
            { "set.howto", new[] { "Nasıl oynanır", "How to play", "Spielanleitung", "Necə oynanılır" } },
            { "set.adPrivacy", new[] { "Reklam gizliliği", "Ad privacy", "Werbe-Datenschutz", "Reklam məxfiliyi" } },
            { "set.privacy", new[] { "Gizlilik politikası", "Privacy policy", "Datenschutz", "Məxfilik siyasəti" } },
            { "set.home", new[] { "Ana sayfa", "Home", "Startseite", "Ana səhifə" } },
            { "set.reset", new[] { "İlerlemeyi sıfırla", "Reset progress", "Fortschritt zurücksetzen", "İrəliləyişi sıfırla" } },
            { "set.resetQ", new[] { "Tüm ilerleme ve jetonlar silinecek. Emin misin?", "All progress and coins will be deleted. Are you sure?", "Aller Fortschritt und alle Münzen werden gelöscht. Sicher?", "Bütün irəliləyiş və jetonlar silinəcək. Əminsən?" } },
            { "set.resetYes", new[] { "Evet, sıfırla", "Yes, reset", "Ja, zurücksetzen", "Bəli, sıfırla" } },
            { "set.version", new[] { "Sürüm {0}  ·  D&S Co.", "Version {0}  ·  D&S Co.", "Version {0}  ·  D&S Co.", "Versiya {0}  ·  D&S Co." } },
            { "set.close", new[] { "Kapat", "Close", "Schließen", "Bağla" } },
            { "set.on", new[] { "Açık", "On", "An", "Açıq" } },
            { "set.off", new[] { "Kapalı", "Off", "Aus", "Bağlı" } },
            { "howto.title", new[] { "NASIL OYNANIR", "HOW TO PLAY", "SPIELANLEITUNG", "NECƏ OYNANILIR" } },
            { "st.title", new[] { "İstatistikler", "Statistics", "Statistik", "Statistika" } },
            { "st.levels", new[] { "Bitirilen bölüm", "Levels finished", "Abgeschlossene Level", "Bitirilən bölmə" } },
            { "st.stars", new[] { "Toplam yıldız", "Total stars", "Sterne gesamt", "Ümumi ulduz" } },
            { "st.perfect", new[] { "3 yıldızlı bölüm", "3-star levels", "3-Sterne-Level", "3 ulduzlu bölmə" } },
            { "st.daily", new[] { "Temizlenen günün halısı", "Daily rugs cleaned", "Tagesteppiche gereinigt", "Təmizlənən günün xalçası" } },
            { "st.dbest", new[] { "En uzun günlük seri", "Longest daily streak", "Längste Tagesserie", "Ən uzun gündəlik seriya" } },
            { "st.clean", new[] { "En uzun güçlendiricisiz seri", "Longest no-booster run", "Längste Serie ohne Booster", "Ən uzun gücləndiricisiz seriya" } },
            { "st.carpets", new[] { "Temizlenen halı", "Rugs cleaned", "Gereinigte Teppiche", "Təmizlənən xalça" } },
            { "st.gum", new[] { "Kazınan sakız", "Gum scraped", "Kaugummi entfernt", "Qaşınan saqqız" } },
            { "st.items", new[] { "Bulunan eşya", "Treasures found", "Gefundene Schätze", "Tapılan əşya" } },
            { "st.tears", new[] { "Dikilen yırtık", "Tears sewn", "Genähte Risse", "Tikilən cırıq" } },
            { "st.album", new[] { "Albüm", "Album", "Album", "Albom" } },
            { "st.hints", new[] { "Pamuk'tan ipucu", "Hints from Pamuk", "Tipps von Pamuk", "Pamukdan ipucu" } },
            { "st.badges", new[] { "Rozet", "Badges", "Abzeichen", "Nişan" } },
            { "st.time", new[] { "Oyun süresi", "Time played", "Spielzeit", "Oyun müddəti" } },
            { "st.hm", new[] { "{0} sa {1} dk", "{0}h {1}m", "{0} Std. {1} Min.", "{0} saat {1} dəq" } },
            { "st.m", new[] { "{0} dk", "{0}m", "{0} Min.", "{0} dəq" } },
            { "share.btn", new[] { "Paylaş", "Share", "Teilen", "Paylaş" } },
            { "share.copied", new[] { "Sonuç panoya kopyalandı", "Result copied to clipboard", "Ergebnis kopiert", "Nəticə kopyalandı" } },
            { "share.days", new[] { "{0} gün", "{0} days", "{0} Tage", "{0} gün" } },
            { "share.moves", new[] { "{0} sürtme", "{0} strokes", "{0} Striche", "{0} sürtmə" } },
            { "share.daily", new[] { "Pırıl Halı · Günün Halısı {0}", "Rug Shine · Daily Rug {0}", "Rug Shine · Tagesteppich {0}", "Rug Shine · Günün Xalçası {0}" } },
            { "push.title", new[] { "Günün halısı hazır 🧹", "Today's rug is ready 🧹", "Der Tagesteppich ist da 🧹", "Günün xalçası hazırdır 🧹" } },
            { "push.body", new[] { "Pamuk yeni bir halıyla seni bekliyor.", "Pamuk is waiting with a fresh rug.", "Pamuk wartet mit einem neuen Teppich.", "Pamuk yeni bir xalça ilə səni gözləyir." } },
            { "push.bodyStreak", new[] { "{0} günlük serini bozma, bugünün halısını temizle!", "Keep your {0}-day streak: clean today's rug!", "Halte deine {0}-Tage-Serie: putz den heutigen Teppich!", "{0} günlük seriyanı pozma, bugünün xalçasını təmizlə!" } },
            { "push.askT", new[] { "Hatırlatayım mı?", "Want a reminder?", "Erinnerung gefällig?", "Xatırladım?" } },
            { "push.askB", new[] { "Her akşam 20:00'de günün halısını hatırlatayım, serin bozulmasın.", "I'll remind you of the daily rug at 8 pm so your streak stays alive.", "Ich erinnere dich um 20 Uhr an den Tagesteppich, damit deine Serie hält.", "Hər axşam saat 20:00-da günün xalçasını xatırladım ki, seriyan pozulmasın." } },
            { "push.yes", new[] { "Evet, hatırlat", "Yes, remind me", "Ja, erinnern", "Bəli, xatırlat" } },
            { "gc.editor", new[] { "Game Center yalnızca iPhone ve iPad'de", "Game Center works on iPhone and iPad", "Game Center nur auf iPhone und iPad", "Game Center yalnız iPhone və iPad-də" } },
            { "gc.signin", new[] { "Game Center'a giriş yapılıyor…", "Signing in to Game Center…", "Anmeldung bei Game Center…", "Game Center-ə daxil olunur…" } },
            { "order.rugs", new[] { "{0}/{1} halı", "{0}/{1} rugs", "{0}/{1} Teppiche", "{0}/{1} xalça" } },
            { "order.done", new[] { "Teslim edildi", "Delivered", "Geliefert", "Təhvil verildi" } },
            { "order.open", new[] { "Siparişi aç", "Open order", "Auftrag öffnen", "Sifarişi aç" } },
            { "order.next", new[] { "Sıradaki sipariş", "Next order", "Nächster Auftrag", "Növbəti sifariş" } },
            { "win.stamp", new[] { "TERTEMİZ", "SPOTLESS", "BLITZSAUBER", "TƏRTƏMİZ" } },
            { "shopd.tab0", new[] { "Dükkân", "Shop", "Laden", "Dükan" } },
            { "shopd.tab1", new[] { "Avlu", "Courtyard", "Hof", "Həyət" } },
            { "shopd.tab2", new[] { "Nadir", "Rare", "Selten", "Nadir" } },
            { "shopd.buyQ1", new[] { "Avluya yerleştirilsin mi?", "Place it in the courtyard?", "Im Hof aufstellen?", "Həyətə qoyulsun?" } },
            { "shopd.buyQ2", new[] { "Bu nadir halı galeriye asılsın mı?", "Hang this rare rug in the gallery?", "Diesen seltenen Teppich in die Galerie hängen?", "Bu nadir xalça qalereyaya asılsın?" } },
            { "album.earlyT", new[] { "Halıyı şimdi aç", "Unlock this rug now", "Teppich jetzt freischalten", "Xalçanı indi aç" } },
            { "album.earlyB", new[] { "Bu halı türünü albüme hemen eklemek ister misin?", "Add this rug type to your album right away?", "Diese Teppichart sofort ins Album aufnehmen?", "Bu xalça növünü albomuna dərhal əlavə etmək istəyirsən?" } },
            { "shop.y_arch", new[] { "Begonvil kemeri", "Bougainvillea arch", "Bougainvillea-Bogen", "Begonvil tağı" } },
            { "shop.y_fountain", new[] { "Çinili çeşme", "Tiled fountain", "Gekachelter Brunnen", "Kaşılı bulaq" } },
            { "shop.y_lemon", new[] { "Limon ağacı", "Lemon tree", "Zitronenbaum", "Limon ağacı" } },
            { "shop.y_bench", new[] { "Kilim minderli bank", "Bench with kilim cushions", "Bank mit Kelimkissen", "Kilim döşəkçəli skamya" } },
            { "shop.y_lanterns", new[] { "Renkli fenerler", "Colourful lanterns", "Bunte Laternen", "Rəngli fənərlər" } },
            { "shop.y_catbed", new[] { "Pamuk'un yatağı", "Pamuk's bed", "Pamuks Bett", "Pamukun yatağı" } },
            { "shop.y_cauldron", new[] { "Bakır kazan", "Copper cauldron", "Kupferkessel", "Mis qazan" } },
            { "shop.y_awning", new[] { "Çizgili tente", "Striped awning", "Gestreifte Markise", "Zolaqlı çardaq" } },
            { "shop.y_wringer", new[] { "Antika halı sıkacağı", "Antique rug wringer", "Antike Teppichmangel", "Antik xalça sıxacağı" } },
            { "wr.title", new[] { "Haftanın Dev Halısı", "Giant Rug of the Week", "Riesenteppich der Woche", "Həftənin Nəhəng Xalçası" } },
            { "wr.btn", new[] { "Dev Halı", "Giant Rug", "Riesenteppich", "Nəhəng Xalça" } },
            { "wr.body", new[] { "Kazandığın her yıldız dev halının bir parçasını temizler.", "Every star you earn washes one patch of the giant rug.", "Jeder Stern wäscht ein Stück des Riesenteppichs sauber.", "Qazandığın hər ulduz nəhəng xalçanın bir parçasını təmizləyir." } },
            { "wr.left", new[] { "Yeni halıya {0} gün", "New rug in {0} days", "Neuer Teppich in {0} Tagen", "Yeni xalçaya {0} gün" } },
            { "wr.last", new[] { "Son gün! Yarın yeni halı gelir", "Last day! A new rug comes tomorrow", "Letzter Tag! Morgen kommt ein neuer", "Son gün! Sabah yeni xalça gəlir" } },
            { "wr.done", new[] { "Dev halı pırıl pırıl!", "The giant rug is spotless!", "Der Riesenteppich ist blitzsauber!", "Nəhəng xalça tərtəmizdir!" } },
            { "wr.ready", new[] { "Dev halıdan ödülün hazır!", "A giant rug reward is ready!", "Eine Belohnung vom Riesenteppich wartet!", "Nəhəng xalçadan mükafatın hazırdır!" } },
            { "ach.week1.t", new[] { "Dev Temizlik", "Giant Wash", "Riesenwäsche", "Nəhəng Təmizlik" } },
            { "ach.week1.d", new[] { "Bir dev halıyı tamamen temizle", "Fully clean a giant rug", "Reinige einen Riesenteppich ganz", "Bir nəhəng xalçanı tam təmizlə" } },
            { "ach.week4.t", new[] { "Ayın Temizlikçisi", "Washer of the Month", "Wäscher des Monats", "Ayın Təmizləyicisi" } },
            { "ach.week4.d", new[] { "4 dev halıyı tamamen temizle", "Fully clean 4 giant rugs", "Reinige 4 Riesenteppiche ganz", "4 nəhəng xalçanı tam təmizlə" } },
            { "shop.free", new[] { "Bedava jeton", "Free coins", "Gratis-Münzen", "Pulsuz jeton" } },
            { "shop.freeB", new[] { "Kısa bir reklam izle, +{0} jeton al. Bugün kalan: {1}", "Watch a short ad, get +{0} coins. Left today: {1}", "Kurze Werbung ansehen, +{0} Münzen. Heute übrig: {1}", "Qısa reklama bax, +{0} jeton al. Bu gün qalan: {1}" } },
            { "daily.save", new[] { "Serini kurtar", "Save your streak", "Serie retten", "Seriyanı xilas et" } },
            { "daily.lost", new[] { "{0} günlük serin kopmak üzere!", "Your {0}-day streak is about to break!", "Deine {0}-Tage-Serie reißt gleich!", "{0} günlük seriyan qırılmaq üzrədir!" } },
            { "push.t2", new[] { "Pamuk seni özledi 🐾", "Pamuk misses you 🐾", "Pamuk vermisst dich 🐾", "Pamuk sənin üçün darıxır 🐾" } },
            { "push.t3", new[] { "Halılar tozlandı 🧹", "The rugs got dusty 🧹", "Die Teppiche sind staubig 🧹", "Xalçalar tozlandı 🧹" } },
            { "push.b3", new[] { "{0}. bölümdeki halı seni bekliyor.", "The rug on level {0} is waiting for you.", "Der Teppich in Level {0} wartet auf dich.", "{0}-ci bölmədəki xalça səni gözləyir." } },
            { "push.rug", new[] { "Dev halının bitmesine {0} yıldız kaldı.", "{0} more stars to finish the giant rug.", "Noch {0} Sterne bis zum sauberen Riesenteppich.", "Nəhəng xalçanın bitməsinə {0} ulduz qaldı." } },
            { "push.order", new[] { "{0} siparişini bekliyor: {1} halı kaldı.", "{0} is waiting: {1} rugs to go.", "{0} wartet: noch {1} Teppiche.", "{0} sifarişini gözləyir: {1} xalça qaldı." } },
            { "back.again", new[] { "Çıkmak için bir kez daha bas", "Press back again to exit", "Zum Beenden nochmal Zurück", "Çıxmaq üçün bir də bas" } },
        };

        static readonly string[][] months =
        {
            new[] { "Ocak", "Şubat", "Mart", "Nisan", "Mayıs", "Haziran", "Temmuz", "Ağustos", "Eylül", "Ekim", "Kasım", "Aralık" },
            new[] { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" },
            new[] { "Januar", "Februar", "März", "April", "Mai", "Juni", "Juli", "August", "September", "Oktober", "November", "Dezember" },
            new[] { "yanvar", "fevral", "mart", "aprel", "may", "iyun", "iyul", "avqust", "sentyabr", "oktyabr", "noyabr", "dekabr" },
            new[] { "enero", "febrero", "marzo", "abril", "mayo", "junio", "julio", "agosto", "septiembre", "octubre", "noviembre", "diciembre" },
            new[] { "janvier", "février", "mars", "avril", "mai", "juin", "juillet", "août", "septembre", "octobre", "novembre", "décembre" },
            new[] { "gennaio", "febbraio", "marzo", "aprile", "maggio", "giugno", "luglio", "agosto", "settembre", "ottobre", "novembre", "dicembre" },
            new[] { "janeiro", "fevereiro", "março", "abril", "maio", "junho", "julho", "agosto", "setembro", "outubro", "novembro", "dezembro" },
        };
        static readonly string[][] days =
        {
            new[] { "Pazar", "Pazartesi", "Salı", "Çarşamba", "Perşembe", "Cuma", "Cumartesi" },
            new[] { "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" },
            new[] { "Sonntag", "Montag", "Dienstag", "Mittwoch", "Donnerstag", "Freitag", "Samstag" },
            new[] { "bazar", "bazar ertəsi", "çərşənbə axşamı", "çərşənbə", "cümə axşamı", "cümə", "şənbə" },
            new[] { "domingo", "lunes", "martes", "miércoles", "jueves", "viernes", "sábado" },
            new[] { "dimanche", "lundi", "mardi", "mercredi", "jeudi", "vendredi", "samedi" },
            new[] { "domenica", "lunedì", "martedì", "mercoledì", "giovedì", "venerdì", "sabato" },
            new[] { "domingo", "segunda-feira", "terça-feira", "quarta-feira", "quinta-feira", "sexta-feira", "sábado" },
        };

        // kulturden bagimsiz tarih (iOS'ta kultur verisi kirpilabilir)
        public static string Date(System.DateTime d)
        {
            int dw = (int)d.DayOfWeek, m = d.Month - 1, i = Idx;
            switch (i)
            {
                case 1: return days[1][dw] + ", " + months[1][m] + " " + d.Day;
                case 2: return days[2][dw] + ", " + d.Day + ". " + months[2][m];
                case 3: return d.Day + " " + months[3][m] + ", " + days[3][dw];
                case 4: return days[4][dw] + ", " + d.Day + " de " + months[4][m];
                case 5: return days[5][dw] + " " + d.Day + " " + months[5][m];
                case 6: return days[6][dw] + " " + d.Day + " " + months[6][m];
                case 7: return days[7][dw] + ", " + d.Day + " de " + months[7][m];
                default: return d.Day + " " + months[0][m] + " " + days[0][dw];
            }
        }

        // kisa tarih (paylasim metni)
        public static string DateShort(System.DateTime d)
        {
            int m = d.Month - 1;
            switch (Idx)
            {
                case 1: return months[1][m] + " " + d.Day;
                case 2: return d.Day + ". " + months[2][m];
                case 3: return d.Day + " " + months[3][m];
                case 4: return d.Day + " de " + months[4][m];
                case 5: return d.Day + " " + months[5][m];
                case 6: return d.Day + " " + months[6][m];
                case 7: return d.Day + " de " + months[7][m];
                default: return d.Day + " " + months[0][m];
            }
        }

        public static string T(string key)
        {
            if (!t.TryGetValue(key, out var v)) return key;
            int i = Idx;
            if (i >= 4 && PHLocEk.T.TryGetValue(key, out var e)) return e[i - 4];
            return i < v.Length && !string.IsNullOrEmpty(v[i]) ? v[i] : v[1];
        }

        public static string F(string key, params object[] args) => string.Format(T(key), args);

        // Turkce/Azerice'ye uygun kucuk harf (I -> ı, İ -> i); cumle icinde ad kullanirken
        public static string Lower(string s)
        {
            if (!Turkic) return s.ToLowerInvariant();
            return s.Replace('I', 'ı').Replace('İ', 'i').ToLowerInvariant();
        }
    }
}
