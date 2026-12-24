# Aletler (uc noktasi/temas yeri orijinde, sap +z ve -y'ye dogru), nesneler, kayip esyalar
import sys, numpy as np
from kit import *
CIK='/home/claude/dedemindeposu/PirilHali/Assets/PirilHali/Resources/Model'; r=np.random.RandomState(5); U=lambda a,b: a+(b-a)*r.rand()
def renk_oyna(h,k=.05): return np.clip(R(h)*(1+r.normal()*k),0,1)
def firca_g(genis=1.0):
    an=lambda o:oval(.74*genis*o,.33*o,36,3.0); L=[lofta(an,[(.90,.46),(.98,.50),(1.0,.56),(1.0,.66),(.95,.73),(.84,.77),(.5,.785)],['A8652F','A8652F','B5713A','B5713A','BC7941','C28149','C28149'],mal=AHX,par=.38,sert=50)]
    L.append(kutu_((0,0,.80),(.62*genis,.24,.07),.035,renk='F2E3C4',mal=YUN,par=.08,seg=2)); 
    for s in (-1,1): L.append(kure_((s*.33*genis,0,.835),(.045,.045,.022),10,6,renk='D9AE57',mal=METAL,par=.8))
    L.append(kutu_((0,0,.475),(1.36*genis,.56,.05),.02,renk='7A4522',mal=AHX,par=.2)); return L
def killar(genis=1.0,renkler=('E9D6A6','F3E6C2','D9C189')):   # w=1 ucta: hareketle ters yone yatar
    L=[]; nx=int(15*genis); ny=6
    for i in range(nx):
        for j in range(ny):
            x=-.64*genis+i*(1.28*genis/(nx-1))+U(-.012,.012); y=-.235+j*.094+U(-.01,.01)
            if (abs(x)/(.72*genis))**3+(abs(y)/.31)**3>1: continue
            ac=.17; p=[(x,y,.47),(x*(1+ac*.35)+U(-.01,.01),y*(1+ac*.5),.22),(x*(1+ac)+U(-.03,.03),y*(1+ac*1.6)+U(-.03,.03),.0)]; V,F,N,C,G,m,w=tup_(egri(p,5),np.array([.036,.043,.047,.050,.046]),6,renk=renk_oyna(renkler[r.randint(3)],.04),mal=KIL,par=.12); L.append((V,F,N,C,G,m,np.clip(1-V[:,2]/.47,0,1)**1.3))
    return L
def hortum_uc():
    D=rot('x',38); L=[donel_([(.085,0),(.115,.02),(.125,.10),(.105,.16),(.105,.34),(.15,.40),(.16,.52),(.16,.80),(.13,.88),(.13,1.0)],(0,0,0),18,renk='D8AC52',mal=METAL,par=.8),donel_([(.165,.50),(.185,.52),(.185,.70),(.165,.72)],(0,0,0),18,renk='D8452F',mal=DUZ,par=.4)]
    L=[tasi(p,(0,0,0),D) for p in L]; u=D@np.array([0,0,1.0]); d=D@np.array([0,0,1.0]); L.append(tup_(egri([u-d*.05,u+d*.7,u+d*1.6+np.array([.15,-.1,-.10]),u+d*2.9+np.array([.6,-.8,-.9]),u+d*3.2+np.array([1.6,-2.6,-2.0])],36),.115,10,renk='3E9B57',mal=DUZ,par=.45)); return L
