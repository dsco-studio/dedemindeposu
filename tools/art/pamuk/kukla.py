# Pamuk kuklasi: poz basina oynayan bolgeler (agirlik haritalari) -> Resources/Model/pamuk_kukla.bytes ; ve ayni hesapla Python onizleme
import cv2,numpy as np,struct
N=32; K=1024; ADIM=K//N
ss=lambda a,b,x:(lambda t:t*t*(3-2*t))(np.clip((x-a)/(b-a),0,1))
Y,X=np.mgrid[0:K,0:K].astype(np.float32)
def pol(p,yum=9):
    m=np.zeros((K,K),np.uint8); cv2.fillPoly(m,[np.array(p,np.int32)],255,cv2.LINE_AA); return cv2.GaussianBlur(m,(0,0),yum).astype(np.float32)/255
uz=lambda p:np.hypot(X-p[0],Y-p[1])
def ray(p,a,b): return ss(a,b,uz(p))
P={}
el=pol([(535,520),(590,465),(660,465),(690,560),(735,640),(700,720),(610,720),(545,660)],10)
P['ev']=dict(piv=[(440,540),(722,800),(325,250),(625,255),(690,690),(0,0),(400,360)],r=(230,180),w=[
  ss(585,440,Y)*(1-el)*np.maximum(ss(765,715,X),ss(540,500,Y)), pol([(724,735),(745,640),(765,555),(790,530),(870,520),(960,580),(940,730),(860,860),(750,895),(712,885)],7)*ss(716,762,X)*ray((722,800),15,330),
  pol([(262,290),(270,200),(290,140),(345,170),(405,205),(340,250)],8)*ss(258,172,Y), pol([(540,215),(600,160),(655,132),(695,250),(685,310),(620,250)],8)*ss(275,168,Y), el*ray((690,690),30,200), None])
P['dusun']=dict(piv=[(480,590),(890,860),(410,265),(665,350),(0,0),(0,0),(440,380)],r=(230,190),w=[
  ss(645,500,Y), pol([(570,1000),(585,930),(690,850),(830,835),(870,900),(890,960),(800,1015),(650,1020)],12)*ray((890,860),40,300),
  pol([(352,240),(390,145),(475,225),(420,275)],8)*ss(272,172,Y), pol([(640,290),(745,250),(742,400),(700,425),(675,330)],8)*ray((665,350),10,110), None, None])
P['sevinc']=dict(piv=[(480,570),(740,830),(300,310),(600,235),(265,620),(720,620),(480,350)],r=(220,180),w=[
  pol([(245,110),(645,110),(752,300),(748,360),(690,460),(600,545),(450,585),(300,548),(225,460),(250,330)],13), pol([(750,770),(780,640),(850,585),(965,640),(950,770),(865,880),(735,910)],7)*ss(738,782,X)*ray((740,830),15,260),
  pol([(250,320),(240,215),(340,228),(385,250),(300,325)],8)*ray((300,310),10,110), pol([(525,215),(615,130),(665,250),(600,245)],8)*ss(248,162,Y),
  pol([(75,290),(232,290),(240,480),(275,645),(195,630),(130,470),(75,410)],11)*ray((265,620),20,260), pol([(752,210),(910,210),(910,340),(845,480),(785,650),(700,650),(690,505),(748,380)],11)*ray((720,620),20,300)])
ka=pol([(100,530),(255,525),(272,640),(252,725),(185,700),(100,610)],9); kb=pol([(480,600),(560,550),(625,600),(700,700),(650,765),(565,735),(515,670)],10)
P['saskin']=dict(piv=[(440,570),(755,800),(365,260),(650,290),(255,690),(680,720),(440,360)],r=(230,190),w=[
  ss(610,470,Y)*(1-kb)*(1-ka)*np.maximum(ss(770,720,X),ss(520,480,Y)), pol([(762,720),(805,640),(808,520),(850,445),(1010,470),(1020,610),(940,770),(860,860),(748,890)],7)*ss(752,800,X)*ray((755,800),15,380),
  pol([(303,260),(345,140),(425,210),(380,285)],8)*ss(262,168,Y), pol([(590,240),(722,185),(728,350),(690,365),(650,285)],8)*ray((650,290),10,120), ka*ray((255,690),15,150), kb*ray((680,720),30,200)])
P['gurur']=dict(piv=[(540,560),(290,810),(335,330),(600,240),(800,680),(0,0),(590,350)],r=(200,170),w=[
  pol([(245,120),(645,120),(792,330),(782,470),(640,548),(450,565),(265,525),(245,400)],16), pol([(292,880),(280,740),(262,620),(262,560),(200,505),(70,535),(70,640),(115,770),(195,870)],7)*ss(292,248,X)*ray((290,810),15,330),
  pol([(280,350),(275,212),(415,242),(340,345)],8)*ray((335,330),10,120), pol([(540,205),(605,138),(655,245),(600,245)],8)*ss(252,162,Y),
  pol([(520,765),(690,560),(775,440),(900,365),(985,470),(860,600),(885,690),(790,705),(700,680),(560,790)],10)*ray((800,680),20,250), None])
