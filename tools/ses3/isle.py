# Piril Hali 3.0 sesleri: ham ElevenLabs kayitlarini kirpar, esitler, dongu yapar -> Resources/Audio/*.ogg
import numpy as np, subprocess, sys
SR=44100; C='/home/claude/dedemindeposu/PirilHali/Assets/PirilHali/Resources/Audio/'; H='/home/claude/h3/ses/ad/'
def oku(f,ch=1):
    r=subprocess.run(['ffmpeg','-v','error','-i',H+f+'.mp3','-ac',str(ch),'-ar',str(SR),'-f','f32le','-'],capture_output=True).stdout
    x=np.frombuffer(r,np.float32).copy(); return x if ch==1 else x.reshape(-1,ch)
def yaz(x,ad,q=5):
    ch=1 if x.ndim==1 else x.shape[1]
    subprocess.run(['ffmpeg','-v','error','-y','-f','f32le','-ar',str(SR),'-ac',str(ch),'-i','-','-c:a','libvorbis','-q:a',str(q),C+ad+'.ogg'],input=x.astype(np.float32).tobytes(),check=True)
    print(ad,round(len(x)/SR,2),'sn','rms %.3f'%np.sqrt((x**2).mean()),'tepe %.2f'%np.abs(x).max())
def suz(x,lo=0,hi=0):
    ax=0; S=np.fft.rfft(x,axis=0); fr=np.fft.rfftfreq(len(x),1/SR); g=np.ones_like(fr)
    if lo: g*=(fr/lo)**3/np.sqrt(1+(fr/lo)**6)
    if hi: g/=np.sqrt(1+(fr/hi)**6)
    return np.fft.irfft(S*(g if x.ndim==1 else g[:,None]),len(x),axis=0)
def kirp(x,esik=.03,on=.004,son=.05):
    m=np.abs(x).max(); w=np.where(np.abs(x)>m*esik)[0]; a=max(0,w[0]-int(on*SR)); b=min(len(x),w[-1]+int(son*SR)); y=x[a:b].copy()
    n=min(len(y),int(.003*SR)); y[:n]*=np.linspace(0,1,n); n=min(len(y),int(son*SR)); y[-n:]*=np.linspace(1,0,n)**1.5; return y
def yuksek(x,rms=.16,tepe=.92,pen=.12):
    h=int(pen*SR); k=np.convolve(x**2,np.ones(h)/h,'same') if len(x)>h else np.array([(x**2).mean()]); x=x*(rms/np.sqrt(k.max()+1e-12)); return np.tanh(x/tepe)*tepe
def zarf(x,pen):
    h=int(pen*SR)|1; w=np.hanning(h); w/=w.sum(); n=len(x); e=np.fft.irfft(np.fft.rfft(x*x,n)*np.fft.rfft(np.roll(np.pad(w,(0,n-h)),-(h//2)),n),n); return np.sqrt(np.maximum(e,1e-12))
def duz(x,pen=.09,taban=.25):      # zarfi duzlestirir: ritmi oyundaki parmak hizi versin
    e=zarf(x,pen); return x/np.maximum(e,e.max()*taban)
def dongu(x,gec=.5):               # bas ile son esit guclu capraz gecis -> kusursuz dongu
    n=int(gec*SR); w=np.linspace(0,1,n); w=w if x.ndim==1 else w[:,None]; y=x[:len(x)-n].copy(); y[:n]=x[:n]*np.sqrt(w)+x[-n:]*np.sqrt(1-w); return y
def esit(x,rms): x=x*(rms/np.sqrt((x**2).mean())); return np.tanh(x/.85)*.85
# --- donguler (ses duzeyi ve perdesi oyunda hizla degisir) ---
a=duz(suz(oku('firca1')[300:-300],170,9500),.08); b=duz(suz(oku('firca2')[300:-300],260,8500),.05); n=min(len(a),len(b)); yaz(dongu(esit(a[:n]*.75+np.roll(b[:n],9000)*.4,.17),.6),'loop_firca',4)
h=duz(suz(oku('hortum1')[300:-300],160,10000),.35,.5); yaz(dongu(esit(h,.16),.8),'loop_hortum',4)
h=duz(suz(oku('buhar')[300:-300],300,9000),.3,.5); yaz(dongu(esit(h,.13),.6),'loop_buhar',4)
r=suz(oku('rulo')[3000:-3000],200,9000); r=duz(r,.12,.35); yaz(dongu(esit(r,.15),.4),'loop_rulo',4)
# kopuk fisirtisi: kopur1'in fisirti govdesi, ince ince patlayan baloncuklar (kopuk varken cok hafif)
k=suz(oku('kopur1'),900,12000); k=k[int(.35*SR):int(1.1*SR)]; k=duz(k,.1,.4); kk=np.concatenate([k,k[::-1],np.roll(k,7000)]); yaz(dongu(esit(kk,.10),.25),'loop_kopuk',3)
av=suz(oku('avlu',2)[400:-400],110,11000); yaz(dongu(esit(av,.07),2.0),'amb_avlu',3)
# --- tek vuruslar ---
yaz(yuksek(kirp(suz(oku('acil2'),70),.08,son=.15),.17),'sfx_acil')
p=suz(oku('pat1'),45,3500); t=np.arange(int(.22*SR))/SR; p=kirp(p,.05,son=.12); g=np.zeros(max(len(p),len(t))); g[:len(p)]+=p/np.abs(p).max()*.6; g[:len(t)]+=np.sin(2*np.pi*(95*t-120*t*t))*np.exp(-t*20)*.75; yaz(yuksek(g,.2),'sfx_pat')
yaz(yuksek(kirp(suz(oku('kopur1'),250,11000),.05,son=.15),.15),'sfx_kopur')
yaz(yuksek(kirp(suz(oku('parla1'),300),.02,son=.25),.13),'sfx_parla')
yaz(yuksek(kirp(suz(oku('bomba1'),60),.03,son=.2),.19),'sfx_bomba')
yaz(yuksek(kirp(suz(oku('tas1'),200),.03),.14),'sfx_tas')
for i in range(4): yaz(yuksek(kirp(suz(oku(f'miyav{i+1}'),250,9500),.03,son=.08),.12),f'sfx_miyav{i+1}')
yaz(yuksek(kirp(suz(oku('silkin1'),150),.05,son=.1),.13),'sfx_silkin')
for i in range(3): yaz(yuksek(kirp(suz(oku(f'fis{i+1}'),500,11000),.04,son=.08),.11),f'sfx_fis{i+1}')
for i in range(3): yaz(yuksek(kirp(suz(oku(f'balon{i+1}'),250),.03,son=.03),.13),f'sfx_balon{i+1}')
