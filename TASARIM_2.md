# Pırıl Halı — 2.0 tasarımı (Dedemin Deposu'nun yeniden yapımı)

> Karar tarihi: 20 Ara 2026 (Serkan: "baştan yapılansın, hikâye kalksın, görseller/fontlar yenilensin,
> ad değişsin, Lokum/Çay ile aynı görsel dil, zorluk testi + ekonomi dengesi + ödüllü reklamlar"). Ad seçimi Claude'a bırakıldı.
> Kredi sınırı: 15.000 (ElevenLabs; görseller toplu/sprite sayfası olarak üretilip koddan ayrılır). Müzik/efekt de yeni.

## Kimlik
- **Ad:** TR "Pırıl Halı: Halı Yıkama" · EN "Rug Shine: Carpet Cleaning" · DE "Rug Shine: Teppichreinigung" · AZ "Rug Shine: Xalça Yuma" (logo TR ve EN olarak iki tane; uluslararası marka tek: Rug Shine)
- Paket kimliği değişmez: `com.dsco.dedemindeposu` (mağaza kayıtları aynı uygulama olarak devam eder).
- **Maskot:** Pamuk — beyaz, tombul, kocaman gözlü bir kedi (kirden kaçar, temiz halıya bayılır). Ruh halleri: sevinçli, şaşkın, düşünceli, gururlu, uykulu.
- Görsel dil: Çay Ocağı / Lokum Ustası ile ortak (sıcak, yumuşak gölgeli 3B-çizgi, altın çerçeveli kartlar, kırmızı/yeşil kurdele, krem panel, yuvarlak altın halkalı düğmeler). Yazı tipi ailesi aynı (Baloo 2 ExtraBold başlık + Nunito gövde).

## Çekirdek oynanış
- Her bölüm = bir halı. Parmakla sürükleyerek aletle temizlenir (mevcut piksel maske sistemi korunur, yeniden yazılır).
- **Su deposu** = hamle karşılığı: aletle temizlik yaptıkça su azalır. Bitmeden hedef tamamlanmazsa "Su bitti" penceresi (+su: reklam / şeker kesesi / jeton).
- **Hedefler** (bölüme göre 1–3 tane): "%95 temizle", "3 inatçı lekeyi çıkar", "5 kayıp eşyayı bul" (kir altında saklı düğme/yüzük/bilye), "tüm sakızları kazı", "saçakları tara".
- **Yıldız:** kalan suya göre 1–3; ödül = taban + kalan su bonusu (Çay'daki gibi tavanlı).
- **Kir katmanları / engeller** (sırayla tanıtılır, tanıtım kartı + kısa öğretici):
  1. Toz (fırça, 1 geçiş) — Bölüm 1
  2. Çamur (önce hortumla ıslat, sonra fırça) — 6
  3. Kahve/çay lekesi (sprey köpük) — 16
  4. Kedi tüyü (rulo) — 26
  5. Sakız (kazıyıcı, dokun-kazı) — 41
  6. İnatçı leke (aynı yere 3 geçiş, çatlak efekti) — 61
  7. Kum/taş (dokunup topla) — 81
  8. Kayıp eşya (kir altında; bulunca parlar) — 101
  9. Küf (buhar) — 131
  10. Saçak düğümü (tarakla çöz, kenarlarda) — 161
  11. Boya sıçraması (iki alet sırası: sprey → fırça) — 201
  12. Yırtık (iğneyle çizgi boyunca dik) — 251
- Hassas halı (ipek): sert aletle fazla bastırınca hasar → ödül düşer (eski mekanik korunur, ileri bölümlerde).

## İlerleme / meta
- **Halı yolu haritası** (Lokum/Çay gibi duraklar, her durak ~60 bölüm, 8 durak, 480 bölüm + sonrası Usta modu): Uşak → Kula → Milas → Isparta → Konya → Kayseri → Hereke → İstanbul Kapalıçarşı. Her durağın kendi arka planı ve halı deseni ailesi.
- **Dükkânı canlandır:** Kazanılan yıldızlarla halı dükkânı (Lokum'daki dükkân gibi) adım adım döşenir (raflar, asılı halılar, tezgâh, semaver, avize, vitrin…). Hikâye yok; yalnızca görsel ilerleme.
- **Koleksiyon:** Bulunan nadir halılar + kayıp eşyalar albümü.
- Günlük ödül, 30 günlük hediye takvimi, rozetler (Game Center/Play Games yok, oyun içi), Günün Halısı (günlük bölüm).

## Ekonomi
- Para birimi: **jeton** (sarı). Güçlendiriciler: Geniş fırça (3 hamle), Buhar bombası (alanı açar), Su +10, Mıknatıs (kayıp eşyaları gösterir). Başlangıç güçlendiricileri: +%20 su, Süper fırça.
- Ödüllü reklamlar: su bitti → +su; bölüm sonu ödülü ×2; günlük hediye ×2; Çarşı'da günlük ücretsiz jeton (sınırlı).
- Geçiş reklamı: bölüm 10'dan sonra her 3 bölümde (reklamsız alana yok).
- IAP (Çay ile aynı yapı, mevcut ürün kimlikleri korunur): `dd_remove_ads`, `dd_master_pack`, `dd_coins_small/medium/large`.
- Denge: `tools/sim/ekonomi.py` (oyuncu tipleri × 30 gün) — kazanma/harcama oranı, takılma noktaları.

## Zorluk
- Bölümler kodla üretilir (`DDLevels`): halı deseni, kir haritası (gürültü + şekiller), engel yerleşimi, hedefler; 12'lik dalgalar (kolay-orta-zor-çok zor) Çay/Lokum ile aynı.
- **Bot** (`PHBot` + `tools/sim`): temizleme yolunu açgözlü kapsama ile simüle eder → gereken su; su sınırı = bot × katsayı (zorluk sınıfına göre). Hedef kazanma oranları Lokum'daki tablo.

## Teknik
- Unity 6000.6.12f1, kod tabanı Çay Ocağı 2.0'dan çatallandı (önek `PH*`, ad alanı `PirilHali`), sahne koddan kurulur.
- Bulut derleme: `.github/workflows/derle.yml` (Çay'dan uyarlanır: webgl/android/ios/ekran/video), iOS `dedemindeposu-ios`.
- Dil: TR, EN, DE, AZ.
- Ekran turu + yazı taşması denetimi, mağaza görselleri (Lokum tarzı panorama), tanıtım videosu (kare kare kayıt).
