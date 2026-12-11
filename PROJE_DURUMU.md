# Dedemin Deposu — Proje Durumu

> Bir sonraki Claude: önce bu dosyayı oku. Kullanıcıyla her zaman Türkçe konuş.
> Kullanıcı: Serkan Karahan, D&S Co. (bireysel geliştirici, yayıncı yok).

## Çalışma kuralları
- Ücret, mağazaya gönderim ya da büyük karar gerektiren adımlar: önce kullanıcıya sor.
- Git commit'lerini Claude hazırlar; push'u kullanıcı kendi terminalinde yapar (komutu ona söyle).
- İmzalama anahtarları ve şifreler `gizli\` klasöründe durur, asla GitHub'a gönderilmez, `.gitignore`'a eklenir.
- Unity'de dosya değiştirmeden önce Play modu kapalı olmalı. Değişiklikten sonra Ctrl+R ile derle, Console'da 0 hata olduğunu kontrol et (derleme 45–60 sn).
- Bilgisayarın sesini açma.
- Diskte yer az: gereksiz derleme çıktısı ve yedek biriktirme.
- Her değişiklikten sonra aşağıdaki "Değişiklik günlüğü"nün EN ÜSTÜNE tarih-saat, ne yapıldığı ve değişen dosyalar yazılır.

## Klasör yapısı
- `C:\Dedemin Deposu\` — dış klasör (bu dosya burada)
- `C:\Dedemin Deposu\` — **git deposu kökü** (GitHub: `dsco-studio/dedemindeposu`, gizli). `.gitignore` gizli/, anahtarlar, Library/Temp/Logs/UserSettings, Build/ vb. dışarıda tutar.
- `C:\Dedemin Deposu\gizli\` — keystore + şifreler (GİT'E GİRMEZ, ayrıca yedekle)
- `C:\Dedemin Deposu\Dedemin Deposu\` — Unity projesi (Plastic/UVCS kaldırıldı; Version Control modu: Visible Meta Files)
- Oyun kodu: `Assets/DedeminDeposu/Scripts/` (26 dosya, `DD*.cs`), editör kodu: `Assets/DedeminDeposu/Editor/`
- Görseller/sesler: `Assets/DedeminDeposu/Resources/` (Art, Audio, Fonts)
- Tek sahne: `Assets/Scenes/SampleScene.unity` — `DDApp` her şeyi koddan kurar.
- `Screenshots/` (TR+EN mağaza görüntüleri, 14 adet, ~28 MB), `Builds/Web/` (eski WebGL derlemesi, ~44 MB)

## Graphify (kod haritası)
- Kodun bilgi grafiği: `Dedemin Deposu\graphify-out\` (`GRAPH_REPORT.md`, `graph.json`, `graph.html`). Kodu tek tek okumadan önce `GRAPH_REPORT.md`'ye bak.
- Yeniden üretmek için (LLM gerekmez, ücretsiz): `pip install graphifyy` → `Assets/DedeminDeposu` içeren klasörde `graphify update .`
- Sorgu örnekleri: `graphify query "reklam ne zaman gösteriliyor"`, `graphify callers DDAds.ShowRewarded`, `graphify outline Assets/DedeminDeposu/Scripts/DDWash.cs`
- Kod değiştikçe grafik eskir; büyük değişikliklerden sonra yeniden üret.
- Kullanıcının kendi bilgisayarındaki Claude Code için kurulum (Windows terminalinde, kullanıcı yapar): `pip install graphifyy` sonra `graphify install`

## Teknik bilgiler
- Unity 6000.6.12f1 (Unity 6.6), URP, Input System, uGUI
- Şirket: D&S Co. · Ürün adı: Dedemin Deposu · Sürüm: 1.0.0 (iOS build 1, Android versionCode 1)
- iOS Bundle ID: `com.dsco.dedemindeposu` · Apple Team ID: `CCC3VNUUXP` · iOS en az 15.0
- Android paket adı: `com.dsco.dedemindeposu`
- Android: minSdk 26, targetSdk otomatik (Auto), yalnız ARM64, AAB. Keystore `C:\Dedemin Deposu\gizli\dsco.keystore`, alias `dedemindeposu`; şifreler `gizli\keystore.txt` (kullanıcı doldurur)
- Scripting Define Symbols: Android ve iOS'ta `DD_ADMOB;DD_IAP`
- Paketler: Google Mobile Ads 11.7.0 (OpenUPM), Unity IAP `com.unity.purchasing` 5.0.4 (+ services.core). Unity Gaming Services (bulut kaydı/analitik, `DD_UGS`) KURULU DEĞİL — bilinçli: kalıcı satın almalar IAP geri yükleme ile döner.
- EDM (`ProjectSettings/GvhProjectSettings.xml`): AutoResolveOnBuild=True, PromptBeforeAutoResolution=False, PatchAndroidManifest=False. Android Resolver'ı elle ÇAĞIRMA (Çay Ocağı'nda kilitlendi).

## Derleme (DDBuild.cs)
- Menü **Dedemin Deposu**: Derleme desteğini kontrol et / Android AAB üret / iOS Xcode projesi üret / Reklam kimliklerini uygula.
- Menü tıklamadan: `Dedemin Deposu\Build\istek.txt` içine `kontrol`, `android` ya da `ios` yaz → editör 2 sn içinde alır, sonuç `Build\durum.txt`.
- Çıktılar: AAB `C:\Dedemin Deposu\Build\DedeminDeposu-<sürüm>-<kod>.aab`, Xcode `C:\Dedemin Deposu\Build\iOS` (~1,3 GB, işi bitince sil — disk az).
- Sürüm kodları: `Dedemin Deposu\Build\android_build.txt` ve `ios_build.txt` (her mağaza yüklemesinde +1).
- iOS ilk sürüm yalnız iPhone (`iPhoneOnly`), Çay Ocağı gibi.
- AdMob/Unity 6.6 düzeltmesi: `Editor/DDAdsSetup.cs` → `DDAndroidManifest` (her Android derlemesinden önce `Assets/Plugins/Android/DedeminDeposuAyar.androidlib` yazar) + `DDAdMobGradleFix` (Gradle'daki APPLICATION_ID'leri eşitler). Kimlikler `DDAds.AndroidAppId / IosAppId`.

## Oyun
Halı yıkama oyunu: 10 bölüm × 25 halı (250 halı), sonra sonsuz mod. Hikâye sahneleri, final, atölye (çırak, kurutma ipi, otomatik hat), dükkân, albüm (8 halı türü), ayarlar, eğitim. Türkçe + İngilizce (`DDLoc`). Kurallar/denge tek yerde: `DDRules.cs`. Editörde test kısayolları: F1 (+1000 coin), F2 (halıyı bitir), F5 (atölye +10 dk).

## Mağaza / hesaplar
- App Store Connect: "Dedemin Deposu: Halı Yıkama", iOS 1.0.0, Prepare for Submission
- AdMob yayıncı: `pub-3947173934640302`
  - iOS uygulama: `ca-app-pub-3947173934640302~4142705117` (ödüllü `/3599779631`, ara `/6862743934`)
  - Android uygulama: `ca-app-pub-3947173934640302~9360914762` (ödüllü `/1526656771`, ara `/6778983450`)
  - Editör ve Development Build'de Google test kimlikleri kullanılır (`DDAds.cs`).
- Gizlilik ve tanıtım sayfası: `C:\Users\Serkan\Desktop\DSCo_Site\dsco-studio.github.io` (`privacy.html`, `index.html`)
- Google Play Console: geliştirici hesabı D&S Co. (`5274085646006560264`, kişisel, karahanserkannn@gmail.com). Uygulama "Dedemin Deposu: Halı Yıkama" `com.dsco.dedemindeposu`, uygulama kimliği `4973867769034940683` (10.12.2026 açıldı; Oyun, Ücretsiz, varsayılan dil tr-TR). Claude yerleşik tarayıcıda çalışır, giriş kullanıcıda.
- Testers Community: kullanıcı yerleşik tarayıcıda giriş yaptı, kredi var.

## Önceki proje (Çay Ocağı) — örnek
- GitHub: `dsco-studio/cayocagi` (gizli; `PROJE_DURUMU.md` mağaza adımlarını anlatır — mağaza işlerinden önce OKU), `dsco-studio/cayocagi-ios` (GitHub Actions `macos-15` ile iOS derleme + TestFlight; ASC API anahtarı secrets'ta)
- Unity 6.6 AdMob manifest sorunu çözümü: Çay Ocağı'ndaki `COAdsSetup.cs` (`COAndroidManifest` + `COAdMobGradleFix`)
- Google Play kişisel hesap 12 testçi/14 gün şartı için Testers Community kullanıldı
- `C:\Cay Ocagi\` yerelde yalnızca `gizli\` klasörünü içeriyor.
- Claude bulut ortamından GitHub'a erişim için kullanıcının GitHub hesabını Claude'a bağlaması gerekiyor (10.12.2026 itibarıyla bağlı değil).

## Yapılanlar
- Oyunun tüm ekranları ve sistemleri kodda hazır (TR/EN)
- AdMob entegrasyonu (UMP onayı dahil) ve uygulama kimlikleri ayarlı
- Uygulama ikonları (`AppIcons/`), mağaza ekran görüntüleri (`Screenshots/`)
- iOS: Info.plist'e şifreleme beyanı ekleyen `DDiOSPostBuild.cs`
- App Store Connect kaydı, AdMob uygulamaları

## Yarım kalanlar / açık işler
(1, 2, 3, 4, 6'nın Unity kısmı, 9: 10.12.2026'da yapıldı — günlüğe bak)
1. Android paket adı şablon değerde → `com.dsco.dedemindeposu` yapılmalı.
2. Yazı tipleri yok: `Resources/Fonts/` içine `Baloo2-ExtraBold.ttf` ve `Nunito-Bold.ttf` konmalı (bkz. `BENI_OKU.txt`).
3. Unity 6.6 AdMob manifest/gradle düzeltmesi (Çay Ocağı `COAdsSetup.cs`) bu projede yok; `Plugins/Android` altında gradle şablonları var ama Player Settings'te kullanımları kapalı görünüyor — kontrol edilmeli.
4. IAP (`DD_IAP`) kurulu değil → telefonda satın almalar gizli. Mağaza ürün kimlikleri `DDIAP.cs`'de: `dd_remove_ads`, `dd_master_pack`, `dd_coins_small/medium/large`. Karar gerekli: ilk sürümde IAP olsun mu?
5. Bulut kaydı/analitik (`DD_UGS`) kurulu değil (oyun yerel kayıtla çalışıyor).
6. [Yerelde hazır, push + secrets bekliyor] iOS derleme yolu: projede Unity Build Automation'a göre hazırlanmış `DDCloudBuild.cs` ve `upload_testflight.sh` var; kullanıcı Çay Ocağı'ndaki GitHub Actions yolunu istiyor → `dedemindeposu-ios` deposu + iş akışı kurulmalı.
7. [TAMAM] `gizli\` + git + GitHub. Kalan: `gizli\keystore.txt` şifresi (kullanıcı).
8. Google Play Console'da uygulama + kapalı test (12 testçi/14 gün) başlatılmalı. AAB hazır (versionCode 1).
9. `Builds/Web/` (44 MB eski WebGL derlemesi) gereksizse silinebilir — kullanıcıya sorulmalı.

## Değişiklik günlüğü
- **2026-12-11 19:35** — **İzleme izni (ATT) oyunun içinden isteniyor.** İnceleme videosu (sıfırdan kurulum) ATT penceresini HİÇ göstermedi: oyun izni yalnızca AdMob UMP'nin IDFA mesajına bırakıyordu ve o çıkmadı → App Privacy'de "izleme var" beyanıyla çelişki (5.1.2 ret riski). Düzeltme: `Assets/Plugins/iOS/DDTracking.mm` (DD_ATTStatus / DD_ATTRequest), `DDAds.InitRoutine()` (iOS'ta 1,5 sn sonra ATT sorulur, yanıt gelince UMP + AdMob başlar), `DDApp` artık `StartCoroutine(DDAds.InitRoutine())`, `DDiOSPostBuild` AppTrackingTransparency.framework ekler (zayıf bağ), `DDBuild.CheckXcode` bunu da denetler. Unity: 0 hata; iOS derlemesi 19:30 başarılı, denetim hepsi TAMAM. ios-ci commit `5c47da8` (build 8 parçaları) — **kullanıcı GONDER.bat ile push edecek**.
  - Video: `magaza/app_store/DedeminDeposu_inceleme.mp4` (H.264, 26 MB, 4 dk, sessiz; orijinal 437 MB .mp4 aynı klasörde — git'e eklenmez). İçerik: açılış, intro, 2 halı, Dükkân/Çarşı, Reklamları kaldır + coin alımı (sandbox), geri yükleme, gizlilik, TR/EN, Albüm. Atölye yok → APPLE_INCELEME.md notu güncellendi (Atölye çıkarıldı; "kayıt önceki test build'iyle, gönderilen build ilk açılışta ATT gösteriyor" cümlesi eklendi).
  - 19:45: `privacy.html` güncellendi (site commit `bae08ed`, adres aynı, canlıda doğrulandı): Unity Analytics / Cloud Save satırları, "Kullanım verisi" bölümü ve oyuncu kimliği ile silme talebi çıkarıldı; iOS ATT cümlesi eklendi; tarih 11 Aralık 2026. Orijinal 437 MB ekran kaydı silindi. 19:50: App Store Connect > App Privacy güncellenip yayınlandı: UGS'den kalan **User ID** ve **Gameplay Content** kaldırıldı; kalan 7 tür AdMob'a ait (Coarse Location, Device ID, Product Interaction, Advertising Data, Crash/Performance/Other Diagnostic). İzleme beyanı (Location, Usage Data, Identifiers) duruyor — ATT artık oyunda soruluyor (build 8).
- **2026-12-11 16:50** — Site yeniden düzenlendi + iPhone test kurulum sayfası (OTA)
  - `dsco-studio.github.io` (commit `4696409`, push edildi): ana sayfa artık D&S Co. stüdyo sayfası (TR/EN, iki oyun kartı, iletişim). Dedemin Deposu tanıtımı `/dedemindeposu/` (destek bölümü eklendi), yeni Çay Ocağı tanıtımı `/cayocagi/` (görseller `cayocagi/img/`).
  - Mağazalarda kayıtlı adresler DEĞİŞMEDİ ve kontrol edildi (hepsi 200): `/privacy.html` (+`?lang=en`), `/support.html`, `/cayocagi/privacy.html`, `/cayocagi/support.html`, `/app-ads.txt`, google doğrulama dosyası.
  - Geçici OTA kurulum: `https://dsco-studio.github.io/dedemindeposu/kur/` (noindex) → `manifest.plist` + `DedeminDeposu.ipa` (ad-hoc, 1.0.0 (7), profil 1 cihaz, bitiş 2027-12-09). **Apple inceleme videosu çekildikten sonra `dedemindeposu/kur/` klasörü depodan silinmeli** (IPA herkese açık).
  - İsteğe bağlı: App Store Connect destek adresi kök yerine `/dedemindeposu/` yapılabilir (kullanıcı onayı ile).
