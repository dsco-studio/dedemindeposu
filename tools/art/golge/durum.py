# ornek durum dokulari: kir (128x160, bikubik), iz (kopuk, su, kirlilik), yon
import numpy as np, cv2, sys, json
ad=sys.argv[1]; G,H=32,40; b=np.fromfile(f'dok/b{ad}.bin',np.uint8).reshape(9,H,G).astype(np.float32)/255
buy=lambda a:np.clip(cv2.resize(cv2.GaussianBlur(a,(0,0),.55),(128,160),interpolation=cv2.INTER_CUBIC),0,1)
k=[buy(x) for x in b]
A=np.stack([k[0],k[1],k[2],k[3]],-1); B=np.stack([k[4],k[5],k[6],k[7]],-1)
cv2.imwrite(f'dok/kirA_{ad}.png',cv2.cvtColor((A*255).astype(np.uint8),cv2.COLOR_RGBA2BGRA)); cv2.imwrite(f'dok/kirB_{ad}.png',cv2.cvtColor((B*255).astype(np.uint8),cv2.COLOR_RGBA2BGRA))
# iz haritasi: zemin alani x:-7..7, z:-12..12 -> 224x384 ; hali x:-4..4 z:-5..5
W,Hh=224,384; X=(np.arange(W)+.5)/W*14-7; Z=(np.arange(Hh)+.5)/Hh*24-12; xx,zz=np.meshgrid(X,Z); u=(xx+4)/8; v=(zz+5)/10
ic=(u>0)&(u<1)&(v>0)&(v<1); s=cv2.remap(np.clip(k[0]+k[1]+k[2],0,1),(u*128-.5).astype(np.float32),(v*160-.5).astype(np.float32),cv2.INTER_LINEAR,borderMode=cv2.BORDER_REPLICATE); temiz=(1-np.clip(s*1.6,0,1))*ic
ken=cv2.GaussianBlur(temiz.astype(np.float32),(0,0),6); r=np.random.RandomState(int(ad)); g=cv2.resize(r.rand(24,14).astype(np.float32),(W,Hh),interpolation=cv2.INTER_CUBIC); g2=cv2.resize(r.rand(60,36).astype(np.float32),(W,Hh),interpolation=cv2.INTER_CUBIC)
kop=np.clip((ken*(1-ken)*4-.35)*1.25*(g*.9+.35)*(.45+.75*g2),0,.95)*np.where(ic,1,.35)
su=np.clip(cv2.GaussianBlur(temiz.astype(np.float32),(0,0),9)*1.2+cv2.GaussianBlur((temiz>0.5).astype(np.float32),(0,0),22)*.9,0,1); pis=np.clip(cv2.GaussianBlur(s*ic,(0,0),8).astype(np.float32),0,1)
iz=np.stack([kop,su,pis,np.ones_like(su)],-1); cv2.imwrite(f'dok/iz_{ad}.png',cv2.cvtColor((np.clip(iz,0,1)*255).astype(np.uint8),cv2.COLOR_RGBA2BGRA))
# yon: yatay gidis gelis seritleri
yy=np.arange(160)[:,None]*np.ones((1,128)); ser=np.sign(np.sin(yy/160*2*np.pi*9)); yon=np.stack([ser*.8*.5+.5,np.full_like(ser,.5)+.1*np.sin(yy*.3),np.zeros_like(ser)],-1); yon=cv2.GaussianBlur(yon.astype(np.float32),(0,0),2.0); cv2.imwrite(f'dok/yon_{ad}.png',cv2.cvtColor((yon*255).astype(np.uint8),cv2.COLOR_RGB2BGR))
