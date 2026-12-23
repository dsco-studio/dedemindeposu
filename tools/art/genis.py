"""Genis pencere ve acilis gorselleri: python3 genis.py  (kaynak: Resources/Art; cikti: Art/perde.jpg, Marka/acilis_yatay.png, Art/Acilis/acilis_tam.png)"""
import os
import numpy as np
from PIL import Image,ImageFilter,ImageDraw
H=os.path.dirname(os.path.abspath(__file__)); V=H+'/../../PirilHali/Assets/PirilHali/'; O=V+'Resources/Art/'; SUTUN=0.76
def kapla(im,w,h,cy=.5): r=max(w/im.width,h/im.height); im=im.resize((round(im.width*r)+1,round(im.height*r)+1),Image.LANCZOS); x=(im.width-w)//2; y=round((im.height-h)*cy); return im.crop((x,y,x+w,y+h))
# dikey acilis: avlu + Pamuk + amblem (yazisiz; logo oyunun dilinde PHApp.BootCover'da belirir). Hepsi dikey iPad'in gosterdigi 3:4 orta alanda (y 240-1680)
b=kapla(Image.open(O+'bg_home.png').convert('RGB'),1080,1920,.5).filter(ImageFilter.GaussianBlur(4.5)).convert('RGBA')
def golge(im,x,y,dy,bl,al): g=Image.new('RGBA',b.size); g.paste((20,14,10,al),(x,y+dy),im.getchannel('A')); b.alpha_composite(g.filter(ImageFilter.GaussianBlur(bl)))
g=Image.new('RGBA',b.size); ImageDraw.Draw(g).ellipse((330,1452,750,1512),fill=(16,30,34,130)); b.alpha_composite(g.filter(ImageFilter.GaussianBlur(16)))
u=Image.open(O+'pamuk_cheer.png').convert('RGBA').resize((560,560),Image.LANCZOS); b.alpha_composite(u,(260,944))
m=Image.open(V+'Marka/dsco_amblem.png').convert('RGBA'); m.thumbnail((158,158),Image.LANCZOS); golge(m,(1080-m.width)//2,1524,8,8,150); b.alpha_composite(m,((1080-m.width)//2,1524)); os.makedirs(O+'Acilis',exist_ok=True); b.convert('RGB').save(O+'Acilis/acilis_tam.png')
p=kapla(Image.open(O+'bg_home.png').convert('RGB'),1024,768,.45).filter(ImageFilter.GaussianBlur(11)); q=np.asarray(p).astype(np.float32)*0.74+np.array([6,6,6],np.float32); p=Image.fromarray(q.clip(0,255).astype(np.uint8)); p.save(O+'perde.jpg',quality=88)
# yatay acilis: oyundaki sutun duzeniyle ayni
tam=Image.open(O+'Acilis/acilis_tam.png').convert('RGB'); W,Hh=2048,1536; y=kapla(p,W,Hh); sw=round(Hh*SUTUN); x0=(W-sw)//2; g=Image.new('L',(W,Hh)); ImageDraw.Draw(g).rectangle((x0,0,x0+sw,Hh),fill=150)
y=Image.composite(Image.new('RGB',(W,Hh),(16,10,6)),y,g.filter(ImageFilter.GaussianBlur(26))); y.paste(kapla(tam,sw,Hh),(x0,0)); y.save(V+'Marka/acilis_yatay.png'); print('tamam',tam.size,p.size,y.size)
