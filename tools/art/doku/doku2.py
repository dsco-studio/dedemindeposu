# camur kabartmasi ve tas zemin (doseli)
exec(open('/home/claude/h3/doku.py').read().split('# kopuk:')[0])
from scipy.spatial import cKDTree
n=512; P=rng.rand(70,2)*n; Q=np.vstack([P+[a,b] for a in(-n,0,n) for b in(-n,0,n)]); yy,xx=np.mgrid[0:n,0:n]; w1=(fbm(n,8,4,.5,21)-.5)*34; w2=(fbm(n,8,4,.5,22)-.5)*34; d,_=cKDTree(Q).query(np.stack([xx+w1,yy+w2],-1).reshape(-1,2),k=2); kenar=(d[:,1]-d[:,0]).reshape(n,n); cat=np.clip(1-kenar/5.5,0,1)**1.2
top_,_=kure_yigini(n,900,3,16,2.6); top_/=top_.max(); h=fbm(n,5,5,.5,23)*.55+top_*.45; H2=h-cat*.35; N=normal(cv2.GaussianBlur(np.pad(H2,8,mode='wrap'),(0,0),1.0)[8:-8,8:-8],11); yaz('camur.png',N[...,0]*.5+.5,N[...,1]*.5+.5,np.clip(h,0,1),cat)
