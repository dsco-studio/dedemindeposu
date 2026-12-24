# PHIz gecis 0'in numpy ikizi: firca darbesi boyunca kopuk/su/kirlilik haritasi (224x384) + temizlenen kir. Zaman kareleri k/iz_<ad>.png, k/kirA_<ad>.png
import numpy as np, cv2, sys, json
W,H=224,384; X=(np.arange(W)+.5)/W*14-7; Z=(np.arange(H)+.5)/H*24-12; px,pz=np.meshgrid(X,Z); px=px.astype(np.float32); pz=pz.astype(np.float32)
gur=cv2.cvtColor(cv2.imread('dok/gurultu.png',-1),cv2.COLOR_BGRA2RGBA).astype(np.float32)/255
def tg(u,v,k): return cv2.remap(gur[...,k],((u%1)*512-.5).astype(np.float32),((v%1)*512-.5).astype(np.float32),cv2.INTER_LINEAR,borderMode=cv2.BORDER_WRAP)
n1=tg(px*.11,pz*.11,0)-.5; n2=tg(px*.13+.4,pz*.13+.4,1)-.5; ic=((np.abs(px)<=4.02)&(np.abs(pz)<=5.52))
gx,gz=-4.95-px,6.35-pz; gd=np.sqrt(gx*gx+gz*gz)+.001; yx,yz=gx/gd,gz/gd; kx,kz=px+.001,pz*.75+.001; kl=np.sqrt(kx*kx+kz*kz); kx/=kl; kz/=kl
P=dict(erime=.10, us=.95, hiz=.34, kur=.018, sac=.55)
P.update(json.loads(sys.argv[2]) if len(sys.argv)>2 else {})
dag=tg(px*.29,pz*.29,1)  # kume kalicilik gurultusu
c=np.zeros((H,W,3),np.float32); DT=1/40
def adim(c,dam):
    g=c[...,1]; f=np.clip(gd*1.2,0,1); vx=np.where(ic,yx*.35+kx*.30,(yx*1.35+n1*1.6)*f); vz=np.where(ic,yz*.35+kz*.30,(yz*1.35+n2*1.6)*f); s=.25+.9*g; vx=vx*s+n1*.25*g; vz=vz*s+n2*.25*g
    mx=((px-vx*DT+7)/14*W-.5).astype(np.float32); mz=((pz-vz*DT+12)/24*H-.5).astype(np.float32); d=cv2.remap(c,mx,mz,cv2.INTER_LINEAR,borderMode=cv2.BORDER_REPLICATE)
    kom=(np.roll(d,1,0)+np.roll(d,-1,0)+np.roll(d,1,1)+np.roll(d,-1,1))*.25; i3=ic
    d[...,1]+=(kom[...,1]-d[...,1])*np.where(i3,1.2,3.0)*DT; d[...,0]+=(kom[...,0]-d[...,0])*.35*DT; d[...,2]+=(kom[...,2]-d[...,2])*DT; yut=1-np.clip((gd-.55)*2.5,0,1)
    k=.45+1.1*np.clip((dag-.25)*2,0,1); d[...,0]-=DT*(np.where(i3,P['erime'],.10)*k+np.where(i3,P['us'],.35)*k*d[...,0])+yut*DT*3*d[...,0]
    d[...,1]-=DT*np.where(i3,P['kur'],.075)+yut*DT*d[...,1]; d[...,2]-=DT*np.where(i3,.03,.05)
    for (x,z,r,ko,su,ki,ka,w) in dam:
        a=1-np.clip(((px-x)**2+(pz-z)**2)/(r*r),0,1); a=a*(2-a); ben=.55+.9*tg(px*.37+w,pz*.37+w,1)
        if ko>=0: d[...,0]=np.maximum(d[...,0],d[...,0]+(ko-d[...,0])*np.clip(a*ben*P['hiz'],0,1))
        else: d[...,0]*=1+ko*a
        d[...,1]=np.clip(d[...,1]+su*a,0,1); d[...,2]+=(ki-d[...,2])*np.clip(a*ka,0,1)
    return np.clip(d,0,1)
# firca yolu: ekranda soldan saga serit serit
yol=[(-2.6,-1.6),(2.6,-1.3),(-2.6,-.9),(2.6,-.5),(-2.6,-.1),(2.6,.4),(-2.6,.8),(2.6,1.3),(-2.6,1.7)]; SN=3.0
import random; random.seed(3)
kir=np.fromfile('dok/b3.bin',np.uint8).reshape(9,40,32).astype(np.float32); hx=(np.arange(32)+.5)/32*8-4; hz=(np.arange(40)+.5)/40*11-5.5; HX,HZ=np.meshgrid(hx,hz)
def yer(t):
    q=np.clip(t/SN,0,1)*(len(yol)-1); j=min(len(yol)-2,int(q)); f=q-j; return yol[j][0]+(yol[j+1][0]-yol[j][0])*f,yol[j][1]+(yol[j+1][1]-yol[j][1])*f
kare=json.loads(sys.argv[1]) if len(sys.argv)>1 else [1.2,3.0,3.5,4.0,5.0,6.5]
t=0; son=yer(0); biri=0; ks=0
while ks<len(kare):
    dam=[]
    if t<SN:
        y=yer(t+DT); L=np.hypot(y[0]-son[0],y[1]-son[1]); n=max(1,int(L/.1))
        for i in range(1,n+1):
            x=son[0]+(y[0]-son[0])*i/n; z=son[1]+(y[1]-son[1])*i/n; m=(HX-x)**2+(HZ-z)**2<.62**2; bu=np.minimum(kir[0],np.where(m,26*.35,0)); rem=bu.sum(); kir[0]-=bu; biri+=L/n
            if biri>.2: biri=0; g=min(1,rem/90); dam.append((x,z,.78,P.get('t0',.50)+g*P.get('t1',.30),.09+g*.06,.5*g,.18+.4*g,random.random()*9))
        son=y
    c=adim(c,dam); t+=DT
    if t>=kare[ks]-1e-6:
        cv2.imwrite(f'k/iz_{ks}.png',cv2.cvtColor((np.dstack([c,np.ones((H,W),np.float32)])*255).astype(np.uint8),cv2.COLOR_RGBA2BGRA)); b=kir/255
        buy=lambda a:np.clip(cv2.resize(cv2.GaussianBlur(a,(0,0),.55),(128,160),interpolation=cv2.INTER_CUBIC),0,1); k=[buy(x) for x in b]; A=np.stack(k[:4],-1)
        cv2.imwrite(f'k/kirA_{ks}.png',cv2.cvtColor((A*255).astype(np.uint8),cv2.COLOR_RGBA2BGRA)); print(ks,round(t,2),'kopuk',c[...,0].max().round(2),c[...,0].mean().round(3)); ks+=1
