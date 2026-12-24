# Piril Hali 3.0 — avlu, aletler, esyalar. Kullanim: python3 avlu.py [ad,ad,...]
import sys, numpy as np
from kit import *
CIK='/home/claude/dedemindeposu/PirilHali/Assets/PirilHali/Resources/Model'; r=np.random.RandomState(5); U=lambda a,b: a+(b-a)*r.rand()
def renk_oyna(h,k=.06): c=R(h)*(1+r.normal()*k); return np.clip(c,0,1)
def cizgisel(a,b,n): return np.linspace(a,b,n)
# ---------- duvar ----------
def duvar():
    L=[kutu_((0,.45,4.6),(27,.7,9.2),.04,renk='FBF3E4',mal=SIVA,par=.04)]; x=-13.4
    for sira,(z0,h) in enumerate(((0,.62),(.62,.54),(1.16,.50))):
        x=-13.5-U(0,.5)
        while x<13.4: w=U(.75,1.55); L.append(kutu_((x+w/2,.02+U(-.03,.03),z0+h/2),(w-.05,.34,h-.05),.09,renk=renk_oyna(('D9C3A0','CDB48E','E2D0B0','C9AF8A')[r.randint(4)],.04),mal=TAS,par=.06)); x+=w
    L.append(kutu_((0,.0,1.70),(27,.46,.14),.05,renk='E9DABD',mal=TAS,par=.05))
    for x in np.arange(-13,13.1,2.6): L.append(kutu_((x,-.55,8.35),(.30,1.3,.30),.05,renk='7A4B2B',mal=AHY,par=.12))
    L.append(kutu_((0,-.30,8.60),(27,1.5,.10),.03,renk='8A5733',mal=AHX,par=.1)); return L
def sacak_kiremit():
    # alaturka kiremit: disbukey (tumsek) kiremitler, altta egimli koyu tahta; on siranin agzi kalin gorunur
    q=np.degrees(np.arctan2(.36,.72)); L=[tasi(kutu_((0,0,0),(27,2.75,.08),.03,renk='8E3F26',mal=TOPRAK,par=.06),(0,-.10,9.235),rot('x',q))]
    for sira in range(3):
        for i in range(50):
            x=-13.48+i*.55; rk=renk_oyna(('C8643C','D37449','BC5A36','DB8255','C25F3A')[r.randint(5)],.05); g=[(.225,.30),(.225,0),(.282,0),(.262,.96)] if sira==0 else [(.282,0),(.262,.96)]
            L.append(tasi(donel_(g,n=11,aci=(180,360),renk=rk,mal=TOPRAK,par=.10),(x+r.normal()*.008,-1.25+sira*.72,8.74+sira*.36+r.normal()*.006),rot('x',-63+r.normal()*.5)))
    L.append(tasi(donel_([(.24,-13.5),(.24,13.5)],n=13,aci=(180,360),renk='B85836',mal=TOPRAK,par=.10),(0,1.10,9.86),rot('y',90)@rot('z',0)))
    return L
def tahta(c,b,yon,h,**k): return kutu_(c,b,.03,renk=renk_oyna(h,.05),mal=yon,par=.16,**k)
def kapi():
    L=[]; G='1E9AA8'
    for s in (-1,1):
        for i in range(4): L.append(tahta((s*(.17+i*.33),.02,2.15),(.31,.12,4.2),AHZ,G))
        for z in (.55,2.1,3.75): L.append(tahta((s*.67,-.07,z),(1.28,.10,.26),AHX,'187F8C'))
        L.append(simit_((s*.20,-.18,2.25),.13,.028,18,7,rot('x',90),renk='C99A3F',mal=METAL,par=.75)); L.append(kure_((s*.20,-.14,2.39),.05,10,7,renk='C99A3F',mal=METAL,par=.75))
    for s in (-1,1):
        for k in range(8): L.append(kutu_((s*1.62,-.02+.0,.32+k*.56),(.50 if k%2 else .62,.34,.53),.07,renk=renk_oyna('DCC7A4',.05),mal=TAS,par=.06))
    for k in range(11):
        a=np.radians(k*18); L.append(tasi(kutu_((0,0,0),(.50,.36,.52),.07,ust=(.88,1),renk=renk_oyna('DCC7A4',.05),mal=TAS,par=.06),(np.cos(a)*1.66,-.02,4.35+np.sin(a)*1.05),rot('y',90-np.degrees(a))))
    ic=[]; 
    for i in range(9): a0=np.radians(i*20); ic.append(tahta((0,0,0),(.10,.10,.92),AHZ,'187F8C')); ic[-1]=tasi(ic[-1],(np.cos(a0)*.62,.0,4.32+np.sin(a0)*.46),rot('y',90-np.degrees(a0)))
    L+=ic; L.append(kutu_((0,.10,4.75),(2.9,.05,1.2),.02,renk='14606B',mal=DUZ,par=.3)); L.append(kutu_((0,-.25,.08),(3.4,.9,.18),.06,renk='D2BC97',mal=TAS)); return L
