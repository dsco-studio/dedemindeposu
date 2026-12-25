using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace PirilHali
{
    // v2.0 "Dukkanim": Pamuk'un hali dukkani tam ekran sahne. Alinan esyalar yerinde durur; acilmis ama alinmamis
    // esyalar soluk golge + fiyat rozetiyle gorunur (dokununca satin alma onayi), kilitliler gorunmez.
    public class PHCollectionPanel : PHModal
    {
        RectTransform scene;
        Image sceneBg, veil;
        Text coinText, progText;
        int room;
        readonly Image[] tabs = new Image[3];
        readonly Text[] tabTexts = new Text[3];

        public static void Show()
        {
            var m = Spawn<PHCollectionPanel>("Dukkan");
            m.Build();
        }

        void Build()
        {
            BuildBase(new Vector2(940, 1640), true);
            // sahne: kartin icini dolduran dukkan resmi (9:16), uste yerlestirilen esyalar
            var frame = PHUI.Img(cardBg.transform, "Sahne", PHArt.Round, Color.white);
            PHUI.Place(frame.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -40), new Vector2(860, 1420));
            frame.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            var bg = PHUI.Img(frame.transform, "Zemin", PHArt.Get("bg_shop"), Color.white);
            PHUI.Place(bg.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(860, 1529));
            sceneBg = bg;
            veil = PHUI.Img(frame.transform, "Ortu", PHArt.Px, new Color(0.04f, 0.12f, 0.18f, 0.62f));
            PHUI.Stretch(veil.rectTransform);
            var sc = PHUI.Rect(frame.transform, "Esyalar");
            PHUI.Place(sc, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(860, 1529));
            scene = sc;
            var br = PHUI.Img(cardBg.transform, "Cerceve", PHArt.CardBorder, PHColors.A(PHColors.Wood, 0.8f));
            PHUI.Place(br.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -40), new Vector2(866, 1426));

            var close = PHUI.RoundButton(cardBg.transform, "Kapat", "close", 92, PHColors.CreamDark, PHColors.Ink, () => Close());
            PHUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-60, -60), new Vector2(92, 92));
            var t = Title(PHLoc2.T("shopd.title"), -54, 56);
            PHUI.Ribbon(cardBg.transform, t, false, 712);      // uzun dillerde kurdelenin ucu kapat dugmesine degmesin

            var pill = PHUI.Img(cardBg.transform, "Jeton", PHArt.Pill, PHColors.CreamDark);
            PHUI.Place(pill.rectTransform, new Vector2(0, 1), new Vector2(150, -165), new Vector2(200, 80));
            var sg = PHUI.Icon(pill.transform, "coin", new Vector2(62, 62), Color.white);
            PHUI.Place(sg.rectTransform, new Vector2(0, 0.5f), new Vector2(40, 2), new Vector2(62, 62));
            coinText = PHUI.Txt(pill.transform, "", 38, PHColors.Ink, true);
            PHUI.Stretch(coinText.rectTransform, 70, 2, 10, 0);

            var prog = PHUI.Img(cardBg.transform, "Ilerleme", PHArt.Pill, PHColors.A(PHColors.Night, 0.85f));
            PHUI.Place(prog.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 90), new Vector2(560, 70));
            progText = PHUI.Txt(prog.transform, "", 30, PHColors.Cream, true);
            PHUI.Stretch(progText.rectTransform, 10, 2, 10, 0);
            // oda sekmeleri: Dukkan / Avlu / Nadir halilar (Usta modu)
            bool rare = PHCollection.CompletedLevels >= 480;
            int nTabs = rare ? 3 : 2;
            for (int r = 0; r < nTabs; r++)
            {
                int rr = r;
                var tb = PHUI.Img(cardBg.transform, "Sekme" + r, PHArt.Pill, PHColors.CreamDark, true);
                PHUI.Place(tb.rectTransform, new Vector2(1, 1), new Vector2(-138 - (nTabs - 1 - r) * 196, -165), new Vector2(186, 72));
                var b = tb.gameObject.AddComponent<Button>();
                b.transition = Selectable.Transition.None;
                b.onClick.AddListener(() => { PHAudio.Tap(); room = rr; Rebuild(-1); });
                tabs[r] = tb;
                tabTexts[r] = PHUI.Txt(tb.transform, PHLoc2.T("shopd.tab" + r), 28, PHColors.Ink, true);
                PHUI.Stretch(tabTexts[r].rectTransform, 10, 2, 10, 0);
                PHUI.Fit(tabTexts[r], 18);
            }
            room = 0;
            if (PHCollection.RoomOwned(0) >= PHCollection.RoomCount(0) && PHCollection.CompletedLevels >= 270) room = 1;
            if (rare && PHCollection.RoomOwned(1) >= PHCollection.RoomCount(1)) room = 2;
            Rebuild(-1);
        }

        void Rebuild(int celebrate)
        {
            coinText.text = PHSave.coins.ToString();
            foreach (Transform c in scene) Destroy(c.gameObject);
            sceneBg.sprite = PHArt.Get(room == 1 ? "bg_avlu" : "bg_shop");
            veil.gameObject.SetActive(room == 2);
            for (int r = 0; r < tabs.Length; r++)
            {
                if (tabs[r] == null) continue;
                tabs[r].color = r == room ? PHColors.Green : PHColors.CreamDark;
                tabTexts[r].color = r == room ? PHColors.Cream : PHColors.Ink;
            }
            float W = scene.sizeDelta.x, H = scene.sizeDelta.y;
            PHCollection.Item next = null;
            foreach (var it in PHCollection.ByZ())
            {
                if (it.room != room) continue;
                bool owned = PHCollection.Owned(it), open = PHCollection.Unlocked(it);
                if (!owned && !open) { if (next == null || it.level < next.level) next = it; continue; }
                var spr = PHArt.Get(it.Sprite);
                float w = it.w * W, h = w * spr.rect.height / spr.rect.width;
                if (room == 2)
                {
                    // nadir hali: beyaz paspartulu cerceve + altinda ad
                    var fr = PHUI.Img(scene, "Cerceve", PHArt.CardBg, owned ? Color.white : PHColors.A(Color.white, 0.25f));
                    PHUI.Place(fr.rectTransform, new Vector2(0, 0), new Vector2(it.x * W, it.y * H - 18), new Vector2(w + 36, h + 36), new Vector2(0.5f, 0));
                    var nm = PHUI.Txt(scene, owned ? PHAlbum.Title(it.carpet) : "", 24, PHColors.Cream, true);
                    PHUI.Place(nm.rectTransform, new Vector2(0, 0), new Vector2(it.x * W, it.y * H - 40), new Vector2(w + 40, 36));
                    PHUI.Fit(nm, 16);
                }
                var img = PHUI.Img(scene, it.id, spr, owned ? Color.white : new Color(0.25f, 0.2f, 0.16f, 0.55f), !owned);
                PHUI.Place(img.rectTransform, new Vector2(0, 0), new Vector2(it.x * W, it.y * H), new Vector2(w, h), new Vector2(0.5f, 0));
                if (owned && it.id == "d_sign")
                {
                    var name = PHUI.Txt(img.transform, PHLoc2.T("shopd.sign"), 40, new Color(1f, 0.92f, 0.7f), true);
                    PHUI.Place(name.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -h * 0.08f), new Vector2(w * 0.7f, h * 0.32f));
                    PHUI.Fit(name, 20);
                    var o = name.gameObject.AddComponent<Outline>(); o.effectColor = new Color(0.25f, 0.1f, 0.03f, 0.9f); o.effectDistance = new Vector2(2, -2);
                }
                if (!owned)
                {
                    var item = it;
                    var btn = img.gameObject.AddComponent<Button>();
                    btn.transition = Selectable.Transition.None;
                    btn.onClick.AddListener(() => Buy(item));
                    bool afford = PHSave.coins >= it.price;
                    var badge = PHUI.Img(scene, "Fiyat", PHArt.Pill, afford ? PHColors.Green : PHColors.Gold, true);
                    PHUI.Place(badge.rectTransform, new Vector2(0, 0), new Vector2(it.x * W, it.y * H + h * 0.5f), new Vector2(170, 64));
                    var bb = badge.gameObject.AddComponent<Button>(); bb.onClick.AddListener(() => Buy(item));
                    var ic = PHUI.Icon(badge.transform, "coin", new Vector2(46, 46), Color.white);
                    var pt = PHUI.Txt(badge.transform, it.price.ToString(), 32, afford ? PHColors.Cream : PHColors.Ink, true, TextAnchor.MiddleLeft);
                    PHUI.CenterRow(ic, pt, 6, 150);
                    badge.gameObject.AddComponent<PHMapPulse>();
                }
                if (it.idx == celebrate) StartCoroutine(Celebrate(img.rectTransform));
            }
            int n = PHCollection.RoomOwned(room);
            progText.text = PHLoc2.F("shopd.prog", n, PHCollection.RoomCount(room)) + (next != null ? "  ·  " + PHLoc2.F("shopd.next", next.level) : "");
            PHUI.Fit(progText, 18);
        }

        void Buy(PHCollection.Item it)
        {
            string nm = it.DisplayName;
            PHConfirm.Show(nm, PHLoc2.T(it.room == 0 ? "shopd.buyQ" : it.room == 1 ? "shopd.buyQ1" : "shopd.buyQ2"), "collection", it.price, () =>
            {
                if (!PHApp.I.Spend(it.price, "col_" + it.id)) return;
                PHCollection.Own(it);
                PHAudio.Play("sfx_buy", 0.85f, 0f);
                PHHaptics.Play(PHHaptics.Kind.Success);
                PHAchievements.Check();
                Rebuild(it.idx);
            });
        }

        IEnumerator Celebrate(RectTransform item)
        {
            var glow = PHUI.Img(scene, "Isik", PHArt.Get("fx_glow"), new Color(1f, 0.8f, 0.4f, 0f));
            glow.rectTransform.anchorMin = glow.rectTransform.anchorMax = Vector2.zero;
            glow.rectTransform.anchoredPosition = item.anchoredPosition + new Vector2(0, item.sizeDelta.y * 0.5f);
            glow.rectTransform.sizeDelta = item.sizeDelta * 1.8f;
            glow.transform.SetSiblingIndex(item.GetSiblingIndex());
            yield return PHAnim.Run(0.6f, t =>
            {
                if (item == null) return;
                item.localScale = Vector3.one * Mathf.LerpUnclamped(0.6f, 1f, PHAnim.OutBack(t, 2.4f));
                if (glow) glow.color = new Color(1f, 0.8f, 0.4f, Mathf.Sin(t * Mathf.PI) * 0.85f);
            });
            if (glow) Destroy(glow.gameObject);
        }

        public override void Close(System.Action after = null)
        {
            PHApp.I.RefreshHome();
            base.Close(after);
        }
    }
}
