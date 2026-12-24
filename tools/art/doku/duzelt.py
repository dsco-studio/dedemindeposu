# Halilarin dokuma alanini dikdortgene oturtur (sacaksiz, pembe artiksiz) -> dok/hali/<ad>.jpg (768x960)
import cv2, numpy as np, glob, os
O='/home/claude/h3/dok/hali/'; os.makedirs(O,exist_ok=True)
def bg_uzak(im):
    lab=cv2.cvtColor(im,cv2.COLOR_BGR2LAB).astype(np.float32); hsv=cv2.cvtColor(im,cv2.COLOR_BGR2HSV); h=hsv[...,0].astype(int); s=hsv[...,1]; v=hsv[...,2]
    pembe=((h>150)&(h<172)&(s>120)&(v>90)); return ~pembe
def cizgi(xs,ys):   # saglam dogru
    p=np.polyfit(ys,xs,1)
    for _ in range(6): r=xs-np.polyval(p,ys); m=np.abs(r)<max(2.0,1.5*np.median(np.abs(r))+.5); p=np.polyfit(ys[m],xs[m],1)
    return p
ad=[]
import json
yer=json.load(open('/home/claude/h3/yer.json')) if os.path.exists('/home/claude/h3/yer.json') else None
for s in (1,2):
    im=cv2.imread(f'/home/claude/ph_art/halilar{s}.png'); m=bg_uzak(im).astype(np.uint8); mm=cv2.morphologyEx(m,cv2.MORPH_OPEN,np.ones((9,9),np.uint8)); n,lab,st,_=cv2.connectedComponentsWithStats(mm)
    K=[i for i in range(1,n) if st[i,4]>150000]; K.sort(key=lambda i:(st[i,1]//500,st[i,0])); print(s,len(K))
    for sira,i in enumerate(K):
        x,y,w,h=st[i,:4]; x0=max(0,x-14); y0=max(0,y-14); c=im[y0:y+h+14,x0:x+w+14]; q=m[y0:y+h+14,x0:x+w+14]; H,W=q.shape
        ys=np.arange(int(H*.10),int(H*.90)); L=np.array([np.argmax(q[t]>0) for t in ys]); R=np.array([W-1-np.argmax(q[t,::-1]>0) for t in ys]); pl=cizgi(L.astype(float),ys.astype(float)); pr=cizgi(R.astype(float),ys.astype(float))
        def ust(bol,ters):
            a,b=bol; g=q[:, int(W*a):int(W*b)]; g=g[::-1] if ters else g; ort=np.convolve(g.mean(1),np.ones(3)/3,'same'); t=int(np.argmax(ort>.985)); return (H-1-t) if ters else t
        T=[ust((.10,.35),0),ust((.65,.90),0)]; B=[ust((.10,.35),1),ust((.65,.90),1)]
        ad.append((s,sira,c,pl,pr,T,B,W,H))
import pickle; pickle.dump([(a[0],a[1],a[2],a[3],a[4],a[5],a[6]) for a in ad],open('/home/claude/h3/hali_ham.pkl','wb'))
t=[]
for (s,k,c,pl,pr,T,B,W,H) in ad:
    def kose(p,Y): return np.polyval(p,Y)
    kt=(T[1]-T[0])/(W*.55); kb=(B[1]-B[0])/(W*.55); yT=lambda X:T[0]+kt*(X-W*.225); yB=lambda X:B[0]+kb*(X-W*.225)
    def kes(p,f):
        X=np.polyval(p,f(W/2))
        for _ in range(4): X=np.polyval(p,f(X))
        return X,f(X)
    P=np.array([kes(pl,yT),kes(pr,yT),kes(pr,yB),kes(pl,yB)],np.float32); v=c.copy(); cv2.polylines(v,[P.astype(int).reshape(-1,1,2)],True,(0,255,0),2); v=cv2.resize(v,(330,int(v.shape[0]*330/v.shape[1])))[:420]; v=np.pad(v,((0,420-v.shape[0]),(0,0),(0,0))); cv2.putText(v,f'{s}-{k}',(8,24),0,.8,(0,255,255),2); t.append(v)
sat=[np.hstack(t[i:i+6]) for i in range(0,18,6)]; cv2.imwrite('/tmp/kose.jpg',np.vstack(sat),[1,88])
