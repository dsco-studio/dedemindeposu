using System;
using UnityEngine;

namespace PirilHali
{
    // WebGL sinama kancasi: yalniz adreste ?test=1 varken kurulur. Disaridaki betik SendMessage("Sinama", "Komut", "bolum 24") ile
    // istedigi ekrani acar, oyunu kendi kendine oynatir (tools/ci/kare.js). Oyuncu surumunde hic calismaz.
    public class PHTest : MonoBehaviour
    {
        public static void Kur() { if (!(Application.absoluteURL ?? "").Contains("test=1")) return; new GameObject("Sinama").AddComponent<PHTest>(); }

        public void Komut(string k)
        {
            var p = k.Split(' '); int n = p.Length > 1 && int.TryParse(p[1], out int q) ? q : 0; var a = PHApp.I; string s = p.Length > 1 ? p[1] : "";
            try
            {
                switch (p[0])
                {
                    case "temiz": PHSave.tutorialDone = 0x7FFFFFFF; PHSave.bStartWater = PHSave.bStartWide = 0; Kapat(); break;
                    case "kapat": Kapat(); break;
                    case "vitrinkur": PHDebugTour.Showcase(); break;
                    case "panel": Kapat(); Panel(s, p.Length > 2 ? int.Parse(p[2]) : 0); break;
                    case "seviye": PHSave.level = n; a.RefreshHome(); break;
                    case "jeton": PHSave.coins = n; a.RefreshHome(); a.Hud.Refresh(); break;
                    case "ev": Kapat(); a.ShowHome(); break;
                    case "bolum": Kapat(); a.PlayLevel(n); break;
                    case "oyna": a.Board.StartCoroutine(a.Board.VideoPlay(n, .12f)); break;
                    case "vitrin": a.Board.DebugShowcase(n / 100f); break;
                    case "susuz": a.Board.DebugEmptyWater(); break;
                    case "kenar": PHKenar.DenemeUst = n / 1000f; PHKenar.DenemeAlt = p.Length > 2 ? int.Parse(p[2]) / 1000f : 0; break;
                    case "dil": PHSave.lang = s; a.OnLanguageChanged(); break;
                    case "sakin": PHSave.reduceMotion = n == 1; break;
                    case "buyuk": PHSave.big = n == 1; PHBuyuk.Yenile(); a.OnLanguageChanged(); break;
                    case "kedi": if (n == 9) PHPamuk.I.Silkelen(); else if (n == 8) PHPamuk.I.Zipla(2); else PHPamuk.I.Dene(n); break;
                    case "alet": a.Board.SetTool((Tool)n); a.Hud.Refresh(); break;
                    case "kazan": a.Board.DebugWin(); break;
                    case "super": a.Board.DebugGuc(3, false); a.Hud.Refresh(); break;
                    case "bomba": a.Board.DebugGuc(0, true); a.Hud.Refresh(); break;
                    case "durum": { var c = a.Board.C; int kalan = 0; foreach (var o in c.objs) if (!o.done) kalan++; Debug.Log("DURUM|bolum " + a.Board.LevelNumber + " temiz " + c.CleanFrac.ToString("0.000") + " su " + c.Water.ToString("0") + "/" + c.WaterMax.ToString("0") + " nesne " + kalan + " kazandi " + a.Board.Won); break; }
                    default: Debug.Log("KOMUT?|" + k); break;
                }
            }
            catch (Exception e) { Debug.Log("KOMUT_HATA|" + k + "|" + e); }
        }
        // magaza kareleri: pencereyi ornek icerikle acar
        static void Panel(string ad, int n)
        {
            var a = PHApp.I; switch (ad)
            {
                case "dev": PHWeekRug.DebugSet(24, 24); PHWeekPanel.Show(); break;
                case "avlu": PHSave.level = 560; PHSave.coins = 4200; PHSave.decor = 0x00DFFFFF; a.OpenCollection(); break;
                case "album": PHBookPanel.Show(); break;
                case "defter": PHJourneyMap.Show(); break;
                case "hikaye": PHStoryCard.Show(PHLevels.Get(n), null); break;
                case "hediye": PHSave.giftDay = 12; PHGift.Show(); break;
                case "kazan": PHWin.Show(Mathf.Max(1, n), false, 35, 14, 6, 3, null); break;
                default: Debug.Log("KOMUT?|panel " + ad); break;
            }
        }
        static void Kapat() { foreach (Transform c in PHApp.I.ModalRoot) Destroy(c.gameObject); PHApp.I.Board.InputLocked = PHApp.I.HomeOpen; }
    }
}
