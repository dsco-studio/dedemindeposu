import cv2, numpy as np, pickle, os
O='/home/claude/h3/dok/hali/'; os.makedirs(O,exist_ok=True)
AD={1:["ladik","dosemealti","canakkale","kayseri","konya","kars","isparta","yoruk","saray"],2:["bergama","kula","hereke","milas","bergama2","sivas","kilim","istanbul","hereke2"]}
# adlar mevcut dosyalarla eslestirilir
import glob
MEV={os.path.basename(f)[5:-4]:cv2.cvtColor(cv2.resize(cv2.imread(f,-1)[60:-60,40:-40,:3],(48,60),interpolation=cv2.INTER_AREA),cv2.COLOR_BGR2LAB).astype(np.float32) for f in glob.glob('/home/claude/dedemindeposu/PirilHali/Assets/PirilHali/Resources/Art/Carpets/*.png')}
A=pickle.load(open('hali_ham.pkl','rb')); t=[]; kul=set()
for (s,k,c,pl,pr,T,B) in A:
    H,W=c.shape[:2]; L=cv2.cvtColor(c,cv2.COLOR_BGR2LAB)[...,0].astype(np.float32)*100/255
    def dok(bol,y0,yon):
        a,b=bol; g=L[:,int(W*a):int(W*b)].mean(1); P=np.array([g[int(np.clip(y0+yon*i,0,H-1))] for i in range(70)]); P=np.convolve(P,np.ones(3)/3,'same'); tp=8+int(np.argmax(P[8:36])); son=P[tp:min(tp+26,70)]; fark=P[tp]-son.min()
        if fark<9: return y0+yon*34,0
        e=tp+int(np.argmax(son<P[tp]-.55*fark)); e=int(np.clip(e,24,50)); return y0+yon*(e+4),1
    r=[dok((.08,.40),T[0],1),dok((.60,.92),T[1],1),dok((.08,.40),B[0],-1),dok((.60,.92),B[1],-1)]; T2=[r[0][0],r[1][0]]; B2=[r[2][0],r[3][0]]
    kt=(T2[1]-T2[0])/(W*.52); kb=(B2[1]-B2[0])/(W*.52); yT=lambda X:T2[0]+kt*(X-W*.24); yB=lambda X:B2[0]+kb*(X-W*.24)
    def kes(p,f,d):
        X=np.polyval(p,f(W/2))+d
        for _ in range(4): X=np.polyval(p,f(X))+d
        return X,f(X)
    P=np.array([kes(pl,yT,4),kes(pr,yT,-5),kes(pr,yB,-5),kes(pl,yB,4)],np.float32)
    w,h=768,960; M=cv2.getPerspectiveTransform(P,np.array([(0,0),(w,0),(w,h),(0,h)],np.float32)); d=cv2.warpPerspective(c,M,(w,h),flags=cv2.INTER_CUBIC,borderMode=cv2.BORDER_REPLICATE)
    q=cv2.cvtColor(cv2.resize(d[60:-60,40:-40],(48,60),interpolation=cv2.INTER_AREA),cv2.COLOR_BGR2LAB).astype(np.float32); ad=min((a for a in MEV if a not in kul),key=lambda a:np.abs(MEV[a]-q).mean()); kul.add(ad); f=np.abs(MEV[ad]-q).mean()
    # hafif keskinlestirme + pembe artik temizligi
    hsv=cv2.cvtColor(d,cv2.COLOR_BGR2HSV); pm=((hsv[...,0]>152)&(hsv[...,0]<171)&(hsv[...,1]>150)&(hsv[...,2]>110)).astype(np.uint8); ken=np.zeros_like(pm); ken[:14]=1; ken[-14:]=1; ken[:,:14]=1; ken[:,-14:]=1; pm&=ken
    if pm.sum(): d=cv2.inpaint(d,cv2.dilate(pm,np.ones((3,3),np.uint8)),3,cv2.INPAINT_TELEA)
    g=cv2.GaussianBlur(d,(0,0),1.6); d=np.clip(d.astype(np.float32)*1.45-g.astype(np.float32)*.45,0,255).astype(np.uint8)
    cv2.imwrite(O+f'hali_{ad}.jpg',d,[1,90]); v=cv2.resize(d,(312,390)); cv2.putText(v,f'{ad} {f:.0f} {"".join(str(x[1]) for x in r)}',(6,20),0,.6,(0,255,255),2); t.append(np.pad(v,((4,4),(4,4),(0,0)),constant_values=255))
cv2.imwrite('/tmp/duz.jpg',np.vstack([np.hstack(t[i:i+6]) for i in range(0,18,6)]),[1,88]); print(sorted(set(MEV)-kul)); os.system('du -sh '+O)
