"""Iki panelli (diptik) gorseli ortadaki magenta ciziginden boler, her paneli 9:16 kirpip 1080x1920 kaydeder.
python3 ikiye.py <gorsel> <sol_cikis.png> <sag_cikis.png> [--sol-kayma 0.5] [--sag-kayma 0.5]"""
import sys, numpy as np
from PIL import Image
src, a, b = sys.argv[1:4]
args = sys.argv[4:]
kl = float(args[args.index("--sol-kayma") + 1]) if "--sol-kayma" in args else 0.5
kr = float(args[args.index("--sag-kayma") + 1]) if "--sag-kayma" in args else 0.5
im = Image.open(src).convert("RGB"); arr = np.asarray(im).astype(int)
W, H = im.size
r, g, bl = arr[..., 0], arr[..., 1], arr[..., 2]
mag = ((r > 150) & (bl > 90) & (g < 90)).mean(0)          # sutun basina magenta orani
mid = range(int(W * 0.42), int(W * 0.58))
cols = [x for x in mid if mag[x] > 0.6]
g0, g1 = (min(cols), max(cols)) if cols else (W // 2, W // 2)
pad = 6
L = im.crop((0, 0, g0 - pad, H)); R = im.crop((g1 + 1 + pad, 0, W, H))
def fit(p, k):
    w, h = p.size; tw = round(h * 9 / 16)
    if tw <= w: x = round((w - tw) * k); p = p.crop((x, 0, x + tw, h))
    else: th = round(w * 16 / 9); y = (h - th) // 2; p = p.crop((0, max(0, y), w, max(0, y) + th))
    return p.resize((1080, 1920), Image.LANCZOS)
fit(L, kl).save(a); fit(R, kr).save(b)
print(src, "cizgi", g0, g1, "->", a, b)
