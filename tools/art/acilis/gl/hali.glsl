uniform sampler2D tHali, tKirA, tKirB, tYon, tTel, tCamur; uniform vec3 uTuyR, uBoyaR; uniform float uKirli; uniform vec4 uParla;
in vec2 vU; in vec3 vW; in vec3 vN; in float vKen; out vec4 cikti;
void main(){
  vec2 p=vU*vec2(8.0,11.0); vec4 g1=texture(tGur,p*0.105), g2=texture(tGur,p*0.41+0.3);
  vec2 kay=(vec2(g1.g,g2.g)-0.5)*0.045+(vec2(g2.r,g2.b)-0.5)*0.022; vec2 ku=vU+kay*vec2(1.0,0.8);
  vec4 A=texture(tKirA,ku)*uKirli, B=texture(tKirB,ku)*uKirli; vec4 iz=texture(tIz,vec2((vW.x+7.0)/14.0,(vW.z+12.0)/24.0))*uKirli;
  vec4 il=texture(tIlmek,p*vec2(1.0,1.12)); vec3 V=normalize(uGoz-vW);
  float gt=g1.r*0.45+g2.g*0.35+g2.a*0.20;
  // dokuma + yon (kadife)
  vec3 hal=texture(tHali,vU).rgb; hal=kareT(hal); float lum=dot(hal,vec3(0.3,0.59,0.11));
  vec2 yon=texture(tYon,vU).rg*2.0-1.0; float kad=dot(yon,normalize(vec2(0.55,-0.83)));
  vec3 n=vec3((il.rg*2.0-1.0)*0.75,1.0); float ilm=il.b; vec3 c=hal*mix(0.62,1.12,ilm)*(0.93+0.14*il.a); c*=1.0+kad*0.17; n.xy+=yon*0.16;
  float par=0.0, yan=0.0; float su=iz.g; float islak=smoothstep(0.08,0.55,su);
  // lekeler: inatci, boya, kahve
  float s=B.r; float ks=smoothstep(0.10,0.30,s+(gt-0.5)*0.35); vec3 leke=vec3(0.115,0.008,0.022); c=mix(c,mix(c*vec3(0.42,0.10,0.14),leke,0.45+0.45*s),ks*0.95);
  float kf=A.b; float kk=smoothstep(0.09,0.20,kf+(gt-0.5)*0.22); float hal2=kk*(1.0-smoothstep(0.22,0.50,kf+(g2.b-0.5)*0.25)); c=mix(c,c*vec3(0.34,0.19,0.09)+vec3(0.020,0.008,0.002),kk*(0.72+0.28*hal2)); c*=1.0-hal2*0.38;
  float by=B.b; float kb=smoothstep(0.16,0.24,by+(gt-0.5)*0.16); float kalB=smoothstep(0.16,0.60,by+(g2.r-0.5)*0.3);
  if(kb>0.0){ vec2 e=vec2(0.006,0.0); vec2 gb=vec2(texture(tKirB,ku+e.xy).b-texture(tKirB,ku-e.xy).b,texture(tKirB,ku+e.yx).b-texture(tKirB,ku-e.yx).b); c=mix(c,kare(uBoyaR.rgb)*(0.80+0.35*kalB),kb); n=mix(n,vec3(-gb*2.4+(g2.rb-0.5)*0.35,1.0),kb*0.92); par=max(par,kb*0.85); }
  // kuf
  float m=B.g; float km=smoothstep(0.08,0.55,m*0.95+(g2.b-0.42)*0.95)*smoothstep(0.03,0.16,m); vec4 gm=texture(tGur,p*1.25); c=mix(c,mix(vec3(0.055,0.105,0.040),vec3(0.24,0.33,0.16),gm.b*0.8+gm.a*0.2),km*0.92); n=mix(n,vec3((gm.rg-0.5)*1.9,1.0),km*0.8);
  // toz: mat ortu + benek
  float t=A.r; float kt=smoothstep(0.03,0.40,t+(gt-0.5)*0.42); vec3 toz=mix(vec3(0.225,0.165,0.100),vec3(0.40,0.31,0.205),g1.r*0.65+g2.r*0.35); toz*=0.82+0.36*texture(tGur,p*2.1).a; vec2 kp=p*0.70; vec4 kt4=texture(tKopuk,kp); vec3 kr3=rast3(floor(kp)+vec2(7.0,7.0)); float kr=fract(kt4.a+kr3.x); float ben=step(0.905,kr)*smoothstep(0.60,0.74,kt4.b)*smoothstep(0.22,0.50,t+(g2.g-0.5)*0.5); toz*=0.90+0.22*g2.b; toz=mix(toz,mix(vec3(0.120,0.080,0.048),vec3(0.300,0.235,0.165),fract(kr*37.0)),ben*0.80);
  float ort=kt*(0.66+0.24*g1.b); vec3 gri=mix(c,vec3(lum,lum,lum)*vec3(0.75,0.66,0.53),0.65); c=mix(c,mix(gri,toz,ort),kt); n.xy*=1.0-0.55*kt; n.xy=mix(n.xy,(kt4.rg*2.0-1.0)*1.1,ben*kt); vec4 cm=texture(tCamur,p*0.55); n.xy+=(cm.rg*2.0-1.0)*0.30*kt;
  // camur: kalin, kabarik; kuruyken catlak, islakken parlak
  float q=A.g; float yq=q*1.15+(cm.b-0.5)*0.55+(g1.g-0.5)*0.30; float kq=smoothstep(0.20,0.29,yq); float isq=doy(B.a*1.4);
  if(kq>0.0){ vec2 e=vec2(0.007,0.0); vec2 gq=vec2(texture(tKirA,ku+e.xy).g-texture(tKirA,ku-e.xy).g,texture(tKirA,ku+e.yx).g-texture(tKirA,ku-e.yx).g); float ic2=smoothstep(0.22,0.62,yq);
    vec3 kuru=mix(vec3(0.165,0.090,0.042),vec3(0.300,0.185,0.098),cm.b*0.75+g2.r*0.25)*(1.0-0.72*cm.a*(1.0-isq)); vec3 yas=mix(vec3(0.060,0.030,0.013),vec3(0.120,0.066,0.032),cm.b); c=mix(c*(1.0-0.45*smoothstep(0.08,0.20,yq)),mix(kuru,yas,isq),kq);
    n=mix(n,vec3((cm.rg*2.0-1.0)*(1.10+0.4*ic2)-gq*3.2*(1.0-ic2*0.6),1.0),kq); par=mix(par,0.10+0.80*isq,kq); }
  // kedi tuyu
  float h=A.a; if(h>0.02){ vec4 tl=texture(tTel,p*0.33), t2=texture(tTel,p.yx*0.35+0.41); float o1=tl.r*smoothstep(0.0,0.12,h*1.15-tl.g), o2=t2.r*smoothstep(0.0,0.12,h*1.15-t2.g); float og=max(texture(tTel,p*0.33+vec2(-0.004,0.007)).r*step(tl.g,h*1.1),0.0); c*=1.0-(0.30*og+0.22*smoothstep(0.1,0.7,h))*h; float o=max(o1,o2); float ust=step(o2,o1), oba=texture(tGur,p*0.16+0.3).r; c=mix(c,kare(uTuyR.rgb)*(0.62+0.95*mix(t2.g,tl.g,ust))*mix(0.70,1.06,ust)*(0.72+0.56*oba),o*0.95); n.xy=mix(n.xy,(o1>o2?tl.ba:t2.ba)*2.0-1.0,o*0.8); }
  // islaklik
  c*=mix(1.0,0.60,islak*(1.0-kb*0.6)); par=max(par,islak*0.42); float film=smoothstep(0.55,0.95,su)*(1.0-kq);
  vec2 dal=(texture(tGur,p*0.23+vec2(uZaman*0.02,-uZaman*0.05)).rg-0.5)+(texture(tGur,p*0.37+vec2(-uZaman*0.03,-uZaman*0.03)).gr-0.5); n.xy=mix(n.xy,n.xy*0.35+dal*0.55,film);
  vec3 N=normalize(vN+vec3(n.x,0.0,n.y)*0.62); vec3 L=uGunY;
  float gol=golge(vW,vec3(0.0,1.0,0.0)); float nl=dot(N,L); float d=doy((nl+0.18)/1.18); float ao=mix(0.70,1.0,ilm*(1.0-kt)+kt)*mix(0.55,1.0,smoothstep(0.0,0.012,min(min(vU.x,1.0-vU.x),min(vU.y,1.0-vU.y))));
  vec3 rs=c*(uGun*d*gol+mix(uYer,uGok,N.y*0.5+0.5)*ao); vec3 H=normalize(L+V); float nh=max(dot(N,H),0.0); float fr=pow(1.0-max(dot(N,V),0.0),5.0);
  rs+=uGun*pow(nh,mix(18.0,160.0,par))*mix(0.018,0.95,par)*max(nl,0.0); vec3 R=reflect(-V,N); rs+=gokyuzu(R)*(0.03+0.97*fr)*par*0.85; float tuyk=pow(1.0-max(dot(normalize(vN),V),0.0),2.0); rs+=c*tuyk*0.35;
  float bant=(vU.x+vU.y*0.55-uParla.x)/uParla.y; rs+=(c*2.2+vec3(0.10,0.09,0.06))*exp(-bant*bant)*uParla.z*mix(0.55,1.25,ilm);
  // kopuk
  if(iz.r>0.015){ float ss=sabunluSu(iz.r)*(0.75+0.5*g2.g); rs=mix(rs,mix(vec3(0.60,0.66,0.72),vec3(0.42,0.34,0.25),doy(iz.b*0.8))*(uGun*0.42*gol+uGok*0.75),ss);
    float yk,kim; vec4 ko=kopukHesap(iz.r,p*0.5,yk,kim); if(ko.w>0.0){ vec2 e=vec2(0.012,0.0); vec2 iu=vec2((vW.x+7.0)/14.0,(vW.z+12.0)/24.0); vec2 gk=vec2(texture(tIz,iu+e.xy).r-texture(tIz,iu-e.xy).r,texture(tIz,iu+e.yx*0.6).r-texture(tIz,iu-e.yx*0.6).r); vec3 KN=normalize(vec3(ko.x-gk.x*1.6,1.05,ko.y-gk.y*1.6)); rs=mix(rs*(1.0-0.30*ko.w),kopukRenk(KN,V,yk,iz.r,iz.b*0.55,mix(0.55,1.0,gol),kim),ko.w); } }
  cikti=vec4(rs,1.0);
}
