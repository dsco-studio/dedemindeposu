"""Piril Hali 2.0 magaza gorselleri (Lokum Ustasi tarzinda): sahne zemini + egik telefon + Usta + iki renkli baslik.
python3 magaza_v2.py <ekran_turu_klasoru> <cikti_klasoru>
Ekran goruntuleri: CI ekran turu (1080x2340, <dil>_<ekran>.jpg). Zeminler oyundaki AI durak resimleri (map_N)."""
import sys, os, math
from PIL import Image, ImageDraw, ImageFont, ImageFilter, ImageEnhance, ImageChops
SHOT, OUT = sys.argv[1], sys.argv[2]
ROOT = os.path.dirname(os.path.abspath(__file__)) + "/../../PirilHali/Assets/PirilHali/Resources/"
ART, FONT = ROOT + "Art/", ROOT + "Fonts/Nunito-Black.ttf"
os.makedirs(OUT, exist_ok=True)
CREAM = (255, 255, 255); GOLD1 = (150, 240, 222); GOLD2 = (34, 174, 151); INK = (14, 44, 58)   # 21 Ara: yeni palet (Green 22AE97, Night 0E2C3A)
CREAM2 = (225, 246, 246)

# (ekran, zemin, usta, egim, usta tarafi)
SCENES = [
    ("magaza_ana", "", "pamuk_cheer", -4, "R"),
    ("magaza_oyun1", "", "pamuk_surprise", 4, "L"),
    ("magaza_oyun2", "", "pamuk_think", -4, "R"),
    ("magaza_kazan", "", "pamuk_proud", 4, "L"),
    ("magaza_yolculuk", "", "pamuk_wink", -4, "R"),
    ("avlu", "", "pamuk_cheer", 4, "L"),
    ("magaza_album", "", "pamuk_wink", -4, "R"),
]
CAP = {
 "tr": [("Halıları yıka,", "pırıl pırıl yap!"), ("Doğru aleti seç,", "her lekeyi çıkar"), ("Kirin altında", "kayıp hazineler!"),
        ("Suyu idareli kullan,", "yıldızları topla!"), ("Mahallenin halıları", "sana emanet!"), ("Dükkânı ve avluyu", "jetonlarla döşe"), ("Türkiye'nin halıları", "albümünde")],
 "en": [("Wash the rugs,", "make them shine!"), ("Pick the right tool,", "beat every stain"), ("Lost treasures", "under the dirt!"),
        ("Save water,", "collect the stars!"), ("Deliver every", "customer's order!"), ("Decorate the shop", "and the courtyard"), ("Turkey's famous rugs", "in your album")],
 "de": [("Wasch die Teppiche,", "bring sie zum Glänzen!"), ("Wähle das Werkzeug,", "besiege jeden Fleck"), ("Verlorene Schätze", "unter dem Schmutz!"),
        ("Spar Wasser,", "sammle Sterne!"), ("Erfülle jede", "Kundenbestellung!"), ("Richte Laden", "und Innenhof ein"), ("Türkische Teppiche", "in deinem Album")],
 "az": [("Xalçaları yu,", "parıl-parıl et!"), ("Düzgün aləti seç,", "hər ləkəni çıxar"), ("Kirin altında", "itmiş xəzinələr!"),
        ("Suya qənaət et,", "ulduzları topla!"), ("Məhəllənin xalçaları", "sənə əmanət!"), ("Dükanı və həyəti", "jetonlarla bəzə"), ("Türkiyə xalçaları", "albomunda")],
}

def cover(im, W, H):
    r = max(W / im.width, H / im.height)
    im = im.resize((round(im.width * r), round(im.height * r)), Image.LANCZOS)
    x, y = (im.width - W) // 2, (im.height - H) // 2
    return im.crop((x, y, x + W, y + H))

def text_img(s, size, fill_top, fill_bot, stroke):
    f = ImageFont.truetype(FONT, size)
    l, t, r, b = f.getbbox(s, stroke_width=stroke)
    w, h = r - l + 40, b - t + 40
    mask = Image.new("L", (w, h), 0); ImageDraw.Draw(mask).text((20 - l, 20 - t), s, font=f, fill=255)
    smask = Image.new("L", (w, h), 0); ImageDraw.Draw(smask).text((20 - l, 20 - t), s, font=f, fill=255, stroke_width=stroke, stroke_fill=255)
    grad = Image.new("RGB", (1, h))
    for y in range(h):
        k = y / max(1, h - 1); grad.putpixel((0, y), tuple(round(fill_top[i] + (fill_bot[i] - fill_top[i]) * k) for i in range(3)))
    grad = grad.resize((w, h))
    out = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    # golge
    sh = Image.new("RGBA", (w, h), (4, 20, 28, 0)); sh.putalpha(smask.filter(ImageFilter.GaussianBlur(6)).point(lambda v: v * 0.7))
    out.alpha_composite(sh, (0, 0)) if False else None
    base = Image.new("RGBA", (w, h), INK + (0,)); base.putalpha(smask)
    fillim = grad.convert("RGBA"); fillim.putalpha(mask)
    canvas = Image.new("RGBA", (w + 0, h + 10), (0, 0, 0, 0))
    canvas.alpha_composite(sh, (0, 8)); canvas.alpha_composite(base, (0, 0)); canvas.alpha_composite(fillim, (0, 0))
    return canvas

