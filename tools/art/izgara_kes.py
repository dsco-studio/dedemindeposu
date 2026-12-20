"""Izgara (NxN) sprite sayfasini hucre hucre keser. Magenta zemin kes.key ile, hazir saydam sayfa alfa ile.
python3 izgara_kes.py <sayfa.png> <cikis> <N> ad1,ad2,... [--en 256]   (ad '-' = atla)"""
import sys, os, numpy as np
from PIL import Image
sys.path.insert(0, os.path.dirname(__file__))
from kes import key, trim
src, out, N, names = sys.argv[1], sys.argv[2], int(sys.argv[3]), sys.argv[4].split(",")
size = int(sys.argv[sys.argv.index("--en") + 1]) if "--en" in sys.argv else 256
os.makedirs(out, exist_ok=True)
im = Image.open(src)
if im.mode == "RGBA" and np.asarray(im)[..., 3].min() < 10:
    arr = np.asarray(im).astype(np.float32)
else:
    arr, _ = key(src)
H, W = arr.shape[:2]; ch, cw = H / N, W / N
for k, n in enumerate(names):
    if n == "-": continue
    r, c = divmod(k, N)
    cell = arr[int(r * ch):int((r + 1) * ch), int(c * cw):int((c + 1) * cw)].copy()
    cell[..., 3] = np.where(cell[..., 3] < 12, 0, cell[..., 3])
    from scipy import ndimage
    lab, nl = ndimage.label(ndimage.binary_dilation(cell[..., 3] > 30, iterations=3))
    h, w = lab.shape
    for i in range(1, nl + 1):   # komsu hucreden tasan kirintilar: kenara degen kucuk parcalar
        m = lab == i
        ys, xs = np.where(m)
        kenar = ys.min() == 0 or xs.min() == 0 or ys.max() == h - 1 or xs.max() == w - 1
        if kenar and m.sum() < 0.08 * h * w: cell[..., 3][m] = 0
    p = trim(cell, pad=4)
    img = Image.fromarray(np.clip(p, 0, 255).astype(np.uint8), "RGBA")
    s = (size - 8) / max(img.size)
    img = img.resize((max(1, round(img.width * s)), max(1, round(img.height * s))), Image.LANCZOS)
    can = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    can.alpha_composite(img, ((size - img.width) // 2, (size - img.height) // 2))
    can.save(f"{out}/{n}.png"); print(n, img.size)
