# Halinin acilma / toplanma / ipe asilma sesleri: yumusak kumas hisirtisi (eski sfx_acil rahatsiz ediciydi, 24 Ara 2026).
# Sert vurus, gurultulu bas ve tiz yok: 250-1800 Hz arasi, yavas giris, dusuk seviye.  python3 hali_kumas.py <Audio klasoru>
import numpy as np, subprocess, sys
from scipy.signal import butter, sosfilt
SR=44100; C=sys.argv[1] if len(sys.argv)>1 else '.'
def bant(x,a,b,n=2): return sosfilt(butter(n,[a/(SR/2),b/(SR/2)],'band',output='sos'),x)
def alcak(x,b,n=2): return sosfilt(butter(n,b/(SR/2),'low',output='sos'),x)
def hiz(t): return np.where(t<.5,12*t*t,12*(1-t)**2)/3.   # InOutCubic turevi (hareketin hizi), 0..1
def kumas(sure,tohum,taneler=16,ince=1300,seviye=.16,kuyruk=.12):
    r=np.random.RandomState(tohum); n=int((sure+kuyruk)*SR); t=np.arange(n)/SR; u=np.clip(t/sure,0,1); y=np.zeros(n)
    y+=bant(r.normal(size=n),260,900)*hiz(u)**.8*.55                      # surekli hafif surtunme
    for _ in range(taneler):                                               # kat kat kumas dalgasi
        c=.5+.30*np.clip(r.normal(),-1.4,1.4); m=int(r.uniform(.07,.15)*SR); o=int(np.clip(c,.05,.92)*sure*SR)-m//2; o=max(0,min(n-m,o)); f=r.uniform(380,ince); y[o:o+m]+=bant(r.normal(size=m+800),f*.6,f*1.45)[800:]*np.hanning(m)**1.3*r.uniform(.35,.9)*(.35+.65*hiz(np.array([c]))[0])
    y=alcak(y,1900,2); g=np.minimum(1,t/.09)*np.minimum(1,np.maximum(0,(sure+kuyruk-t)/.18)); y*=g; return y/np.abs(y).max()*seviye*2.2
def kon(seviye=.20):   # halinin yere/ipe degmesi: kecemsi, cok yumusak
    n=int(.20*SR); t=np.arange(n)/SR; r=np.random.RandomState(9); y=np.sin(2*np.pi*(215*t-190*t*t))*np.exp(-t/.040)*.8+alcak(r.normal(size=n),650)*np.exp(-t/.030)*1.1; y*=np.minimum(1,t/.010); y=bant(y,140,1200); return y/np.abs(y).max()*seviye*2
def yaz(ad,y):
    p=subprocess.run(['ffmpeg','-v','error','-y','-f','f32le','-ar',str(SR),'-ac','1','-i','-','-c:a','libvorbis','-q:a','5',f'{C}/{ad}.ogg'],input=y.astype(np.float32).tobytes()); S=np.abs(np.fft.rfft(y))**2; f=np.fft.rfftfreq(len(y),1/SR); print(f'{ad:16s} {len(y)/SR:.2f} sn tepe {np.abs(y).max():.2f} rms {np.sqrt((y**2).mean()):.3f} agirlik {(f*S).sum()/S.sum():.0f} Hz  <200 {S[f<200].sum()/S.sum():.2f}  >3k {S[f>3000].sum()/S.sum():.3f}')
yaz('sfx_hali_ac',kumas(.85,3)); yaz('sfx_hali_topla',kumas(.50,7,10,1100,.13)); yaz('sfx_hali_as',kumas(.60,12,11,1200,.13)); yaz('sfx_hali_kon',kon())