def fit_text(s, maxw, size, *a):
    while True:
        t = text_img(s, size, *a)
        if t.width <= maxw or size < 18: return t
        size -= 4 if size > 44 else 1

def phone(shot, w):
    h = round(w * shot.height / shot.width)
    tab = shot.width / shot.height > 0.6      # iPad ekrani: ince cerceve, az yuvarlak kose
    b = round(w * (0.030 if tab else 0.045))   # cerceve
    R = round(w * (0.058 if tab else 0.11))
    W, H = w + 2 * b, h + 2 * b
    ph = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    m = Image.new("L", (W, H), 0); ImageDraw.Draw(m).rounded_rectangle([0, 0, W - 1, H - 1], R, fill=255)
    body = Image.new("RGBA", (W, H), (14, 44, 58, 255)); body.putalpha(m)
    ph.alpha_composite(body)
    ImageDraw.Draw(ph).rounded_rectangle([3, 3, W - 4, H - 4], R - 2, outline=(34, 174, 151, 255), width=max(4, b // 5))
    sm = Image.new("L", (w, h), 0); ImageDraw.Draw(sm).rounded_rectangle([0, 0, w - 1, h - 1], R - b, fill=255)
    sc = shot.convert("RGBA").resize((w, h), Image.LANCZOS); sc.putalpha(sm)
    ph.alpha_composite(sc, (b, b))
    return ph

def bubble(d):
    """yari saydam sabun kabarcigi (kenar parlak, ici acik, ustte isik)"""
    k = 4; D = d * k
    im = Image.new("RGBA", (D, D), (0, 0, 0, 0)); dr = ImageDraw.Draw(im)
    dr.ellipse([0, 0, D - 1, D - 1], fill=(220, 240, 255, 40), outline=(255, 255, 255, 190), width=max(2, D // 22))
    dr.ellipse([D * 0.2, D * 0.16, D * 0.42, D * 0.34], fill=(255, 255, 255, 200))
    dr.arc([D * 0.1, D * 0.1, D * 0.9, D * 0.9], 200, 260, fill=(255, 200, 240, 150), width=max(2, D // 30))
    return im.resize((d, d), Image.LANCZOS)

def shadowed(im, blur, off, alpha=0.55):
    pad = blur * 3
    c = Image.new("RGBA", (im.width + 2 * pad, im.height + 2 * pad), (0, 0, 0, 0))
    sh = Image.new("RGBA", im.size, (4, 20, 28, 0)); sh.putalpha(im.split()[3].point(lambda v: v * alpha))
    c.alpha_composite(sh, (pad + off[0], pad + off[1])); c = c.filter(ImageFilter.GaussianBlur(blur))
    c.alpha_composite(im, (pad, pad))
    return c, pad

HERE = os.path.dirname(os.path.abspath(__file__))
_pano = {}
def panorama(W, H, n):
    """Iki AI manzarasini (Ege kasabasi -> Isparta, Kayseri -> Kapalicarsi) yumusak gecisle birlestirir.
    Kareler bu tek resimden kesilir -> magaza sayfasinda butunluk."""
    key = (W, H, n)
    if key in _pano: return _pano[key]
    A = Image.open(HERE + "/pano_a.jpg").convert("RGB"); B = Image.open(HERE + "/pano_b.jpg").convert("RGB")
    need = W * n
    h = H
    while True:
        a = A.resize((round(A.width * h / A.height), h), Image.LANCZOS); b = B.resize((round(B.width * h / B.height), h), Image.LANCZOS)
        ov = round(a.width * 0.10)
        tot = a.width + b.width - ov
        if tot >= need: break
        h = round(h * need / tot) + 2
    P = Image.new("RGB", (tot, h)); P.paste(a, (0, 0))
    m = Image.new("L", (b.width, h), 255)
    gr = Image.linear_gradient("L").rotate(90).resize((ov, h))   # soldan saga 0->255
    m.paste(gr.transpose(Image.FLIP_LEFT_RIGHT).point(lambda v: 255 - v), (0, 0))
    P.paste(b, (a.width - ov, 0), m)
    # dikeyde H'ye kirp (alt kisim daha onemli), yatayda ortala
    y0 = max(0, round((h - H) * 0.75)); x0 = (tot - need) // 2
    P = P.crop((x0, y0, x0 + need, y0 + H))
    P = ImageEnhance.Color(P).enhance(1.05).convert("RGBA")
    # ust kararti (baslik okunur)
    g = Image.new("L", (1, H))
    for y in range(H): g.putpixel((0, y), round(max(0, 1 - y / (H * 0.40)) ** 1.4 * 170))
    dark = Image.new("RGBA", (need, H), (14, 44, 58, 255)); dark.putalpha(g.resize((need, H))); P.alpha_composite(dark)
    _pano[key] = P
    return P

def compose(lang, idx, W, H):
    scr, bg, usta, tilt, side = SCENES[idx]
    shot = Image.open(f"{SHOT}/{lang}_{scr}.jpg").convert("RGB")
    can = panorama(W, H, len(SCENES)).crop((idx * W, 0, idx * W + W, H)).copy()
    # baslik
    l1, l2 = CAP[lang][idx]
    t1 = fit_text(l1, W * 0.92, round(W * 0.105), CREAM, CREAM2, round(W * 0.009))
    t2 = fit_text(l2, W * 0.92, round(W * 0.105), GOLD1, GOLD2, round(W * 0.009))
    y0 = round(H * 0.035)
    can.alpha_composite(t1, ((W - t1.width) // 2, y0))
    can.alpha_composite(t2, ((W - t2.width) // 2, y0 + t1.height - round(W * 0.03)))
    top = y0 + t1.height + t2.height - round(W * 0.03)
    # telefon
    tab = shot.width / shot.height > 0.6
    pw = round(W * (0.70 if not tab else 0.74 if H / W < 1.5 else 0.86))   # tablet ekrani daha genis durur
    if H / W < 1.6 and not tab: pw = round(min(pw, (H - top - H * 0.03) / 2.35))   # iPad: telefon tamamen sigsin
    ph = phone(shot, pw).rotate(tilt, resample=Image.BICUBIC, expand=True)
    phs, pad = shadowed(ph, round(W * 0.02), (round(W * 0.012), round(W * 0.02)))
    px = (W - phs.width) // 2 + (round(W * 0.05) if side == "L" else -round(W * 0.05))
    py = top + round(H * 0.012) - pad
    can.alpha_composite(phs, (px, py))
    # usta (her karede degil: 1, 3, 5, 7)
    if idx % 2 == 1: return can.convert("RGB")
    u = Image.open(ART + usta + ".png").convert("RGBA")
    uw = round(W * (0.46 if H / W > 2 else 0.36)); u = u.resize((uw, round(u.height * uw / u.width)), Image.LANCZOS)
    if side == "L": u = u.transpose(Image.FLIP_LEFT_RIGHT)
    us, upad = shadowed(u, round(W * 0.012), (0, round(W * 0.01)), 0.5)
    ux = (W - uw - round(W * 0.02)) if side == "R" else round(W * 0.02)
    can.alpha_composite(us, (ux - upad, H - u.height + round(H * 0.015) - upad))
    # sabun kabarciklari
    for (fx, fy, s_) in [(0.08, 0.36, 0.07), (0.9, 0.30, 0.05), (0.88, 0.62, 0.04), (0.12, 0.6, 0.035)]:
        can.alpha_composite(bubble(round(W * s_)), (round(W * fx), round(H * fy)))
    return can.convert("RGB")

TAG = {"tr": "HALI YIKAMA", "en": "CARPET CLEANING", "de": "TEPPICHREINIGUNG", "az": "XALÇA YUMA"}

def header(lang, W=1024, H=500):
    """Google Play one cikan gorsel: manzara + logo + kirmizi serit + Usta."""
    A = Image.open(ART + "bg_home.png").convert("RGB")
    can = cover(A, W, H).convert("RGBA")
    g = Image.new("L", (W, 1))
    for x in range(W): g.putpixel((x, 0), round(max(0, 1 - abs(x - W * 0.35) / (W * 0.45)) * 120))
    dk = Image.new("RGBA", (W, H), (14, 44, 58, 255)); dk.putalpha(g.resize((W, H))); can.alpha_composite(dk)
    logo = Image.open(ART + ("logo_tr" if lang == "tr" else "logo_en") + ".png").convert("RGBA")
    lw = round(W * 0.44); logo = logo.resize((lw, round(logo.height * lw / logo.width)), Image.LANCZOS)
    ls, lp = shadowed(logo, 8, (0, 6), 0.6)
    lx = round(W * 0.35 - lw / 2); ly = round(H * (0.045 if lang == "tr" else 0.09))   # tr logosu daha uzun: serit altta kesilmesin
    can.alpha_composite(ls, (lx - lp, ly - lp))
    rib = Image.open(ART + "ui_ribbon_red.png").convert("RGBA")
    rw = round(W * 0.50); rib = rib.resize((rw, round(rib.height * rw / rib.width)), Image.LANCZOS)
    ry = ly + logo.height - round(H * 0.02)
    can.alpha_composite(rib, (round(W * 0.35 - rw / 2), ry))
    t = fit_text(TAG[lang], rw * 0.71, round(H * 0.075), CREAM, CREAM2, 3)
    can.alpha_composite(t, (round(W * 0.35 - t.width / 2), ry + round(rib.height * 0.434) - (t.height - 10) // 2))
    u = Image.open(ART + "pamuk_cheer.png").convert("RGBA")
    uw = round(W * 0.38); uh = round(u.height * uw / u.width); u = u.resize((uw, uh), Image.LANCZOS)
    us, up = shadowed(u, 8, (0, 6), 0.5)
    can.alpha_composite(us, (W - u.width - round(W * 0.02) - up, H - uh + round(H * 0.04) - up))
    return can.convert("RGB")

def header_asc(lang, W=3840, H=1646):
    """App Store urun sayfasi basligi (Header): manzara + ortada logo/serit + yaninda Usta.
    Telefonda yanlar kirpilabildigi icin her sey ortadaki ~%55'lik bantta."""
    A = Image.open(HERE + "/pano_a.jpg").convert("RGB")   # bg_home 810 px: 3840 icin fazla bulanik
    can = cover(A, W, H).convert("RGBA")
    g = Image.new("L", (W, H))
    for y in range(0, H, 2):
        for x in range(0, W, 8):
            d = ((x - W * 0.5) / (W * 0.42)) ** 2 + ((y - H * 0.45) / (H * 0.55)) ** 2
            g.putpixel((x, y), round(max(0, 1 - d) * 110))
    g = g.resize((W // 8, H // 2)).resize((W, H), Image.BILINEAR)
    dk = Image.new("RGBA", (W, H), (14, 44, 58, 255)); dk.putalpha(g); can.alpha_composite(dk)
    cx = W * 0.38
    logo = Image.open(ART + ("logo_tr" if lang == "tr" else "logo_en") + ".png").convert("RGBA")
    lw = round(W * 0.28); logo = logo.resize((lw, round(logo.height * lw / logo.width)), Image.LANCZOS)
    ls, lp = shadowed(logo, 18, (0, 14), 0.6)
    lx = round(cx - lw / 2); ly = round(H * 0.16)
    can.alpha_composite(ls, (lx - lp, ly - lp))
    rib = Image.open(ART + "ui_ribbon_red.png").convert("RGBA")
    rw = round(W * 0.30); rib = rib.resize((rw, round(rib.height * rw / rib.width)), Image.LANCZOS)
    ry = ly + logo.height - round(H * 0.02)
    can.alpha_composite(rib, (round(cx - rw / 2), ry))
    t = fit_text(TAG[lang], rw * 0.62, round(H * 0.075), CREAM, CREAM2, 6)
    can.alpha_composite(t, (round(cx - t.width / 2), ry + round(rib.height * 0.434) - (t.height - 10) // 2))
    u = Image.open(ART + "pamuk_cheer.png").convert("RGBA")
    uh = round(H * 0.80); uw = round(u.width * uh / u.height); u = u.resize((uw, uh), Image.LANCZOS)
    us, up = shadowed(u, 18, (0, 14), 0.5)
    can.alpha_composite(us, (round(W * 0.765 - uw / 2) - up, H - uh + round(H * 0.03) - up))
    return can.convert("RGB")

if __name__ == "__main__":
    langs = sys.argv[3].split(",") if len(sys.argv) > 3 else ["tr", "en", "de", "az"]
    for lang in langs:
        for i in range(len(SCENES)):
            compose(lang, i, 1290, 2796).save(f"{OUT}/ios_{lang}_{i+1}.png")
            compose(lang, i, 1080, 1920).save(f"{OUT}/play_{lang}_{i+1}.png")
        header(lang).save(f"{OUT}/play_{lang}_one_cikan_1024x500.png")
        header_asc(lang).save(f"{OUT}/ios_header_{lang}_3840x1646.jpg", quality=92)
        print(lang, "tamam")

