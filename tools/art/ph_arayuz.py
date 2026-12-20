"""Piril Hali'ya ozgu arayuz takimi (Cay Ocagi'ndan ayrilmak icin, 20 Ara 2026).
- Beyaz (kodla renklendirilen) temel sekiller: cairo ile cizilir; dikis (kilim ilmegi) cizgili, kopuk parlakli.
- Yapay zeka ikonlari ve suslu parcalar: /home/claude/ph_art/ui2/{ikon,kit} (izgara_kes.py ile kesildi).
python3 ph_arayuz.py [Assets/PirilHali/Resources]"""
import sys, os, math, shutil
import cairocffi as cairo
from PIL import Image, ImageFilter

RES = sys.argv[1] if len(sys.argv) > 1 else os.path.join(os.path.dirname(__file__), "../../PirilHali/Assets/PirilHali/Resources")
ART = os.path.join(RES, "Art")
SRC = "/home/claude/ph_art/ui2"


def surf(w, h):
    s = cairo.ImageSurface(cairo.FORMAT_ARGB32, w, h)
    return s, cairo.Context(s)


def save(s, name):
    p = os.path.join(ART, name + ".png")
    s.write_to_png(p)
    # cairo on-carpilmis alfa yazar -> PIL ile duz alfaya cevir (Unity duz alfa bekler)
    Image.open(p).convert("RGBA").save(p)


def rrect(c, x, y, w, h, r):
    r = min(r, w / 2, h / 2)
    c.new_sub_path()
    c.arc(x + w - r, y + r, r, -math.pi / 2, 0)
    c.arc(x + w - r, y + h - r, r, 0, math.pi / 2)
    c.arc(x + r, y + h - r, r, math.pi / 2, math.pi)
    c.arc(x + r, y + r, r, math.pi, 1.5 * math.pi)
    c.close_path()


def stitch(c, x, y, w, h, r, lw, dash, a):
    rrect(c, x, y, w, h, r)
    c.set_source_rgba(0.62, 0.66, 0.70, a)
    c.set_line_width(lw)
    c.set_dash([dash, dash * 0.8])
    c.set_line_cap(cairo.LINE_CAP_ROUND)
    c.stroke()
    c.set_dash([])


def bubble_btn(w, h, r, bevel, name, stitch_on=True):
    """beyaz kabarcik buton: alt kenarda koyu 'su' payi, ustte kopuk parlakligi, icte kilim dikisi."""
    s, c = surf(w, h)
    pad = 4
    # alt pay (3B)
    rrect(c, pad, pad + bevel, w - 2 * pad, h - 2 * pad - bevel, r)
    c.set_source_rgba(0.70, 0.74, 0.78, 1); c.fill()
    # govde
    rrect(c, pad, pad, w - 2 * pad, h - 2 * pad - bevel, r)
    g = cairo.LinearGradient(0, pad, 0, h - bevel)
    g.add_color_stop_rgba(0, 1, 1, 1, 1); g.add_color_stop_rgba(1, 0.93, 0.95, 0.97, 1)
    c.set_source(g); c.fill()
    # ust parlaklik (kopuk)
    hh = (h - 2 * pad - bevel) * 0.42
    rrect(c, pad + r * 0.35, pad + 5, w - 2 * pad - r * 0.7, hh, r * 0.7)
    c.set_source_rgba(1, 1, 1, 0.55); c.fill()
    if stitch_on:
        ins = max(9, r * 0.28)
        stitch(c, pad + ins, pad + ins, w - 2 * pad - 2 * ins, h - 2 * pad - bevel - 2 * ins, max(2, r - ins), 3, 7, 0.55)
    save(s, name)


def card(w, h, r, name, shade=True):
    s, c = surf(w, h)
    pad = 3
    rrect(c, pad, pad, w - 2 * pad, h - 2 * pad, r)
    g = cairo.LinearGradient(0, 0, 0, h)
    g.add_color_stop_rgba(0, 1, 1, 1, 1); g.add_color_stop_rgba(1, 0.95 if shade else 1, 0.96 if shade else 1, 0.98 if shade else 1, 1)
    c.set_source(g); c.fill()
    stitch(c, pad + 12, pad + 12, w - 2 * pad - 24, h - 2 * pad - 24, r - 10, 2.5, 6, 0.35)
    save(s, name)


