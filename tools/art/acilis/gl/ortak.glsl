uniform vec3 uGunY, uGun, uGok, uYer; uniform float uZaman; uniform vec3 uGoz;
uniform sampler2D tGur, tKopuk, tIz, tOrtam, tIlmek; uniform highp sampler2DShadow tGolge; uniform mat4 uGVP;
float golge(vec3 w, vec3 n){ vec4 p=uGVP*vec4(w+n*0.035,1.0); vec3 q=p.xyz*0.5+0.5; if(q.x<0.01||q.x>0.99||q.y<0.01||q.y>0.99||q.z>0.999) return 1.0; float s=0.0; for(int i=-1;i<=1;i++) for(int j=-1;j<=1;j++) s+=texture(tGolge,vec3(q.xy+vec2(float(i),float(j))*1.5/4096.0,q.z-0.0012)); return s/9.0; }
float doy(float x){ return clamp(x,0.0,1.0); }
vec3 kare(vec3 c){ return c*(c*(c*0.305306011+0.682171111)+0.012522878); }
vec3 kareT(vec3 c){ return kare(c); }
vec3 gokyuzu(vec3 r){ float y=r.y; vec3 c=mix(vec3(0.93,0.90,0.84),vec3(0.36,0.62,0.93),doy(y*1.15+0.05)); c=mix(vec3(0.50,0.42,0.34),c,smoothstep(-0.12,0.10,y)); float g=max(dot(r,uGunY),0.0); return c+vec3(1.0,0.88,0.66)*(pow(g,48.0)*1.1+pow(g,900.0)*14.0); }
vec3 rast3(vec2 p){ vec3 q=fract(vec3(p.xyx)*vec3(0.1031,0.1030,0.0973)); q+=dot(q,q.yxz+33.33); return fract((q.xxy+q.yzz)*q.zyx); }
// kopuk: kalinlik + uc boy balon; ince yerde zarli (kenari beyaz, ortasi saydam), kalin yerde opak. w = ortme, xy = normal egimi
vec4 kopukHesap(float kal, vec2 p, out float yuks, out float kim){
  vec4 a=texture(tKopuk,p*0.55), b=texture(tKopuk,p*1.35+vec2(0.37,0.11)), g=texture(tGur,p*0.29+0.13); float kalin=smoothstep(0.42,0.85,kal);
  float yama=(g.g-0.5)*0.85+(g.b-0.5)*0.45; float h=mix(b.b,a.b*0.6+b.b*0.4,0.25+0.6*kalin); kim=mix(b.a,a.a,0.35*kalin);
  float e=kal*1.45-(1.0-h)*0.80-0.10+yama*(0.62-0.50*kalin); float o=smoothstep(0.0,0.16,e); yuks=doy(e*0.75+h*0.40-0.08);
  float kenar=1.0-smoothstep(0.50,0.93,b.b); float say=mix(0.40+0.60*kenar,1.0,smoothstep(0.10,0.62,e));
  vec2 n=(a.rg*2.0-1.0)*mix(0.30,0.55,kalin)+(b.rg*2.0-1.0)*mix(0.85,0.55,kalin)+(vec2(g.r,g.b)-0.5)*1.9*kalin; yuks=mix(yuks,doy(yuks*0.55+0.25+(g.g-0.5)*0.9),kalin); float w=o*say;
  vec2 q=p*2.1, hc=floor(q); vec3 r=rast3(hc); vec2 of=(q-hc)-0.5-(r.xy-0.5)*0.42; float yr=0.10+0.20*r.z*r.z; float d=length(of)/yr; float iri=(1.0-smoothstep(0.90,1.0,d))*smoothstep(0.0,0.03,kal-0.06-0.30*r.x)*step(0.55*kalin,r.y); iri*=1.0-0.55*kalin; if(iri>0.0){ float k2=smoothstep(0.45,0.98,d); w=max(w*(1.0-0.60*iri*(1.0-kalin)),(0.14+0.74*k2)*iri); n=mix(n,of/yr*1.5,iri); kim=mix(kim,r.y,iri); yuks=mix(yuks,0.9,iri); }
  return vec4(n,1.0,w);
}
// kopugun cevresindeki sutlu sabunlu su
float sabunluSu(float kal){ return smoothstep(0.02,0.42,kal)*0.42; }
vec3 kopukRenk(vec3 N, vec3 V, float h, float kal, float pis, float gol, float kim){
  float nl=dot(N,uGunY); float d=doy(nl*0.62+0.38); vec3 alb=mix(vec3(0.90,0.93,0.96),vec3(0.60,0.48,0.35),doy(pis)); float oy=mix(0.42,1.0,smoothstep(0.0,0.75,h));
  vec3 c=alb*(uGun*d*mix(0.30,1.0,gol)*0.52*mix(0.75,1.0,oy)+mix(uYer,uGok,N.y*0.5+0.5)*oy*0.78+vec3(0.05,0.07,0.10)*oy); vec3 H=normalize(uGunY+V); float s=pow(max(dot(N,H),0.0),140.0)*1.1*gol+pow(max(dot(N,H),0.0),24.0)*0.10*gol; float f=pow(1.0-max(dot(N,V),0.0),2.5);
  vec3 ren=0.5+0.5*cos(6.28318*(kim*1.7+f*1.5+vec3(0.0,0.33,0.67))); return c+vec3(s,s,s)+f*0.24*mix(vec3(0.9,0.95,1.0),ren,0.45)*mix(0.4,1.0,gol);
}