def sise():
    S='4FC3D9'; L=[lofta(lambda o:oval(.34*o,.24*o,30,2.6),[(.90,0),(.99,.03),(1.0,.10),(1.0,.62),(.92,.76),(.55,.90),(.42,.97),(.42,1.05)],[S,S,S,S,S,S,S],mal=CAM,par=.85,sert=40),lofta(lambda o:oval(.345*o,.245*o,30,2.6),[(1.0,.16),(1.012,.17),(1.012,.55),(1.0,.56)],['FFF7E4']*3,kapak=False,mal=DUZ,par=.3)]
    for k in range(3): L.append(kure_((U(-.14,.14),-.249,.27+k*.10),(.06,.012,.06),12,7,renk=('8BD3E6','F27FA5','8BD3E6')[k],mal=DUZ,par=.4))
    L+= [donel_([(.16,0),(.17,.02),(.17,.14),(.15,.16)],(0,0,1.03),18,renk='F05A7E',mal=DUZ,par=.45),kutu_((0,-.07,1.30),(.20,.46,.20),.06,renk='FFFFFF',mal=DUZ,par=.45,seg=2),kutu_((0,.16,1.24),(.16,.20,.22),.05,renk='FFFFFF',mal=DUZ,par=.45),donel_([(.045,0),(.06,.02),(.06,.10),(.04,.12)],(0,-.30,1.32),14,rot('x',90),renk='F05A7E',mal=DUZ,par=.5),tasi(kutu_((0,0,0),(.09,.07,.30),.03,renk='F05A7E',mal=DUZ,par=.45),(0,-.20,1.10),rot('x',-22))]; return L
def rulo_s():
    L=[tup_([(-.60,0,.27),(.70,0,.27)],.05,10,renk='9FB2BC',mal=METAL,par=.7),tup_(egri([(.68,0,.27),(.84,-.02,.28),(.86,-.12,.42),(.62,-.34,.72),(.0,-.52,.92),(0,-.62,1.02)],24),.045,9,renk='9FB2BC',mal=METAL,par=.7)]; D=rot('x',45); L.append(tasi(donel_([(.07,0),(.105,.03),(.115,.30),(.10,.55),(.12,.80),(.09,.90),(0,.92)],(0,0,0),18,renk='E2433C',mal=DUZ,par=.5),(0,-.60,1.0),D)); return L
def rulo_c(): return [tasi(donel_([(.0,-.58),(.24,-.58),(.262,-.55),(.262,.55),(.24,.58),(0,.58)],(0,0,0),28,renk='FDFBF3',mal=YUN,par=.10),(0,0,0),rot('y',90)),tasi(donel_([(.0,-.60),(.12,-.60),(.12,.60),(0,.60)],(0,0,0),18,renk='C9A06A',mal=TOPRAK,par=.1),(0,0,0),rot('y',90))]
def spatula():
    D=rot('x',52); b=lofta(lambda o:oval(.40*o,.022,20,3.5),[(1.0,.0),(.98,.42),(.55,.66),(.28,.74)],['C3CFD6']*4,mal=METAL,par=.85); L=[b,donel_([(.055,.70),(.06,.86),(.10,.88),(.115,1.10),(.10,1.40),(.125,1.62),(.10,1.72),(0,1.74)],(0,0,0),18,renk='D9782F',mal=AHZ,par=.4),donel_([(.075,.84),(.10,.85),(.10,.92),(.085,.93)],(0,0,0),18,renk='D8AC52',mal=METAL,par=.8)]; return [tasi(p,(0,0,.0),D) for p in L]
def buhar():
    an=lambda o:oval(.62*o,.36*o,34,2.8); L=[lofta(an,[(1.0,0),(1.03,.03),(1.03,.10),(.96,.13)],['D6DEE3']*4,mal=METAL,par=.8),lofta(an,[(.95,.12),(.97,.16),(.93,.34),(.74,.50),(.40,.58)],['F6F2E8']*5,mal=DUZ,par=.55,sert=50),lofta(lambda o:oval(.63*o,.37*o,34,2.8),[(.955,.19),(.975,.20),(.965,.25),(.94,.26)],['F05A7E']*3,kapak=False,mal=DUZ,par=.5)]
    L.append(tup_(egri([(0,-.10,.52),(0,-.30,.84),(0,-.62,1.10),(0,-.98,1.28)],18),np.linspace(.13,.10,18),12,renk='F6F2E8',mal=DUZ,par=.55)); L.append(tup_(egri([(0,-.60,1.09),(0,-.98,1.28),(0,-1.14,1.36)],10),.125,12,renk='F05A7E',mal=DUZ,par=.5)); L.append(tup_(egri([(0,-1.12,1.35),(.2,-1.6,1.45),(.9,-2.4,.9),(2.0,-3.6,-.6)],26),.055,8,renk='5B6770',mal=DUZ,par=.4)); L.append(kure_((0,-.42,1.10),(.045,.045,.03),10,6,renk='54C98A',mal=CAM,par=.8)); return L