def border(w, h, r, lw, name):
    s, c = surf(w, h)
    rrect(c, lw / 2 + 3, lw / 2 + 3, w - lw - 6, h - lw - 6, r)
    c.set_source_rgba(1, 1, 1, 1); c.set_line_width(lw); c.stroke()
    # icte ince ikinci cizgi (cift dikis)
    rrect(c, lw + 8, lw + 8, w - 2 * lw - 16, h - 2 * lw - 16, max(2, r - lw - 6))
    c.set_source_rgba(1, 1, 1, 0.7); c.set_line_width(3); c.set_dash([7, 6]); c.stroke()
    save(s, name)


def circle(d, name, ring=0):
    s, c = surf(d, d)
    if ring:
        c.arc(d / 2, d / 2, d / 2 - ring / 2 - 3, 0, 2 * math.pi)
        c.set_source_rgba(1, 1, 1, 1); c.set_line_width(ring); c.stroke()
        c.arc(d / 2, d / 2, d / 2 - ring - 10, 0, 2 * math.pi)
        c.set_source_rgba(1, 1, 1, 0.75); c.set_line_width(3); c.set_dash([8, 7]); c.stroke()
    else:
        c.arc(d / 2, d / 2, d / 2 - 3, 0, 2 * math.pi)
        g = cairo.RadialGradient(d * 0.4, d * 0.32, d * 0.05, d / 2, d / 2, d / 2)
        g.add_color_stop_rgba(0, 1, 1, 1, 1); g.add_color_stop_rgba(1, 0.94, 0.96, 0.98, 1)
        c.set_source(g); c.fill()
    save(s, name)


def soft(d, name, power=2.0, peak=1.0, rgb=(1, 1, 1)):
    im = Image.new("RGBA", (d, d))
    px = im.load()
    for y in range(d):
        for x in range(d):
            r = math.hypot(x - d / 2 + 0.5, y - d / 2 + 0.5) / (d / 2)
            a = max(0.0, 1 - r) ** power * peak
            px[x, y] = (int(rgb[0] * 255), int(rgb[1] * 255), int(rgb[2] * 255), int(a * 255))
    im.save(os.path.join(ART, name + ".png"))


def shadow(name):
    im = Image.new("RGBA", (160, 160), (0, 0, 0, 0))
    m = Image.new("L", (160, 160), 0)
    from PIL import ImageDraw
    ImageDraw.Draw(m).rounded_rectangle((36, 36, 124, 124), 30, fill=255)
    m = m.filter(ImageFilter.GaussianBlur(14))
    im.putalpha(m)
    im.save(os.path.join(ART, name + ".png"))


def rays(name):
    d = 512
    s, c = surf(d, d)
    cx = cy = d / 2
    n = 14
    for i in range(n):
        a0 = i * 2 * math.pi / n
        c.move_to(cx, cy)
        c.arc(cx, cy, d / 2, a0 - 0.09, a0 + 0.09)
        c.close_path()
        g = cairo.RadialGradient(cx, cy, 10, cx, cy, d / 2)
        g.add_color_stop_rgba(0, 1, 1, 1, 0.9); g.add_color_stop_rgba(1, 1, 1, 1, 0)
        c.set_source(g); c.fill()
    # aralara kucuk kabarciklar
    for i in range(n):
        a = (i + 0.5) * 2 * math.pi / n
        rr = d * (0.30 + 0.08 * (i % 3))
        c.arc(cx + math.cos(a) * rr, cy + math.sin(a) * rr, 6 + 3 * (i % 2), 0, 2 * math.pi)
        c.set_source_rgba(1, 1, 1, 0.55); c.set_line_width(2.5); c.stroke()
    save(s, name)


def bubble(d, name):
    """parilti yerine sabun kabarcigi (parcacik)"""
    s, c = surf(d, d)
    r = d / 2 - 4
    c.arc(d / 2, d / 2, r, 0, 2 * math.pi)
    g = cairo.RadialGradient(d / 2, d / 2, r * 0.6, d / 2, d / 2, r)
    g.add_color_stop_rgba(0, 1, 1, 1, 0.12); g.add_color_stop_rgba(1, 1, 1, 1, 0.85)
    c.set_source(g); c.fill()
    c.arc(d * 0.38, d * 0.34, r * 0.22, 0, 2 * math.pi)
    c.set_source_rgba(1, 1, 1, 0.95); c.fill()
    save(s, name)


