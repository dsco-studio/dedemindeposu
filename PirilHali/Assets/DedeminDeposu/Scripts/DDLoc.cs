using System.Collections.Generic;
using UnityEngine;

// Iki dil destegi: oyundaki butun metinler burada, Turkce ve Ingilizce.
// Kullanim: DDLoc.T("hud.tools") ya da DDLoc.F("hud.carpet", 7)
public static class DDLoc
{
    public static bool English => DDSave.lang == "en";

    public static string T(string key)
    {
        if (!Texts.TryGetValue(key, out var v))
        {
            Debug.LogWarning("Dedemin Deposu: ceviri yok -> " + key);
            return key;
        }
        return English ? v[1] : v[0];
    }

    public static string F(string key, params object[] args) => string.Format(T(key), args);

    public static bool Has(string key) => Texts.ContainsKey(key);

    // cihaz dili Turkce ise Turkce, degilse Ingilizce
    public static string DefaultLang() => Application.systemLanguage == SystemLanguage.Turkish ? "tr" : "en";

    static readonly Dictionary<string, string[]> Texts = new Dictionary<string, string[]>
    {
        // ---------- Genel ----------
        { "coins", new[] { "{0} coin", "{0} coins" } },
        { "game.title", new[] { "Dedemin Deposu", "Dedemin Deposu" } },
        { "game.subtitle", new[] { "", "Grandpa's Rug Shop" } },

        // ---------- Oyun ekrani ----------
        { "hud.carpet", new[] { "Halı {0}", "Rug {0}" } },
        { "hud.chapter", new[] { "Bölüm {0} · {1}/{2}", "Chapter {0} · {1}/{2}" } },
        { "hud.percent", new[] { "%{0}", "{0}%" } },
        { "hud.tools", new[] { "Aletler", "Tools" } },
        { "hud.reward", new[] { "Bu halı: {0}", "This rug: {0}" } },
        { "hud.rareReward", new[] { "Nadir halı! {0}", "Rare rug! {0}" } },
        { "hud.level", new[] { "Seviye {0}", "Level {0}" } },
        { "hud.ready", new[] { "Hazır", "Ready" } },
        { "hud.chapterN", new[] { "Bölüm {0}", "Chapter {0}" } },
        { "chip.pct", new[] { "{0} %{1}", "{0} {1}%" } },

        // ---------- Kir katmanlari ----------
        { "layer.hair", new[] { "Tüy", "Hair" } },
        { "layer.dust", new[] { "Toz", "Dust" } },
        { "layer.mud", new[] { "Çamur", "Mud" } },
        { "layer.spot", new[] { "Kahve", "Spills" } },
        { "layer.grime", new[] { "Küf", "Grime" } },
        { "layer.stain", new[] { "Leke", "Stain" } },

        // ---------- Aletler ----------
        { "tool.brush", new[] { "El fırçası", "Hand brush" } },
        { "tool.hose", new[] { "Hortum", "Hose" } },
        { "tool.roller", new[] { "Tüy rulosu", "Lint roller" } },
        { "tool.remover", new[] { "Leke sökücü", "Stain remover" } },
        { "tool.pressure", new[] { "Basınçlı yıkama", "Pressure washer" } },
        { "tool.steam", new[] { "Buhar makinesi", "Steam cleaner" } },
        { "tooldesc.hose", new[] { "İnatçı lekeleri hızla yıkar.", "Quickly washes away stubborn stains." } },
        { "tooldesc.roller", new[] { "Kedi tüylerini anında toplar.", "Picks up cat hair in a flash." } },
        { "tooldesc.remover", new[] { "Kahve ve şarap lekelerini çözer.", "Dissolves coffee and wine spills." } },
        { "tooldesc.pressure", new[] { "Çamura ve lekeye karşı çok güçlü. İpeğe dikkat!", "Blasts mud and stains. Careful with silk!" } },
        { "tooldesc.steam", new[] { "Eski halıların küfünü çözer.", "Melts the grime off old rugs." } },

        // ---------- Ipuclari ----------
        { "hint.brushFirst", new[] { "Toz ve çamur için önce fırça", "Brush away dust and mud first" } },
        { "hint.hair.use", new[] { "Tüyleri rulo ile topla!", "Pick up the hair with the lint roller!" } },
        { "hint.hair.buy", new[] { "Kedi tüyü! Tüy rulosu dükkânda seni bekliyor.", "Cat hair! The lint roller is waiting in the shop." } },
        { "hint.hair.slow", new[] { "Kedi tüyü! Sabırla fırçala.", "Cat hair! Brush patiently." } },
        { "hint.spot.use", new[] { "Kahve lekelerine leke sökücü sık!", "Spray stain remover on the spills!" } },
        { "hint.spot.buy", new[] { "İnatçı lekeler! Leke sökücü dükkânda.", "Stubborn spills! Stain remover is in the shop." } },
        { "hint.spot.slow", new[] { "İnatçı lekeler! Sabırla uğraş.", "Stubborn spills! Keep at it." } },
        { "hint.grime.use", new[] { "Eski halı! Buharla canlandır.", "An old rug! Revive it with steam." } },
        { "hint.grime.buy", new[] { "Eski kir! Buhar makinesi dükkânda.", "Old grime! The steam cleaner is in the shop." } },
        { "hint.grime.slow", new[] { "Eski kir! Sabırla temizle.", "Old grime! Clean it patiently." } },
        { "hint.stain.use", new[] { "Toz ve çamur gitti, şimdi hortumla yıka!", "Dust and mud are gone, now wash it with the hose!" } },
        { "hint.stain.buy", new[] { "İnatçı leke! Hortum dükkânda seni bekliyor.", "Stubborn stain! The hose is waiting in the shop." } },
        { "hint.stain.slow", new[] { "İnatçı leke! Sabırla fırçala.", "Stubborn stain! Brush patiently." } },
        { "hint.silk", new[] { "İpek halı! Basınçlı yıkama zarar veriyor.", "Silk rug! The pressure washer is damaging it." } },

        // ---------- Bildirimler ----------
        { "toast.toolSoon", new[] { "{0}, {1}. bölümde açılır", "{0} unlocks in chapter {1}" } },
        { "toast.toolShop", new[] { "{0} dükkânda: {1} coin", "{0} is in the shop: {1} coins" } },
        { "toast.noCoins", new[] { "Yeterli coin yok", "Not enough coins" } },
        { "toast.rare", new[] { "Nadir halı! Ödül 3 kat", "Rare rug! Triple reward" } },
        { "toast.newTool", new[] { "Dükkânda yeni alet: {0}!", "New tool in the shop: {0}!" } },
        { "toast.bought", new[] { "{0} açıldı!", "{0} unlocked!" } },
        { "toast.upgraded", new[] { "{0} geliştirildi!", "{0} upgraded!" } },
        { "toast.reset", new[] { "İlerleme sıfırlandı", "Progress reset" } },
        { "toast.resetConfirm", new[] { "Her şey silinecek. Emin misin? Tekrar dokun.", "Everything will be erased. Sure? Tap again." } },
        { "toast.finalSoon", new[] { "Son halıyı temizledin! Final sahnesi yakında.", "You cleaned the last rug! The finale is coming soon." } },

        // ---------- Dukkan ----------
        { "shop.title", new[] { "Dükkân", "Shop" } },
        { "shop.tools", new[] { "ALETLER", "TOOLS" } },
        { "shop.myShop", new[] { "DÜKKÂNIM", "MY SHOP" } },
        { "shop.soon", new[] { "YAKINDA", "COMING SOON" } },
        { "shop.max", new[] { "Maks", "Max" } },
        { "shop.unlockAt", new[] { "{0}. bölümde açılır", "Unlocks in chapter {0}" } },
        { "up.brushWidth", new[] { "Fırça genişliği", "Brush width" } },
        { "up.brushWidth.desc", new[] { "Fırça daha geniş bir iz bırakır.", "The brush leaves a wider trail." } },
        { "up.brushPower", new[] { "Sert kıllar", "Stiff bristles" } },
        { "up.brushPower.desc", new[] { "Toz ve çamur daha az geçişte kalkar.", "Dust and mud come off in fewer passes." } },
        { "up.toolPower", new[] { "{0}", "{0}" } },
        { "up.toolPower.desc", new[] { "Gücünü artır: daha hızlı temizler.", "Boost its power: cleans faster." } },
        { "up.vitrin", new[] { "Vitrin", "Showcase" } },
        { "up.vitrin.desc", new[] { "Her halı %15 daha pahalıya satılır.", "Every rug sells for 15% more." } },
        { "soon.apprentice", new[] { "Çırak", "Apprentice" } },
        { "soon.apprentice.when", new[] { "{0}. bölümde dükkâna katılır", "Joins the shop in chapter {0}" } },
        { "soon.line", new[] { "Otomatik yıkama hattı", "Automatic wash line" } },
        { "soon.line.when", new[] { "{0}. bölümde kurulur", "Built in chapter {0}" } },

        // ---------- Hali bitti ----------
        { "done.title", new[] { "Tertemiz!", "Spotless!" } },
        { "done.sub", new[] { "Halı {0} tamamlandı", "Rug {0} complete" } },
        { "done.rare", new[] { "Nadir halı! · ", "Rare rug! · " } },
        { "done.found", new[] { "HALININ ARASINDAN ÇIKTI", "FOUND IN THE RUG" } },
        { "done.shop", new[] { "Dükkân", "Shop" } },
        { "done.next", new[] { "Sonraki halı  ›", "Next rug  ›" } },
        { "done.damaged", new[] { "İpek zarar gördü: -%{0}", "Silk damaged: -{0}%" } },

        // ---------- Bolum gecisi ----------
        { "ch.done", new[] { "Bölüm {0} tamamlandı!", "Chapter {0} complete!" } },
        { "ch.left", new[] { "Yığında {0} halı kaldı", "{0} rugs left in the pile" } },
        { "ch.continue", new[] { "Devam  ›", "Continue  ›" } },
        { "ch.q1", new[] { "\"Yığın küçülüyor evlat. Ellerine sağlık.\"", "\"The pile is shrinking, kiddo. Well done.\"" } },
        { "ch.q2", new[] { "\"Her temiz halı, dükkâna geri dönen bir hatıra.\"", "\"Every clean rug is a memory coming home.\"" } },
        { "ch.q3", new[] { "\"Acele etme. İlmek ilmek, halı halı.\"", "\"Don't rush. Knot by knot, rug by rug.\"" } },
        { "ch.q4", new[] { "\"Ustamın fırçası hâlâ duvarda asılı. Artık senin.\"", "\"My master's brush still hangs on the wall. It's yours now.\"" } },
        { "ch.q5", new[] { "\"Bir çırak bul. Bu iş tek kişilik değil.\"", "\"Find an apprentice. This job isn't for one person.\"" } },
        { "ch.q6", new[] { "\"İpeğe nazik davran, insanlara da.\"", "\"Be gentle with silk, and with people too.\"" } },
        { "ch.q7", new[] { "\"Dükkân kalabalıklaştı. Ninen görse çok sevinirdi.\"", "\"The shop is busy again. Grandma would have loved it.\"" } },
        { "ch.q8", new[] { "\"Eski halılar sabır ister, eski dostlar gibi.\"", "\"Old rugs need patience, like old friends.\"" } },
        { "ch.q9", new[] { "\"Dibe yaklaştıkça ne bulacağını merak ediyorum.\"", "\"The closer you get to the bottom, the more I wonder what you'll find.\"" } },
        { "ch.q10", new[] { "\"Hoş geldin, dükkânın sahibi.\"", "\"Welcome, owner of the shop.\"" } },

        // ---------- Ana sayfa ----------
        { "menu.play", new[] { "Oyna", "Play" } },
        { "menu.story", new[] { "Hikâye", "Story" } },
        { "menu.soundOn", new[] { "Ses: Açık", "Sound: On" } },
        { "menu.soundOff", new[] { "Ses: Kapalı", "Sound: Off" } },
        { "menu.lang", new[] { "Dil: Türkçe", "Language: EN" } },
        { "menu.reset", new[] { "İlerlemeyi sıfırla", "Reset progress" } },
        { "menu.info", new[] { "Halı {0}  ·  {1} coin", "Rug {0}  ·  {1} coins" } },
        { "menu.welcome", new[] { "Dedenin deposu seni bekliyor", "Grandpa's depot is waiting for you" } },

        // ---------- Giris hikayesi ----------
        { "intro.1", new[] { "Dedem bu dükkânı elli yıl boyunca açık tuttu.", "My grandpa kept this shop open for fifty years." } },
        { "intro.2", new[] { "Bana her halının bir hikâyesi olduğunu, her ilmeğin bir şey anlattığını öğretti.", "He taught me that every rug has a story, and every knot tells something." } },
        { "intro.3", new[] { "Geçen kış onu kaybettik. Dükkân ve bir mektup bana kaldı.", "We lost him last winter. He left me the shop, and a letter." } },
        { "intro.4", new[] { "Mektupta tek bir cümle vardı:", "The letter held a single sentence:" } },
        { "intro.5", new[] { "\"En değerli halım o yığının en dibinde. Onu bulan, dükkânın gerçek sahibidir.\"", "\"My most precious rug lies at the very bottom of the pile. Whoever finds it is the shop's true owner.\"" } },
        { "intro.6", new[] { "Dükkânın altındaki depoyu yıllar önce su basmış. Yüzlerce halı… çamurun içinde.", "Years ago, the depot under the shop flooded. Hundreds of rugs… buried in mud." } },
        { "intro.7", new[] { "Tamam dede. Birinci halıdan başlıyoruz.", "Alright, Grandpa. Let's start with the first rug." } },
        { "intro.skip", new[] { "Geç  ›", "Skip  ›" } },
        { "intro.tap", new[] { "dokun", "tap" } },

        // ---------- Ogretici ----------
        { "tut.name", new[] { "Dede", "Grandpa" } },
        { "tut.start", new[] { "Önce tozu al evlat. Parmağını halının üstünde gezdir.", "Start with the dust, kiddo. Move your finger over the rug." } },
        { "tut.mud", new[] { "Altındaki çamur inatçıdır. Birkaç kez üstünden geç, sabırla.", "The mud underneath is stubborn. Go over it a few times, patiently." } },
        { "tut.shop", new[] { "Kazandığın coin'lerle dükkândan daha iyi fırçalar alabilirsin.", "Spend your coins on better brushes at the shop." } },
        { "tut.newTool", new[] { "Dükkâna yeni bir alet geldi: {0}!", "A new tool arrived at the shop: {0}!" } },
        { "tut.hair", new[] { "Kedi tüyleri fırçaya pek yapışmaz. Tüy rulosu lazım.", "Cat hair won't stick to a brush. You need a lint roller." } },
        { "tut.spot", new[] { "Kahve lekesi mi o? Leke sökücü sık, sonra ovala.", "Is that coffee? Spray the stain remover, then scrub." } },
        { "tut.silk", new[] { "Bu ipek, evlat. Basınçlı yıkamayla yaklaşma!", "This is silk, kiddo. Keep the pressure washer away!" } },
        { "tut.grime", new[] { "Eski halıların kiri buharla çözülür.", "An old rug's grime melts away with steam." } },
        { "tut.stain", new[] { "Çamuru fırçayla al, lekeyi hortumla yıka.", "Brush off the mud, wash the stain with the hose." } },

        // ---------- Hikaye notlari (halilarin arasindan cikanlar) ----------
        { "note.t.note", new[] { "Dedenin notu", "Grandpa's note" } },
        { "note.t.photo", new[] { "Eski bir fotoğraf", "An old photo" } },
        { "note.t.letter", new[] { "Bir mektup parçası", "A piece of a letter" } },
        { "note.t.key", new[] { "Paslı bir anahtar", "A rusty key" } },
        { "note.t.receipt", new[] { "Eski bir makbuz", "An old receipt" } },
        { "note.t.clipping", new[] { "Gazete kupürü", "A newspaper clipping" } },
        { "note.t.map", new[] { "Eski bir harita", "An old map" } },
        { "note.1", new[] { "\"Bu dükkânı açtığım gün cebimde tek bir fırça vardı.\"", "\"The day I opened this shop, all I had was one brush.\"" } },
        { "note.2", new[] { "Dükkânın açılış günü. Kapıda genç bir adam gülümsüyor.", "Opening day. A young man smiles in the doorway." } },
        { "note.3", new[] { "\"Ustam Hamdi Efendi derdi ki: Halı acele sevmez.\"", "\"My master Hamdi used to say: a rug doesn't like to be rushed.\"" } },
        { "note.4", new[] { "\"Ninen dükkâna ilk geldiğinde bir yolluk almak istedi. Satmadım; evlendik.\"", "\"When your grandma first came in, she wanted a runner. I didn't sell it; we got married.\"" } },
        { "note.5", new[] { "Ninenle deden, dükkânın önünde yeni bir halıyı sergiliyor.", "Grandma and Grandpa in front of the shop, showing off a new rug." } },
        { "note.6", new[] { "\"Her halının bir sahibi olur. Bazen sahibini bulması yıllar sürer.\"", "\"Every rug has an owner. Sometimes it takes years to find them.\"" } },
        { "note.7", new[] { "1987, bir saray halısı. Hiç satılmamış. Köşesine \"BEKLESİN\" yazılmış.", "1987, a palace rug. Never sold. In the corner: \"LET IT WAIT\"." } },
        { "note.8", new[] { "\"Annen küçükken bu yığının arasında saklambaç oynardı.\"", "\"When your mother was little, she played hide-and-seek in this pile.\"" } },
        { "note.9", new[] { "\"Sen doğduğun gün dükkânı kapatıp bütün çarşıya çay ısmarladım.\"", "\"The day you were born, I closed the shop and bought tea for the whole bazaar.\"" } },
        { "note.10", new[] { "Deponun arkasındaki kilitli kapıyı açıyor olabilir.", "It might open the locked door at the back of the depot." } },
        { "note.11", new[] { "\"Su o gece dizlerimize kadar çıktı. En değerli halıyı en dibe, en kuru köşeye sakladım.\"", "\"That night the water rose to our knees. I hid the most precious rug at the bottom, in the driest corner.\"" } },
        { "note.12", new[] { "\"Çarşıda sel, esnaf zarar gördü.\" Kenarında dedenin el yazısı: \"Halılar sağ.\"", "\"Flood in the bazaar, shops damaged.\" In the margin, Grandpa wrote: \"The rugs survived.\"" } },
        { "note.13", new[] { "Küçük bir çocuk, elinde minicik bir fırça, bir halının üstünde uyuyakalmış.", "A little child asleep on a rug, a tiny brush still in hand." } },
        { "note.14", new[] { "\"O halıyı kimseye satmadım. O halı satılmaz, devredilir.\"", "\"I never sold that rug to anyone. That rug isn't sold, it's passed on.\"" } },
        { "note.15", new[] { "\"Uçan halı masaldır derler. Ben de öyle sanırdım.\"", "\"They say flying carpets are fairy tales. I used to think so too.\"" } },
        { "note.16", new[] { "\"Dükkân, sen fırçayı eline aldığın gün asıl açılacak.\"", "\"This shop will truly open on the day you pick up the brush.\"" } },
        { "note.17", new[] { "Deponun planı. En dipte bir köşe kırmızıyla işaretlenmiş.", "A plan of the depot. A corner at the very bottom is circled in red." } },
        { "note.18", new[] { "\"Yorulursan bir çay koy. Halılar bekler, ama sen kendini bekletme.\"", "\"If you get tired, brew some tea. The rugs can wait, but don't keep yourself waiting.\"" } },
        { "note.19", new[] { "\"Yaklaştın. Dibe vardığında beni düşün, ama üzülme.\"", "\"You're close. When you reach the bottom, think of me, but don't be sad.\"" } },
        { "note.20", new[] { "Dedenin el yazısıyla iki kelime: \"Hazır mısın?\"", "A single word in Grandpa's handwriting: \"Ready?\"" } },
        // ---------- Atolye (cirak, kurutma ipi, otomatik hat) ----------
        { "ws.title", new[] { "Atölye", "Workshop" } },
        { "ws.name", new[] { "Çırak Rıza", "Rıza the apprentice" } },
        { "ws.washing", new[] { "Halı yıkıyor… %{0}", "Washing a rug… {0}%" } },
        { "ws.waiting", new[] { "İp doldu! Kuru halıları sat.", "The line is full! Sell the dry rugs." } },
        { "ws.speed", new[] { "Bir halı: {0} sn  ·  Satış: {1} coin", "One rug: {0}s  ·  Sells for {1} coins" } },
        { "ws.rope", new[] { "KURUTMA İPİ  {0}/{1}", "DRYING LINE  {0}/{1}" } },
        { "ws.sellAll", new[] { "Hepsini sat  +{0}", "Sell all  +{0}" } },
        { "ws.nothing", new[] { "Henüz kuru halı yok", "Nothing is dry yet" } },
        { "ws.dry", new[] { "Kuru", "Dry" } },
        { "ws.auto.on", new[] { "Otomatik hat çalışıyor: kuru halılar kendiliğinden satılır.", "The automatic line is running: dry rugs sell themselves." } },
        { "ws.auto.off", new[] { "Otomatik hat {0}. bölümde gelir ve halıları senin yerine satar.", "The automatic line arrives in chapter {0} and sells rugs for you." } },
        { "ws.auto.buy", new[] { "Otomatik hat dükkânda seni bekliyor!", "The automatic line is waiting in the shop!" } },
        { "ws.locked.soon", new[] { "Rıza {0}. bölümde dükkâna gelecek. O halı yıkarken sen de yıkarsın, sen yokken de çalışır.", "Rıza joins the shop in chapter {0}. He washes rugs alongside you, even while you're away." } },
        { "ws.locked.buy", new[] { "Rıza seninle çalışmak istiyor. O halı yıkarken sen de yıkarsın, sen yokken de çalışır.", "Rıza wants to work with you. He washes rugs alongside you, even while you're away." } },
        { "ws.hire", new[] { "İşe al", "Hire" } },
        { "ws.autoSold", new[] { "Otomatik hat {0} halı sattı: +{1}", "Automatic line sold {0} rugs: +{1}" } },
        { "shop.workshop", new[] { "ATÖLYE", "WORKSHOP" } },
        { "up.apprentice.desc", new[] { "Sen yokken bile halı yıkar, ipe asar.", "Washes rugs and hangs them to dry, even while you're away." } },
        { "up.appSpeed", new[] { "Çırak hızı", "Apprentice speed" } },
        { "up.appSpeed.desc", new[] { "Rıza halıları daha hızlı yıkar.", "Rıza washes rugs faster." } },
        { "up.rope", new[] { "Uzun ip", "Longer line" } },
        { "up.rope.desc", new[] { "İpe 2 halı daha sığar.", "Fits 2 more rugs on the line." } },
        { "up.auto", new[] { "Otomatik hat", "Automatic line" } },
        { "up.auto.desc", new[] { "Rıza daha hızlı yıkar, kuruyan halılar kendiliğinden satılır.", "Rıza washes faster and dry rugs sell themselves." } },

        // ---------- Geri donus ----------
        { "off.title", new[] { "Hoş geldin!", "Welcome back!" } },
        { "off.washed", new[] { "Sen yokken Rıza {0} halı yıkadı.", "While you were away, Rıza washed {0} rugs." } },
        { "off.sold", new[] { "Otomatik hat {0} tanesini sattı.", "The automatic line sold {0} of them." } },
        { "off.waiting", new[] { "İpte {0} kuru halı seni bekliyor.", "{0} dry rugs are waiting on the line." } },
        { "off.cap", new[] { "En fazla 4 saat sayılır. Sen yokken Rıza biraz daha yavaş çalışır.", "Up to 4 hours count. Rıza works a little slower while you're away." } },
        { "off.ok", new[] { "Harika!", "Great!" } },
        { "off.go", new[] { "Atölyeye git", "Go to workshop" } },

        // ---------- Albüm ----------
        { "album.title", new[] { "Albüm", "Album" } },
        { "album.rugs", new[] { "Halılar", "Rugs" } },
        { "album.memories", new[] { "Hatıralar", "Memories" } },
        { "album.count", new[] { "{0} kez yıkandı", "Washed {0}×" } },
        { "album.unknown", new[] { "Henüz bulunmadı", "Not found yet" } },
        { "album.noteLocked", new[] { "{0}. bölümde bir halının arasından çıkacak", "Will turn up in a rug in chapter {0}" } },
        { "album.found", new[] { "{0}/{1} bulundu", "{0}/{1} found" } },
        { "album.replay", new[] { "Finali yeniden izle", "Watch the finale again" } },
        { "rug.0", new[] { "Madalyonlu halı", "Medallion rug" } },
        { "rug.1", new[] { "Kilim", "Kilim" } },
        { "rug.2", new[] { "Yolluk", "Runner" } },
        { "rug.3", new[] { "Yıldızlı halı", "Star rug" } },
        { "rug.4", new[] { "İpek halı", "Silk rug" } },
        { "rug.5", new[] { "Antika halı", "Antique rug" } },
        { "rug.6", new[] { "Saray halısı", "Palace rug" } },
        { "rug.7", new[] { "Uçan halı", "Flying carpet" } },

        // ---------- Final ve sonsuz mod ----------
        { "final.1", new[] { "Yığının en dibinde, eski bir örtünün altında bir şey parlıyordu.", "At the very bottom of the pile, something glowed under an old cloth." } },
        { "final.2", new[] { "Dedemin en değerli halısı… Tıpkı anlattığı masallardaki gibi.", "Grandpa's most precious rug… just like the tales he used to tell." } },
        { "final.3", new[] { "Halıya dokunduğum an, yerden usulca yükseldi.", "The moment I touched it, it gently rose from the floor." } },
        { "final.4", new[] { "Kapalıçarşı'nın kubbeleri, Galata, Boğaz… Dedemin bütün hikâyeleri ayaklarımın altındaydı.", "The domes of the Grand Bazaar, Galata, the Bosphorus… all of Grandpa's stories lay beneath my feet." } },
        { "final.5", new[] { "O an anladım: en değerli şey halı değildi. Ona verilen sabır, emek ve sevgiydi.", "Then I understood: the most precious thing wasn't the rug. It was the patience, work and love it was given." } },
        { "final.6", new[] { "Dükkân yeniden açıldı. Kapının yanında dedemin fırçası asılı.", "The shop opened again. Grandpa's brush hangs by the door." } },
        { "final.7", new[] { "\"Hoş geldin, dükkânın sahibi.\"", "\"Welcome, owner of the shop.\"" } },
        { "credits.title", new[] { "Dedemin Deposu", "Dedemin Deposu" } },
        { "credits.made", new[] { "Yapım", "Made by" } },
        { "credits.story", new[] { "Hikâye ve tasarım", "Story and design" } },
        { "credits.music", new[] { "Müzik ve sesler", "Music and sounds" } },
        { "credits.dedication", new[] { "Bütün dedelere ve onların sabrına.", "To all grandparents, and their patience." } },
        { "credits.thanks", new[] { "Oynadığın için teşekkürler!", "Thank you for playing!" } },
        { "endless.title", new[] { "Sonsuz mod açıldı", "Endless mode unlocked" } },
        { "endless.text", new[] { "Çarşının dört bir yanından halılar gelmeye devam ediyor. Ustalığını göster!", "Rugs keep arriving from every corner of the bazaar. Show your mastery!" } },
        { "endless.continue", new[] { "Dükkâna dön  ›", "Back to the shop  ›" } },
        { "hud.endless", new[] { "Sonsuz · Usta {0} · {1}/{2}", "Endless · Master {0} · {1}/{2}" } },
        { "ch.master", new[] { "Usta seviyesi {0}!", "Master level {0}!" } },
        { "ch.newRugs", new[] { "Depoya yeni halılar geldi", "New rugs arrived at the depot" } },
        { "menu.album", new[] { "Albüm", "Album" } },
        { "tut.apprentice", new[] { "Bu Rıza, komşumuzun oğlu. Atölyede sana yardım etmek istiyor.", "This is Rıza, our neighbour's son. He wants to help you in the workshop." } },
        { "tut.autoLine", new[] { "Otomatik hat geldi! Rıza artık halıları kendisi satabilir.", "The automatic line is here! Rıza can sell the rugs himself now." } },
        { "tut.final", new[] { "Bu son halı, evlat. Ellerin titremesin.", "This is the last rug, kiddo. Steady hands." } },
        // ---------- Reklamlar ----------
        { "ads.double", new[] { "Reklam izle: 2 kat ödül  +{0}", "Watch an ad: double reward  +{0}" } },
        { "ads.doubleOffline", new[] { "Reklam izle: bir o kadar daha  +{0}", "Watch an ad: get that again  +{0}" } },
        { "ads.allowance", new[] { "Dedenin harçlığı", "Grandpa's allowance" } },
        { "ads.allowance.desc", new[] { "Kısa bir reklam izle, dede harçlığını versin.", "Watch a short ad and Grandpa slips you some coins." } },
        { "ads.allowance.wait", new[] { "Dede biraz dinleniyor. Tekrar: {0} sa {1} dk", "Grandpa is resting. Again in: {0}h {1}m" } },
        { "ads.allowance.got", new[] { "Dedenin harçlığı: +{0}", "Grandpa's allowance: +{0}" } },
        { "ads.notReady", new[] { "Reklam henüz hazır değil, biraz sonra tekrar dene.", "No ad is ready yet, try again in a moment." } },
        { "ads.testRewarded", new[] { "TEST REKLAMI\n(ödüllü)", "TEST AD\n(rewarded)" } },
        { "ads.testInterstitial", new[] { "TEST REKLAMI\n(ara reklam)", "TEST AD\n(interstitial)" } },

        // ---------- Satin almalar ----------
        { "shop.bazaar", new[] { "ÇARŞI", "BAZAAR" } },
        { "shop.owned", new[] { "Alındı", "Owned" } },
        { "shop.restoreHint", new[] { "Önceki satın almalar için: Ayarlar > Satın almaları geri yükle", "For earlier purchases: Settings > Restore purchases" } },
        { "iap.noads", new[] { "Reklamları kaldır", "Remove ads" } },
        { "iap.noads.desc", new[] { "Ara reklamlar tamamen kalkar. Ödüllü reklamlar isteğe bağlı kalır.", "No more interstitial ads. Rewarded ads stay optional." } },
        { "iap.master", new[] { "Usta paketi", "Master bundle" } },
        { "iap.master.desc", new[] { "Reklamsız oyun + 10.000 coin. Tek seferlik.", "Ad-free game + 10,000 coins. One time only." } },
        { "iap.coinsS", new[] { "Bir kese coin", "Pouch of coins" } },
        { "iap.coinsM", new[] { "Bir sandık coin", "Chest of coins" } },
        { "iap.coinsL", new[] { "Dedenin hazinesi", "Grandpa's treasure" } },
        { "iap.coins.desc", new[] { "{0} coin", "{0} coins" } },
        { "iap.thanks", new[] { "Teşekkürler! {0} hesabına eklendi.", "Thank you! {0} has been added." } },
        { "iap.test", new[] { "Test satın alma (para çekilmedi)", "Test purchase (no charge)" } },
        { "iap.notReady", new[] { "Mağazaya bağlanılamadı. İnternetini kontrol et.", "Couldn't reach the store. Check your connection." } },
        { "iap.failed", new[] { "Satın alma tamamlanmadı.", "The purchase didn't go through." } },
        { "iap.restored", new[] { "Satın almalar geri yüklendi.", "Purchases restored." } },
        { "iap.restoreFail", new[] { "Geri yükleme başarısız oldu.", "Restore failed." } },

        // ---------- Ayarlar ----------
        { "menu.settings", new[] { "Ayarlar", "Settings" } },
        { "set.title", new[] { "Ayarlar", "Settings" } },
        { "set.music", new[] { "Müzik", "Music" } },
        { "set.sfx", new[] { "Ses efektleri", "Sound effects" } },
        { "set.vibration", new[] { "Titreşim", "Vibration" } },
        { "set.language", new[] { "Dil", "Language" } },
        { "set.analytics", new[] { "Kullanım verisi", "Usage data" } },
        { "set.analytics.desc", new[] { "Oyunu geliştirmemize yardım eder. Kimliğini içermez.", "Helps us improve the game. Contains no personal identity." } },
        { "set.on", new[] { "Açık", "On" } },
        { "set.off", new[] { "Kapalı", "Off" } },
        { "set.restore", new[] { "Satın almaları geri yükle", "Restore purchases" } },
        { "set.privacy", new[] { "Gizlilik politikası", "Privacy policy" } },
        { "set.consent", new[] { "Reklam gizlilik seçenekleri", "Ad privacy options" } },
        { "set.menu", new[] { "Ana sayfaya dön", "Back to main menu" } },
        { "cloud.loaded", new[] { "Buluttaki ilerlemen yüklendi.", "Your cloud progress was loaded." } },
    };
}
