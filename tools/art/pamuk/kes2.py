# Pamuk cizimlerini pembe zeminden sac telinde keser (kapali bicim matlama + coklu duzey on plan kestirimi). python3 kes2.py [poz...]
import cv2,numpy as np,sys,time
from pymatting import estimate_alpha_cf,estimate_foreground_ml
I=cv2.imread('/home/claude/ph_art/pamuk.png')[...,::-1].astype(np.float64)/255
KUTU=dict(cheer=(164,60,628,526),surprise=(729,76,1198,534),think=(1287,76,1728,534),proud=(174,550,648,1010),wink=(736,558,1174,1018),sleep=(1276,606,1744,1010))
def kes(ad):
    x0,y0,x1,y1=[2*v for v in KUTU[ad]]; C=I[y0:y1,x0:x1].copy(); S=C.sum(-1)+1e-6; g=C[...,1]/S; pem=(C[...,0]-C[...,1])/S      # zemin: g~.06, pem~.55; kirmizi fular pem yuksek ama b dusuk
    b=C[...,2]/S; zem=((g<.128)&(b>.245)&(pem>.36)).astype(np.uint8); zem=cv2.morphologyEx(zem,cv2.MORPH_OPEN,np.ones((3,3),np.uint8))
    n,L,st,_=cv2.connectedComponentsWithStats(zem,connectivity=4); kenar=set(np.unique(np.r_[L[0],L[-1],L[:,0],L[:,-1]]))-{0}; dis=np.isin(L,list(kenar))
    for k in range(1,n):
        if k in kenar or st[k,4]<120: continue
        m=L==k; r=C[m].mean(0)
        if abs(r[0]-.85)<.14 and r[1]<.17 and .30<r[2]<.62: dis|=m
    dis=dis.astype(np.uint8); uz=cv2.distanceTransform(1-dis,cv2.DIST_L2,5); ic=cv2.distanceTransform(dis,cv2.DIST_L2,5)
    tri=np.full(g.shape,.5); tri[ic>1.7]=0; tri[uz>13]=1; tri[(uz>5.5)&(g>.302)&(S>1.35)]=1
    t=time.time(); a=estimate_alpha_cf(C,tri,laplacian_kwargs=dict(epsilon=1e-6)); F=estimate_foreground_ml(C,a,n_small_iterations=10,n_big_iterations=2)
    a=np.clip((a-.03)/.94,0,1); F=np.clip(F,0,1); mg=np.maximum(0,np.minimum(F[...,0],F[...,2])-F[...,1]); F[...,1]+=mg*.92; print(ad,C.shape,'%.1f sn'%(time.time()-t)); return C,a,F,uz
if __name__=='__main__':
    for ad in sys.argv[1:] or KUTU:
        C,a,F,uz=kes(ad); np.savez_compressed(f'/tmp/gd/{ad}.npz',a=a.astype(np.float32),F=F.astype(np.float32),uz=uz.astype(np.float32),C=C.astype(np.float32))