def foam(w, h, name, n=5, seed=3):
    """buhar yerine kopuk tutami"""
    import random
    rnd = random.Random(seed)
    s, c = surf(w, h)
    for i in range(n * 3):
        x = rnd.uniform(w * 0.2, w * 0.8); y = rnd.uniform(h * 0.15, h * 0.85)
        r = rnd.uniform(min(w, h) * 0.06, min(w, h) * 0.16)
        c.arc(x, y, r, 0, 2 * math.pi)
        c.set_source_rgba(1, 1, 1, rnd.uniform(0.25, 0.6)); c.fill()
    im = Image.frombuffer("RGBA", (w, h), bytes(s.get_data()), "raw", "BGRA", 0, 1).filter(ImageFilter.GaussianBlur(2))
    im.save(os.path.join(ART, name + ".png"))


def play_tri(name):
    s, c = surf(128, 128)
    c.move_to(42, 28); c.line_to(104, 64); c.line_to(42, 100); c.close_path()
    c.set_line_join(cairo.LINE_JOIN_ROUND); c.set_line_width(14)
    c.set_source_rgba(1, 1, 1, 1); c.fill_preserve(); c.stroke()
    save(s, name)


def question(name):
    s, c = surf(128, 128)
    c.set_source_rgba(1, 1, 1, 1); c.set_line_width(17); c.set_line_cap(cairo.LINE_CAP_ROUND)
    c.arc(64, 44, 22, math.pi * 1.05, math.pi * 2.35); c.line_to(64, 76); c.stroke()
    c.arc(64, 104, 10, 0, 2 * math.pi); c.fill()
    save(s, name)


def motion(name):
    s, c = surf(128, 128)
    c.set_source_rgba(1, 1, 1, 1)
    c.arc(80, 64, 26, 0, 2 * math.pi); c.fill()
    c.set_line_width(8); c.set_line_cap(cairo.LINE_CAP_ROUND)
    for i, (y, l) in enumerate([(46, 30), (64, 40), (82, 30)]):
        c.move_to(44 - l + 4, y); c.line_to(44, y); c.stroke()
    save(s, name)


def coin_base(name):
    s, c = surf(128, 128)
    c.arc(64, 66, 58, 0, 2 * math.pi); c.set_source_rgb(0.78, 0.52, 0.12); c.fill()
    c.arc(64, 62, 58, 0, 2 * math.pi)
    g = cairo.RadialGradient(48, 42, 6, 64, 62, 58)
    g.add_color_stop_rgb(0, 1.0, 0.93, 0.55); g.add_color_stop_rgb(1, 0.95, 0.70, 0.18)
    c.set_source(g); c.fill()
    c.arc(64, 62, 44, 0, 2 * math.pi); c.set_source_rgba(0.80, 0.50, 0.10, 0.8)
    c.set_line_width(3); c.set_dash([6, 5]); c.stroke(); c.set_dash([])
    save(s, name)


