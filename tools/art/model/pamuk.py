# Pamuk: pofuduk beyaz kedi (oturur). on = -y. govde, bas (boyun pivotu), kuyruk (kok pivotu), goz, pati
import sys, numpy as np
from kit import *
CIK='/home/claude/dedemindeposu/PirilHali/Assets/PirilHali/Resources/Model'
def tutam(p,f=1.0,a=.022): q=p*f; return a*(np.sin(q[...,0]*15+np.sin(q[...,2]*9)*1.4)*np.sin(q[...,1]*14+q[...,2]*5)+.6*np.sin(q[...,0]*27+q[...,2]*21)*np.sin(q[...,1]*25-q[...,2]*13))
def ay(p): q=p.copy(); q[...,0]=np.abs(q[...,0]); return q
def govde_f(p):
    q=ay(p); d=elips(p,(0,.10,.46),(.44,.46,.50)); d=bir(d,elips(p,(0,-.05,.86),(.31,.30,.34)),.16)        # govde + omuz
    d=bir(d,elips(q,(.31,-.02,.23),(.21,.32,.24)),.08); d=bir(d,elips(q,(.33,-.27,.075),(.12,.20,.085)),.05)   # but + arka pati
    d=bir(d,koni(q,(.145,-.27,.62),(.150,-.335,.11),.125,.100),.07); d=bir(d,elips(q,(.152,-.385,.075),(.115,.150,.080)),.045)  # on ayak + pati
    for x,z,b in ((0,.80,.17),(-.12,.70,.14),(.12,.70,.14),(0,.58,.13)): d=bir(d,koni(p,(x,-.24,z+.10),(x*1.2,-.335,z-.12),b,.03),.06)   # gogus tuyu
    t=tutam(p)*np.clip((p[...,2]-.16)*6,0,1); return np.maximum(d+t,-p[...,2])
def govde_boya(V,N):
    n=len(V); C=np.tile(R('FBF8F3'),(n,1)); x,y,z=V.T; g=np.clip((.42-z)/.42,0,1)*.10; C=C*(1-g[:,None]*np.array([.35,.55,.9])); u=np.exp(-((np.abs(x)-.152)/.10)**2-((y+.50)/.05)**2)*(z<.13); C=C*(1-.0*u[:,None]); return C
def bas_f(p):   # orijin: boyun
    q=ay(p); d=elips(p,(0,-.03,.30),(.360,.310,.300)); d=bir(d,elips(q,(.205,-.10,.20),(.200,.175,.150)),.08); d=bir(d,elips(q,(.062,-.300,.185),(.092,.075,.068)),.05); d=bir(d,elips(p,(0,-.265,.115),(.075,.070,.045)),.04)
    d=bir(d,koni(q,(.205,.02,.50),(.300,.045,.745),.125,.022,.55),.05)
    for a in range(5): z=.08+a*.055; d=bir(d,koni(q,(.30,-.02,z+.05),(.435-.02*abs(a-1.5),.02,z-.035),.075,.012),.035)   # yanak tuyu
    for x in (-.05,.03,.09): d=bir(d,koni(p,(x*.6,-.05,.56),(x*1.7,-.10,.655),.045,.010),.03)   # tepe tutami
    t=tutam(p,1.2,.014)*np.clip((-.10-p[...,1]+.12)*-7,0,1); return cik(d+t,kulak_ic(p),.03)
def kulak_ic(p): q=ay(p); return koni(q,(.212,-.055,.525),(.288,-.020,.680),.070,.014,.45)
def bas_boya(V,N):
    n=len(V); C=np.tile(R('FCF9F4'),(n,1)); x,y,z=V.T; ax=np.abs(x); k=(1-yum(kulak_ic(V),.004,.020))*(z>.46); C=C*(1-k[:,None])+R('F7B7B9')*k[:,None]
    al=(1-yum(np.sqrt(((ax-.232)/.075)**2+((z-.185)/.045)**2),.3,1.0))*(y<-.12)*.40; C=C*(1-al[:,None])+R('F6A6AE')*al[:,None]; return C
