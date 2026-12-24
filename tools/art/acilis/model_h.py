import numpy as np, cv2
from kit import *
from sdf import *
CIK='/home/claude/ac3/model'
rs=np.random.RandomState(5)
def balon(p,K,k=.03):
    d=None
    for c in K:
        q=np.sqrt(((p-np.array(c[:3]))**2).sum(-1))-c[3]; d=q if d is None else bir(d,q,k)
    return d
def yigin(ad,rx,ry,h,n,rmin,rmax,seed,adim=.045,oyuk=None):
    r=np.random.RandomState(seed); K=[]
    for i in range(n):
        t=r.rand()*2*np.pi; q=np.sqrt(r.rand()); x,y=np.cos(t)*q*rx,np.sin(t)*q*ry; e=np.clip(1-q*q,0,1)**.7; R0=rmin+(rmax-rmin)*r.rand()**2.2*(.45+.55*e); z=e*h*(.55+.45*r.rand())*r.rand()**.35
        if oyuk is not None and oyuk(x,y): continue
        K.append((x,y,max(z,R0*.25),R0))
    f=lambda p: np.maximum(balon(p,K),-p[...,2]+0.0)
    V,F=orgu(f,(-rx-rmax,-ry-rmax,-.02),(rx+rmax,ry+rmax,h+rmax*1.2),adim); N=egim(f,V)
    C=np.tile([.955,.975,1.0,0.0],(len(V),1)); t=yum(V[:,2],0,h*.5); C[:,0]=.86+.10*t; C[:,1]=.92+.06*t
    yaz(ad,P(V,F,N,C=C,mal=21,par=.42),CIK,uzak=.5)
def bulut(ad,seed,n=11,gen=2.6):
    r=np.random.RandomState(seed); K=[(0,0,0,1.0)]
    for i in range(n): x=(r.rand()*2-1)*gen; K.append((x,(r.rand()-.5)*.8,(r.rand()-.25)*.75*(1-abs(x)/gen/1.25),.42+.55*r.rand()*(1-abs(x)/gen*.75)))
    f=lambda p: np.maximum(balon(p,K,.16),-(p[...,2]+.42)+.0)
    V,F=orgu(f,(-gen-1.1,-1.5,-.6),(gen+1.1,1.5,2.0),.11); N=egim(f,V); yaz(ad,P(V,F,N,renk='FFFFFF',mal=20,par=.02),CIK,zemin=-9,uzak=1.2)
def golge():
    a=cv2.imread('/home/claude/pk/doku/sevinc.png',cv2.IMREAD_UNCHANGED)[...,3]; k=8; b=cv2.resize(a,(128,128),interpolation=cv2.INTER_AREA)>110; o=3.9/868; V=[];F=[]
    for j in range(128):
        i=0
        while i<128:
            if not b[j,i]: i+=1; continue
            i1=i
            while i1<128 and b[j,i1]: i1+=1
            x0,x1=((i*k)-512)*o,((i1*k)-512)*o; z0,z1=(1000-(j+1)*k)*o,(1000-j*k)*o; n=len(V); V+=[(x0,0,z0),(x1,0,z0),(x1,0,z1),(x0,0,z1)]; F+=[(n,n+1,n+2),(n,n+2,n+3)]; i=i1
    V=np.array(V,float); yaz('pamuk_golge',P(V,F,np.tile([0,-1,0],(len(V),1))),CIK,aoyok=True)
def direk():
    L=[donel_([(.085,0,'8A5A34',AHY,.2),(.07,5.4,'9A6840',AHY,.2),(.10,5.4,'C9A24B',METAL,.6),(.10,5.5,'C9A24B',METAL,.6),(0,5.62,'C9A24B',METAL,.6)],n=16)]; yaz('direk',L,CIK)
def ip(ad,x0,x1,sark,n=40):
    t=np.linspace(0,1,n); X=np.column_stack([x0+(x1-x0)*t,0*t,-sark*4*t*(1-t)]); yaz(ad,tup_(X,.036,m=7,renk='C9B48A',mal=0,par=.1),CIK,aoyok=True)
def mandal(): yaz('mandal',[kutu_((0,0,0),(.07,.07,.24),.02,renk='D9A55C',mal=AHY,par=.15)],CIK,aoyok=True)
def servi(ad,seed,h=3.0):
    r=np.random.RandomState(seed); f=lambda p:(np.sqrt((p[...,0]/(.52*np.clip(np.sin(np.clip(p[...,2]/h,0.001,.999)*np.pi)**.62*(1.18-.75*p[...,2]/h),.02,2)))**2+(p[...,1]/(.52*np.clip(np.sin(np.clip(p[...,2]/h,0.001,.999)*np.pi)**.62*(1.18-.75*p[...,2]/h),.02,2)))**2)-1)*.2+.018*np.sin(p[...,0]*17+p[...,2]*9)*np.cos(p[...,1]*15-p[...,2]*11)
    V,F=orgu(f,(-.8,-.8,.02),(.8,.8,h-.02),.055); N=egim(f,V); C=np.tile([.24,.47,.22,0.0],(len(V),1)); C[:,:3]*=(.75+.45*(V[:,2]/h))[:,None]; yaz(ad,P(V,F,N,C=C,mal=8,par=.08),CIK,uzak=.4)
def tepe(ad,seed,rx,ry,rz,renk):
    f=lambda p: elips(p,(0,0,0),(rx,ry,rz))+.10*np.sin(p[...,0]*1.3+seed)*np.cos(p[...,1]*1.1)
    V,F=orgu(f,(-rx-.3,-ry-.3,-.05),(rx+.3,ry+.3,rz+.3),.22); N=egim(f,V); yaz(ad,P(V,F,N,renk=renk,mal=8,par=.05),CIK,aoyok=True)
if __name__=='__main__':
    yigin('kopuk_on',1.95,.75,.36,230,.05,.25,3,.032)
    yigin('kopuk_yan',.95,.70,.66,170,.05,.29,8,.032)
    yigin('kopuk_kova',.60,.60,.44,110,.045,.24,11,.03)
    bulut('bulut_a',4,14); bulut('bulut_b',21,12,2.1); golge(); direk(); ip('ip_a',-5.2,5.2,.16); mandal(); servi('servi',2,3.6); tepe('tepe_a',1,6.5,2.2,1.9,'5F9457'); tepe('tepe_b',4,5.0,2.0,1.35,'7BAA62')
