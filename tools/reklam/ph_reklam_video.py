"""Piril Hali reklam videolari (TR/EN; dikey 1080x1920, kare 1080x1080, yatay 1920x1080).
python3 ph_reklam_video.py <video dali klasoru: sessiz_xx.mp4 + sesler_xx.txt> <cikis klasoru>
Kaynak kayit: GitHub Actions > derle.yml > hedef=video ('video' dali). Yazilar kaydin zaman cizelgesine gore (KES)."""
import sys,os,subprocess,tempfile
from PIL import Image,ImageDraw,ImageFont,ImageFilter
K,O=sys.argv[1:3]; os.makedirs(O,exist_ok=True); H=os.path.dirname(os.path.abspath(__file__)); R=H+'/../../PirilHali/Assets/PirilHali/Resources/'; A=R+'Art/'; F=R+'Fonts/Nunito-Black.ttf'; T=tempfile.mkdtemp()
TEAL=(10,110,112); MERCAN=(236,92,84); KREM=(255,250,238); SON=24.2; UZ=3.6
KES=[(0,6.3),(6.3,11.9),(11.9,13.4),(13.4,14.9),(14.9,17.9),(17.9,19.95),(19.95,22.4),(22.4,SON)]
YAZI=dict(tr=['Kirli halıyı fırçala!','Desen ortaya çıksın!','Pırıl pırıl!','Sakızları kazı!','Yüzlerce bölüm','Siparişleri teslim et','Dükkânını süsle','Pamuk seni bekliyor!'],
          en=['Scrub the dirty rug!','Reveal the pattern!','Sparkling clean!','Scrape off the gum!','Hundreds of levels','Deliver every order','Decorate your shop','Pamuk is waiting!'])
SONY=dict(tr=('Halıları yıka, rahatla','ÜCRETSİZ İNDİR'),en=('Wash rugs and relax','DOWNLOAD FREE'))
def font(t,s,w):
    while True:
        f=ImageFont.truetype(F,s)
        if f.getlength(t)<=w: return f
        s-=2