P['esne']=dict(piv=[(430,640),(820,900),(145,450),(440,360),(0,0),(0,0),(290,520)],r=(180,180),w=[
  pol([(40,380),(250,315),(475,245),(610,400),(590,520),(450,625),(330,690),(200,690),(95,620)],18), pol([(390,930),(470,805),(600,795),(750,835),(780,900),(700,1010),(500,1000)],12)*ray((820,900),40,380),
  pol([(40,415),(150,385),(140,500),(95,495)],8)*ray((145,450),10,90), pol([(390,330),(470,245),(495,370),(470,392)],8)*ray((440,360),10,110), None, None])
SIRA=['ev','dusun','sevinc','saskin','gurur','esne']; GOZ=dict(ev=(264,252,600,412),dusun=(280,256,612,464))
def agir(ad):
    p=P[ad]; W=[]
    for i,w in enumerate(p['w']): w=np.zeros((K,K),np.float32) if w is None else w; W.append(cv2.copyMakeBorder(w,0,1,0,1,cv2.BORDER_REPLICATE)[::ADIM,::ADIM])
    r=((np.arange(N+1)*ADIM)[None]-p['piv'][6][0])/p['r'][0]; s=((np.arange(N+1)*ADIM)[:,None]-p['piv'][6][1])/p['r'][1]; q=np.clip(1-(r*r+s*s),0,1); W.append(q*q); return np.stack(W).astype(np.float32)
def dolu(ad):
    a=cv2.imread(f'/home/claude/pk/doku/{ad}.png',-1)[...,3]; m=a.reshape(N,ADIM,N,ADIM).max((1,3))>2; return m.astype(np.uint8).tobytes()
def yaz(yol):
    b=b'PKK1'+struct.pack('<ii',N,len(SIRA))
    for ad in SIRA:
        p=P[ad]; b+=struct.pack('<14f',*[float(v) for q in p['piv'] for v in q])+struct.pack('<4f',*[float(v) for v in GOZ.get(ad,(0,0,0,0))])+(agir(ad).clip(0,1)*255).round().astype(np.uint8).tobytes()+dolu(ad)
    open(yol,'wb').write(b); print(yol,len(b))
# d: dict(bas=derece,bx,by,kuy,kl,kr,ka,kb,yaw,pit,nef)
def bozuk(ad,d,W=None):
    W=agir(ad) if W is None else W; pv=P[ad]['piv']; gy,gx=np.mgrid[0:N+1,0:N+1].astype(np.float32)*ADIM; x,y=gx.copy(),gy.copy()
    def don(i,a):
        nonlocal x,y; t=np.deg2rad(a)*W[i]; c,s=np.cos(t),np.sin(t); dx,dy=x-pv[i][0],y-pv[i][1]; x,y=pv[i][0]+dx*c-dy*s,pv[i][1]+dx*s+dy*c
    don(2,d.get('kl',0)); don(3,d.get('kr',0)); x+=d.get('yaw',0)*W[6]*30; y+=d.get('pit',0)*W[6]*22; don(0,d.get('bas',0)); x+=d.get('bx',0)*W[0]; y+=d.get('by',0)*W[0]; don(4,d.get('ka',0)); don(5,d.get('kb',0)); don(1,d.get('kuy',0))
    n=d.get('nef',0); h=(1000-y)/860; y=1000-(1000-y)*(1+.011*n); x=512+(x-512)*(1+.010*n*np.clip(4*h*(1-h),0,1)); return x,y
def ciz(tex,x,y):      # izgarayi ters eslemeyle ciz
    gy,gx=np.mgrid[0:N+1,0:N+1].astype(np.float32)*ADIM; dx=cv2.resize(x-gx,(K+ADIM,K+ADIM),interpolation=cv2.INTER_LINEAR)[ADIM//2:ADIM//2+K,ADIM//2:ADIM//2+K]; dy=cv2.resize(y-gy,(K+ADIM,K+ADIM),interpolation=cv2.INTER_LINEAR)[ADIM//2:ADIM//2+K,ADIM//2:ADIM//2+K]
    dx,dy=dx.astype(np.float32),dy.astype(np.float32); mx,my=X-dx,Y-dy
    for _ in range(4): mx,my=X-cv2.remap(dx,mx,my,cv2.INTER_LINEAR,borderMode=cv2.BORDER_REPLICATE),Y-cv2.remap(dy,mx,my,cv2.INTER_LINEAR,borderMode=cv2.BORDER_REPLICATE)
    return cv2.remap(tex,mx,my,cv2.INTER_LINEAR)
if __name__=='__main__':
    yaz('/home/claude/pk/pamuk_kukla.bytes'); R=[]
    U=[dict(bas=3,yaw=1,pit=.4,kuy=12,kl=-9,kr=9,ka=5,kb=-6,nef=1),dict(bas=-3,yaw=-1,pit=-.6,kuy=-12,kl=9,kr=-9,ka=-5,kb=6,nef=-1)]
    for ad in SIRA:
        t=cv2.imread(f'/home/claude/pk/doku/{ad}.png',-1).astype(np.float32); a=t[...,3:]/255; t[...,:3]*=a
        for d in U:
            d=dict(d); 
            if ad in('dusun','esne'): d['kuy']=max(0,d['kuy'])*.45
            q=ciz(t,*bozuk(ad,d)); R.append(cv2.resize((q[...,:3]+np.array((150,178,196))*(1-q[...,3:]/255)).clip(0,255).astype(np.uint8)[90:],(620,int(620*934/1024)),interpolation=cv2.INTER_AREA))
    cv2.imwrite('/tmp/gd/uclar.png',np.vstack([np.hstack(R[:4]),np.hstack(R[4:8]),np.hstack(R[8:])]))