def fit_canvas(im, w, h, fill=0.94, valign=0.5):
    im = im.copy()
    s = min(w * fill / im.width, h * fill / im.height)
    im = im.resize((max(1, round(im.width * s)), max(1, round(im.height * s))), Image.LANCZOS)
    can = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    can.alpha_composite(im, ((w - im.width) // 2, int((h - im.height) * valign)))
    return can


def nine(im, tw, th, ax="x"):
    """yatay parcayi hedef boya getir: yuksekligi esle, ortayi sikistir/uzat, uclar bozulmasin"""
    s = th / im.height
    im = im.resize((max(1, round(im.width * s)), th), Image.LANCZOS)
    if im.width == tw: return im
    m = min(im.width // 3, tw // 3)
    left, right = im.crop((0, 0, m, th)), im.crop((im.width - m, 0, im.width, th))
    mid = im.crop((m, 0, im.width - m, th)).resize((tw - 2 * m, th), Image.LANCZOS)
    out = Image.new("RGBA", (tw, th)); out.paste(left, (0, 0)); out.paste(mid, (m, 0)); out.paste(right, (tw - m, 0))
    return out


def place_ai():
    ikon = os.path.join(SRC, "ikon")
    for f in sorted(os.listdir(ikon)):
        if not f.startswith("ic_"): continue
        im = Image.open(os.path.join(ikon, f)).convert("RGBA")
        n = f[:-4]
        if n == "ic_close": im = fit_canvas(im, 128, 128, 0.96)
        elif n == "ic_hintarrow": im = fit_canvas(im, 128, 150, 0.96)
        else: im = fit_canvas(im, 256, 256, 0.96)
        im.save(os.path.join(ART, f))
    k = lambda n: Image.open(os.path.join(SRC, "kit", n + ".png")).convert("RGBA")
    # pencere: 448x541, 9 dilim kenari 70 -> once orantili buyut, sonra ortayi uzat
    p = k("k_panel")
    s = 448 / p.width
    p = p.resize((448, round(p.height * s)), Image.LANCZOS)
    m = 110
    top, bot = p.crop((0, 0, 448, m)), p.crop((0, p.height - m, 448, p.height))
    mid = p.crop((0, m, 448, p.height - m)).resize((448, 541 - 2 * m), Image.LANCZOS)
    out = Image.new("RGBA", (448, 541)); out.paste(top, (0, 0)); out.paste(mid, (0, m)); out.paste(bot, (0, 541 - m))
    out.save(os.path.join(ART, "ui_panel.png"))
    fit_canvas(k("k_rib_red"), 768, 220, 0.98).save(os.path.join(ART, "ui_ribbon_red.png"))
    fit_canvas(k("k_rib_green"), 768, 208, 0.98).save(os.path.join(ART, "ui_ribbon_green.png"))
    nine(k("k_plaque"), 568, 219).save(os.path.join(ART, "ui_plaque.png"))
    fit_canvas(k("k_divider"), 648, 82, 0.98).save(os.path.join(ART, "ui_divider.png"))
    fit_canvas(k("k_divider"), 760, 60, 0.98).save(os.path.join(ART, "home_divider.png"))
    for kind in ["cream", "gold", "green", "locked", "red", "vhard"]:
        fit_canvas(k("k_n_" + kind), 312, 312, 0.98, valign=0.6 if kind == "vhard" else 0.5).save(os.path.join(ART, f"node_{kind}.png"))
    # portre halkasi: ip dairesi tuvalin %80'i, puskuller tasabilsin (kodda boyut 1.25x)
    r = k("k_ring")
    import numpy as np
    a = np.asarray(r).astype(int)
    tq = (a[..., 3] > 128) & (a[..., 1] > a[..., 0] + 30) & (a[..., 2] > a[..., 0] + 30)
    ys, xs = np.where(tq)
    cx, cy = (xs.min() + xs.max()) / 2, (ys.min() + ys.max()) / 2
    D = max(xs.max() - xs.min(), ys.max() - ys.min())
    S = int(D / 0.80)
    can = Image.new("RGBA", (S, S)); can.alpha_composite(r, (int(S / 2 - cx), int(S / 2 - cy)))
    can.resize((330, 330), Image.LANCZOS).save(os.path.join(ART, "portrait_ring.png"))


def main():
    os.makedirs(ART, exist_ok=True)
    bubble_btn(256, 128, 46, 12, "ui_btn")
    bubble_btn(256, 256, 124, 14, "ui_btn_circle", stitch_on=True)
    bubble_btn(128, 128, 46, 0, "ui_round", stitch_on=False)
    bubble_btn(128, 128, 61, 0, "ui_pill", stitch_on=False)
    card(256, 256, 46, "ui_card")
    card(256, 256, 46, "ui_card2", shade=False)
    border(256, 256, 46, 12, "ui_card_border")
    border(256, 256, 46, 12, "ui_card_border2")
    border(256, 128, 60, 10, "ui_pill_border")
    circle(256, "ui_circle")
    circle(256, "ui_ring", ring=22)
    shadow("ui_shadow")
    soft(512, "fx_glow", 2.2, 1.0)
    soft(128, "fx_soft", 1.6, 1.0)
    soft(384, "fx_lamp", 2.4, 0.9, (0.75, 0.95, 1.0))
    rays("fx_rays")
    bubble(128, "fx_sparkle")
    foam(256, 128, "fx_steam")
    foam(160, 480, "fx_wisp", seed=7)
    play_tri("ic_play"); question("ic_question"); motion("ic_motion"); coin_base("ic_coin_base")
    place_ai()
    fdir = os.path.join(RES, "Fonts")
    for f in ["Nunito-Bold.ttf", "Nunito-Black.ttf"]:
        shutil.copy(os.path.join("/tmp/fnt", f), os.path.join(fdir, f))
    print("tamam")


if __name__ == "__main__":
    main()
