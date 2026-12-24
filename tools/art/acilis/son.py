# acilis resmi bitirme: kucult, hafif parilti, sabun baloncuklari, amblem. python3 son.py <ham.png> <cikti.png> <oyun>
import cv2,numpy as np,sys
def ss(a,b,x): t=np.clip((x-a)/(b-a),0,1); return t*t*(3-2*t)
def balon(im,cx,cy,r,ton=0,al=1.0,bul=0):
    H,W=im.shape[:2]; R=int(r*1.15+6+bul*3); x0,x1,y0,y1=max(0,int(cx)-R),min(W,int(cx)+R),max(0,int(cy)-R),min(H,int(cy)+R)
    if x1<=x0 or y1<=y0: return
    yy,xx=np.mgrid[y0:y1,x0:x1]; X=(xx+.5-cx)/r; Y=(yy+.5-cy)/r; d=np.hypot(X,Y); ic=ss(1.0,1.0-2.2/r,d); an=np.arctan2(Y,X)
    faz=d**3*1.5+.18*np.sin(an*2+ton*5)+.10*np.sin(an*5+ton*9)+ton; ren=np.stack([.5+.5*np.cos(6.283*(faz+p)) for p in (.62,.33,0.0)],-1); ren=.62*ren+.38      # bgr
    ken=d**5; a=(.07+.80*ken)*ic; c=ren
    par=np.exp(-(((X*.8+Y*.6+.52)/.10)**2+((X*.6-Y*.8)/.30)**2)*1.2)*.95+np.exp(-(((X-.42)/.11)**2+((Y-.46)/.07)**2)*1.3)*.55+np.exp(-(((X+.62)/.07)**2+((Y+.10)/.09)**2))*.5
    par=par*ic; A=np.clip(a+par,0,1)*al; c=(c*a[...,None]+par[...,None])/np.maximum(a+par,1e-4)[...,None]
    if bul: A=cv2.GaussianBlur(A,(0,0),bul); c=cv2.GaussianBlur(c,(0,0),bul)
    b=im[y0:y1,x0:x1]; im[y0:y1,x0:x1]=b*(1-A[...,None])+np.clip(c,0,1)*A[...,None]
def amblem(im,cx=540,cy=1580,en=170):
    m=cv2.imread('/home/claude/pati/tools/art/dsco_amblem.png',cv2.IMREAD_UNCHANGED).astype(np.float32)/255; m=m[20:1004,11:1013]; h=round(en*m.shape[0]/m.shape[1]); a=m[...,3:]; p=cv2.resize(m[...,:3]*a,(en,h),interpolation=cv2.INTER_AREA); a=cv2.resize(a,(en,h),interpolation=cv2.INTER_AREA)
    x0,y0=cx-en//2,cy-h//2; G=np.zeros(im.shape[:2],np.float32); G[y0+8:y0+8+h,x0:x0+en]=a; G=cv2.GaussianBlur(G,(0,0),11)*.55; im*=(1-G[...,None]*(1-np.array([.16,.10,.06])))
    im[y0:y0+h,x0:x0+en]=im[y0:y0+h,x0:x0+en]*(1-a[...,None])+p
def parla(im,g=.10,e=.82):
    k=cv2.resize(im,None,fx=.25,fy=.25,interpolation=cv2.INTER_AREA); l=k.max(-1,keepdims=True); k=k*ss(e,1.0,l); k=cv2.GaussianBlur(k,(0,0),14); return 1-(1-im)*(1-g*cv2.resize(k,(im.shape[1],im.shape[0]),interpolation=cv2.INTER_LINEAR))
def oku(f,w=1080,h=1920): i=cv2.imread(f)[...,:3]; return cv2.resize(i,(w,h),interpolation=cv2.INTER_AREA).astype(np.float32)/255
if __name__=='__main__':
    im=oku(sys.argv[1]); im=np.clip(parla(im,.10),0,1)
    B=[(150,1010,46,.1,0),(212,1112,24,.5,0),(108,860,30,.8,0),(905,985,54,.35,0),(842,1096,22,.9,0),(972,820,26,.6,0),(330,1172,18,.2,0),(735,1190,20,.75,0),(905,560,36,.45,0),(168,596,40,.25,0),(256,520,20,.65,0),(812,470,22,.15,0),(500,560,17,.4,0),(60,1235,34,.55,0),(1010,1130,30,.05,0),(600,1225,14,.3,0),(965,1290,16,.8,0)]
    for x,y,r,t,b in B: balon(im,x,y,r,t,1.0,b)
    balon(im,985,300,78,.3,.75,5); balon(im,70,1390,92,.7,.70,6)
    amblem(im); cv2.imwrite(sys.argv[2],(np.clip(im,0,1)*255+.5).astype(np.uint8))
