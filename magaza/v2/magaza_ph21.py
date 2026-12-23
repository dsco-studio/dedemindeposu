"""Piril Hali 2.1 magaza gorselleri: ilk kare oyun ani, 'Haftanin Dev Halisi' karesi, 8 dil. Cizim kodu magaza_ph.py'den.
python3 magaza_ph21.py <ekran_turu_klasoru> <cikti_klasoru> [diller] [ipad]   (ekranlar: ?adim=magaza|avlu turu; son soz "ipad" ise yalniz iPad (ipad_) + Google Play tablet (tab_) boylari, ekranlar &boyut=1032x1376 turundan)"""
import sys, magaza_ph as M
M.SCENES[:] = [("magaza_oyun1", "", "pamuk_cheer", -4, "R"), ("magaza_oyun2", "", "pamuk_surprise", 4, "L"), ("magaza_dev", "", "pamuk_think", -4, "R"),
               ("magaza_kazan", "", "pamuk_proud", 4, "L"), ("magaza_yolculuk", "", "pamuk_wink", -4, "R"), ("avlu", "", "pamuk_cheer", 4, "L"), ("magaza_album", "", "pamuk_wink", -4, "R")]
M.CAP = {
 "tr": [("Halıları yıka,", "pırıl pırıl yap!"), ("Kirin altında", "kayıp hazineler!"), ("Haftanın Dev Halısı:", "her yıldız temizler!"), ("Suyu idareli kullan,", "yıldızları topla!"), ("Mahallenin halıları", "sana emanet!"), ("Dükkânı ve avluyu", "jetonlarla döşe"), ("Türkiye'nin halıları", "albümünde")],
 "en": [("Wash the rugs,", "make them shine!"), ("Lost treasures", "under the dirt!"), ("Giant Rug of the Week:", "every star washes it!"), ("Save water,", "collect the stars!"), ("Deliver every", "customer's order!"), ("Decorate the shop", "and the courtyard"), ("Turkey's famous rugs", "in your album")],
 "de": [("Wasch die Teppiche,", "bring sie zum Glänzen!"), ("Verlorene Schätze", "unter dem Schmutz!"), ("Riesenteppich der Woche:", "jeder Stern wäscht!"), ("Spar Wasser,", "sammle Sterne!"), ("Erfülle jede", "Kundenbestellung!"), ("Richte Laden", "und Innenhof ein"), ("Türkische Teppiche", "in deinem Album")],
 "az": [("Xalçaları yu,", "parıl-parıl et!"), ("Kirin altında", "itmiş xəzinələr!"), ("Həftənin Nəhəng Xalçası:", "hər ulduz təmizləyir!"), ("Suya qənaət et,", "ulduzları topla!"), ("Məhəllənin xalçaları", "sənə əmanət!"), ("Dükanı və həyəti", "jetonlarla bəzə"), ("Türkiyə xalçaları", "albomunda")],
 "es": [("¡Lava las alfombras", "y hazlas brillar!"), ("¡Tesoros perdidos", "bajo la suciedad!"), ("Alfombra gigante:", "¡cada estrella la lava!"), ("Ahorra agua,", "¡consigue estrellas!"), ("¡Entrega el pedido", "de cada cliente!"), ("Decora la tienda", "y el patio"), ("Alfombras de Turquía", "en tu álbum")],
 "fr": [("Lavez les tapis,", "faites-les briller !"), ("Des trésors perdus", "sous la saleté !"), ("Tapis géant :", "chaque étoile le lave !"), ("Économisez l’eau,", "gagnez des étoiles !"), ("Livrez la commande", "de chaque client !"), ("Décorez la boutique", "et la cour"), ("Les tapis de Turquie", "dans votre album")],
 "it": [("Lava i tappeti,", "falli splendere!"), ("Tesori perduti", "sotto lo sporco!"), ("Tappeto gigante:", "ogni stella lo lava!"), ("Risparmia acqua,", "raccogli stelle!"), ("Consegna gli ordini", "di ogni cliente!"), ("Decora il negozio", "e il cortile"), ("I tappeti turchi", "nel tuo album")],
 "pt": [("Lave os tapetes,", "faça-os brilhar!"), ("Tesouros perdidos", "sob a sujeira!"), ("Tapete gigante:", "cada estrela lava!"), ("Economize água,", "junte estrelas!"), ("Entregue o pedido", "de cada cliente!"), ("Decore a loja", "e o pátio"), ("Tapetes da Turquia", "no seu álbum")],
}
M.TAG.update(es="LAVADO DE ALFOMBRAS", fr="LAVAGE DE TAPIS", it="LAVAGGIO TAPPETI", pt="LAVAGEM DE TAPETES")
if __name__ == "__main__":
    langs = sys.argv[3].split(",") if len(sys.argv) > 3 else list(M.CAP)
    from concurrent.futures import ProcessPoolExecutor
    def is_(a):
        l, i, b = a; W, H = {"ios": (1290, 2796), "play": (1080, 1920), "ipad": (2064, 2752), "tab": (1440, 2560)}[b]; M.compose(l, i, W, H).save(f"{M.OUT}/{dict(ios='ios69', play='play', ipad='ipad', tab='tab')[b]}_{l}_{i+1}.jpg", quality=92); return a
    with ProcessPoolExecutor(2) as h: list(h.map(is_, [(l, i, b) for l in langs for i in range(7) for b in (("ipad", "tab") if "ipad" in sys.argv else ("ios", "play"))]))
    if "ipad" in sys.argv: print("ipad tamam"); sys.exit()
    for l in langs:
        if hasattr(M, "header") and l in getattr(M, "TAG", {l: 1}): M.header(l).save(f"{M.OUT}/play_{l}_one_cikan_1024x500.jpg", quality=94)
        print(l, "tamam")
