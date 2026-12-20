"""Piril Hali oynanabilir reklam: sablon.html + varlik/ -> cikti/<dil>/<ag>/index.html (+ Google zip)
python3 yap.py"""
import base64, json, zipfile, pathlib

KOK = pathlib.Path(__file__).parent
V = KOK / "varlik"
CIK = KOK / "cikti"

TEXTS = {
    "tr": dict(appName="Pırıl Halı", scrub="Parmağınla halıyı fırçala!", yourTurn="Sıra sende!", yourTurnShort="Şimdi sen temizle! Suyu idareli kullan.",
               noWater="Eyvah, su bitti!", great="Pırıl pırıl!", master="Tertemiz!", stamp="TERTEMİZ", treasure="Kayıp hazine!",
               install="İNDİR", cta="HEMEN İNDİR", endWin="Halı ustası oldun!", endFail="Az kaldı! Oyunda tekrar dene!",
               endSub="Yüzlerce halı, sevimli Pamuk ve kirin altındaki hazineler seni bekliyor"),
    "en": dict(appName="Rug Shine", scrub="Scrub the rug with your finger!", yourTurn="Your turn!", yourTurnShort="Now you clean it! Save water.",
               noWater="Oh no, out of water!", great="Sparkling!", master="Spotless!", stamp="SPOTLESS", treasure="Lost treasure!",
               install="INSTALL", cta="PLAY NOW", endWin="You're a rug master!", endFail="So close! Try the full game!",
               endSub="Hundreds of rugs, Pamuk the cat and treasures under the dirt"),
}
IMGS = {"bg": "bg.jpg", "rug1": "rug1.webp", "rug2": "rug2.webp", "pamuk_cheer": "pamuk_cheer.webp", "pamuk_proud": "pamuk_proud.webp",
        "pamuk_talk": "pamuk_talk.webp", "ring": "ring.webp", "brush": "brush.webp", "tank": "tank.webp", "sparkle": "sparkle.webp",
        "icon": "icon.jpg"}
SNDS = ["sfx_brush", "sfx_found", "sfx_win", "sfx_star", "sfx_fail", "mus"]
MIME = {".jpg": "image/jpeg", ".png": "image/png", ".webp": "image/webp"}


def uri(p, mime):
    return f"data:{mime};base64," + base64.b64encode(p.read_bytes()).decode()


def build(lang, ag):
    s = (KOK / "sablon.html").read_text(encoding="utf-8")
    files = dict(IMGS, logo=f"logo_{lang}.webp")
    imgs = {k: uri(V / f, MIME[pathlib.Path(f).suffix]) for k, f in files.items()}
    snds = {k: uri(V / f"{k}.mp3", "audio/mpeg") for k in SNDS}
    head = ""
    if ag == "google":
        head = ('<meta name="ad.size" content="width=320,height=480">\n'
                '<meta name="ad.orientation" content="portrait">\n'
                '<script type="text/javascript" src="https://tpc.googlesyndication.com/pagead/gadgets/html5/api/exitapi.js"></script>')
    elif ag == "mraid":
        head = '<script src="mraid.js"></script>'
    s = (s.replace("__LANG__", lang).replace("__HEAD__", head).replace("__APPNAME__", TEXTS[lang]["appName"])
          .replace("__TEXTS__", json.dumps(TEXTS[lang], ensure_ascii=False))
          .replace("__ANDROID_URL__", "").replace("__FONT__", uri(V / "nunito.woff2", "font/woff2"))
          .replace("__IMAGES__", json.dumps(imgs)).replace("__SOUNDS__", json.dumps(snds)))
    d = CIK / lang / ag
    d.mkdir(parents=True, exist_ok=True)
    (d / "index.html").write_text(s, encoding="utf-8")
    if ag == "google":
        with zipfile.ZipFile(CIK / f"pirilhali_oynanabilir_{lang}_google.zip", "w", zipfile.ZIP_DEFLATED) as z:
            z.write(d / "index.html", "index.html")
    return d / "index.html"


if __name__ == "__main__":
    for lang in TEXTS:
        for ag in ("genel", "mraid", "google", "meta"):
            p = build(lang, ag)
            print(p, round(p.stat().st_size / 1024), "KB")
