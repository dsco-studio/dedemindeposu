s=open('gl/motor.js').read()
# 1) gokyuzu gecisi + kumas (asili hali) + kart (resim) + yalniz golge
s=s.replace("// golge gecisi","""// ek: asili kumaslar
 const KU=[]; for(const k of (o.kumaslar||[])){ const nx=44,ny=64,V=[],I=[]; const f=(u,v)=>{ const x=(u-.5)*k.w*(1+.02*Math.sin(v*4+k.f)), A=k.a||.10; const z=A*(Math.sin(u*7.5+k.f+v*1.3)*.6+Math.sin(u*3.1+k.f*2.1-v*.8)*.7)*(.10+.90*v)+ (k.e||0)*v*v; const y=-v*k.h+(k.sark||0)*Math.pow(Math.abs(u-.5)*2,2)*0 - .05*k.w*Math.sin(u*Math.PI)*(1-v)*.6; return [x,y,z]; };
   for(let j=0;j<=ny;j++)for(let i=0;i<=nx;i++){ const u=i/nx,v=j/ny,e=.004,p=f(u,v),a=f(u+e,v),b=f(u,v+e); const T=a.map((q,c)=>q-p[c]),B=b.map((q,c)=>q-p[c]); let n=nz(cr(T,B)); if(n[2]>0) n=n.map(q=>-q); V.push(...p,...n,u,1-v); }
   for(let j=0;j<ny;j++)for(let i=0;i<nx;i++){const a=j*(nx+1)+i;I.push(a,a+nx+1,a+nx+2,a,a+nx+2,a+1);}
   // sacak ipleri: ustte ve altta
   const N0=V.length/8; let q=N0; const rs=(n=>()=>{n=(n*16807)%2147483647;return n/2147483647})(Math.floor(k.f*1000)+7); const adet=Math.round(k.w*26);
   for(let s=0;s<adet;s++){ const u=(s+.5)/adet, p=f(u,1), L=(k.sac||.17)*(.8+.4*rs()), en=k.w/adet*.36, eg=(rs()-.5)*.05; for(let j=0;j<=3;j++){ const t=j/3; for(const s2 of [-1,1]) V.push(p[0]+s2*en*(1-.35*t)+eg*t*t,p[1]-L*t,p[2]+.02*Math.sin(t*3+s),.25*s2,0.05,-.97,-1,t); } for(let j=0;j<3;j++){ const a=q+j*2; I.push(a,a+2,a+3,a,a+3,a+1);} q+=8; }
   KU.push([orgu(V,I),k,trs(k),await doku(k.doku,1,0)]); }
 const KA=[]; for(const k of (o.kartlar||[])){ const w=k.w/2,h=k.h; KA.push([orgu([-w,0,0,0,0,-1,0,0, w,0,0,0,0,-1,1,0, w,h,0,0,0,-1,1,1, -w,h,0,0,0,-1,0,1],[0,1,2,0,2,3]),k,trs(k),await doku(k.doku,1,0)]); }
 // golge gecisi""")