def tarak():
    L=[kutu_((0,-.06,.62),(1.22,.13,.24),.06,renk='C8863F',mal=AHX,par=.4,seg=2),kutu_((0,-.06,.505),(1.16,.10,.05),.02,renk='D8AC52',mal=METAL,par=.8)]
    for i in range(15): x=-.525+i*.075; L.append(donel_([(.0,0),(.010,.02),(.020,.12),(.022,.50)],(x,-.06,.0),8,renk='C9D4DA',mal=METAL,par=.85))
    D=rot('x',40); L.append(tasi(donel_([(.07,0),(.10,.04),(.115,.35),(.095,.62),(.12,.86),(.09,.95),(0,.97)],(0,0,0),18,renk='E2433C',mal=DUZ,par=.5),(0,-.08,.70),D)); return L
def igne():
    D=rot('x',46); L=[tasi(donel_([(0,0),(.022,.10),(.036,.40),(.038,1.45),(.030,1.60)],(0,0,0),12,renk='D3DDE3',mal=METAL,par=.92),(0,0,0),D),tasi(simit_((0,0,1.70),.075,.026,18,8,rot('x',90),renk='D3DDE3',mal=METAL,par=.92),(0,0,0),D)]; g=D@np.array([0,0,1.70]); L.append(tup_(egri([g+np.array([-.05,.03,0]),g+np.array([.05,-.03,.0]),g+np.array([.5,-.15,-.35]),g+np.array([.9,.2,-.9]),g+np.array([1.5,-.4,-1.05])],40),.030,7,renk='E2433C',mal=YUN,par=.1)); return L
def bomba():
    L=[kure_((0,0,.52),.50,26,17,renk='8FE3F2',mal=CAM,par=.95),donel_([(.15,0),(.17,.02),(.17,.13),(.14,.15),(0,.15)],(0,0,.98),18,renk='D8AC52',mal=METAL,par=.8),tup_(egri([(0,0,1.12),(.03,0,1.22),(.10,.0,1.30),(.20,0,1.31)],10),.028,7,renk='F3E6C2',mal=YUN)]
    for i in range(12): a=U(0,6.28); e=U(-.6,1.2); L.append(kure_((np.cos(a)*np.cos(e)*.46,np.sin(a)*np.cos(e)*.46,.52+np.sin(e)*.46),U(.05,.10),9,6,renk='FFFFFF',mal=DUZ,par=.5))
    return L
# ---------- nesneler ----------
def sakiz():   # basilmis sakiz: yayvan dalgali kenar, ortada katlanmis topak, haliya yapisip uzayan bir iki iplik
    q=np.random.RandomState(9)
    def z(x,y):
        t=np.arctan2(y,x); ro=np.hypot(x,y); Rk=.350+.062*np.sin(2*t+.7)+.050*np.sin(3*t+2.1)+.022*np.sin(5*t+1.0); k=np.clip(1-(ro/Rk)**2,0,1); h=.070*np.sqrt(k)+.022*np.exp(-((ro/Rk-.78)/.12)**2)
        u=x*.8+y*.6; v=-x*.6+y*.8; g=np.exp(-((u+.03)**2/.034+(v-.02)**2/.013)); h=h+.150*g*(1+.24*np.sin(u*24+v*10))+.050*np.exp(-((x-.15)**2+(y+.11)**2)/.007)+.036*np.exp(-((x+.17)**2+(y+.09)**2)/.005); return np.where(ro<Rk,h,-.05-(ro-Rk))
    f=lambda p: np.maximum((p[...,2]-z(p[...,0],p[...,1]))*.72,-p[...,2]-.012); L=[govde(f,(-.52,-.52,-.03),(.52,.52,.32),.020,None,2400,DUZ,.80,renk='FFFFFF')]
    n=len(L[0][0]); L=[L[0][:3]+(np.ones((n,4)),np.full(n,.80),np.full(n,DUZ),np.zeros(n))]
    for a,l,kv in ((.35,.17,.16),(2.75,.20,-.18),(4.35,.13,.10)):
        d=np.array([np.cos(a),np.sin(a)]); yan=np.array([-d[1],d[0]])*kv; p=[(d[0]*.20,d[1]*.20,.030),(d[0]*.36+yan[0]*.25,d[1]*.36+yan[1]*.25,.030),(d[0]*(.36+l*.6)+yan[0]*.7,d[1]*(.36+l*.6)+yan[1]*.7,.020),(d[0]*(.36+l)+yan[0]*1.5,d[1]*(.36+l)+yan[1]*1.5,.016)]; uc=p[-1]
        for t in (tup_(egri(p,12),np.array([.075,.070,.062,.052,.044,.036,.030,.026,.023,.022,.022,.022]),8,renk='FFFFFF',mal=DUZ,par=.80),kure_((uc[0],uc[1],.020),(.052,.046,.026),12,7,renk='FFFFFF',mal=DUZ,par=.80)): m=len(t[0]); L.append(t[:3]+(np.ones((m,4)),)+t[4:])
    return L
