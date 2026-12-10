# Dedemin Deposu: Halı Yıkama

D&S Co. (Serkan Karahan) — Unity 6.6 (6000.6.12f1) mobil oyun. **Gizli depo.**

- `Dedemin Deposu/` — Unity projesi (Unity Hub → Add → bu klasör)
- `PROJE_DURUMU.md` — projenin güncel durumu, kurallar ve değişiklik günlüğü (önce bunu oku)
- iOS derleme deposu: `dsco-studio/dedemindeposu-ios` (GitHub Actions ile TestFlight)

## Depoda OLMAYANLAR
- `gizli/` — Android imzalama anahtarı (`dsco.keystore`) ve şifreler (`keystore.txt`). **Ayrıca yedekle.** Kaybolursa Play'e güncelleme yüklemek için Google'dan anahtar sıfırlama istemek gerekir.
- `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `Build/` — Unity ve derleme yeniden üretir.

## Geri yükleme
1. `git clone https://github.com/dsco-studio/dedemindeposu.git "C:\Dedemin Deposu"`
2. Yedeklenen `gizli/` klasörünü `C:\Dedemin Deposu\gizli\` olarak geri koy.
3. Unity Hub → Add → `C:\Dedemin Deposu\Dedemin Deposu` (ilk açılış uzun sürer).
