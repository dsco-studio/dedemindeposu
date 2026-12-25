using UnityEngine;
using UnityEngine.UI;

namespace PirilHali
{
    // v1.2: Istatistikler. Hepsi cihazdaki sayaclardan (PHSave) okunur; hicbir veri disari gitmez.
    public class PHStatsPanel : PHModal
    {
        public static void Show()
        {
            var m = Spawn<PHStatsPanel>("Istatistikler");
            m.Build();
        }

        static int Perfect()
        {
            int n = 0;
            foreach (var c in PHSave.stars) if (c == '3') n++;
            return n;
        }

        static string Duration(int sec)
        {
            int h = sec / 3600, m = (sec / 60) % 60;
            return h > 0 ? PHLoc.F("st.hm", h, m) : PHLoc.F("st.m", Mathf.Max(0, m));
        }

        void Build()
        {
            BuildBase(new Vector2(900, 1480), true);
            var badge = PHUI.Img(cardBg.transform, "Rozet", PHArt.Circle, PHColors.Night);
            PHUI.Place(badge.rectTransform, new Vector2(0.5f, 1), new Vector2(0, 10), new Vector2(220, 220));
            PHUI.GoldRing(badge.transform);
            var bi = PHUI.Icon(badge.transform, "stats", new Vector2(110, 110), PHColors.Gold);
            bi.rectTransform.anchoredPosition = new Vector2(0, 2);
            StartCoroutine(PHAnim.Pop(badge.transform, 0.5f, 0.3f));
            var close = PHUI.RoundButton(cardBg.transform, "Kapat", "close", 92, PHColors.CreamDark, PHColors.Ink, () => Close());
            PHUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-70, -70), new Vector2(92, 92));
            Title(PHLoc.T("st.title"), -160, 60);

            int done = Mathf.Min(PHSave.level - 1, PHLevels.Count);
            var items = new (string icon, string label, string value)[]
            {
                ("brush",      PHLoc.T("st.levels"),  done + " / " + PHLevels.Count),
                ("star",       PHLoc.T("st.stars"),   PHSave.TotalStars().ToString()),
                ("star",       PHLoc.T("st.perfect"), Perfect().ToString()),
                ("daily",      PHLoc.T("st.daily"),   PHSave.stDaily.ToString()),
                ("daily",      PHLoc.T("st.dbest"),   PHLoc.F("share.days", PHSave.dailyBest)),
                ("check",      PHLoc.T("st.clean"),   PHSave.bestStreak.ToString()),
                ("sponge",     PHLoc2.T("st.carpets"), PHSave.stCarpets.ToString("N0")),
                ("scraper",    PHLoc2.T("st.gum"),     PHSave.stGum.ToString("N0")),
                ("magnet",     PHLoc2.T("st.items"),   PHSave.stItems.ToString("N0")),
                ("needle",     PHLoc2.T("st.tears"),   PHSave.stTears.ToString("N0")),
                ("hint",       PHLoc.T("st.hints"),   PHSave.stHints.ToString()),
                ("book",       PHLoc2.T("st.album"),   PHAlbum.UnlockedCount() + " / " + PHAlbum.Count),
                ("trophy",     PHLoc.T("st.badges"),  PHAchievements.EarnedCount() + " / " + PHAchievements.All.Length),
                ("music",      PHLoc.T("st.time"),    Duration(PHSave.stSeconds)),
            };

            // iki sutunlu kutucuklar
            const float tw = 390, th = 150, gx = 16, gy = 16;
            float top = -240;
            for (int i = 0; i < items.Length; i++)
            {
                int col = i % 2, row = i / 2;
                float x = (col == 0 ? -1 : 1) * (tw + gx) * 0.5f;
                float y = top - row * (th + gy);
                var tile = PHUI.Img(cardBg.transform, "Kutu", PHArt.Round, PHColors.A(PHColors.CreamDark, 0.6f));
                PHUI.Place(tile.rectTransform, new Vector2(0.5f, 1), new Vector2(x, y), new Vector2(tw, th), new Vector2(0.5f, 1));
                var ic = PHUI.Icon(tile.transform, items[i].icon, new Vector2(52, 52), PHColors.A(PHColors.TeaDark, 0.85f));
                PHUI.Place(ic.rectTransform, new Vector2(0, 0.5f), new Vector2(50, 0), new Vector2(52, 52));
                var v = PHUI.Txt(tile.transform, items[i].value, 46, PHColors.Ink, true, TextAnchor.MiddleLeft);
                PHUI.Place(v.rectTransform, new Vector2(0, 0.5f), new Vector2(96, 20), new Vector2(tw - 112, 60), new Vector2(0, 0.5f));
                v.resizeTextForBestFit = true; v.resizeTextMinSize = 28; v.resizeTextMaxSize = 46; v.verticalOverflow = VerticalWrapMode.Truncate;
                var l = PHUI.Fit(PHUI.Txt(tile.transform, items[i].label, 26, PHColors.InkSoft, false, TextAnchor.MiddleLeft), 18);
                PHUI.Place(l.rectTransform, new Vector2(0, 0.5f), new Vector2(96, -30), new Vector2(tw - 112, 44), new Vector2(0, 0.5f));
                l.resizeTextForBestFit = true; l.resizeTextMinSize = 18; l.resizeTextMaxSize = 26; l.verticalOverflow = VerticalWrapMode.Truncate;
                // kutucuklar sirayla belirir
                if (!PHSave.reduceMotion) StartCoroutine(PHAnim.Pop(tile.transform, 0.28f + i * 0.025f, 0.75f));
            }
        }
    }
}
