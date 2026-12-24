# parcacik atlasi 4x4 (her goz 128): 0 nokta 1 halka 2 balon 3 damla 4 kopuk 5 pirilti 6 buhar 7 tacyaprak 8 kil 9 toz 10 konfeti 11 yaprak 12 kalp 13 cizgi 14 yildiz 15 su yildizi
exec(open('/home/claude/h3/doku.py').read().split('# kopuk:')[0])
n=128; yy,xx=(np.mgrid[0:n,0:n]+.5)/n*2-1; r_=np.hypot(xx,yy); G=[]
def s(a,b,x): t=np.clip((x-a)/(b-a),0,1); return t*t*(3-2*t)
def goz(rgb,a): G.append(np.dstack([np.broadcast_to(np.asarray(c,float) if np.ndim(c)==0 else c,(n,n)) for c in rgb]+[np.clip(a,0,1)]))
goz((1,1,1),np.exp(-(r_/.42)**2)*s(1,.75,r_))
goz((1,1,1),np.exp(-((r_-.76)/.075)**2))
f=np.clip(r_/.86,0,1); ren=[.5+.5*np.cos(6.283*(f**3*1.6+p)) for p in (0,.33,.67)]; ken=s(.72,.97,f)*s(1.0,.985,r_/.86+.0); a=np.where(r_<.86,.10+.62*f**4,0)*s(.88,.84,r_); par=np.exp(-(((xx+.34)/.20)**2+((yy+.40)/.13)**2)*1.4)+.55*np.exp(-(((xx-.36)/.10)**2+((yy-.42)/.07)**2)*1.5); goz([.72+.28*c+0*par for c in ren],a+par*.95)
d=np.hypot(xx/.46,(yy-.18)/(.52+.0*yy)); d=np.where(yy<.18,np.hypot(xx/np.maximum(.46*np.clip((yy+.88)/1.06,0,1)**.8,.001),0),d); a=s(1.05,.88,d)*(yy>-.88); par=np.exp(-(((xx+.15)/.10)**2+((yy-.10)/.20)**2)*1.6); goz([.62+.38*np.clip(par+.35*(1-d)*0+.25*s(.5,1.0,d),0,1),.86+.14*par,1.0],a*(.62+.3*s(.4,1,d))+par*.6)
rr=np.random.RandomState(3); K=[(rr.normal()*.30,rr.normal()*.28,.18+rr.rand()*.24) for _ in range(22)]; H=np.zeros((n,n)); 
for cx,cy,q in K: H=np.maximum(H,np.sqrt(np.clip(q*q-(xx-cx)**2-(yy-cy)**2,0,None))*1.0+.10*((xx-cx)**2+(yy-cy)**2<q*q))
gx=np.gradient(H,axis=1)*n/2; gy=np.gradient(H,axis=0)*n/2; L=np.clip(.78-.22*gx*.5-.30*gy*.5,.45,1.0); goz((L*.97,L*.985,np.clip(L*1.03,0,1)),s(.02,.12,H))
a=np.clip(np.exp(-np.abs(xx)*17)*np.exp(-(yy/.40)**2)+np.exp(-np.abs(yy)*17)*np.exp(-(xx/.40)**2)+np.exp(-(r_/.13)**2),0,1)*s(1,.7,r_); goz((1,1,1),a)
f0=cv2.resize(fbm(256,4,5,.55,9),(n,n)); goz((1,1,1),np.clip(np.exp(-(r_/.55)**2)*(.35+1.1*f0)-.10,0,1)*s(1,.7,r_)*.9)
d=np.hypot(xx/.46,yy/.80)+.18*np.abs(xx)*(yy<0); goz((1,.94+.0*xx,.97),s(1.0,.90,d)*(.92+.08*yy)); G[-1][...,:3]*=(1-.22*np.exp(-(xx/.06)**2))[...,None]
a=np.zeros((n*4,n*4),np.uint8); t=np.linspace(0,1,40); P=np.stack([(-.7+1.4*t),.35*np.sin(t*5.2)+.12*np.cos(t*9)],1); cv2.polylines(a,[(((P+1)/2*n*4)*16).astype(np.int32).reshape(-1,1,2)],False,255,20,cv2.LINE_AA,4); goz((1,1,1),cv2.resize(a,(n,n),interpolation=cv2.INTER_AREA)/255.)
f1=cv2.resize(fbm(256,8,5,.6,12),(n,n)); goz((1,1,1),s(.42,.62,f1+.35*(1-r_)-.20)*s(.95,.55,r_))
goz((1,1,1),((np.abs(xx)<.40)&(np.abs(yy)<.62)).astype(float)); G[-1][...,:3]*=(.86+.14*np.clip(-yy,0,1))[...,None]
d=np.abs(xx)/(.42*np.clip(1-yy**2,0,1)**.8+.001); goz((.95,1,.9),s(1.0,.86,d)*(np.abs(yy)<.95)); G[-1][...,:3]*=(1-.25*np.exp(-(xx/.05)**2))[...,None]
X,Y=xx*1.25,-yy*1.25+.15; k=(X*X+Y*Y-.72)**3-X*X*Y**3*1.05; goz((1,1,1),s(.03,-.03,k))
goz((1,1,1),np.exp(-(xx/.10)**2)*s(1,.6,np.abs(yy)))
an=np.arctan2(xx,-yy); m=np.abs(((an/(2*np.pi)*5+.5)%1)-.5)*2; R0=.86-.42*m; goz((1,1,1),s(R0,R0-.04,r_))
an2=np.abs(np.sin(an*4.5+np.sin(an*3)*.6))**3; goz((.90,.97,1),np.clip(s(.35+.55*an2,.25+.45*an2,r_)*.85,0,1))
A=np.vstack([np.hstack(G[i:i+4]) for i in range(0,16,4)]); assert A.shape==(512,512,4); cv2.imwrite(D+'parca3.png',cv2.cvtColor((np.clip(A,0,1)*255+.5).astype(np.uint8),cv2.COLOR_RGBA2BGRA)); bg=np.full((512,512,3),(.30,.55,.60)); cv2.imwrite('/tmp/parca.png',cv2.cvtColor(((A[...,:3]*A[...,3:]+bg*(1-A[...,3:]))*255).clip(0,255).astype(np.uint8),cv2.COLOR_RGB2BGR))
