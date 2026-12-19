using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PirilHali
{
    // "Piril Halim" koleksiyon penceresi: sekmeler (Bardak / Tabak / Masa), 2 sutunlu kaydirilabilir urun izgarasi.
    // Her kart: onizleme, ad, durum (Secili / Sec / fiyat / kilit).
    public class PHCollectionPanel : PHModal
    {
        const float CardW = 860 * 0.5f - 34, CardH = 540;
        PHCollection.Kind tab = PHCollection.Kind.Glass;
        readonly List<Button> tabButtons = new List<Button>();
        RectTransform content;
        ScrollRect scroll;
        Text coinText;

        public static void Show()
        {
            var m = Spawn<PHCollectionPanel>("Koleksiyon");
            m.Build();
        }

        void Build()
        {
            BuildBase(new Vector2(900, 1560), true);

            var badge = PHUI.Img(cardBg.transform, "Rozet", PHArt.Circle, PHColors.Night);
            PHUI.Place(badge.rectTransform, new Vector2(0.5f, 1), new Vector2(0, 10), new Vector2(240, 240));
            PHUI.GoldRing(badge.transform);
            var ic = PHUI.Icon(badge.transform, "collection", new Vector2(126, 126), PHColors.Gold);
            ic.rectTransform.anchoredPosition = new Vector2(0, 2);
            StartCoroutine(PHAnim.Pop(badge.transform, 0.5f, 0.3f));

            var close = PHUI.RoundButton(cardBg.transform, "Kapat", "close", 92, PHColors.CreamDark, PHColors.Ink, () => Close());
            PHUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-70, -70), new Vector2(92, 92));

            // sol ustte seker
            var pill = PHUI.Img(cardBg.transform, "Seker", PHArt.Pill, PHColors.CreamDark);
            PHUI.Place(pill.rectTransform, new Vector2(0, 1), new Vector2(150, -86), new Vector2(200, 80));
            var sg = PHUI.Icon(pill.transform, "sugar", new Vector2(62, 62), Color.white);
            PHUI.Place(sg.rectTransform, new Vector2(0, 0.5f), new Vector2(40, 2), new Vector2(62, 62));
            coinText = PHUI.Txt(pill.transform, "", 38, PHColors.Ink, true);
            PHUI.Stretch(coinText.rectTransform, 70, 2, 10, 0);

            Title(PHLoc.T("col.title"), -170, 62);
            Body(PHLoc.T("col.sub"), -222, 50, 32).alignment = TextAnchor.MiddleCenter;

            // sekmeler
            for (int i = 0; i < 4; i++)
            {
                var k = (PHCollection.Kind)i;
                var b = PHUI.Btn(cardBg.transform, "Sekme" + i, new Vector2(196, 92), PHColors.CreamDark, () => SetTab(k), null, false);
                PHUI.Place((RectTransform)b.transform, new Vector2(0.5f, 1), new Vector2((i - 1.5f) * 206, -312), new Vector2(196, 92));
                PHUI.Fit(PHUI.Label(b, PHLoc.T("col.tab" + i), 32, PHColors.InkSoft), 20);
                tabButtons.Add(b);
            }

            // kaydirilabilir izgara
            var view = PHUI.Img(cardBg.transform, "Gorunum", PHArt.Px, new Color(0, 0, 0, 0), true);
            var vrt = view.rectTransform;
            vrt.anchorMin = new Vector2(0, 0); vrt.anchorMax = new Vector2(1, 1);
            vrt.offsetMin = new Vector2(24, 40); vrt.offsetMax = new Vector2(-24, -376);
            view.gameObject.AddComponent<RectMask2D>();
            content = PHUI.Rect(vrt, "Icerik");
            content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0.5f, 1);
            content.anchoredPosition = Vector2.zero;
            scroll = view.gameObject.AddComponent<ScrollRect>();
            scroll.content = content;
            scroll.viewport = vrt;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Elastic;
            scroll.scrollSensitivity = 30;

            SetTab(PHCollection.Kind.Glass);
        }

        void SetTab(PHCollection.Kind k)
        {
            tab = k;
            for (int i = 0; i < tabButtons.Count; i++)
            {
                bool on = i == (int)k;
                tabButtons[i].transform.Find("Yuz").GetComponent<Image>().color = on ? PHColors.Tea : PHColors.CreamDark;
                tabButtons[i].GetComponentInChildren<Text>().color = on ? PHColors.Cream : PHColors.InkSoft;
            }
            Rebuild(null);
        }

        void Rebuild(string celebrate)
        {
            coinText.text = PHSave.coins.ToString();
            foreach (Transform c in content) Destroy(c.gameObject);
            int i = 0;
            foreach (var it in PHCollection.Of(tab))
            {
                int col = i % 2, row = i / 2;
                var card = ItemCard(it);
                PHUI.Place(card, new Vector2(0.5f, 1), new Vector2((col - 0.5f) * (CardW + 24), -16 - row * (CardH + 24)), new Vector2(CardW, CardH), new Vector2(0.5f, 1));
                if (it.id == celebrate) StartCoroutine(Celebrate(card));
                i++;
            }
            int rows = (i + 1) / 2;
            content.sizeDelta = new Vector2(0, 32 + rows * (CardH + 24));
            if (celebrate == null) content.anchoredPosition = Vector2.zero;
        }

        RectTransform ItemCard(PHCollection.Item it)
        {
            bool owned = PHCollection.Owned(it);
            bool unlocked = PHCollection.Unlocked(it);
            bool selected = PHCollection.SelectedId(it.kind) == it.id;

            var bg = PHUI.Img(content, it.id, PHArt.CardBg, selected ? new Color(1f, 0.93f, 0.72f) : new Color(1f, 0.97f, 0.90f));
            var rt = bg.rectTransform;
            // gorsel: kartin ustunu kaplayan yuvarlak koseli pencere (kirpilmis), altin ince cerceve
            const float TW = CardW - 28, TH = 316;
            var win = PHUI.Img(rt, "Pencere", PHArt.Round, Color.white);
            PHUI.Place(win.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -14), new Vector2(TW, TH), new Vector2(0.5f, 1));
            win.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            var th = PHUI.Img(win.transform, "Onizleme", PHArt.Get(it.Thumb), unlocked || owned ? Color.white : new Color(0.45f, 0.42f, 0.40f, 1f));
            th.preserveAspect = true;
            PHUI.Place(th.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -10), new Vector2(TW, TW));
            var wf = PHUI.Img(rt, "PencereCerceve", PHArt.CardBorder, PHColors.A(PHColors.GoldDark, 0.7f));
            PHUI.Place(wf.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -14), new Vector2(TW, TH), new Vector2(0.5f, 1));
            var br = PHUI.Img(rt, "Cerceve", PHArt.CardBorder, selected ? PHColors.Gold : PHColors.A(PHColors.GoldDark, 0.5f));
            PHUI.Stretch(br.rectTransform, selected ? -4 : 0, selected ? -4 : 0, selected ? -4 : 0, selected ? -4 : 0);
            if (!unlocked && !owned)
            {
                var lk = PHUI.Img(win.transform, "Kilit", PHArt.Circle, PHColors.A(PHColors.Ink, 0.78f));
                PHUI.Place(lk.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(110, 110));
                PHUI.Stretch(PHUI.Img(lk.transform, "H", PHArt.Ring, PHColors.A(PHColors.Gold, 0.8f)).rectTransform);
                var li = PHUI.Icon(lk.transform, "lock", new Vector2(58, 58), PHColors.Cream);
                li.rectTransform.anchoredPosition = new Vector2(0, 2);
            }

            var name = PHUI.Txt(rt, PHLoc.T(it.NameKey), 32, PHColors.Ink, true);
            PHUI.Place(name.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -360), new Vector2(CardW - 20, 50));
            PHUI.Fit(name, 22);

            // durum / eylem
            var act = new Vector2(CardW - 70, 96);
            var actPos = new Vector2(0, 66);
            if (selected)
            {
                var p = PHUI.Img(rt, "Secili", PHArt.Pill, PHColors.Green);
                PHUI.Place(p.rectTransform, new Vector2(0.5f, 0), actPos, new Vector2(CardW - 90, 80));
                var ck = PHUI.Icon(p.transform, "check", new Vector2(44, 44), PHColors.Cream);
                var t = PHUI.Txt(p.transform, PHLoc.T("col.selected"), 34, PHColors.Cream, true, TextAnchor.MiddleLeft);
                PHUI.CenterRow(ck, t, 8, CardW - 170);
            }
            else if (owned)
            {
                var b = PHUI.Btn(rt, "Sec", act, PHColors.Cream, () => { PHCollection.Select(it); PHAudio.Play("sfx_select", 0.6f); Rebuild(it.id); });
                PHUI.Place((RectTransform)b.transform, new Vector2(0.5f, 0), actPos, act);
                PHUI.Label(b, PHLoc.T("col.select"), 38, PHColors.Ink);
            }
            else if (unlocked)
            {
                bool afford = PHSave.coins >= it.price;
                var b = PHUI.Btn(rt, "Al", act, afford ? PHColors.Green : PHColors.CreamDark, () => Buy(it));
                PHUI.Place((RectTransform)b.transform, new Vector2(0.5f, 0), actPos, act);
                var face = b.transform.Find("Yuz");
                var sg = PHUI.Icon(face, "sugar", new Vector2(60, 60), Color.white);
                var pt = PHUI.Txt(face, it.price.ToString(), 42, afford ? PHColors.Cream : PHColors.InkSoft, true, TextAnchor.MiddleLeft);
                PHUI.CenterRow(sg, pt, 8, CardW - 160, 6);
            }
            else
            {
                string req = !PHCollection.LevelOk(it) ? PHLoc.F("col.lock", it.level) : PHLoc.F("col.lockStars", it.stars);
                var p = PHUI.Img(rt, "Kilitli", PHArt.Pill, PHColors.A(PHColors.Ink, 0.10f));
                PHUI.Place(p.rectTransform, new Vector2(0.5f, 0), actPos, new Vector2(CardW - 90, 80));
                var li = PHUI.Icon(p.transform, PHCollection.LevelOk(it) ? "star" : "lock", new Vector2(40, 40), PHColors.InkSoft);
                var t = PHUI.Txt(p.transform, req, 32, PHColors.InkSoft, true, TextAnchor.MiddleLeft);
                PHUI.CenterRow(li, t, 8, CardW - 160);
            }
            return rt;
        }

        void Buy(PHCollection.Item it)
        {
            PHConfirm.Show(PHLoc.T(it.NameKey), PHLoc.T("col.buyQ"), "collection", it.price, () =>
            {
                if (!PHApp.I.Spend(it.price)) return;
                PHCollection.Own(it);
                PHCollection.Select(it);
                PHAudio.Play("sfx_buy", 0.85f, 0f);
                PHHaptics.Play(PHHaptics.Kind.Success);
                Rebuild(it.id);
            });
        }

        // yeni secilen/alinan kart: esneyerek buyur, arkasinda altin isik
        IEnumerator Celebrate(RectTransform card)
        {
            var glow = PHUI.Img(content, "Isik", PHArt.Get("fx_glow"), new Color(1f, 0.8f, 0.4f, 0f));
            glow.rectTransform.anchorMin = glow.rectTransform.anchorMax = card.anchorMin;
            glow.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            glow.rectTransform.anchoredPosition = card.anchoredPosition + new Vector2(0, -CardH * 0.5f);
            glow.rectTransform.sizeDelta = new Vector2(CardW * 1.6f, CardH * 1.4f);
            glow.transform.SetSiblingIndex(card.GetSiblingIndex());
            yield return PHAnim.Run(0.5f, t =>
            {
                if (card == null) return;
                card.localScale = Vector3.one * Mathf.LerpUnclamped(0.9f, 1f, PHAnim.OutBack(t, 2.6f));
                if (glow) glow.color = new Color(1f, 0.8f, 0.4f, Mathf.Sin(t * Mathf.PI) * 0.8f);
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
