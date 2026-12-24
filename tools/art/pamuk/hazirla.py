# Pamuk kuklasi dokulari: temiz kesim + goz varyantlari + avlu isigina uygun ton. Cikti: /home/claude/pk/doku/pm_*.png (1024x1024, taban cizgisi ve merkez KUR'da)
import cv2,numpy as np,json,os
import kes2
from kes2 import kes,KUTU
I0=kes2.I.copy(); os.makedirs('/home/claude/pk/doku',exist_ok=True)
u8=lambda a:(np.clip(a,0,1)*255).round().astype(np.uint8)
def alan(ad): b=[2*v for v in KUTU[ad]]; return I0[b[1]:b[3],b[0]:b[2]].copy()
def elips(sh,c,r,aci=0,yum=0):
    m=np.zeros(sh[:2],np.uint8); cv2.ellipse(m,(int(c[0]),int(c[1])),(int(r[0]),int(r[1])),aci,0,360,255,-1,cv2.LINE_AA); return cv2.GaussianBlur(m,(0,0),yum) if yum else m
def tasi(src,sc,dst,dc,olc=(1,1),aci=0,ayna=False,r=(62,54),mr=None,maci=0):
    """src'deki sc merkezli parca -> dst'de dc merkezine; olcek/aci/ayna; dikissiz"""
    M=np.array([[(-1 if ayna else 1)*olc[0],0,0],[0,olc[1],0]],np.float64); t=np.deg2rad(aci); R=np.array([[np.cos(t),-np.sin(t)],[np.sin(t),np.cos(t)]]); A=R@M[:,:2]; b=np.array(dc,float)-A@np.array(sc,float)
    p=cv2.warpAffine(u8(src),np.c_[A,b],(dst.shape[1],dst.shape[0]),flags=cv2.INTER_CUBIC,borderMode=cv2.BORDER_REFLECT); m=elips(dst.shape,dc,mr or r,maci); m=(m>127).astype(np.uint8)*255
    x,y,w,h=cv2.boundingRect(m); return cv2.seamlessClone(p,u8(dst),m,(x+w//2,y+h//2),cv2.NORMAL_CLONE).astype(np.float64)/255
W=alan('wink'); S=alan('surprise'); T=alan('think')
# 1) wink'in kapali goz cizgisini sil, surprise'in sag gozunu koy -> iki gozu acik (ev)
siy=((W.mean(-1)<.42)&(np.arange(W.shape[1])[None]>360)&(np.arange(W.shape[1])[None]<484)&(np.arange(W.shape[0])[:,None]>196)&(np.arange(W.shape[0])[:,None]<244)).astype(np.uint8); siy=cv2.dilate(siy,np.ones((9,9),np.uint8)); W0=cv2.inpaint(u8(W)[...,::-1],siy,5,cv2.INPAINT_TELEA)[...,::-1].astype(np.float64)/255
EV=tasi(S,(439,225),W0,(420,217),(.90,.86),0,False,mr=(66,57),maci=10)
# 2) iki gozu kapali (ev): sag = wink'in kendisi, sol = aynasi
EVK=tasi(W,(420,214),W,(253,217),(.94,1.0),-4,True,mr=(53,49),maci=-14)
# 3) dusunen: iki goz kapali
TK=tasi(W,(420,212),T,(408,262),(1.02,1.02),13,False,mr=(66,56),maci=12); TK=tasi(W,(420,212),TK,(251,218),(.90,1.0),-14,True,mr=(60,64),maci=-20)
cv2.imwrite('/tmp/gd/gozler.png',np.hstack([u8(EV)[90:380,170:530],u8(EVK)[90:380,170:530],u8(T)[90:380,160:520],u8(TK)[90:380,160:520]])[...,::-1].repeat(2,0).repeat(2,1))
np.savez_compressed('/tmp/gd/gozler.npz',EV=EV.astype(np.float32),EVK=EVK.astype(np.float32),TK=TK.astype(np.float32),W=W.astype(np.float32),T=T.astype(np.float32))
# ---------------- ton + 1024 tuval ----------------
ANK=dict(wink=(424,886),surprise=(413,878),proud=(459,878),think=(400,877),cheer=(452,894),sleep=(500,766)); KANT=1024; TAB=1000; ORT=512
ss=lambda a,b,x:(lambda t:t*t*(3-2*t))(np.clip((x-a)/(b-a),0,1))
def ton(F,uz,ad):
    F=np.clip(F,0,1); mx=F.max(-1); mn=F.min(-1); sat=(mx-mn)/np.maximum(mx,1e-3); L=F@np.array([.3,.59,.11]); y0=np.linspace(0,1,L.shape[0])[:,None]; m=(ss(.30+.06*ss(.5,.8,y0),.15+.05*ss(.5,.8,y0),sat)*ss(.22,.42,L))[...,None]      # tuy
    r=np.clip((L-.45)/.55,0,1)[...,None]; hedef=L[...,None]*((1-r)*np.array([1.055,.985,.935])+r*np.array([1.008,.999,.985])); kz=.74+.20*ss(.42,.80,np.linspace(0,1,L.shape[0]))[:,None,None]; F=F*(1-kz*m)+hedef*kz*m      # pembe-mor golge -> sicak bej (altta daha guclu)
    w=((uz>5)&(uz<16)).astype(np.float32); bb=cv2.GaussianBlur(F*w[...,None],(0,0),4); cc=cv2.GaussianBlur(w,(0,0),4); gec=ss(.004,.03,cc)[...,None]; Fk=bb/np.maximum(cc,1e-5)[...,None]; Lk=np.maximum(L,.88)[...,None]*np.array([1.0,.99,.97]); t=(1-ss(3.0,6.5,uz))[...,None]; F=F*(1-t)+(Fk*gec+np.minimum(Lk,1)*(1-gec))*t
    w=((uz>15)&(uz<46)).astype(np.float32); bb=cv2.GaussianBlur(F*w[...,None],(0,0),11); cc=cv2.GaussianBlur(w,(0,0),11); Ic=bb/np.maximum(cc,1e-5)[...,None]; mx=Ic.max(-1); doyI=(mx-Ic.min(-1))/np.maximum(mx,1e-3); Ln=F@np.array([.3,.59,.11]); LI=np.maximum(Ic@np.array([.3,.59,.11]),1e-3); n=((1-ss(14,24,uz))*ss(.30,.17,doyI)*ss(.003,.02,cc))[...,None]; F=F*(1-n)+np.clip(Ic*np.maximum(Ln/LI,.90*(1-ss(9,17,uz)))[...,None],0,1)*n; mg=(ss(.018,.06,F[...,2]-F[...,1])*ss(.05,.13,F[...,0]-F[...,1])*(1-ss(20,30,uz))*ss(.40,.52,F.mean(-1)))[...,None]; Ln=(F@np.array([.3,.59,.11]))[...,None]; F=F*(1-mg)+np.clip(Ln*1.12,0,1)*np.array([1.0,.975,.95])*mg      # kenar rengi ic komsudan; biyik beyaz
    H,W_=L.shape; y=np.linspace(0,1,H)[:,None,None]; F=F+m*ss(.55,1.0,y)*np.array([.050,.036,.012]); F=F+m*.018; return np.clip(F,0,1)
def tuval(F,a,ad,deg=0):
    ax,ay=ANK[ad]; M=np.float32([[1,0,ORT-ax],[0,1,TAB-ay]]); o=np.zeros((KANT,KANT,F.shape[2]),np.float32)
    f=cv2.warpAffine(F.astype(np.float32),M,(KANT,KANT),flags=cv2.INTER_NEAREST,borderMode=cv2.BORDER_CONSTANT); al=cv2.warpAffine(a.astype(np.float32),M,(KANT,KANT),flags=cv2.INTER_NEAREST); return f,al
def dolgu(f,al):     # saydam yerlere kenar rengi yayilir (mipmap'te koyu kenar olmasin)
    w=(al>.02).astype(np.float32); r=f*w[...,None]; g=w.copy(); out=f.copy(); eks=w<.5
    for k in (3,9,27,81,200):
        b=cv2.GaussianBlur(r,(0,0),k); c=cv2.GaussianBlur(g,(0,0),k); t=(c>.004)&eks; out[t]=(b/np.maximum(c,1e-6)[...,None])[t]; eks=eks&~t
    out[eks]=(.95,.93,.90); return out
def yaz(ad,f,al): cv2.imwrite(f'/home/claude/pk/doku/{ad}.png',np.dstack([u8(f)[...,::-1],u8(al)]))
if __name__=='__main__':
    kaynak=dict(ev=('wink',EV),dusun=('think',T),sevinc=('cheer',alan('cheer')),saskin=('surprise',S),gurur=('proud',alan('proud')),esne=('sleep',alan('sleep')))
    for ad,(poz,C) in kaynak.items():
        d=np.load(f'/tmp/gd/{poz}.npz'); a=d['a'].astype(np.float64); F=d['F'].astype(np.float64); ic=(d['uz']>16)[...,None]
        if ad=='ev': F=np.where(ic,C,F)
        if poz=='proud':      # yanak ile firca arasindaki kucuk pembe delik
            c=alan('proud'); mag=((c[...,0]-c[...,1]>.42)&(c[...,2]>.34)&(c[...,2]-c[...,1]>.16)).astype(np.uint8); mag[:,:560]=0; mag[420:]=0; mag=cv2.dilate(mag,np.ones((5,5),np.uint8)); a=np.where(cv2.GaussianBlur(mag.astype(np.float32),(0,0),1.0)>.25,np.minimum(a,1-np.clip(cv2.GaussianBlur(mag.astype(np.float32),(0,0),1.2)*1.6,0,1)),a)
        G=ton(F,d['uz'],ad); f,al=tuval(G,a,poz); yaz(ad,dolgu(f,al),al); print(ad,'tamam')
        if ad in('ev','dusun'):
            K=dict(ev=EVK,dusun=TK)[ad]; g=ton(np.where(ic,K,F),d['uz'],ad); kf,_=tuval(g,a,poz)
            m=np.zeros(K.shape[:2],np.float32)
            for c,r,ac in (((420,217),(70,60),10),((253,217),(58,54),-14)) if ad=='ev' else (((408,262),(70,60),12),((251,218),(63,67),-20)): m=np.maximum(m,elips(K.shape,c,r,ac,5).astype(np.float32)/255)
            _,mm=tuval(g,m,poz); ys,xs=np.where(mm>.004); x0,x1,y0,y1=(xs.min()-6)//4*4,(xs.max()+10)//4*4,(ys.min()-6)//4*4,(ys.max()+10)//4*4; mm[y0,:]=mm[y1-1,:]=0; yaz(ad+'_goz',kf[y0:y1,x0:x1],mm[y0:y1,x0:x1]); print(ad,'goz kutusu',x0,y0,x1,y1)
