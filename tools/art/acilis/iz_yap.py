# zemin izi: R kopuk kalinligi, G islaklik, B kir. x -7..7, z -12..12 (resimde v=0 altta: z=-12)
import cv2,numpy as np
W,H=1024,1752; yy,xx=np.mgrid[0:H,0:W]; X=(xx+.5)/W*14-7; Z=(yy+.5)/H*24-12
rs=np.random.RandomState(2)
def gur(k,s): a=rs.rand(k*2,k).astype(np.float32); return cv2.resize(a,(W,H),interpolation=cv2.INTER_CUBIC)
G=.5*gur(9,1)+.3*gur(22,1)+.2*gur(50,1)
d=np.hypot(X/2.55,(Z-.35)/1.35); R=np.clip(1.15-d,0,1)*1.2*(.35+.95*G); R=np.where(d<1.35,R,0)
# yanlara sacilmis kucuk kopuk kumeleri
for x,z,r in ((-2.7,-1.0,.35),(2.75,-1.35,.32),(-1.5,-1.15,.22),(1.35,-1.1,.20),(-3.2,.9,.5),(3.3,1.0,.5)): e=np.hypot(X-x,(Z-z)*1.2)/r; R=np.maximum(R,np.clip(1.1-e,0,1)*(.3+.9*G))
g=np.clip(1.45-np.hypot(X/3.3,(Z+.7)/2.9),0,1)*(.55+.8*G); g=np.clip(g*1.25,0,1)
im=np.zeros((H,W,3),np.uint8); im[...,2]=(np.clip(R,0,1)*255); im[...,1]=(g*255); cv2.imwrite('iz_acilis.png',cv2.GaussianBlur(im,(0,0),2))
