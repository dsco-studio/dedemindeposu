import json,sys,math
B=json.load(open('/home/claude/h3/s.json'))[0]
def n(m,x,y,z,r=0,s=1,**k): d=dict(m=m,p=[x,y,z],r=r,s=s); d.update(k); return d
def sahne(w,h,cik,fov=40,yatay=False,egim=5.6,goz=3.6,geri=14.0):
    o=dict(B); f=math.radians(egim); o.update(w=w,h=h,egim=egim,uzak=geri,hedef=[0,goz-geri*math.sin(f),-geri+geri*math.cos(f)],fov=fov,cik=cik,yol='/model',haliVar=False,gokUst=[.36,.66,.93],gokAlt=[.80,.92,.99],gOrta=[0,1.5,2.5],gBoy=8.5,gunR=[1.42,1.26,1.02],gok=[.46,.54,.66],yer=[.40,.33,.26])
    S=.60; Z=8.0; D=9.6
    def d(m,x,y,z,r=0,s=1,**k): return n(m,x*S,y*S,Z+(z-D)*S,r,s*S,**k)
    L=[]
    for kx in ((0,) if not yatay else (-1,0,1)):
        X=kx*18.0
        L+=[d('duvar',X,0,9.6),d('sacak_kiremit',X,0,9.7)]
    L+=[d('cesme',-4.2,0,9.15),d('pencere',5.0,3.2,9.2),d('begonvil',-6.6,7.4,9.0,s=1.25,salla=1),d('begonvil',7.6,7.0,9.0,r=0,s=[-1.15,1.15,1.15],salla=1) if False else d('saksi2',-6.6,0,8.0,s=.95,salla=1),d('saksi',4.0,0,8.3,20,.95,salla=1),d('saksi',5.6,0,7.9,140,1.12,salla=1)]
    # uzak: bulut, tepe, servi
    L+=[n('bulut_a',-4.9,12.6,30,0,1.15,golgesiz=1),n('bulut_b',5.4,13.8,32,0,1.05,golgesiz=1),n('tepe_a',-5.6,7.0,26,0,1.15),n('tepe_b',5.6,7.3,26,0,1.2),n('servi',-5.35,5.2,17,0,1.15),n('servi',-4.45,4.9,18,40,.95),n('servi',4.75,5.0,17,0,1.0),n('servi',5.6,4.9,18,70,1.22)]
    # ipler, direkler
    L+=[n('direk',-4.55,0,5.2),n('direk',4.55,0,5.2),n('ip_a',0,5.25,5.2,0,.88)]
    KU=[]; H=[('kars',-3.35,1.62,2.55,.3),('hereke2',-1.45,1.62,2.75,1.7),('usak',.55,1.75,2.85,3.1),('konya',2.45,1.6,2.6,4.4)]
    H=[('kars',-3.05,1.75,2.75,.3),('hereke2',-1.05,1.70,2.95,1.7),('milas',1.0,1.72,2.90,3.1),('istanbul',3.05,1.75,2.70,4.4)]
    for ad,x,w_,h_,f_ in H:
        sark=.16*.88*4*((x+4.55)/9.1)*(1-(x+4.55)/9.1); y=5.27-sark; KU.append(dict(doku=f'dok/hali/hali_{ad}.jpg',p=[x,y,5.12],w=w_,h=h_,f=f_,a=.09,e=.10,sac=.13)); L+=[n('mandal',x-w_*.42,y+.02,5.06,0,.9),n('mandal',x+w_*.42,y+.02,5.06,0,.9)]
    # on: Pamuk + kopuk
    PX,PZ,PS=.05,0,1.0
    L+=[dict(n('pamuk_golge',PX,0,PZ+.05,0,PS),yalnizGolge=1)]
    L+=[n('kopuk_on',.05,0,.55,0,1.0),n('kopuk_yan',-1.75,0,.75,20,1.0),n('kopuk_yan',1.85,0,.85,200,.95)]
    L+=[n('kopuk_on',.05,-.10,-.42,180,.86,on=1)]
    KA=[dict(doku='/K/home/claude/pk/doku/sevinc.png',p=[PX,-.108*PS,PZ],w=4.6*PS,h=4.6*PS)]
    # yan esya
    L+=[n('kova',2.35,0,-.55,20,.62),n('kopuk_kova',2.35,.62,-.55,0,.72),n('sabun',-2.05,0,-.95,25,.55),n('firca_g',-2.55,0,-.35,60,.62),n('firca_k',-2.55,0,-.35,60,.62)]
    o['dokular']=[d if d[0]!='tIz' else ['tIz','iz_acilis.png',0,0] for d in B['dokular']]; o['nesneler']=L; o['kumaslar']=KU; o['kartlar']=KA; return o
if __name__=='__main__':
    t=len(sys.argv)>1; json.dump([sahne(2160,3840,'cik/ha_b.png') if t else sahne(540,960,'cik/ha.png')],open('ha.json','w'))