def pencere():
    L=[kutu_((0,.14,0),(1.9,.06,2.3),.02,renk='7FB7C9',mal=CAM,par=.9)]
    for x in (-.95,0,.95): L.append(tahta((x,.05,0),(.12,.16,2.4),AHZ,'F6EEDC'))
    for z in (-1.15,0,1.15): L.append(tahta((0,.05,z),(2.0,.16,.12),AHX,'F6EEDC'))
    for s in (-1,1):
        D=rot('z',s*16); par=[]
        for k in range(11): par.append(tasi(tahta((0,0,0),(.86,.05,.20),AHX,'25A3B0'),(0,0,-1.02+k*.205),rot('x',-28)))
        for z in (-1.15,0,1.15): par.append(tahta((0,0,z),(1.04,.10,.12),AHX,'1C8B98'))
        for x in (-.48,.48): par.append(tahta((x,0,0),(.12,.10,2.42),AHZ,'1C8B98'))
        for q in par: L.append(tasi(tasi(q,(s*.52,0,0)),(s*1.04,-.02,0),D))
    L.append(kutu_((0,-.22,-1.36),(2.6,.66,.16),.05,renk='E6D5B5',mal=TAS)); L.append(kutu_((0,-.30,-1.06),(2.1,.42,.42),.05,renk='B9643E',mal=TOPRAK,par=.1)); L+=sardunya(2.0,.36,.62,26,16,(0,-.30,-.82)); return L
# ---------- bitki ----------
def yaprak_(c,b,d,h,w=.5): return kure_(c,(b,b*.92,b*.16),9,5,d,renk=h,mal=YAPRAK,par=.12,w=w)
def rasgele_don(eg=50): return rot('z',U(0,360))@rot('x',U(-eg,eg))
def sardunya(gx,gy,yuk,ny,nc,c=(0,0,0)):
    L=[]
    for i in range(ny):
        a=U(0,6.28); q=np.sqrt(U(0,1)); x=np.cos(a)*q*gx/2; y=np.sin(a)*q*gy/2; z=U(.05,yuk*.72)*(1-.3*q); L.append(yaprak_((c[0]+x*1.15,c[1]+y*1.25,c[2]+z),U(.13,.20),rasgele_don(42),('4E8F3A','5FA548','3F7D33','74B658')[r.randint(4)],.3+z*.3))
    for i in range(nc):
        a=U(0,6.28); q=np.sqrt(U(0,1)); x=np.cos(a)*q*gx/2; y=np.sin(a)*q*gy/2; z=yuk*(.78+.35*(1-q))+U(-.05,.08); h=('E2333C','F04A4A','D9264A')[r.randint(3)]; L.append(tup_([(c[0]+x*.7,c[1]+y*.7,c[2]+.1),(c[0]+x,c[1]+y,c[2]+z)],.012,5,renk='6FAE4E',mal=YAPRAK,w=.6))
        for k in range(7):
            b=U(0,6.28); s=U(.02,.085); L.append(kure_((c[0]+x+np.cos(b)*s,c[1]+y+np.sin(b)*s,c[2]+z+U(-.03,.06)),(.052,.052,.038),7,5,rasgele_don(40),renk=renk_oyna(h,.06),mal=YAPRAK,par=.12,w=.8))
    return L
