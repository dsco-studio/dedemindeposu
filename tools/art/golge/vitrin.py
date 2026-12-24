import json
from avlu_sahne import *
A=['firca_g','hortum_uc','sise','rulo_s','spatula','buhar','tarak','igne','bomba','sfirca_g','sakiz','tas0','tas1','tas2','yuzuk','misket','anahtar','dugme','kupe','para','dugum']
L=[]
for i,a in enumerate(A):
    x=(i%5)*2.2-4.4; z=8.4-(i//5)*2.3-(0 if i<10 else .3); s=1 if i<10 else 1.9; L.append(n(a,x,.05,z,0 if i<10 else 25,s,ton='F27FA5' if a=='sakiz' else 'FFFFFF'))
    if a=='firca_g': L.append(n('firca_k',x,.05,z))
    if a=='sfirca_g': L.append(n('sfirca_k',x,.05,z))
    if a=='rulo_s': L.append(n('rulo_c',x,.05+.27,z))
def pamuk(x,z,r,s=1,b=0,bx=0,goz='pamuk_goz'): 
    import math; q=math.radians(r); f=lambda px,py,pz:[x+(px*math.cos(q)+pz*math.sin(q))*s,py*s,z+(-px*math.sin(q)+pz*math.cos(q))*s]
    B=f(0,1.0,-.02); return [dict(m='pamuk_govde',p=[x,0,z],r=r,s=s),dict(m='pamuk_bas',p=B,r=r+b,rx=bx,s=s),dict(m=goz,p=B,r=r+b,rx=bx,s=s),dict(m='pamuk_kuyruk',p=f(.18,.14,.38),r=r,s=s)]
V=kare(3,'kars','cik/v1.png',w=1100,h=1100,egim=50,uzak=34,hedef=[0,.4,4.6],fov=20,haliVar=False); V['nesneler']=L
K=kare(3,'kars','cik/v2.png',w=1000,h=1000,egim=16,uzak=16,hedef=[0,1.05,0],fov=11.5,haliVar=False); K['nesneler']=pamuk(-.62,0,12,1,0,0)+pamuk(1.05,.4,-50,1,22,6,'pamuk_kapali')
json.dump([V,K],open('v.json','w'))
