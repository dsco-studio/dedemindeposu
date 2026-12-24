uniform vec3 uGunY, uGun, uGok, uYer; uniform float uZaman; uniform vec3 uGoz;
uniform sampler2D tGur, tKopuk, tIz, tOrtam, tIlmek; uniform highp sampler2DShadow tGolge; uniform mat4 uGVP;
float golge(vec3 w, vec3 n){ vec4 p=uGVP*vec4(w+n*0.035,1.0); vec3 q=p.xyz*0.5+0.5; float s=0.0; for(int i=-1;i<=1;i++) for(int j=-1;j<=1;j++) s+=texture(tGolge,vec3(q.xy+vec2(float(i),float(j))*1.3/2048.0,q.z-0.0012)); return s/9.0; }
float doy(float x){ return clamp(x,0.0,1.0); }
vec3 kare(vec3 c){ return c*(c*(c*0.305306011+0.682171111)+0.012522878); }
vec3 kareT(vec3 c){ return kare(c); }
vec3 gokyuzu(vec3 r){ float y=r.y; vec3 c=mix(vec3(0.93,0.90,0.84),vec3(0.36,0.62,0.93),doy(y*1.15+0.05)); c=mix(vec3(0.50,0.42,0.34),c,smoothstep(-0.12,0.10,y)); float g=max(dot(r,uGunY),0.0); return c+vec3(1.0,0.88,0.66)*(pow(g,48.0)*1.1+pow(g,900.0)*14.0); }
// kopuk: kalinlik + iki boy balon dokusu; w = ortme, xyz = normal (yuzey uzayi)
vec4 kopukHesap(float kal, vec2 p, out float yuks, out float kim){
  vec4 a=texture(tKopuk,p*0.55), b=texture(tKopuk,p*1.35+vec2(0.37,0.11)); float ince=1.0-smoothstep(0.25,0.75,kal); float h=mix(a.b*0.55+b.b*0.45,b.b,ince*0.45); kim=mix(a.a,b.a,ince);
  float e=kal*1.55-(1.0-h)*0.95; float o=smoothstep(0.0,0.07,e); yuks=doy(e*0.9+h*0.35-0.05);
  vec2 n=(a.rg*2.0-1.0)*mix(0.55,0.9,ince)+(b.rg*2.0-1.0)*0.75; return vec4(n,1.0,o);
}
vec3 kopukRenk(vec3 N, vec3 V, float h, float kal, float pis, float gol, float kim){
  float nl=dot(N,uGunY); float d=doy(nl*0.62+0.38); vec3 alb=mix(vec3(0.90,0.93,0.96),vec3(0.60,0.48,0.35),doy(pis)); float oy=mix(0.42,1.0,smoothstep(0.0,0.75,h));
  vec3 c=alb*(uGun*d*mix(0.30,1.0,gol)*0.52*mix(0.75,1.0,oy)+mix(uYer,uGok,N.y*0.5+0.5)*oy*0.78+vec3(0.05,0.07,0.10)*oy); vec3 H=normalize(uGunY+V); float s=pow(max(dot(N,H),0.0),140.0)*1.1*gol+pow(max(dot(N,H),0.0),24.0)*0.10*gol; float f=pow(1.0-max(dot(N,V),0.0),2.5);
  vec3 ren=0.5+0.5*cos(6.28318*(kim*1.7+f*1.5+vec3(0.0,0.33,0.67))); return c+vec3(s,s,s)+f*0.24*mix(vec3(0.9,0.95,1.0),ren,0.45)*mix(0.4,1.0,gol);
}