def saksi(): return [donel_([(.30,0),(.36,.02),(.47,.62),(.55,.62),(.57,.66),(.57,.80),(.54,.83),(.47,.83),(.45,.70),(0,.70,'4A3222',TAS,.0)],n=26,renk='C76B42',mal=TOPRAK,par=.10)]+sardunya(1.15,1.15,.75,46,15,(0,0,.72))
def saksi2():
    L=[donel_([(.34,0),(.40,.03),(.56,.30),(.60,.62),(.52,.92),(.56,1.0),(.60,1.03),(.60,1.10),(.52,1.10),(.48,.98),(0,.98,'4A3222',TAS,0)],n=26,renk='2C7FA6',mal=CINI,par=.70)]
    for i in range(12): a=i*np.pi/6; L.append(kure_((np.cos(a)*.592,np.sin(a)*.592,.55),(.09,.03,.09),8,6,rot('z',np.degrees(a)+90),renk='F4EFE0',mal=CINI,par=.7))
    for i in range(90):
        a=U(0,6.28); e=np.arcsin(U(-.15,1)); q=.72+U(-.06,.05); L.append(yaprak_((np.cos(a)*np.cos(e)*q,np.sin(a)*np.cos(e)*q,1.75+np.sin(e)*q*1.05),U(.10,.15),rasgele_don(75),('3E7F3F','4F9A46','336B35','68AE55')[r.randint(4)],.4+.4*max(0,np.sin(e))))
    L.append(kure_((0,0,1.75),(.66,.66,.70),14,9,renk='2F6632',mal=YAPRAK,w=.4)); L.append(tup_([(0,0,.95),(0,0,1.4)],.07,7,renk='7A5535',mal=AHZ))
    for i in range(9): a=U(0,6.28); e=np.arcsin(U(.0,.9)); L.append(kure_((np.cos(a)*np.cos(e)*.80,np.sin(a)*np.cos(e)*.80,1.75+np.sin(e)*.82),.115,10,7,renk='F7B12E',mal=YAPRAK,par=.45,w=.6))
    return L
def begonvil():
    L=[]; dal=[egri([(0,.1,0),(.6,-.1,-.5),(1.5,-.25,-.7),(2.6,-.30,-1.4)],16),egri([(0,.1,0),(-.5,-.15,-.8),(-.4,-.3,-1.9),(-.7,-.35,-2.9)],16),egri([(0,.1,0),(.3,-.2,-.9),(.9,-.35,-1.9),(1.1,-.4,-2.6)],16)]
    for D in dal: L.append(tup_(D,np.linspace(.07,.02,len(D)),6,renk='7A5A40',mal=AHZ,w=.1))
    for i in range(620):
        D=dal[r.randint(3)]; p=D[int(U(0,1)**.75*15.9)]+np.array([r.normal()*.27,-abs(r.normal())*.20-.02,r.normal()*.24]); 
        if r.rand()<.28: L.append(yaprak_(p,U(.09,.15),rasgele_don(80),('4E8F3A','5FA548','3F7D33')[r.randint(3)],.5)); continue
        h=('D92C86','E8439B','C81F74','F062AE')[r.randint(4)]; D0=rasgele_don(80)
        for k in range(3): a=k*2.094; L.append(kure_(p+D0@np.array([np.cos(a)*.052,np.sin(a)*.052,.012]),(.092,.070,.020),7,4,D0@rot('z',np.degrees(a))@rot('y',-28),renk=renk_oyna(h,.05),mal=YAPRAK,par=.08,w=.6))
    return L
# ---------- cesme ve su esyalari ----------
def cesme():
    L=[kutu_((0,.25,1.75),(3.0,.8,3.5),.08,renk='E8DBC2',mal=TAS,par=.08),kutu_((0,.12,3.62),(3.4,1.1,.26),.08,renk='DCCBAA',mal=TAS),kutu_((0,.18,3.86),(2.9,.9,.24),.08,renk='E8DBC2',mal=TAS)]
    for s in (-1,1): L.append(donel_([(.20,0),(.20,.25),(.14,.32),(.13,2.75),(.18,2.85),(.21,2.95),(.21,3.10)],(s*1.22,-.22,.35),16,renk='E3D3B3',mal=TAS,par=.12))
    n=7; g=.29; REN=('1F6FA8','F3EFE2','1F9AA8','D8452F')
    for i in range(n):
        for j in range(8):
            x=(i-(n-1)/2)*g; z=1.42+j*g; q=(i%2+2*(j%2)); L.append(kutu_((x,-.19,z),(g-.022,.07,g-.022),.018,renk='F2EDE0',mal=CINI,par=.75)); L.append(tasi(kutu_((0,0,0),(.135,.04,.135),.012,renk=REN[0] if (i+j)%2==0 else REN[2],mal=CINI,par=.8),(x,-.215,z),rot('y',45)))
            for sx,sz in ((-1,-1),(1,-1),(-1,1),(1,1)): L.append(kure_((x+sx*.105,-.222,z+sz*.105),(.026,.012,.026),6,4,renk=REN[3] if (i+j)%2 else REN[0],mal=CINI,par=.8))
    L.append(kutu_((0,-.75,.36),(2.7,1.5,.72),.14,renk='DECDAC',mal=TAS)); L.append(kutu_((0,-.78,.70),(2.86,1.62,.14),.06,renk='EADDC3',mal=TAS)); L.append(kutu_((0,-.78,.735),(2.34,1.12,.09),.05,renk='3FA9BF',mal=CAM,par=.95))
    L.append(tup_(egri([(0,-.2,2.05),(0,-.42,2.07),(0,-.56,2.02),(0,-.60,1.88)],14),.065,10,renk='C99A3F',mal=METAL,par=.8)); L.append(kure_((0,-.24,2.05),(.15,.05,.15),14,8,renk='C99A3F',mal=METAL,par=.8)); L.append(tup_([(-.17,-.42,2.18),(.17,-.42,2.18)],.03,8,renk='D8AC52',mal=METAL,par=.8)); return L
