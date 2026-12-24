# Avlu tas dosemesi: 1024x1024, doseli (9.6 birim). renk + normal(rg)/yukseklik(b)/islak cukur(a)
exec(open('/home/claude/h3/doku.py').read().split('# kopuk:')[0])
rng=np.random.RandomState(11); n=1024; G=16; hc=n//G; dolu=-np.ones((G,G),int); K=[]
boy=[(4,3),(3,3),(3,2),(2,3),(2,2),(3,4),(2,1),(1,2),(1,1)]
for y in range(G):
    for x in range(G):
        if dolu[y,x]>=0: continue
        sec=[b for b in boy if all(dolu[(y+j)%G,(x+i)%G]<0 for j in range(b[1]) for i in range(b[0]))]; p=np.array([b[0]*b[1] for b in sec],float)**.75; b=sec[rng.choice(len(sec),p=p/p.sum())]
        for j in range(b[1]):
            for i in range(b[0]): dolu[(y+j)%G,(x+i)%G]=len(K)
        K.append((x,y)+b)
yy,xx=np.mgrid[0:n,0:n].astype(np.float32); w1=(fbm(n,10,4,.5,31)-.5)*13; w2=(fbm(n,10,4,.5,32)-.5)*13; f1,f2,f3=fbm(n,6,6,.55,33),fbm(n,24,5,.55,34),fbm(n,70,3,.6,35)
H=np.zeros((n,n),np.float32); C=np.zeros((n,n,3),np.float32); SDF=np.full((n,n),-99.,np.float32); pal=np.array([(224,205,170),(214,192,152),(232,216,186),(205,184,148),(219,197,163),(228,207,176)],float)/255
for k,(x,y,bw,bh) in enumerate(K):
    cx,cy=(x+bw/2)*hc,(y+bh/2)*hc; dx=(xx+w1-cx+n*1.5)%n-n/2; dy=(yy+w2-cy+n*1.5)%n-n/2; r=11; qx=np.abs(dx)-(bw*hc/2-5)+r; qy=np.abs(dy)-(bh*hc/2-5)+r; sd=-(np.hypot(np.maximum(qx,0),np.maximum(qy,0))+np.minimum(np.maximum(qx,qy),0)-r); m=(dolu[(yy//hc).astype(int),(xx//hc).astype(int)]==k)|(sd>0); m&=sd>SDF; SDF=np.where(m,sd,SDF)
    a,b_=rng.normal()*.10,rng.normal()*.10; h=np.clip(sd/9,0,1); h=np.sqrt(1-(1-h)**2)*(.80+rng.rand()*.14)+(a*dx+b_*dy)/(bw*hc); H=np.where(m&(sd>0),h,H); t=pal[rng.randint(6)]*(1+rng.normal()*.035); C=np.where((m&(sd>0))[...,None],t,C)
tas=np.clip(SDF/3,0,1); H=H*tas; hh=H+tas*(f1*.10+f2*.08+f3*.04)-(1-tas)*.04*(1-f3); oyuk=np.clip((fbm(n,40,3,.5,36)-.80)/.10,0,1)*tas; hh-=oyuk*.16
C=C*(.80+.26*f1[...,None]+.16*f2[...,None]); C*=1-.22*oyuk[...,None]; C=C*(1-.35*np.clip(1-SDF/14,0,1)[...,None]*tas[...,None]*(.4+.6*f2[...,None])); der=np.array([(122,98,70)],float)/255*(.7+.6*f3[...,None]); yos=np.array([(96,112,58)],float)/255*(.7+.6*f3[...,None]); ym=np.clip((f1-.62)/.12,0,1)[...,None]; der=der*(1-ym)+yos*ym; C=C*tas[...,None]+der*(1-tas[...,None])
N=normal(cv2.GaussianBlur(np.pad(hh,8,mode='wrap'),(0,0),.9)[8:-8,8:-8],5.2); yaz('tas_n.png',N[...,0]*.5+.5,N[...,1]*.5+.5,np.clip(hh,0,1),np.clip(1-hh*1.05,0,1)); cv2.imwrite(D_:='/home/claude/h3/dok/tas_c.jpg',cv2.cvtColor((np.clip(C,0,1)*255).astype(np.uint8),cv2.COLOR_RGB2BGR),[1,90]); print(len(K),D_)
