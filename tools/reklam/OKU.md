# Pırıl Halı oynanabilir reklam (21 Ara 2026)
- `sablon.html` + `varlik/` → `python3 yap.py` → `cikti/<tr|en>/<genel|mraid|google|meta>/index.html` (+ `cikti/pirilhali_oynanabilir_<dil>_google.zip`).
- Oynanış: 1. halı (Uşak) — Pamuk "Parmağınla halıyı fırçala", el kısa bir gösterim yapar (%22'ye kadar), sonra oyuncu; 2. halı (kilim) — toz + çamur lekeleri + kirin altında yüzük ("Kayıp hazine!"), su deposu (biterse "Su bitti" → bitiş kartı). Hedef %93 → TERTEMİZ damgası, konfeti. Bitiş kartı: logo, ikon, HEMEN İNDİR, tekrar oyna.
- Mağaza: App Store id6843465348; Android bağlantısı boş (Play herkese açık olunca `yap.py` → `__ANDROID_URL__`).
- Mağaza açma sırası: FbPlayableAd → ExitApi (Google) → playableSDK (TikTok) → dapi (ironSource) → mraid.open → window.open.
- Boyut ~1,05 MB (Meta sınırı 2 MB, Google 5 MB). Varlıklar oyundan (webp/jpg, Nunito alt kümesi woff2, mp3).
- Test: `node /tmp/pl_test.js <index.html>` tarzı playwright betiği (ekran görüntüsü + fare zikzak).