def kova():
    L=[donel_([(.40,0),(.42,.02),(.56,.86),(.60,.88),(.60,.92),(.55,.92),(.53,.72),(0,.72,'E9F4F8',DUZ,.3)],n=28,renk='A9B9C2',mal=METAL,par=.62)]
    for z in (.24,.62): L.append(simit_((0,0,z),.42+z*.165,.014,28,6,renk='93A5AF',mal=METAL,par=.6))
    for i in range(44): a=U(0,6.28); q=np.sqrt(U(0,1))*.48; b=U(.05,.15); L.append(kure_((np.cos(a)*q,np.sin(a)*q,.76+U(0,.13)*(1-q)),b,10,7,renk='FBFDFF',mal=DUZ,par=.5))
    L.append(simit_((0,0,.90),.60,.018,26,6,rot('y',90)@rot('x',28),(0,180),renk='7B8B94',mal=METAL,par=.6)); return L
def tas_bakir(): return [donel_([(.20,0),(.24,.01),(.40,.14),(.47,.30),(.49,.31),(.47,.33),(.44,.30),(.36,.15),(0,.07)],n=30,renk='C8713F',mal=METAL,par=.8),kure_((.02,0,.16),(.36,.36,.06),20,8,renk='8FD0E0',mal=CAM,par=.95)]
def sabun():
    L=[kutu_((0,0,.10),(.86,.60,.20),.06,renk='B98A56',mal=AHX,par=.15)]
    for i,(x,y,z,a) in enumerate(((-.18,-.02,.31,8),(.22,.04,.30,-12),(.02,.0,.50,34))): L.append(tasi(kutu_((0,0,0),(.40,.27,.19),.05,renk=renk_oyna('9DB26A',.04),mal=DUZ,par=.35),(x,y,z),rot('z',a)))
    return L
def tabure():
    L=[donel_([(0,.0),(.62,.0),(.66,.04),(.66,.13),(.62,.16),(0,.16)],(0,0,.98),26,renk='A8703F',mal=AHX,par=.18)]
    for i in range(4): a=np.pi/4+i*np.pi/2; L.append(tup_([(np.cos(a)*.56,np.sin(a)*.56,0),(np.cos(a)*.38,np.sin(a)*.38,1.0)],[.055,.075],9,renk='8F5B31',mal=AHZ,par=.18))
    return L
def gider():
    L=[donel_([(.0,.02),(.86,.02),(.90,.05),(.90,.10),(.86,.13),(.72,.13),(.68,.09),(0,.05,'2A2018',DUZ,.1)],n=40,renk='B58B45',mal=METAL,par=.55)]
    for i in range(8): L.append(tasi(kutu_((.40,0,.095),(.56,.085,.055),.022,renk='C39A52',mal=METAL,par=.6),(0,0,0),rot('z',i*45)))
    L.append(kure_((0,0,.10),(.16,.16,.05),16,7,renk='C39A52',mal=METAL,par=.6)); return L
def hortum():
    L=[]; P0=[]
    for k in range(5):
        for a in np.linspace(0,2*np.pi,30,endpoint=False): q=.95-k*.13+.012*np.sin(a*3+k); P0.append((np.cos(a)*q-(a/6.28)*.13*np.cos(a),np.sin(a)*q-(a/6.28)*.13*np.sin(a),.085+k*.045+.02*np.sin(a*2+k)))
    P0+= [(.42,-.1,.36),(.9,-.55,.30),(1.5,-.75,.09),(2.0,-.60,.085)]; L.append(tup_(egri(P0,330),.082,9,renk='3E9B57',mal=DUZ,par=.45)); return L