def bant(t,w,h,ad):
    im=Image.new('RGBA',(w,h+16),(0,0,0,0)); d=ImageDraw.Draw(im); d.rounded_rectangle((4,8,w-4,h+12),h//2.6,fill=(0,0,0,90)); im=im.filter(ImageFilter.GaussianBlur(6)); d=ImageDraw.Draw(im)
    d.rounded_rectangle((4,2,w-4,h),h//2.6,fill=TEAL,outline=KREM,width=max(5,h//22)); d.text((w/2,h/2+1),t,font=font(t,int(h*.52),w-90),fill=KREM,anchor='mm'); im.save(ad)
def sonkart(l,W,Hh,ad):
    bg=Image.open(A+'bg_home.png').convert('RGB'); s=max(W/bg.width,Hh/bg.height); bg=bg.resize((round(bg.width*s),round(bg.height*s)),Image.LANCZOS); x=(bg.width-W)//2; y=(bg.height-Hh)//2; z=bg.crop((x,y,x+W,y+Hh)).filter(ImageFilter.GaussianBlur(14)); z=Image.blend(z,Image.new('RGB',(W,Hh),(8,60,70)),.35).convert('RGBA')
    lo=Image.open(A+f'logo_{l}.png').convert('RGBA'); ca=Image.open(A+'pamuk_cheer.png').convert('RGBA'); a,b=SONY[l]
    if W>Hh: lw,lx,ly,cw,cx,cy,tx,ty,by=760,W//2-820,90,640,W-820,Hh-650,W//2-440,Hh-330,Hh-190
    else: k=min(W,Hh); lw=int(k*(.72 if Hh>W else .5)); lx=(W-lw)//2; ly=int(Hh*(.09 if Hh>W else .04)); cw=int(k*(.7 if Hh>W else .42)); cx=(W-cw)//2; cy=int(Hh*(.38 if Hh>W else .36)); tx=W//2; ty=int(Hh*(.79 if Hh>W else .81)); by=int(Hh*(.88 if Hh>W else .915))
    lo=lo.resize((lw,round(lw*lo.height/lo.width)),Image.LANCZOS); ca=ca.resize((cw,round(cw*ca.height/ca.width)),Image.LANCZOS); z.alpha_composite(lo,(lx,ly)); z.alpha_composite(ca,(cx,cy)); d=ImageDraw.Draw(z)
    f=font(a,64,760); d.text((tx,ty),a,font=f,fill=KREM,anchor='mm',stroke_width=6,stroke_fill=(8,60,70)); bw,bh=640,112; d.rounded_rectangle((tx-bw//2,by-bh//2+8,tx+bw//2,by+bh//2+8),50,fill=(150,40,40)); d.rounded_rectangle((tx-bw//2,by-bh//2,tx+bw//2,by+bh//2),50,fill=MERCAN,outline=KREM,width=6); d.text((tx,by),b,font=font(b,62,bw-70),fill=KREM,anchor='mm'); z.convert('RGB').save(ad)
def yap(l,ad,W,Hh):
    v=f'{K}/sessiz_{l}.mp4'; fl=[]; g=['-i',v]
    dikey=Hh>W; bw,bh=(960,150) if dikey else (900,118)
    for i,t in enumerate(YAZI[l]): bant(t,bw,bh,f'{T}/{ad}_{l}_{i}.png'); g+=['-i',f'{T}/{ad}_{l}_{i}.png']
    sonkart(l,W,Hh,f'{T}/{ad}_{l}_son.png'); g+=['-loop','1','-framerate','30','-t',str(UZ),'-i',f'{T}/{ad}_{l}_son.png']
    n=len(YAZI[l]); bulanik=f'[a]scale={W//4}:{Hh//4}:force_original_aspect_ratio=increase,crop={W//4}:{Hh//4},boxblur=8:3,eq=brightness=-0.1,scale={W}:{Hh}[bg];'
    if dikey: on='[b]scale=-2:1920[fg];'; yy=8
    else:   # hali yakin plani; pencereli ve ana ekran bolumlerinde kesit kayar
        on=f"[b]crop=886:1000:0:'if(between(t,11.9,13.4),330,if(gte(t,{SON-1.8}),860,if(gte(t,17.9),if(lt(t,19.95),300,620),440)))',scale=-2:{Hh}[fg];"; yy=14
    fl.append(f'[0:v]trim=0:{SON},setpts=PTS-STARTPTS,split[a][b];'+bulanik+on+'[bg][fg]overlay=(W-w)/2:0[v0];')
    for i,(s,e) in enumerate(KES): fl.append(f"[v{i}][{i+1}:v]overlay=(W-w)/2:'{yy}-max(0,(0.22-(t-{s}))*700)':enable='between(t,{s},{e})'[v{i+1}];")
    fl.append(f'[v{n}]format=yuv420p,setsar=1,fps=30[p];[{n+1}:v]format=yuv420p,setsar=1,fps=30[q];[p][q]xfade=transition=fade:duration=0.35:offset={SON-.4}[o]')
    cik=f'{O}/pirilhali_{l}_{ad}.mp4'; subprocess.run(['ffmpeg','-y','-loglevel','error',*g,'-i',f'{T}/ses_{l}.wav','-filter_complex',''.join(fl),'-map','[o]','-map',f'{n+2}:a','-c:v','libx264','-preset','medium','-crf','19','-c:a','aac','-b:a','192k','-shortest','-movflags','+faststart',cik],check=True); print(cik)
W=T+'/wav'; os.makedirs(W)
for f in os.listdir(R+'Audio'):
    if f.endswith('.ogg'): subprocess.run(['ffmpeg','-y','-loglevel','error','-i',R+'Audio/'+f,'-c:a','pcm_s16le',f'{W}/{f[:-4]}.wav'],check=True)
for l in ('tr','en'):
    subprocess.run([sys.executable,H+'/../ci/video_ses.py',f'{K}/sessiz_{l}.mp4',f'{K}/sesler_{l}.txt',W,f'{T}/x.mp4',str(SON+UZ-.4)],check=True,env=dict(os.environ,MUZIK='mus_game')); os.replace('/tmp/_ses.wav',f'{T}/ses_{l}.wav')
    for ad,w,h in (('dikey',1080,1920),('kare',1080,1080),('yatay',1920,1080)): yap(l,ad,w,h)