s=s.replace("for(const [m,n,mt] of M){ if(n.golgesiz) continue;","for(const [m,k,mt] of KU){ g.useProgram(GH); um(GH,'uVP',GV); um(GH,'uM',mt); g.bindVertexArray(m.v); g.drawElements(g.TRIANGLES,m.n,m.t,0); } g.useProgram(GN); for(const [m,n,mt] of M){ if(n.golgesiz) continue;")
s=s.replace("GH=await prog('ghali',VSH,null);","GH=await prog('ghali',VSH,null),PK=await prog('kumas',VSH,'gl/kumas.glsl'),PG=await prog('gok',`#version 300 es\nprecision highp float; layout(location=0) in vec3 p; out vec2 q; void main(){ q=p.xy; gl_Position=vec4(p.xy,0.99999,1.0); }`,'gl/gok.glsl'),PA=await prog('kart',VSH,'gl/kart.glsl');")
s=s.replace("if(!o.ciftyuz) g.enable(g.CULL_FACE);","if(o.gokUst){ g.useProgram(PG); g.disable(g.DEPTH_TEST); g.disable(g.CULL_FACE); u1(PG,'uA',...o.gokUst); u1(PG,'uB',...o.gokAlt); const Q=orgu([-1,-1,0,0,0,1,0,0, 1,-1,0,0,0,1,1,0, 1,1,0,0,0,1,1,1, -1,1,0,0,0,1,0,1],[0,1,2,0,2,3]); g.bindVertexArray(Q.v); g.drawElements(g.TRIANGLES,Q.n,Q.t,0); g.enable(g.DEPTH_TEST); } if(!o.ciftyuz) g.enable(g.CULL_FACE);")
s=s.replace("for(const [m,n,mt] of M){ um(PN,'uM',mt);","for(const [m,n,mt] of M){ if(n.yalnizGolge) continue; um(PN,'uM',mt);")
s=s.replace("\n return 'tamam '","""
 if(KU.length){ hazir(PK); g.disable(g.CULL_FACE); for(const [m,k,mt,tx] of KU){ um(PK,'uM',mt); g.activeTexture(g.TEXTURE15); g.bindTexture(g.TEXTURE_2D,tx); g.uniform1i(g.getUniformLocation(PK,'tKum'),15); g.bindVertexArray(m.v); g.drawElements(g.TRIANGLES,m.n,m.t,0);} g.enable(g.CULL_FACE); }
 if(KA.length){ hazir(PA); g.disable(g.CULL_FACE); g.enable(g.BLEND); g.blendFunc(g.SRC_ALPHA,g.ONE_MINUS_SRC_ALPHA); g.depthMask(false); for(const [m,k,mt,tx] of KA){ um(PA,'uM',mt); g.activeTexture(g.TEXTURE15); g.bindTexture(g.TEXTURE_2D,tx); g.uniform1i(g.getUniformLocation(PA,'tKum'),15); g.bindVertexArray(m.v); g.drawElements(g.TRIANGLES,m.n,m.t,0);} g.depthMask(true); g.disable(g.BLEND); g.enable(g.CULL_FACE);
  hazir(PN); for(const [m,n,mt] of M){ if(!n.on) continue; um(PN,'uM',mt); u1(PN,'uSalla',n.salla||0); u1(PN,'uTon',...hex(n.ton||'FFFFFF'),1); g.bindVertexArray(m.v); g.drawElements(g.TRIANGLES,m.n,m.t,0);} }
 return 'tamam '""")
# kart: renk donusumu yok, alfa korunur
s=s.replace("if(fs!==null) k=k.replace(","if(fs!==null&&ad!=='kart'&&ad!=='gok') k=k.replace(")
open('gl/motor.js','w').write(s)
open('gl/gok.glsl','w').write("in vec2 q; uniform vec3 uA,uB; out vec4 cikti; void main(){ cikti=vec4(mix(uB,uA,smoothstep(-0.15,1.0,q.y)),1.0); }\n")
open('gl/kart.glsl','w').write("uniform sampler2D tKum; in vec3 vW; in vec3 vN; in vec2 vU; in float vKen; out vec4 cikti; void main(){ vec4 c=texture(tKum,vU); cikti=c; }\n")
open('gl/kumas.glsl','w').write("""uniform sampler2D tKum; in vec3 vW; in vec3 vN; in vec2 vU; in float vKen; out vec4 cikti;
void main(){ vec3 N=normalize(vN), V=normalize(uGoz-vW); bool ip=vU.x<-0.5; vec3 alb; float ao=1.0;
  if(ip){ alb=kare(vec3(0.95,0.90,0.78))*(0.82+0.18*vU.y); } else { alb=kare(texture(tKum,vU).rgb)*1.12; vec4 il=texture(tIlmek,vU*vec2(9.0,13.0)); alb*=0.80+0.34*il.b; N=normalize(N+vec3(il.r-0.5,il.g-0.5,0.0)*0.55); ao=mix(0.72,1.0,smoothstep(0.0,0.10,1.0-vU.y)); }
  float nl=dot(N,uGunY); float gol=golge(vW,normalize(vN)); float d=doy((nl+0.35)/1.35)*gol; float f=1.0-max(dot(N,V),0.0);
  vec3 ort=mix(uYer,uGok,N.y*0.5+0.5)*ao; vec3 c=alb*(uGun*d+ort*1.05); c+=alb*f*f*0.45*(uGok+uGun*0.35); cikti=vec4(c,1.0); }
""")
