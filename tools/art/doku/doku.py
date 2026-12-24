# Uretilen ortak dokular (hepsi doseli): kopuk, ilmek, gurultu, tel (tuy)
import numpy as np, cv2, sys
rng=np.random.RandomState(7); D='/home/claude/h3/dok/'
def normal(h,k):
    gx=(np.roll(h,-1,1)-np.roll(h,1,1))*k; gy=(np.roll(h,-1,0)-np.roll(h,1,0))*k; n=np.stack([-gx,gy,np.ones_like(h)],-1); return n/np.linalg.norm(n,axis=-1,keepdims=True)
def fbm(n,f0,okt,per=0.5,tohum=0):
    r=np.random.RandomState(tohum); out=np.zeros((n,n),np.float32); a=1; t=0
    for o in range(okt):
        f=f0*2**o; g=r.rand(f,f).astype(np.float32); g=np.pad(g,2,mode='wrap'); s=n/f
        x=(np.arange(n)+.5)/s-.5+2; m1,m2=np.meshgrid(x,x); out+=a*cv2.remap(g,m1.astype(np.float32),m2.astype(np.float32),cv2.INTER_CUBIC); t+=a; a*=per
    out/=t; lo,hi=np.percentile(out,.5),np.percentile(out,99.5); return np.clip((out-lo)/(hi-lo),0,1)
def kure_yigini(n,adet,rmin,rmax,us):
    h=np.zeros((n,n),np.float32); kim=np.zeros((n,n),np.float32); yy,xx=np.mgrid[0:n,0:n].astype(np.float32)
    R=rmin+(rmax-rmin)*rng.rand(adet)**us
    for r in sorted(R,reverse=True):
        cx,cy=rng.rand(2)*n; k=rng.rand(); q=int(r)+2
        ix=(np.arange(int(cx)-q,int(cx)+q+1)); iy=(np.arange(int(cy)-q,int(cy)+q+1)); X,Y=np.meshgrid(ix-cx,iy-cy); d2=X*X+Y*Y; z=np.sqrt(np.maximum(r*r-d2,0))*0.92+ (rng.rand()*rmax*0.25)*(d2<r*r); jx,jy=np.meshgrid(ix%n,iy%n); eski=h[jy,jx]; m=z>eski; h[jy,jx]=np.where(m,z,eski); kim[jy,jx]=np.where(m,k,kim[jy,jx])
    return h,kim
def yaz(ad,*k): im=np.stack([np.clip(c,0,1) for c in k],-1); im=(im*255+.5).astype(np.uint8); cv2.imwrite(D+ad,cv2.cvtColor(im,cv2.COLOR_RGBA2BGRA if im.shape[2]==4 else cv2.COLOR_RGB2BGR)); print(ad,im.shape)
# kopuk: normal xy, yukseklik, balon kimligi
h,kim=kure_yigini(512,2600,5,34,3.2); h/=h.max(); N=normal(cv2.GaussianBlur(np.pad(h,8,mode='wrap'),(0,0),.8)[8:-8,8:-8],512*.045); yaz('kopuk.png',N[...,0]*.5+.5,N[...,1]*.5+.5,h**.8,kim)
# ilmek: 16x16 dugum, her biri 32 px; sirali, hafif kayik yun ilmekleri
n=512; m=16; c=n//m; H=np.zeros((n,n),np.float32); T=np.zeros((n,n),np.float32); yy,xx=np.mgrid[0:n,0:n].astype(np.float32)
for j in range(m):
    for i in range(m):
        cx=(i+.5+rng.normal()*.06)*c; cy=(j+.5+rng.normal()*.05)*c; rx=c*(.56+rng.rand()*.06); ry=c*(.60+rng.rand()*.06); a=rng.normal()*.22; dx=(xx-cx+n/2)%n-n/2; dy=(yy-cy+n/2)%n-n/2; u=(dx*np.cos(a)+dy*np.sin(a))/rx; v=(-dx*np.sin(a)+dy*np.cos(a))/ry
        z=np.maximum(1-(np.abs(u)**2.4+np.abs(v)**2.4),0)**.55*(.86+rng.rand()*.14); tel=.5+.5*np.sin((u*2.2+v*1.2)*6.0+rng.rand()*6); z=z*(.90+.10*tel); mm=z>H; H=np.where(mm,z,H); T=np.where(mm,rng.rand(),T)
N=normal(H,3.4); yaz('ilmek.png',N[...,0]*.5+.5,N[...,1]*.5+.5,H,T)
# gurultu: iri, orta, ince fbm + tane
yaz('gurultu.png',fbm(512,4,6,.52,1),fbm(512,16,5,.55,2),fbm(512,5,4,.45,3),np.clip(rng.rand(512,512)*.6+fbm(512,64,3,.6,4)*.4,0,1))
# tel: kedi tuyu; R kapsama, G telin esigi, BA normal
n=1024; R=np.zeros((n,n),np.uint8); G=np.zeros((n,n),np.uint8); S=4
def tel_ciz(R,G,k):
    x,y=rng.rand(2)*n; a=rng.rand()*6.28; eg=rng.normal()*.035; L=int(60+rng.rand()*130); es=int(20+rng.rand()*230); P=[]
    for s in range(L//4): a+=eg+rng.normal()*.05; x+=np.cos(a)*4; y+=np.sin(a)*4; P.append((x,y))
    P=np.array(P)
    for ox in(-n,0,n):
        for oy in(-n,0,n):
            q=P+[ox,oy]
            if q[:,0].max()<-9 or q[:,0].min()>n+9 or q[:,1].max()<-9 or q[:,1].min()>n+9: continue
            qi=(q*16).astype(np.int32).reshape(-1,1,2); cv2.polylines(G,[qi],False,es,4,cv2.LINE_8,4); cv2.polylines(R,[qi],False,255,2,cv2.LINE_AA,4)
for k in range(1500): tel_ciz(R,G,k)
Rf=R.astype(np.float32)/255; N=normal(cv2.GaussianBlur(Rf,(0,0),1.2),2.5); yaz('tel.png',Rf,G/255.,N[...,0]*.5+.5,N[...,1]*.5+.5)