def tas_(t):
    q=np.random.RandomState(40+t); L=[]
    for k in range(3+t%2):
        c=(q.normal()*.20,q.normal()*.16,.11+.03*k); b=(.22+q.rand()*.13,.17+q.rand()*.10,.12+q.rand()*.06); ph=q.rand(3)*6; h=('A79E93','8C857C','C0B5A5','99867A')[q.randint(4)]
        f=lambda p,c=c,b=b,ph=ph: elips(p,c,b)+.018*np.sin(p[...,0]*13+ph[0])*np.sin(p[...,1]*12+ph[1])+.012*np.sin(p[...,2]*19+ph[2]); L.append(govde(f,np.array(c)-np.array(b)*1.35,np.array(c)+np.array(b)*1.35,.030,None,420,TAS,.12,renk=h))
    return L
def yuzuk():
    L=[simit_((0,0,.06),.27,.045,36,10,renk='F2C24B',mal=METAL,par=.9)]; f=[]; 
    L.append(donel_([(0,0),(.10,.12),(.135,.17),(.10,.215),(0,.215)],(0,.30,.03),8,renk='F0264F',mal=CAM,par=1.0,sert=5))
    for i in range(4): a=np.pi/4+i*np.pi/2; L.append(tup_([(np.cos(a)*.07,.30+np.sin(a)*.07,.06),(np.cos(a)*.125,.30+np.sin(a)*.125,.21)],.016,6,renk='F2C24B',mal=METAL,par=.9))
    return L
def misket():
    a=kure_((0,0,.25),.25,26,17,renk='2F7DE0',mal=CAM,par=1.0); V=a[0]; t=np.arctan2(V[:,1],V[:,0])+V[:,2]*7; k=(np.sin(t*2)>.35)[:,None]; C=a[3].copy(); C[:,:3]=np.where(k,R('FFE27A'),np.where((np.sin(t*2+2)>.6)[:,None],R('FFFFFF'),C[:,:3])); return [a[:3]+(C,)+a[4:]]
def anahtar():
    L=[simit_((-.30,0,.06),.15,.042,26,9,renk='D9A441',mal=METAL,par=.8),tup_([(-.16,0,.06),(.44,0,.06)],.040,10,renk='D9A441',mal=METAL,par=.8),kutu_((.36,-.10,.06),(.07,.17,.07),.018,renk='D9A441',mal=METAL,par=.8),kutu_((.24,-.08,.06),(.06,.13,.07),.018,renk='D9A441',mal=METAL,par=.8),simit_((-.12,0,.06),.045,.022,16,7,rot('y',90),renk='C28F33',mal=METAL,par=.8)]
    for a in (90,180,270): L.append(kure_((-.30+np.cos(np.radians(a))*.17,np.sin(np.radians(a))*.17,.06),.055,10,7,renk='D9A441',mal=METAL,par=.8))
    return L
