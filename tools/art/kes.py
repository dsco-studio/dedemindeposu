"""Sprite sayfasini kes: duz renkli (magenta/pembe) zemini renk uzakligiyla saydamlastirir, parcalari bulur,
okuma sirasina (satir satir) dizer ve adlandirarak kaydeder.
python3 kes.py <sayfa.png> <cikis_klasoru> ad1,ad2,... [--en 512] [--min 0.004]"""
import sys, numpy as np
from PIL import Image
from scipy import ndimage

def key(path, t0=38, t1=110, dolu=False):
    im = Image.open(path).convert("RGB")
    arr = np.asarray(im).astype(np.float32)
    H, W = arr.shape[:2]
    c = np.concatenate([arr[:30, :30].reshape(-1, 3), arr[:30, -30:].reshape(-1, 3), arr[-30:, :30].reshape(-1, 3), arr[-30:, -30:].reshape(-1, 3)])
    bg = np.median(c, 0)
    d = np.sqrt(((arr - bg) ** 2).sum(-1))
    al = np.clip((d - t0) / (t1 - t0), 0, 1)
    k = (1 - al)[..., None]
    rgb = (arr - k * bg) / np.maximum(al[..., None], 1e-3)       # zemin rengini kenarlardan geri cikar
    # zemine dusen golge: zemin tonunda ama daha koyu pikseller -> yumusak siyah golge
    lum = arr.mean(-1); bl = bg.mean()
    v = arr - lum[..., None]; cb = bg - bl
    cos = (v * cb).sum(-1) / (np.linalg.norm(v, axis=-1) * np.linalg.norm(cb) + 1e-3)
    bgm = bg[2] - bg[1]
    if dolu:   # dikdortgen/dolu nesne (hali): golge kurali yok, ici tamamen opak
        m = ndimage.binary_fill_holes(ndimage.binary_closing(al > 0.5, iterations=4))
        al = np.maximum(al, m.astype(np.float32)); rgb = np.where(m[..., None], arr, rgb)
        return np.dstack([np.clip(rgb, 0, 255), al * 255]), bg
    R, G, B = arr[..., 0], arr[..., 1], arr[..., 2]
    # golge: zemin (magenta) yonunde ama koyu; kirmizi nesneler B~G oldugu icin disarida kalir
    sh = ((cos > 0.93) & ((B - G) > 0.35 * bgm) & ((R - G) > 0.35 * (bg[0] - bg[1])) & (lum < bl * 1.02)) | \
         (((B - G) > 0.28 * (R - G)) & ((R - G) > 30) & (lum < bl * 0.97) & (al > 0.2))
    sa = np.clip((1 - lum / bl) * 1.3, 0, 0.8)
    al = np.where(sh, sa, al)
    rgb = np.where(sh[..., None], 0, rgb)
    return np.dstack([np.clip(rgb, 0, 255), al * 255]), bg

def parts(arr, minfrac):
    H, W = arr.shape[:2]
    m = ndimage.binary_closing(arr[..., 3] > 60, iterations=5)
    m = ndimage.binary_fill_holes(m)
    lab, n = ndimage.label(ndimage.binary_dilation(m, iterations=6))
    out = []
    for i, sl in enumerate(ndimage.find_objects(lab)):
        h, w = sl[0].stop - sl[0].start, sl[1].stop - sl[1].start
        if h * w < H * W * minfrac: continue
        piece = arr[sl].copy(); piece[..., 3] *= (lab[sl] == i + 1)
        out.append(((sl[0].start + sl[0].stop) / 2, (sl[1].start + sl[1].stop) / 2, piece))
    # satir satir: once satira ayir (yukseklik araligi), sonra soldan saga
    out.sort(key=lambda t: t[0])
    rows, cur = [], []
    for o in out:
        if cur and o[0] - cur[-1][0] > max(p[2].shape[0] for p in cur) * 0.55: rows.append(cur); cur = []
        cur.append(o)
    if cur: rows.append(cur)
    res = []
    for r in rows: res += sorted(r, key=lambda t: t[1])
    return [p for _, _, p in res]

def trim(piece, pad=6):
    a = piece[..., 3] > 8
    ys, xs = np.where(a)
    p = piece[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
    c = np.zeros((p.shape[0] + 2 * pad, p.shape[1] + 2 * pad, 4), np.float32); c[pad:-pad, pad:-pad] = p
    return c

if __name__ == "__main__":
    src, out, names = sys.argv[1], sys.argv[2], sys.argv[3].split(",")
    args = sys.argv[4:]
    size = int(args[args.index("--en") + 1]) if "--en" in args else 512
    minf = float(args[args.index("--min") + 1]) if "--min" in args else 0.004
    import os; os.makedirs(out, exist_ok=True)
    arr, bg = key(src, dolu='--dolu' in args)
    ps = parts(arr, minf)
    print(src, "zemin", bg.astype(int), "parca", len(ps), "ad", len(names))
    for i, p in enumerate(ps):
        p = trim(p)
        im = Image.fromarray(p.astype(np.uint8), "RGBA")
        s = size / max(im.size)
        if s < 1: im = im.resize((round(im.width * s), round(im.height * s)), Image.LANCZOS)
        n = names[i] if i < len(names) else f"_fazla{i}"
        im.save(f"{out}/{n}.png"); print(" ", n, im.size)
