# Dedemin Deposu — App Store incelemesine hazırlık (Çay Ocağı 2.1 reddinden ders)

Çay Ocağı 11 Ara 2026'da **Guideline 2.1 – Information Needed** ile döndü: Apple gerçek cihazda ekran kaydı + 7 maddelik bilgi
istedi ve bunların **App Review Information > Notes** alanına da yazılmasını söyledi. Dedemin Deposu'nda bunları BAŞTAN veriyoruz.

## 1) Gönderimden önce yapılacaklar (sıra önemli)
1. Build 4'ü (Info.plist düzeltilmiş) TestFlight'a al; App Store Connect'te build'i sürüm 1.0.0'a bağla.
2. GitHub Actions artifact'ı **DedeminDeposu-adhoc-ipa** indir → iPhone'a kur (Çay Ocağı'ndaki gibi; iPhone UDID'i Apple Developer > Devices'ta kayıtlı).
3. iPhone'da **Ayarlar > Geliştirici > Sandbox Hesabı** (ya da App Store > Sandbox) ile giriş — satın alma ücretsiz test edilir.
4. Ekran kaydını aşağıdaki senaryoyla çek (iOS en güncel sürüm, Kontrol Merkezi > Ekran Kaydı). 2–4 dk yeterli.
5. Videoyu **App Review Information > Attachment**'a ekle, aşağıdaki notu **Notes**'a yapıştır, sonra incelemeye gönder.

## 2) Ekran kaydı senaryosu (sırayla)
1. Uygulama ikonuna dokunarak **uygulamayı başlat** (kayıt açılıştan başlamalı).
2. Reklam izni / izleme izni (ATT) penceresi çıkarsa göster ve yanıtla.
3. İlk açılışta hikâye girişi (birkaç sayfa geç), ana ekran.
4. **Oyna** → bir halıyı baştan sona temizle (toz, çamur, leke; birkaç farklı alet), "Halı bitti" ekranı, coin ödülü.
5. Ödüllü reklam: "Reklam izle: 2 kat ödül" (isteğe bağlı) — bir kez izle, ödülün geldiğini göster.
6. **Dükkân** (alet geliştirme) ve **Çarşı** sekmesi: 5 satın alma ürünü görünür.
7. **Satın alma**: "Reklamları kaldır" (sandbox) satın al → onay → reklamsız durum. İstersen bir coin paketi de al (coin sayacı artar).
8. **Ayarlar** → **Satın almaları geri yükle** → "Satın almalar geri yüklendi." uyarısı. Gizlilik politikası düğmesi, dil (TR/EN).
9. **Atölye** ve **Albüm** ekranlarını kısaca göster.
10. Ana sayfaya dön, bitir.

## 3) App Review Notes / yanıt metni (İngilizce — Notes alanına yapıştır)
```
1. Screen recording: attached (recorded on a physical iPhone running the latest iOS). It starts with launching the app and shows the story intro, cleaning two complete rugs, the reward screen, the Shop and Bazaar, in-app purchases made with a sandbox account ("Remove Ads" and a coin pack), Settings with "Restore purchases" and the privacy policy, the language switch (Turkish/English) and the Album. The recording was made with the previous test build; the submitted build additionally shows the App Tracking Transparency prompt at first launch, right after the Unity splash screen. Everything else is identical.

2. Purpose and audience: Dedemin Deposu ("Grandpa's Depot") is a relaxing, offline rug-washing game for a general audience. The player inherits their grandfather's rug shop and cleans 250 muddy rugs (dust, mud and stains) with their finger and simple tools, following a short story to find the most precious rug at the bottom of the pile. It offers a calm, satisfying cleaning experience with a light story, tool upgrades in the Shop and an album of rug types.

3. Setup and access: No account, login or setup is required. Launch the app, skip or read the short intro, then tap "Oyna" (Play) to start the next rug. Swipe on the rug to clean it; tools are at the bottom. The language can be switched between Turkish and English in Settings ("Ayarlar" > "Dil"/Language). The Shop ("Dükkân") has tool upgrades and the "Çarşı" (Bazaar) tab with the in-app purchases. Restore purchases: Settings > "Restore purchases".

4. External services: Google AdMob (Google Mobile Ads SDK) for optional rewarded ads and interstitial ads (interstitials only after the first chapter, at most once every few rugs), with Google UMP for consent; the app asks for Apple App Tracking Transparency permission at first launch, before any ad is requested; Apple StoreKit for in-app purchases. Progress is stored only on the device. No login, account, server, data provider, other payment processor or AI services are used.

5. Regional differences: The app works identically in all regions. The only difference is the ad consent message shown in the EEA/UK/Switzerland as required by law.

6. Regulated industry / third-party material: Not a regulated industry. All artwork, music and story content are original and owned by the developer (D&S Co.). The only third-party content is the ads served by Google AdMob.

7. In-App Purchases (all optional; the full game can be played without paying):
- Remove Ads (dd_remove_ads, non-consumable): permanently removes interstitial ads. Optional rewarded ads stay available.
- Master Bundle (dd_master_pack, non-consumable): removes interstitial ads and gives 10,000 in-game coins once.
- Pouch of Coins / Chest of Coins / Grandpa's Treasure (dd_coins_small / dd_coins_medium / dd_coins_large, consumable): 2,500 / 8,000 / 20,000 in-game coins used for tool upgrades.
Purchases are made in Shop > "Çarşı" (Bazaar) and non-consumables can be restored in Settings > "Restore purchases".
```

## 4) Diğer kontrol listesi (ret sebebi olabilecekler)
- [ ] Info.plist: GADApplicationIdentifier, ITSAppUsesNonExemptEncryption=false, NSUserTrackingUsageDescription, SKAdNetworkItems (DDBuild "XCODE DENETIMI" + iş akışı kontrolü).
- [ ] App Privacy'de "tracking = Evet" beyanı var → uygulamada **ATT izni gerçekten soruluyor olmalı** (AdMob > Gizlilik ve mesajlar > IDFA açıklayıcı mesajı Dedemin Deposu (iOS) için YAYINDA olmalı). Yoksa 5.1.2 reddi.
- [ ] App Privacy'de UGS'den kalma "User ID / Gameplay Content" beyanları varsa kaldır (UGS kurulu değil).
- [ ] Ayarlar'da çalışmayan "Kullanım verisi" anahtarı gizlendi (DD_UGS yok).
- [ ] 5 IAP sürüme eklenmiş ve "Ready to Submit"; Paid Apps sözleşmesi aktif.
- [ ] Ekran görüntüleri gerçek oyunu gösteriyor (2.3.3).
- [ ] Sürüm notu/incelemeci iletişim bilgileri dolu; demo hesap gerekmez.