def dugme():
    pr=[(0,.045),(.20,.045),(.24,.085),(.29,.10),(.32,.07),(.32,.03),(.29,0)]; L=[donel_(pr[::-1],(0,0,0),32,renk='E8457A',mal=DUZ,par=.7)]
    for i in range(4): a=np.pi/4+i*np.pi/2; L.append(kure_((np.cos(a)*.085,np.sin(a)*.085,.047),(.034,.034,.008),10,5,renk='5B1430',mal=DUZ,par=.2))
    return L
def kupe(): return [simit_((0,.20,.05),.10,.020,22,7,None,(0,300),renk='F2C24B',mal=METAL,par=.9),kure_((0,.05,.07),.055,12,8,renk='F2C24B',mal=METAL,par=.9),kure_((0,-.13,.13),.15,20,13,renk='F7EFE6',mal=CAM,par=.95),donel_([(.05,0),(.06,.02),(.03,.05)],(0,-.02,.11),12,rot('x',-90),renk='F2C24B',mal=METAL,par=.9)]
def para():
    L=[donel_([(.0,0),(.30,0),(.33,.02),(.33,.06),(.30,.08),(.26,.08),(.25,.062),(0,.062)],(0,0,0),36,renk='F4C545',mal=METAL,par=.85)]
    for i in range(5): a=np.pi/2+i*2*np.pi/5; L.append(tasi(kutu_((0,.075,0),(.055,.15,.03),.012,ust=None,renk='FFDD77',mal=METAL,par=.9),(0,0,.065),rot('z',np.degrees(a)-90)))
    return L
def dugum():   # sacak dugumu: dolanmis yun
    L=[]
    for k in range(9): t=np.linspace(0,2*np.pi,22); a,b,c=r.rand(3)*6.28; D=rot('z',U(0,360))@rot('x',U(0,180)); q=U(.13,.21); p=np.column_stack([np.cos(t)*q,np.sin(t)*q*U(.8,1.1),np.sin(t*2+a)*.05])@D.T; p[:,2]=p[:,2]*.72+.17; L.append(tup_(p,.040,7,False,renk=renk_oyna(('C2452F','D9603F','EAD9B8')[k%3],.05),mal=YUN,par=.05))
    for k in range(5): a=U(0,6.28); L.append(tup_(egri([(np.cos(a)*.12,np.sin(a)*.12,.12),(np.cos(a)*.30,np.sin(a)*.30,.10),(np.cos(a+.3)*.42,np.sin(a+.3)*.42,.03)],7),[.036,.036,.034,.032,.028,.024,.014],6,renk=renk_oyna(('C2452F','EAD9B8')[k%2]),mal=YUN,par=.05,w=.4))
    return L
M2=dict(firca_g=(firca_g,None,.5),firca_k=(killar,None,.22),sfirca_g=(lambda:firca_g(1.55),None,.5),sfirca_k=(lambda:killar(1.55,('8FE0C8','FFFFFF','6FCFB4')),None,.22),hortum_uc=(hortum_uc,None,.4),sise=(sise,None,.4),rulo_s=(rulo_s,None,.4),rulo_c=(rulo_c,None,.4),spatula=(spatula,None,.4),buhar=(buhar,None,.4),tarak=(tarak,None,.4),igne=(igne,None,.3),bomba=(bomba,0,.4),
 sakiz=(sakiz,0,.25),tas0=(lambda:tas_(0),0,.3),tas1=(lambda:tas_(1),0,.3),tas2=(lambda:tas_(2),0,.3),yuzuk=(yuzuk,0,.2),misket=(misket,0,.3),anahtar=(anahtar,0,.2),dugme=(dugme,0,.2),kupe=(kupe,0,.2),para=(para,0,.2),dugum=(dugum,0,.25))
if __name__=='__main__':
    sec=sys.argv[1].split(',') if len(sys.argv)>1 else list(M2)
    for a in sec: f,z,u=M2[a]; r.seed(sum(map(ord,a))); yaz(a,birles(f()),CIK,z,u)
