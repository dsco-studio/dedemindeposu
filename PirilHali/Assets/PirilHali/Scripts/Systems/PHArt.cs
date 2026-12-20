using System.Collections.Generic;
using UnityEngine;

namespace PirilHali
{
    // Resources/Art altindaki PNG'lerden sprite uretir (ice aktarma ayarina bagli kalmadan).
    public static class PHArt
    {
        public const float PPU = 100f;
        static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();
        static Font uiFont, boldFont;

        // name: "glass", "ui_round" ... border: 9 dilim kenari (piksel)
        public static Sprite Get(string name, float border = 0f, Vector2? pivot = null, float ppu = PPU)
        {
            string key = name + "|" + border + "|" + ppu + "|" + (pivot.HasValue ? pivot.Value.ToString() : "c");
            if (cache.TryGetValue(key, out var s) && s != null) return s;
            var tex = Resources.Load<Texture2D>("Art/" + name);
            if (tex == null)
            {
                Debug.LogWarning("Piril Hali: gorsel bulunamadi: Art/" + name);
                tex = Texture2D.whiteTexture;
            }
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            var b = new Vector4(border, border, border, border);
            s = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), pivot ?? new Vector2(0.5f, 0.5f), ppu, 0,
                              SpriteMeshType.FullRect, b);
            s.name = name;
            cache[key] = s;
            return s;
        }

        // isiklandirmadan bagimsiz sprite malzemesi (2D isiklar oyunda kullanilmiyor)
        static Material spriteMat;
        public static Material SpriteMat
        {
            get
            {
                if (spriteMat == null)
                {
                    // Resources'taki malzeme (derlemede shader'in dahil olmasini garanti eder)
                    var m = Resources.Load<Material>("PH_SpriteUnlit");
                    if (m != null) spriteMat = m;
                    else
                    {
                        var sh = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
                        if (sh == null) sh = Shader.Find("Sprites/Default");
                        spriteMat = new Material(sh) { name = "PH_SpriteUnlit" };
                    }
                }
                return spriteMat;
            }
        }

        public static Sprite Round => Get("ui_round", 48f);
        public static Sprite Btn3D => Get("ui_btn", 60f);
        public static Sprite BtnCircle => Get("ui_btn_circle");
        public static Sprite Ring => Get("ui_ring");
        public static Sprite CardBg => Get("ui_card2", 60f);          // simetrik kart (eskisi ui_card yamuk 9 dilim veriyordu)
        public static Sprite CardBorder => Get("ui_card_border2", 60f);
        // 2.0 arayuz takimi 3 (yapay zeka): ceviz cerceveli parsomen pencere, seritler, harita dugumleri
        public static Sprite Panel => Get("ui_panel", 70f);
        public static Sprite RibbonRed => Get("ui_ribbon_red");
        public static Sprite RibbonGreen => Get("ui_ribbon_green");
        public static Sprite Divider => Get("ui_divider");
        public static Sprite Node(string kind) => Get("node_" + kind);
        public static Sprite PillBorder => Get("ui_pill_border", 60f);
        public static Sprite Pill => Get("ui_pill", 63f);
        public static Sprite Shadow => Get("ui_shadow", 60f);
        public static Sprite Circle => Get("ui_circle");
        public static Sprite Px => Get("px");
        public static Sprite Icon(string n) => Get("ic_" + n);

        // v2.0: yapay zeka ile cizilen renkli ikonlar (tools/art2/yerlestir.py). Bunlar renklendirilmez,
        // istenen rengin yalnizca saydamligi kullanilir. Listede olmayanlar eski beyaz (renklendirilen) simgelerdir.
        static readonly System.Collections.Generic.HashSet<string> colorIcons = new System.Collections.Generic.HashSet<string>
        {
            "undo", "hint", "settings", "coin", "coins", "star", "lock", "map", "gift", "shop", "video", "music",
            "sound_on", "sound_off", "home", "moves", "close", "check", "restart", "share", "stats", "book", "collection", "daily",
            "globe", "vibrate", "eye", "help", "trophy", "purse", "coin_base", "cloth", "pin", "adfilm", "chest", "lantern", "key", "sparkle2",
            "brush", "hose", "spray", "roller", "scraper", "steam", "comb", "needle", "magnet", "widebrush", "steambomb", "waterplus", "tank", "sponge",
        };
        public static bool IsColorIcon(string n) => colorIcons.Contains(n);

        public static Font UIFont
        {
            get
            {
                if (uiFont == null) uiFont = Resources.Load<Font>("Fonts/Nunito-Bold") ?? Builtin();
                return uiFont;
            }
        }

        public static Font BoldFont
        {
            get
            {
                if (boldFont == null) boldFont = Resources.Load<Font>("Fonts/Nunito-Black") ?? Builtin();
                return boldFont;
            }
        }

        static Font Builtin() => Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }

    // Renk paleti (arayuz) - Piril Hali: turkuaz/kopuk/mercan (20 Ara 2026, Cay paletinden ayrildi)
    public static class PHColors
    {
        public static readonly Color Cream = Hex("F1FAFA");
        public static readonly Color CreamDark = Hex("D3ECEE");
        public static readonly Color Ink = Hex("17344A");
        public static readonly Color InkSoft = Hex("4D6E80");
        public static readonly Color Tea = Hex("E0605A");
        public static readonly Color TeaDark = Hex("A93C43");
        public static readonly Color Gold = Hex("E9B44C");
        public static readonly Color GoldDark = Hex("B9822A");
        public static readonly Color Green = Hex("22AE97");
        public static readonly Color GreenDark = Hex("177E70");
        public static readonly Color Night = Hex("0E2C3A");
        public static readonly Color NightPanel = Hex("1A4558");
        public static readonly Color Wood = Hex("1F4E62");

        public static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out var c);
            return c;
        }

        public static Color A(Color c, float a) { c.a = a; return c; }
    }
}
