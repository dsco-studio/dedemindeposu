"""Piril Hali gorsellerini Unity Resources/Art altina yerlestirir (kaynak: /home/claude/ph_art).
python3 yerlestir_ph.py [kaynak] [Assets/PirilHali/Resources]"""
import sys, os, glob, shutil
from PIL import Image, ImageFilter, ImageEnhance
SRC = sys.argv[1] if len(sys.argv) > 1 else "/home/claude/ph_art"
RES = sys.argv[2] if len(sys.argv) > 2 else os.path.join(os.path.dirname(__file__), "../../PirilHali/Assets/PirilHali/Resources")
ART = os.path.join(RES, "Art")
os.makedirs(ART + "/Carpets", exist_ok=True); os.makedirs(ART + "/Shop", exist_ok=True); os.makedirs(ART + "/Obj", exist_ok=True)

def fit(im, size):
    im = im.copy(); s = size / max(im.size)
    if s < 1: im = im.resize((round(im.width * s), round(im.height * s)), Image.LANCZOS)
    return im

# halilar: alfa kutusuna kirp, 720x900'e (0.8) sigdir (saçaklar dahil)
for f in sorted(glob.glob(SRC + "/halilar/*.png")):
    im = Image.open(f).convert("RGBA"); im = im.crop(im.getbbox())
    im = im.resize((720, 900), Image.LANCZOS)
    im.save(f"{ART}/Carpets/{os.path.basename(f)}")
# maskot, aletler, nesneler
for f in glob.glob(SRC + "/cikti2/pamuk_*.png"): fit(Image.open(f), 512).save(f"{ART}/{os.path.basename(f)}")
for f in glob.glob(SRC + "/cikti2/ic_*.png"): fit(Image.open(f), 256).save(f"{ART}/{os.path.basename(f)}")
for f in glob.glob(SRC + "/cikti2/ob_*.png") + glob.glob(SRC + "/cikti2/it_*.png"): fit(Image.open(f), 192).save(f"{ART}/Obj/{os.path.basename(f)}")
for f in glob.glob(SRC + "/dukkan/*.png"): fit(Image.open(f), 384).save(f"{ART}/Shop/{os.path.basename(f)}")
# arka planlar (1080x1920 -> 720x1280 yeter, telefonda yumusak)
for f in glob.glob(SRC + "/arka/*.png"):
    n = os.path.basename(f)
    Image.open(f).convert("RGB").resize((810, 1440), Image.LANCZOS).save(f"{ART}/{n}")
# logolar
for n in ["logo_tr", "logo_en"]: fit(Image.open(f"{SRC}/logo/{n}.png"), 1024).save(f"{ART}/{n}.png")
# uygulama ikonu
ic = Image.open(SRC + "/ikon_kaynak.png").convert("RGB").resize((1024, 1024), Image.LANCZOS)
ic.save(f"{ART}/app_icon_1024.png")
# acilis: Usak arka plani (hafif bulanik/koyu) + logo + Pamuk
bg = Image.open(SRC + "/arka/map_1.png").convert("RGB").resize((1080, 1920), Image.LANCZOS)
bg = ImageEnhance.Brightness(bg.filter(ImageFilter.GaussianBlur(6))).enhance(0.8).convert("RGBA")
lg = fit(Image.open(SRC + "/logo/logo_tr.png"), 900)
bg.alpha_composite(lg, ((1080 - lg.width) // 2, 430))
pm = fit(Image.open(SRC + "/cikti2/pamuk_cheer.png"), 560)
bg.alpha_composite(pm, ((1080 - pm.width) // 2, 1080))
os.makedirs(ART + "/Acilis", exist_ok=True)
bg.convert("RGB").save(ART + "/Acilis/acilis_tam.png")
print("tamam")