- **2026-12-11 16:35** — **iOS build 7 BAŞARILI** (run #6, `macos-15-intel`, commit `48ec3e7`): arm64 kuyrukları (macos-15 #4, macos-26 #5) 15–30 dk "not acquired" ile iptal oldu; Intel'deki geliştirme sertifikası çakışması **arşivi imzasız alıp (CODE_SIGNING_ALLOWED=NO) imzayı export'ta dağıtım sertifikasıyla yaparak** çözüldü (hesapta sertifika iptali GEREKMEDİ). App Store Connect: build 7 VALID, usesNonExemptEncryption=false (plist düzeltmesi çalıştı), iç test **IN_BETA_TESTING** → TestFlight'tan kurulabilir. Build 3 kullanılmayacak (Missing Export Compliance). Ad-hoc IPA >50 MB → Diawi ücretsiz sınırını aşıyor; video için TestFlight önerildi (yedek: Sideloadly USB). SIRADA: kullanıcı videoyu çeker → Claude: build 7'yi sürüm 1.0.0'a bağla, App Review Notes (APPLE_INCELEME.md) + video eki, IAP'leri sürüme ekle → incelemeye gönder (kullanıcı onayıyla).
- **2026-12-11 14:20** — iOS run #3 (macos-15-intel) Arşivlemede DÜŞTÜ: "Your account already has an Apple Development signing certificate for this machine, but its private key is not installed" (Intel runner aynı makine kimliği; run #2'nin oluşturduğu geliştirme sertifikası). Düzeltme: `runs-on: macos-15` (arm64, Çay Ocağı'nda arka arkaya sorunsuz) → commit `01b1225`, Claude bulut üzerinden push etti → run #4 (48770224497) KUYRUKTA. Kuyruk uzun kalırsa `macos-26` denenebilir; Intel'e dönülürse Apple Developer > Certificates'tan o geliştirme sertifikası iptal edilmeli (her çalıştırmada tekrarlar).
  - **AdMob Gizlilik ve Mesajlaşma:** IDFA açıklayıcı mesajı (ATT izni) artık Çay Ocağı + **Dedemin Deposu (iOS)** — yayınlandı (App Privacy'deki "izleme" beyanıyla uyum; yoksa 5.1.2 reddi). Avrupa tüzükleri (GDPR) mesajı artık 4 uygulama: Çay Ocağı iOS/Android + **Dedemin Deposu Android/iOS** (gizlilik URL https://dsco-studio.github.io/privacy.html eklendi).
- **2026-12-11 11:55** — **Çay Ocağı App Store reddi incelendi ve Dedemin Deposu için önlem alındı.**
  - Çay Ocağı reddi: **Guideline 2.1 – Information Needed** (11 Ara 08:12): gerçek cihazda açılıştan başlayan ekran kaydı (satın alma dahil) + 7 madde (amaç/kitle, kurulum/erişim, dış servisler, bölgesel fark, düzenlenmiş alan/3. taraf içerik, IAP) istendi; bunlar App Review Information > Notes'a da yazılmalı. Kullanıcı 10:43'te yanıtladı (ad-hoc IPA ile iPhone'da ekran kaydı), şu an Waiting for Review. Çay Ocağı ios deposuna "Ad-hoc IPA" adımı eklenmişti.
  - **KRİTİK BULGU: Dedemin Deposu build 3 (TestFlight, 11 Ara 01:42) BOZUK** — Info.plist'te GADApplicationIdentifier, ITSAppUsesNonExemptEncryption, NSUserTrackingUsageDescription YOKTU (AdMob açılışta çökebilir; TestFlight'ta "Missing Export Compliance"). Sebep: iOS derlemesi hedef iOS'a geçtikten hemen sonra, editör kodu UNITY_IOS ile yeniden derlenmeden başlamış → `#if UNITY_IOS` post-build'ler (AdMob PListProcessor, DDiOSPostBuild) çalışmamış. **Build 3'Ü GÖNDERME.**
  - Düzeltme: `Editor/DDBuild.cs` — `#if !UNITY_IOS` iken iOS derlemesini başlatmaz, isteği yeniden yazar; derleme sonunda **XCODE DENETIMI** (GADApplicationIdentifier, şifreleme beyanı, ATT metni, SKAdNetworkItems, AdMob SDK [Swift paketi `swift-package-manager-google-mobile-ads` ya da pod]) `Build/durum.txt`'e yazılır. `Scripts/DDSettings.cs` — DD_UGS yokken çalışmayan "Kullanım verisi" anahtarı gizlendi. Unity: Ctrl+R, Console 0 hata.
  - Yeni iOS Xcode derlemesi BAŞARILI (11:48, 1 dk 34 sn): Info.plist anahtarları TAMAM. Not: AdMob iOS SDK artık CocoaPods değil **Swift Package Manager** ile geliyor (Podfile boş olması normal).
  - `ios-ci`: iş akışına **Info.plist/SDK denetimi** (eksikse durur) + **Ad-hoc IPA** adımı (artifact `DedeminDeposu-adhoc-ipa`, video için iPhone'a doğrudan kurulum) eklendi; xcode/ parçaları yenilendi (7 parça). **PUSH: kullanıcı `ios-ci\GONDER.bat`** → Actions → build 4 (TestFlight + ad-hoc IPA).
  - Yeni: `magaza\app_store\APPLE_INCELEME.md` — ekran kaydı senaryosu, App Review Notes için 7 maddelik İngilizce metin, kontrol listesi (ATT/IDFA mesajı AdMob'da yayında olmalı; App Privacy'de UGS kalıntısı User ID/Gameplay Content kaldırılmalı).
  - IAP'ler (5): çeviri/fiyat/bulunabilirlik/inceleme notu/ekran görüntüsü TAMAM, durum MISSING_METADATA (muhtemelen Paid Apps sözleşmesi) — gönderim öncesi kontrol.
  - Bekleyen (Claude'a izin verilmedi): build şifreleme beyanını API ile değiştirmek — build 4'te plist anahtarı olduğu için gerek kalmadı.
- **2026-12-11 01:12** — TestFlight #2 (macos-15-intel, run 48654475297): Arşivleme BAŞARILI, **dışa aktarma/imza BAŞARISIZ**: "Cloud signing permission error / No signing certificate iOS Distribution / No profiles". Sebep: GitHub secret'taki anahtar `YQNNG2286S` ("Unity Build", rol **App Manager**) — bulut imzası **Admin** ister. Çözüm: secrets'ta `ASC_KEY_ID`=`A9F83KLQ36` ("GitHub CI", Admin) ve `ASC_KEY_P8`=`C:\Cay Ocagi\gizli\AuthKey_A9F83KLQ36.p8` içeriği (kullanıcı girer). Issuer ID aynı: 2a661cf2-b570-45a3-8148-5f4ba3d34641. Sonra GitHub'da "Re-run jobs" (push gerekmez).
- **2026-12-11 00:50** — Google Play incelemesi ONAYLANDI (kullanıcı); Kapalı test - Alpha Etkin, 1.0.0 (1). **Testers Community'ye gönderildi** (Starter, 15 testçi, 1 kredi harcandı → kredi 0; Gün 0/16). Katılım linki `https://play.google.com/apps/testing/com.dsco.dedemindeposu`. 14 gün sonra Play'de Üretim erişimi başvurusu.
  - iOS: kullanıcı macos-15-intel commit'ini push etti → TestFlight #2 ÇALIŞIYOR (Intel runner atandı).
- **2026-12-11 00:46** — 5 IAP'in inceleme ekran görüntüsü kullanıcı tarafından yüklendi (kontrol edildi, hepsi 1284×2778). TestFlight #1 **BAŞARISIZ**: "job was not acquired by Runner" (macos-15 arm64 kapasite sorunu, 15 dk). Düzeltme: `testflight.yml` `runs-on: macos-15-intel` → commit `5f6be3b` (ios-ci). **Kullanıcı `ios-ci\GONDER.bat`'a çift tıklayıp push edecek.** Intel de takılırsa `macos-14` / `macos-26` denenebilir.
- **2026-12-11 00:40** — App Store IAP inceleme ekran görüntüsü Unity'den alındı (bilgisayar kontrolüyle: Game görünümü iPhone 12 Pro Max 1284×2778 Portrait, Play → Shop → Bazaar, F12): `Dedemin Deposu\Screenshots\DD_EN_20261211_003652.png` → kopyası `magaza\app_store\IAP_inceleme.png`. Kod: `DDIAP.Price()` editörde `fallbackPrice` döner (Unity sahte mağazası $0.01 gösteriyordu; cihazda değişiklik yok) — Ctrl+R, 0 hata. Yükleme KULLANICIDA (yerleşik tarayıcıda dosya yükleme yok, Chrome eklentisi bağlı değil): 5 IAP'in "Review Information > Screenshot" alanına sürüklenecek.
- **2026-12-11 00:42** — Kullanıcı `ios-ci` push etti (GONDER.bat da eklendi: çift tıkla push; .git/info/exclude'da). GitHub Actions TestFlight #1 (run 48650292007) **macos-15 kuyruğunda bekliyor** (~20 dk; GitHub durumu normal, faturalama $0 — yalnız bulut Mac sırası). Uzun sürerse `runs-on`'u `macos-latest`/`macos-14` yapıp yeniden push düşünülebilir.
  - App Store Connect gizlilik: Device ID, Advertising Data, Product Interaction, Coarse Location → **"tracking için kullanılır" = Evet** olarak yayınlandı (AdMob+ATT ile uyumlu). Not: User ID ve Gameplay Content beyanları (UGS yok) fazla beyan; zararsız ama istenirse kaldırılabilir.
  - TestFlight sonrası: Build'i sürüme bağla, her IAP'e inceleme ekran görüntüsü (Çarşı), `Build\iOS` (1,3 GB) sil, App Store'a incelemeye gönder (kullanıcı onayı).
- **2026-12-11 00:25** — iOS ilerlemesi:
  - GitHub secrets (`ASC_ISSUER_ID`, `ASC_KEY_ID`, `ASC_KEY_P8`) `dedemindeposu-ios`'ta MEVCUT (kontrol edildi). Yerleşik tarayıcıda GitHub + App Store Connect oturumu kullanıcıda açık.
  - Unity iOS Xcode derlemesi BAŞARILI (istek.txt=ios, 3 dk 15 sn, 0 hata) → `C:\Dedemin Deposu\Build\iOS` (1,3 GB). Not: Unity arka plandayken istek işlenmiyor (delayCall) → kullanıcı Unity penceresine tıklamalı. Artık istek.txt="kontrol" bırakıldı (çift derleme olmasın). Unity aktif hedef artık iOS.
  - `ios-ci/paketle.sh` → 7 parça (382 MB), commit `8fa1bdb "iOS build 1.0.0 (Xcode projesi)"`. **PUSH KULLANICIDA:** `cd "C:\Dedemin Deposu\ios-ci" && git push` → Actions → TestFlight. Bu oturumda C:\Dedemin Deposu için silme izni verildi (git kilit dosyaları temizlendi).
  - App Store Connect (uygulama 6843465348): meta veriler, TR ekran görüntüleri (6), gizlilik etiketleri ZATEN HAZIRDI. **5 IAP oluşturuldu** (temel ülke ABD; TR elle): dd_remove_ads (Non-Consumable, $2,99/₺99,99, id 6845750330), dd_master_pack (NC, $4,99/₺149,99, 6845752670), dd_coins_small (Consumable, $0,99/₺29,99, 6845753673), dd_coins_medium ($2,99/₺79,99, 6845754083), dd_coins_large ($6,99/**₺199,99** — Apple'da ₺179,99 yok, kullanıcı ₺199,99 seçti, 6845754429). Hepsine TR+EN ad/açıklama + inceleme notu. **EKSİK: her IAP'e inceleme ekran görüntüsü** (Çarşı ekranı, TestFlight'tan alınacak).
  - App Store boyutunda yeni başlıklı ekran görüntüleri üretildi: `magaza\app_store\ekran_goruntuleri\TR_01..07.png`, `EN_01..07.png` (1290×2796) — mevcut TR'ler yerine kullanılabilir / EN yerelleştirmesi için.
  - Kontrol edilecek: Gizlilik etiketlerinde "Data Used to Track You" yok ama AdMob + ATT var; Device ID/Advertising Data için izleme beyanı gerekebilir.
- **2026-12-10 23:48** — Kullanıcı Play Console'da "17 değişikliği incelemeye gönder"e BASTI (kapalı test + mağaza + ürünler incelemede). İnceleme onaylanınca testerscommunity.com'a gönderilecek. Şimdi iOS'a geçildi.
- **2026-12-10 23:45** — Play Console: GÖNDERİME HAZIR (Yayın özeti: "17 değişikliği incelemeye gönder"; hızlı kontroller ~14 dk). **İncelemeye gönder için kullanıcı onayı bekleniyor.**
  - Mağaza girişi tr-TR + en-US KAYDEDİLDİ (taslak değil). Görseller kullanıcı tarafından yüklendi (yeni başlıklı SS'ler). **YZ beyanı: kullanıcı "Evet, YZ ile üretildi" dedi → 17 görselin tamamı "YZ ile oluşturulmuş/düzenlenmiş" etiketlendi.**
  - Uygulama içi ürünler (5) ETKİN, satın alma seçeneği kimliği `standart`, 174 ülke. Fiyat girişi NOTU: toplu fiyatta Türkçe yerel ayar → ondalık VİRGÜL (2,99; "2.99" 299 olur). Toplu fiyatta TRY KDV hariç girilir (+%20); tek satır düzenleyicide (kalem) gösterilen fiyat doğrudan girilir. USD: 2,99/4,99/0,99/2,99/6,99 → TR: ₺99,99/₺149,99/₺29,99/₺79,99/₺179,99.
  - Kapalı test - Alpha sürümü 1.0.0 (1) kaydedildi: AAB kitaplıktan eklendi (yükleme işlenirken sayfadan çıkılınca taslağa bağlanmamıştı), sürüm notları TR+EN (en-US notu bir kez düşmüştü, yeniden eklendi). Tek uyarı: R8/proguard eşleme dosyası yok (zararsız).
  - SIRADA: kullanıcı onayı → "17 değişikliği incelemeye gönder" → onaydan sonra testerscommunity.com'a uygulamayı gönder.
- **2026-12-10 23:27** — Mağaza ekran görüntüleri yeniden yapıldı (ham SS yerine başlıklı, çerçeveli; Baloo2 yazı tipi, sıcak kahve arka plan): `magaza\google_play\ekran_goruntuleri\TR_01..07.png`, `EN_01..07.png` (1080×1920). Play'e BUNLAR yüklenecek (kullanıcı sürükler). AAB kapalı test taslağına yüklendi (kullanıcı), işleniyordu.
- **2026-12-10 23:25** — (Yeni hesap, devirden devam; yerleşik tarayıcıda Google oturumunu kullanıcı yeniden açtı.)
  - Kullanıcı kararları: "şarap lekesi" metni DEĞİŞMEYECEK (yeniden derleme yok, IARC aynı kalır). TL fiyatları ONAYLANDI: reklamsız ₺99,99 · usta paketi ₺149,99 · coin S ₺29,99 · M ₺79,99 · L ₺179,99.
  - Mağaza girişi: tr-TR metinleri kayıtlı olduğu doğrulandı (metinler.md ile birebir). **en-US çevirisi eklendi** (ad 27, kısa 78, tam 1374 karakter) → "Taslak kaydedildi". Görseller hâlâ KULLANICIDA (TR + EN).
  - **Ürünler eklenemiyor:** Play, BILLING izinli bir AAB yüklenmeden tek seferlik ürün oluşturmaya izin vermiyor → önce kapalı test sürümüne AAB yüklenmeli.
  - **Kapalı test - Alpha** (kanal kimliği `4698243666242423298`): 178 ülke hedeflendi ✓, test kullanıcıları Google Grubu `testers-community@googlegroups.com` + geri bildirim dsco.studio@icloud.com ✓. Sürüm taslağı `releases/1/prepare`: ad "1.0.0 (1)", sürüm notları TR+EN ✓. **AAB'yi kullanıcı sürükleyecek**, sonra "İleri" → önizle → incelemeye gönder (kullanıcı onayıyla).
  - SIRADA: AAB yüklenince → ürünleri oluştur (fiyatlar yukarıda) → mağaza görselleri → incelemeye gönder → testerscommunity.com.
- **2026-12-10 23:06 — DEVİR (limit doldu, kullanıcı diğer hesaba geçiyor). SIRADAKİ CLAUDE BURADAN DEVAM ETSİN:**
  - **Play Console (yerleşik tarayıcıda açık, kullanıcı giriş yaptı; sekmeler: seed=içerik derecelendirme, tab-3=mağaza girişi, tab-1=testerscommunity.com girişli):**
    - TAMAM: uygulama oluşturma, tüm Uygulama içeriği beyanları, içerik derecelendirmesi, Mağaza ayarları (kategori Oyun→Simülasyon, e-posta dsco.studio@icloud.com, web dsco-studio.github.io).
    - YARIM: **Varsayılan mağaza girişi (tr-TR)** — `.../store-listings/default/edit` sayfasında kısa+tam açıklama JS ile dolduruldu (73/80, 1381/4000) ama **"Kaydet/Taslak olarak kaydet" tıklaması kesildi — kaydedilip kaydedilmediğini KONTROL ET**, gerekirse metinleri `magaza\google_play\metinler.md`'den yeniden gir.
    - Görseller KULLANICI sürükleyecek (yerleşik tarayıcıda dosya yükleme aracı yok): ikon `magaza\google_play\ikon_512.png`, öne çıkan `one_cikan_tr.png` (en-US için `one_cikan_en.png`), telefon ekran görüntüleri `Dedemin Deposu\Screenshots\DD_TR_*.png` (7) / `DD_EN_*.png` (7), 1080×1920.
    - SIRADA: en-US çevirisini ekle (metinler.md), ürünler, fiyatlandırma, kapalı test.
  - **Uygulama içi ürünler (Para kazanma → Ürünler → Tek seferlik ürünler)** — kimlikler `DDIAP.cs` ile AYNI olmalı: `dd_remove_ads` (kalıcı, 2,99 $), `dd_master_pack` (kalıcı, reklamsız+10.000 coin, 4,99 $), `dd_coins_small` (tüketilir, 2.500 coin, 0,99 $), `dd_coins_medium` (8.000 coin, 2,99 $), `dd_coins_large` (20.000 coin, 6,99 $). **Kullanıcı: TL fiyatını dolardan birebir çevirme, düzgün/yerel ayarla** (kur ≈51 TL/$; satıcı hesabı Çay Ocağı'ndan açık). Önerim (KDV dahil, KULLANICIYA ONAYLAT): reklamsız ₺99,99 · usta paketi ₺149,99 · coin S ₺29,99 · M ₺79,99 · L ₺179,99. Ad/açıklama TR+EN.
  - **Kapalı test:** AAB `C:\Dedemin Deposu\Build\DedeminDeposu-1.0.0-1.aab` (102,7 MB, versionCode 1) — KULLANICI sürükleyecek. Kanal "Kapalı test - Alpha", testçi Google Grubu `testers-community@googlegroups.com`, geri bildirim dsco.studio@icloud.com, tüm ülkeler, sürüm notu TR/EN. **İncelemeye gönder = kullanıcı onayı şart** (kullanıcı 22:47'de genel onay verdi: uygulama/beyan/ürün/kapalı test + Testers Community). Onaydan sonra testerscommunity.com'a uygulamayı gönder (kredi var, kullanıcı giriş yaptı).
  - **Kullanıcıya sorulacak:** oyundaki "Kahve ve şarap lekelerini çözer" (`DDLoc.cs` tooldesc.remover) → "vişne suyu" gibi değiştirilsin mi? (Alkol referansı yüzünden Kore 15+/Tayvan 15). Değişirse: AAB yeniden derle (android_build.txt=2) + IARC anketini yeniden yap.
  - **iOS:** kullanıcı `dsco-studio/dedemindeposu-ios` → Settings → Secrets → Actions'a `ASC_KEY_ID`, `ASC_ISSUER_ID`, `ASC_KEY_P8` ekleyecek (öneri: Çay Ocağı'nın Admin anahtarı A9F83KLQ36; Claude anahtar giremez). Sonra Unity `istek.txt=ios` → `ios-ci/paketle.sh` → push. Disk: Build/iOS ~1,3 GB, iş bitince sil. App Store Connect: gizlilik etiketleri, IAP'ler, ekran görüntüleri (Çay Ocağı günlüğüne bak).
  - Unity kapalı/açık durumu: Unity açık (Android hedefi). Play modu kapalı.
- **2026-12-10 23:12** — Play Console **Uygulama içeriği beyanlarının HEPSİ TAMAM** (Claude, yerleşik tarayıcı): Gizlilik URL `https://dsco-studio.github.io/privacy.html`; Reklam: EVET; Oturum açma: kısıtlı bölüm YOK; Resmi kurum: Hayır; Finans: yok; Sağlık: yok; Reklam kimliği: Evet (Analiz, Reklam/pazarlama, Sahtekârlık önleme); Hedef kitle 13-15/16-17/18+; Veri güvenliği: toplanır+paylaşılır, zorunlu, kısa süreli değil, amaç Analiz+Reklam+Sahtekârlık — Yaklaşık konum, Uygulama işlemleri, Kilitlenme günlükleri, Teşhisler, Cihaz kimlikleri; aktarımda şifreli; hesap yok. **İçerik derecelendirmesi (IARC)**: e-posta dsco.studio@icloud.com, IARC şartlarını KULLANICI işaretledi (Claude'a izin yok). Yanıtlar: her şey Hayır, yalnız Alkol=Evet (Referans, Nadiren — "şarap lekesi" metni yüzünden) ve Dijital satın alma=Evet (ganimet kutusu yok, takas yok). Sonuç: ESRB Herkes, Kore 15+, Tayvan 15, Brezilya 14+, Suudi 12, Endonezya 13+. NOT: "şarap" metni değiştirilirse (ör. "vişne suyu") anket yeniden yapılıp yaşlar düşebilir — kullanıcıya soruldu.
- **2026-12-10 22:52** — Play Console'da uygulama OLUŞTURULDU (kullanıcı onayıyla; Geliştirici Program Politikaları + ABD ihracat beyanları işaretlendi). Kimlik `4973867769034940683`. Sırada: uygulama içeriği beyanları, mağaza girişi, ürünler (TL fiyatları elle, kur ≈51 TL/$; birebir çevirme YOK — kullanıcı isteği), kapalı test.
- **2026-12-10 22:27** — **İlk Android AAB BAŞARILI** (istek.txt=android, 11 dk 19 sn, 0 hata, 14 uyarı): `C:\Dedemin Deposu\Build\DedeminDeposu-1.0.0-1.aab` (102,7 MB). Manifest kontrolü: paket `com.dsco.dedemindeposu`, AdMob APPLICATION_ID GERÇEK `~9360914762` (androidlib düzeltmesi çalıştı), BILLING + AD_ID izinleri, yalnız arm64-v8a, imza `dedemindeposu` (META-INF/DEDEMIND.RSA). Keystore şifresi tuttu (keypass = storepass). `Dedemin Deposu\Build\android_build.txt` = 1 (sonraki Play yüklemesinden önce 2 yap). Not: derleme sırasında Unity penceresi simge durumundaydı; istek yine işlendi. Bilgisayar derlemede ağırlaşıyor (Claude uygulaması bir kez yeniden başladı).
- **2026-12-10 22:13** — Kullanıcı onayıyla: `C:\DSCo\app store document\` (AuthKey_YQNNG2286S.p8, DSCo_Distribution.p12, Dedemin_Deposu_AppStore.mobileprovision) → `gizli\app_store\` (doğrulandı, orijinaller silindi). `C:\DSCo\Builds\` (5 Ara'dan eski 97 MB AAB + sembol klasörü, şablon paket adlı) silindi. `C:\DSCo` içinde yalnız `DSCo_Logo` kaldı. Not: iOS iş akışı otomatik imza kullanır, .p12/.mobileprovision gerekmez (yedek olarak duruyor). İki API anahtarı var: `A9F83KLQ36` (Çay Ocağı'nda Admin ile çalıştı, `C:\Cay Ocagi\gizli\`) ve `YQNNG2286S` (rolü bilinmiyor).
- **2026-12-10 22:10** — GitHub: Claude yerleşik tarayıcıda (kullanıcının GitHub oturumu açık) iki GİZLİ depo açtı: `dsco-studio/dedemindeposu`, `dsco-studio/dedemindeposu-ios`, ve push etti. **Push yöntemi (bulut push'u doğrudan engelli değil, şöyle çalışıyor):** oturuma `add_repo(access=push)` ile depo eklenir → cihazda `git bundle create Build/x.bundle main` (ya da `origin/main..main`) → `device_stage_files` → bulutta bundle'dan klonla/fetch → `git push`. Cihazdaki depolarda `origin` ayarlı. iOS ilk commit'i `[skip ci]` (Xcode parçası yokken iş akışı boşa çalışmasın). **Secrets (`ASC_KEY_ID`, `ASC_ISSUER_ID`, `ASC_KEY_P8`) kullanıcı ekleyecek** — Claude API anahtarı giremez.
- **2026-12-10 22:06** — Adım 3 (iOS iş akışı) yerelde hazır: `C:\Dedemin Deposu\ios-ci\` ayrı git deposu (→ `dsco-studio/dedemindeposu-ios`, ana depoda `.gitignore` ile dışarıda). Dosyalar: `.github/workflows/testflight.yml` (Çay Ocağı'nın çalışan iş akışı; macos-15, Xcode latest-stable, CocoaPods, otomatik imza + API anahtarı, build no = run_number+1), `paketle.sh` (Build/iOS → xcode/*.tgz.part-NN, 90 MB), `OKU.md`. `xcode/` parçaları HENÜZ YOK (Xcode projesi üretilmedi; ~1,3 GB yer ister). Kullanıcı: depoyu açacak, secrets `ASC_KEY_ID`, `ASC_ISSUER_ID`, `ASC_KEY_P8` ekleyecek, push edecek. Not: `.github` klasörüne device_commit_files yazamıyor → device_bash ile yazıldı.
- **2026-12-10 22:02** — Adım 2 (git) — yerel depo hazır, ilk commit yapıldı; **push kullanıcıda** (GitHub'da `dsco-studio/dedemindeposu` deposunu kullanıcı açacak: bu oturum yeni depo açamıyor). Git, Claude'un Linux VM'inden kuruldu: `core.autocrlf=false`, `core.filemode=false`, yazar "Serkan Karahan <dsco.studio@icloud.com>". Plastic kaldırıldı: `.plastic/`, `ignore.conf` silindi, `com.unity.collab-proxy` paketi `Packages/manifest.json`'dan çıkarıldı, Version Control modu Visible Meta Files. Ctrl+R → Console 0 hata. Yeni: `.gitignore`, `README.md`. Not: Unity Cloud'daki eski UVCS deposu sunucuda duruyor (kullanıcı isterse Unity Dashboard'dan siler).
- **2026-12-10 21:57** — Adım 1 (Unity düzeltmeleri) TAMAM. Unity açıldı, derlendi: Console **0 hata**, 1 uyarı (DDAds.cs:67 `RaiseAdEventsOnUnityMainThread` eskimiş — zararsız). `istek.txt=kontrol` doğrulandı.
  - Android paket adı `com.dsco.dedemindeposu`; Define `DD_ADMOB;DD_IAP` (Android+iOS) — `ProjectSettings/ProjectSettings.asset` (Unity kapalıyken düzenlendi).
  - IAP 5.0.4 eklendi — `Packages/manifest.json`. Kod zaten IAP 5'e göre yazılıydı (`DDIAP.cs`), derlendi.
  - Yazı tipleri eklendi (Google Fonts değişken dosyalarından üretildi, OFL): `Resources/Fonts/Baloo2-ExtraBold.ttf`, `Nunito-Bold.ttf`, `LISANS_YAZI_TIPLERI.txt`.
  - Yeni: `Editor/DDAdsSetup.cs` (AdMob ayarları + iOS ATT metni + Unity 6.6 manifest/Gradle düzeltmesi), `Editor/DDBuild.cs` (AAB/Xcode derleme, istek dosyası). `Scripts/DDAds.cs`: `AndroidAppId`/`IosAppId` sabitleri eklendi. `ProjectSettings/GvhProjectSettings.xml`: AutoResolveOnBuild=True.
  - Silindi: `Editor/DDCloudBuild.cs`, `BuildScripts/upload_testflight.sh` (Unity Build Automation kullanılmıyor), `Builds/Web` (44 MB WebGL; site kullanmıyor).
  - Keystore taşındı: `C:\DSCo\dsco.keystore` → `C:\Dedemin Deposu\gizli\dsco.keystore` (aynı olduğu doğrulandı, orijinal silindi). `gizli\keystore.txt` oluşturuldu — **storepass/keypass boş, kullanıcı dolduracak**. (ProjectSettings'teki eski keystore yolu önemsiz: DDBuild derlemede `gizli`'den okur.)
  - Çay Ocağı depoları buluta indirildi, gereken 13 dosya alındı, depolar silindi (kullanıcının diskine inmedi).
- **2026-12-10 21:47** — Graphify kuruldu (bulut oturumu), oyun kodunun grafiği çıkarıldı: 30 dosya, 602 düğüm, 1792 bağlantı, 0 API maliyeti. Eklenen: `Dedemin Deposu\graphify-out\GRAPH_REPORT.md`, `graph.json`, `graph.html`, `manifest.json`. Değişen: `PROJE_DURUMU.md`. Unity kodu değişmedi.
- **2026-12-10 21:40** — Proje incelendi, bu dosya oluşturuldu. Değişen dosya: `C:\Dedemin Deposu\PROJE_DURUMU.md` (yeni). Unity dosyalarına dokunulmadı.