def yuzey(x,z,f=bas_f):
    y=-.6
    for _ in range(90):
        d=f(np.array([[x,y,z]]))[0]; y+=d*.7
        if d<2e-4: break
    return y
def goz():   # iki goz; w=1: kirpma icin
    L=[]
    for s in (1,-1):
        x,z=s*.152,.325; c=np.array([x,yuzey(x,z)+.020,z]); D=rot('z',s*26)@rot('x',-6)
        L.append(kure_(c,(.090,.040,.100),22,13,D,renk='2B1B22',mal=DUZ,par=1.0)); L.append(kure_(c+D@np.array([0,-.012,0]),(.080,.034,.086),22,13,D,renk='F2A72B',mal=DUZ,par=1.0)); L.append(kure_(c+D@np.array([0,-.020,-.012]),(.068,.031,.064),18,11,D,renk='FFC74A',mal=DUZ,par=1.0)); L.append(kure_(c+D@np.array([0,-.027,.004]),(.056,.030,.066),18,11,D,renk='1B1016',mal=DUZ,par=1.0))
        L.append(kure_(c+D@np.array([-.026*1,-.050,.034]),(.024,.010,.028),10,7,D,renk='FFFFFF',mal=DUZ,par=.8)); L.append(kure_(c+D@np.array([.026,-.045,-.034]),(.011,.006,.012),8,5,D,renk='FFFFFF',mal=DUZ,par=.8))
    return L
def kapak():   # ust goz kapagi: tuy renginde, bakisi yumusatir
    L=[]
    for sg in (1,-1):
        x,z=sg*.152,.325; c=np.array([x,yuzey(x,z)+.020,z]); D=rot('z',sg*26)@rot('x',-6); L.append(tasi(kure_((0,0,0),(.106,.060,.052),18,9,renk='FCF9F4',mal=KURK,par=.05),c+D@np.array([0,-.006,.082]),D@rot('y',sg*7)))
    return L
def kapali(mutlu=1):   # kapali goz yaylari
    L=[]
    for sg in (1,-1):
        pts=[]
        for t in np.linspace(-1,1,11): x=sg*.152+t*.078; z=.318+mutlu*(.040-.052*t*t); pts.append((x,yuzey(x,z)-.004,z))
        L.append(tup_(pts,np.array([.006,.010,.012,.013,.0135,.0135,.0135,.013,.012,.010,.006]),7,renk='2B1B22',mal=DUZ,par=.5))
    return L
def bas():
    L=[govde(bas_f,(-.52,-.46,-.06),(.52,.36,.82),.0165,bas_boya,9000,KURK,.05,e=.010)]
    y=yuzey(0,.232); L.append(kure_((0,y+.006,.236),(.040,.024,.027),14,9,renk='F0839A',mal=DUZ,par=.75))
    for s in (1,-1): L.append(tup_([(x,yuzey(x,z)-.003,z) for x,z in ((s*(.046-.046*np.cos(t)),.196-.034*np.sin(t)) for t in np.linspace(0,np.pi*.9,9))],.0085,6,renk='8A4654',mal=DUZ,par=.2))
    for s in (1,-1):
        for k in range(3): z=.205-.022*k; x=s*.13; y0=yuzey(x,z); L.append(tup_(egri([(x,y0,z),(s*.30,y0-.10,z+.03-.03*k),(s*.47,y0-.08,z+.045-.055*k)],8),[.0055,.005,.0048,.0044,.004,.0034,.0027,.0015],5,renk='FFFFFF',mal=DUZ,par=.3))
    return L