def fener():
    L=[kutu_((0,0,.06),(.60,.60,.12),.03,renk='A3743A',mal=METAL,par=.55),kutu_((0,0,.98),(.62,.62,.10),.03,renk='A3743A',mal=METAL,par=.55),donel_([(.40,0),(.10,.30),(.05,.36),(0,.36)],(0,0,1.02),4,rot('z',45),renk='B98544',mal=METAL,par=.55,sert=10),simit_((0,0,1.50),.10,.02,16,6,rot('x',90),renk='A3743A',mal=METAL,par=.55),kure_((0,0,.45),(.15,.15,.24),12,9,renk='FFD98A',mal=CAM,par=.9)]
    for sx in (-1,1):
        for sy in (-1,1): L.append(kutu_((sx*.26,sy*.26,.52),(.05,.05,.86),.015,renk='A3743A',mal=METAL,par=.55))
    return L
def rulo_hali():   # rulo hali: maske = desen rengi
    L=[]; n=150; t=np.linspace(0,5.2*np.pi,n); q=.10+t/(5.2*np.pi)*.42; c=np.column_stack([np.cos(t)*q,np.sin(t)*q]); kal=.052; u=3.0
    for s,mask in ((1,1.0),(-1,0.0)):
        rr=q+s*kal/2; p=np.column_stack([np.cos(t)*rr,np.sin(t)*rr]); V=[];N=[];F=[]
        for i in range(n):
            nn=(np.cos(t[i])*s,np.sin(t[i])*s)
            for x in (-u/2,u/2): V.append((x,p[i,0],p[i,1]+.55)); N.append((0,nn[0],nn[1]))
        for i in range(n-1): a=i*2; F+=[(a,a+1,a+3),(a,a+3,a+2)] if s<0 else [(a,a+3,a+1),(a,a+2,a+3)]
        L.append(P(V,F,N,'FFFFFF' if mask else 'D9C7A6',YUN,.03,mask))
    for x,sg in ((-u/2,-1),(u/2,1)):
        V=[];F=[]
        for i in range(n):
            for s in (-1,1): rr=q[i]+s*kal/2; V.append((x,np.cos(t[i])*rr,np.sin(t[i])*rr+.55))
        for i in range(n-1): a=i*2; F+=[(a,a+1,a+3),(a,a+3,a+2)] if sg>0 else [(a,a+3,a+1),(a,a+2,a+3)]
        L.append(P(V,F,np.tile((sg,0,0),(len(V),1)),'E9DCC0',YUN,.03))
    for x in (-.75,.75): L.append(simit_((x,0,.55),.548,.022,30,6,rot('y',90),renk='B5542F',mal=YUN))
    return L
def sacak():   # halinin bir kenari: 8 birim boyunca orgulu puskuller; +y disari
    L=[]; n=96
    for i in range(n):
        x=-3.96+i*(7.92/(n-1)); u=U(.42,.60); eg=r.normal()*.05; eg2=r.normal()*.045; k=egri([(x,-.04,.095),(x+eg*.3,u*.30,.085),(x+eg*.8+eg2*.6,u*.68,.05),(x+eg*1.1+eg2*1.6,u,.03+U(0,.02))],7); kk=U(.85,1.12); rk=np.array([.022,.034,.036,.034,.031,.026,.012])*kk
        V,F,N,C,G,m,w=tup_(k,rk,6,renk=renk_oyna(('EFE3CB','E6D8BC','F4EAD6')[r.randint(3)],.035),mal=YUN,par=.04); w=np.clip(V[:,1]/u,0,1); L.append((V,F,N,C,G,m,w)); L.append(kure_(k[1]+np.array([0,.0,.005]),(.040*kk,.030,.036),8,6,renk='DCCBA9',mal=YUN,w=.15))
    return L
M1=dict(duvar=(duvar,0,1.2),sacak_kiremit=(sacak_kiremit,None,1.0),kapi=(kapi,0,1.0),pencere=(pencere,None,.8),saksi=(saksi,0,.7),saksi2=(saksi2,0,.8),begonvil=(begonvil,None,.6),cesme=(cesme,0,1.0),kova=(kova,0,.7),tas_bakir=(tas_bakir,0,.4),sabun=(sabun,0,.4),tabure=(tabure,0,.9),gider=(gider,0,.3),hortum=(hortum,0,.3),fener=(fener,0,.6),rulo_hali=(rulo_hali,0,.5),sacak=(sacak,0,.12))
if __name__=='__main__':
    sec=sys.argv[1].split(',') if len(sys.argv)>1 else list(M1)
    for a in sec: f,z,u=M1[a]; r.seed(sum(map(ord,a))); yaz(a,birles(f()),CIK,z,u)
