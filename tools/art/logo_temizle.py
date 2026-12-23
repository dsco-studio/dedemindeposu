"""Logolarda mor kesim artigini, alt kenardaki saydam delikleri ve tirtikli golgeyi duzeltir. python3 tools/art/logo_temizle.py (kaynak ve cikti: Resources/Art/logo_tr|en.png; ilk hali tools/art/logo_ham/)"""
import os,shutil
import numpy as np, cv2
from PIL import Image
from scipy import ndimage as ndi
H=os.path.dirname(os.path.abspath(__file__)); O=H+'/../../PirilHali/Assets/PirilHali/Resources/Art/'; R=H+'/logo_ham/'; os.makedirs(R,exist_ok=True)
def rampa(t,st): xs=[x for x,_ in st]; return np.dstack([np.interp(t,xs,[c[i] for _,c in st]) for i in range(3)])
ALTIN=[(0,(120,40,6)),(90,(190,88,12)),(140,(232,134,26)),(190,(252,196,84)),(228,(255,236,178)),(255,(255,253,240))]; KIRMIZI=[(0,(58,8,8)),(80,(112,20,20)),(140,(146,32,30)),(200,(186,62,46)),(255,(226,120,88))]
for f in ('logo_en.png','logo_tr.png'):
    if not os.path.exists(R+f): shutil.copy(O+f,R+f)
    a=np.array(Image.open(R+f).convert('RGBA')).astype(np.float32); a=np.pad(a,((14,34),(20,20),(0,0))); r,g,b,al=[a[...,i] for i in range(4)]; al=al/255; h,w=al.shape
    mx=a[...,:3].max(-1); mn=a[...,:3].min(-1); lum=.45*r+.42*g+.13*b
    lab,n=ndi.label(al<.20); dis=set(np.unique(np.r_[lab[0],lab[-1],lab[:,0],lab[:,-1]])); bos=np.isin(lab,[i for i in range(1,n+1) if i not in dis])      # golgeyle cevrili saydam delikler
    kat=al>.62
    # harf yuzleri: parlak sari/krem buyuk parcalar
    yuz=(r>225)&(g>140)&kat&(r-b>18); l1,k1=ndi.label(yuz); s1=ndi.sum(yuz,l1,range(1,k1+1)); yuz=np.isin(l1,[i+1 for i in range(k1) if s1[i]>900]); harf=ndi.binary_closing(np.pad(yuz,20),iterations=8)[20:-20,20:-20]; harf=ndi.binary_dilation(harf,iterations=9)
    mor=np.minimum(r,b)-g                                                            # mor payi
    gu=np.clip((mor-4)/14,0,1)*(al>.04); yak=ndi.binary_dilation((mor>16)&(al>.2),iterations=22)
    mav=np.clip((b-r+26)/30,0,1)*(mx>112)*yak*(al>.2)*np.clip((mx-mn-6)/12,0,1)*np.clip((lum-95)/30,0,1); gu=np.maximum(gu,mav); gu=cv2.GaussianBlur(np.maximum(gu,bos).astype(np.float32),(0,0),.8)
    hed=np.where(harf[...,None],rampa(lum,ALTIN),rampa(lum,KIRMIZI)); hed[bos]=np.where(harf[bos][:,None],[226,122,24],[136,28,28]); hed=np.where(bos[...,None],hed,hed); c=a[...,:3]*(1-gu[...,None])+hed*gu[...,None]
    # govde + kapanan delikler; kenar 1 px yumusak
    # yan duvarin deligi: govdenin altinda, golgeden parlak kalan yerler de duvardir
    govde=kat|bos|((mor>16)&(al>.35)); l2,k=ndi.label(govde); boy=ndi.sum(govde,l2,range(1,k+1)); govde=l2==(int(np.argmax(boy))+1); govde=ndi.binary_fill_holes(govde); govde=ndi.binary_closing(govde,structure=np.ones((3,3)),iterations=3)|govde
    yv,xv=np.ogrid[-10:11,-10:11]; kap2=ndi.binary_closing(np.pad(govde,30),structure=xv*xv+yv*yv<=100)[30:-30,30:-30]; govde=govde|(kap2&ndi.binary_dilation(((mor>16)&(al>.2))|bos,iterations=15)&(np.arange(h)[:,None]>h*.30))   # duvardaki centikler
    yeni=govde&(al<.62)&~((mn>170)&(al>.3)); c[yeni]=np.where(harf[yeni][:,None],[226,122,24],[136,28,28]); c=np.where(cv2.dilate(yeni.astype(np.uint8),np.ones((3,3)))[...,None]>0,cv2.GaussianBlur(c.astype(np.float32),(0,0),1.6),c)
    ga=np.clip((cv2.GaussianBlur(govde.astype(np.float32),(0,0),1.1)-.5)*1.7+.5,0,1); ga=np.where(govde&(al>.93),1,ga)
    # kose parilti yildizlari ve sabun kopugu: govde disinda, parlak; pembesi alinir
    par=(~govde)&(al>.04)&(mn>118); par[int(h*.60):]=False; pc=np.stack([np.full_like(r,255),np.clip(mx,235,252),np.clip(mx*.92,205,236)],-1); pa=np.where(par,al,0); c=np.where((par&(ga<.5))[...,None],pc,c); ks=par&(ga<.5)
    kap=np.where(ks,np.maximum(pa,ga),ga); s=np.zeros_like(ga); s[13:,7:]=ga[:-13,:-7]; s=cv2.GaussianBlur(s,(0,0),8)*.42; oa=kap+s*(1-kap)
    ix=ndi.distance_transform_edt(~(govde|ks),return_distances=False,return_indices=True); c=np.where((govde|ks)[...,None],c,c[ix[0],ix[1]])
    out=(c*kap[...,None]+np.array([36,10,8],np.float32)*(s*(1-kap))[...,None])/np.maximum(oa,1e-4)[...,None]; im=np.dstack([out.clip(0,255),oa*255]).round().astype(np.uint8); ys,xs=np.where(im[...,3]>3); im=im[ys.min():ys.max()+1,xs.min():xs.max()+1]; Image.fromarray(im).save(O+f); print(f,im.shape,'delik',int(bos.sum()))