def govde_():
    L=[govde(govde_f,(-.62,-.62,-.02),(.62,.66,1.22),.024,govde_boya,9500,KURK,.05,e=.013)]
    for s in (1,-1):
        for k in (-1,0,1): x=s*.152+k*.040; L.append(tup_([(x,-.528+abs(k)*.012,.105),(x,-.540+abs(k)*.012,.060)],.007,5,renk='D9C2BE',mal=DUZ))
    # kirmizi bandana
    pr=lambda: None; t=np.linspace(0,2*np.pi,56,endpoint=False); al=np.column_stack([np.cos(t)*.335,np.sin(t)*.315-.05,np.full(56,.985)+np.where(np.sin(t)<0,.02*np.sin(t),0)]); L.append(tup_(np.vstack([al,al[:2]]),.062,10,False,renk='D6303B',mal=YUN,par=.12))
    V=[];F=[];n=15; m=11
    for j in range(m):
        v=j/(m-1); gen=.37*(1-v**1.15)+.012; zz=.97-v*.46
        for i in range(n):
            u=i/(n-1)*2-1; x=u*gen; y=-.395-.085*np.sin(v*np.pi*.75)+.15*(abs(u)**2.4)*(1-v*.6)-.02*np.sin(u*7+v*4); V.append((x,y,zz+.035*np.cos(u*1.5)))
    V=np.array(V); 
    for j in range(m-1):
        for i in range(n-1): a=j*n+i; F+=[(a,a+n,a+n+1),(a,a+n+1,a+1)]
    G=V.reshape(m,n,3); du=np.gradient(G,axis=1); dv=np.gradient(G,axis=0); N=np.cross(dv,du).reshape(-1,3); N/=np.linalg.norm(N,axis=1,keepdims=True); N*=np.sign(-N[:,1:2]); C=np.tile(R('D6303B'),(len(V),1))
    for k in range(len(V)):
        j,i=divmod(k,n)
        if j%3==1 and i%3==1: C[k]=R('F4C95D')
    C=np.column_stack([C,np.zeros(len(C))]); Q=P(V,F,N,mal=YUN,par=.10,C=C); L.append(Q); Fa=np.array(F)[:,::-1]; L.append((V+N*-.012,Fa,-N,C,Q[4],Q[5],Q[6]))
    L.append(kure_((.0,-.335,.985),(.075,.055,.060),12,8,renk='B9222D',mal=YUN)); return L
def kuyruk():
    K=egri([(0,0,0),(.24,.10,.02),(.52,-.02,.05),(.66,-.34,.07),(.52,-.62,.09)],15); rr=np.interp(np.linspace(0,1,15),[0,.15,.5,.8,1],[.10,.15,.185,.165,.06])
    def f(p):
        d=None
        for i in range(14): e=koni(p,K[i],K[i+1],rr[i],rr[i+1]); d=e if d is None else bir(d,e,.03)
        return np.maximum(d+tutam(p,1.0,.022),-p[...,2]-.13)
    return [govde(f,(-.25,-.90,-.14),(.95,.42,.36),.026,None,3600,KURK,.05,w=lambda V:np.clip(np.linalg.norm(V[:,:2],axis=1)/.9,0,1)**1.4,renk='FCF9F4',e=.013)]
def pati(): return [govde(lambda p: bir(bir(koni(p,(0,0,0),(0,-.10,-.34),.095,.085),elips(p,(0,-.17,-.40),(.105,.135,.075)),.04),elips(p,(0,0,.04),(.11,.10,.12)),.05)+tutam(p,1,.010),(-.16,-.36,-.52),(.16,.16,.20),.020,None,1600,KURK,.05,renk='FCF9F4')]
M3=dict(pamuk_govde=(govde_,0,.6),pamuk_bas=(bas,None,.4),pamuk_goz=(goz,None,.1),pamuk_kapali=(kapali,None,.1),pamuk_kuyruk=(kuyruk,None,.3),pamuk_pati=(pati,None,.3))
if __name__=='__main__':
    sec=sys.argv[1].split(',') if len(sys.argv)>1 else list(M3)
    for a in sec: f,z,u=M3[a]; yaz(a,birles(f()),CIK,z,u,aoyok=a in('pamuk_goz','pamuk_kapali'))
