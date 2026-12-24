import json,sys
YOL='/K/home/claude/dedemindeposu/PirilHali/Assets/PirilHali/Resources/Model'
def n(m,x,y,z,r=0,s=1,**k): d=dict(m=m,p=[x,y,z],r=r,s=s); d.update(k); return d
def avlu():
    L=[n('duvar',0,0,9.6),n('cesme',-3.7,0,9.15),n('kapi',1.0,0,9.2,s=.95),n('pencere',4.7,3.2,9.2),n('begonvil',-6.3,7.4,9.0,s=1.25,salla=1),n('sacak_kiremit',0,0,9.7),
       n('saksi2',-6.4,0,8.0,s=.95,salla=1),n('saksi',3.5,0,8.3,20,.95,salla=1),n('saksi',5.0,0,7.9,140,1.12,salla=1),n('gider',-4.95,0,6.35),n('hortum',-5.6,0,3.6,70,.85),
       n('kova',4.75,0,-6.9,30,1.05),n('tas_bakir',3.3,0,-7.5,0,1.1),n('sabun',2.0,0,-7.75,20,1.05),n('tabure',-4.7,0,-7.6,10,.95),n('fener',5.4,0,5.9,20,.8),
       n('sacak',0,0,5.5),n('sacak',0,0,-5.5,180)]
    return L
def kare(b,hali,cik,**k):
    o=dict(w=900,h=1950,egim=62,uzak=38,hedef=[0,0,.35],fov=30.5,gun=[-.50,.74,-.46],gunR=[1.42,1.24,.98],gok=[.42,.50,.62],yer=[.34,.27,.20],zaman=3.0,yol=YOL,nesneler=avlu(),gOrta=[0,0,1.5],gBoy=13,arka=[.62,.82,.95],cik=cik,
      dokular=[['tHali',f'dok/hali/hali_{hali}.jpg',1,0],['tKirA',f'dok/kirA_{b}.png',0,0],['tKirB',f'dok/kirB_{b}.png',0,0],['tIz',f'dok/iz_{b}.png',0,0],['tYon',f'dok/yon_{b}.png',0,0],['tIlmek','dok/ilmek.png',1,1],['tKopuk','dok/kopuk.png',1,1],['tGur','dok/gurultu.png',1,1],['tTel','dok/tel.png',1,1],['tCamur','dok/camur.png',1,1],['tTas','dok/tas_c.jpg',1,1],['tTasN','dok/tas_n.png',1,1]]); o.update(k); return o
if __name__=='__main__':
    json.dump([kare(3,'kars','cik/a1.png'),kare(12,'usak','cik/a2.png',egim=26,uzak=30,hedef=[0,3.4,4],fov=30)],open('a.json','w'))
