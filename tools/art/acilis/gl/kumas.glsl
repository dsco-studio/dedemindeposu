uniform sampler2D tKum; in vec3 vW; in vec3 vN; in vec2 vU; in float vKen; out vec4 cikti;
void main(){ vec3 N=normalize(vN), V=normalize(uGoz-vW); bool ip=vU.x<-0.5; vec3 alb; float ao=1.0;
  if(ip){ alb=kare(vec3(0.95,0.90,0.78))*(0.82+0.18*vU.y); } else { alb=kare(texture(tKum,vU).rgb)*1.12; vec4 il=texture(tIlmek,vU*vec2(9.0,13.0)); alb*=0.80+0.34*il.b; N=normalize(N+vec3(il.r-0.5,il.g-0.5,0.0)*0.55); ao=mix(0.72,1.0,smoothstep(0.0,0.10,1.0-vU.y)); }
  float nl=dot(N,uGunY); float gol=golge(vW,normalize(vN)); float d=doy((nl+0.35)/1.35)*gol; float f=1.0-max(dot(N,V),0.0);
  vec3 ort=mix(uYer,uGok,N.y*0.5+0.5)*ao; vec3 c=alb*(uGun*d+ort*1.05); c+=alb*f*f*0.45*(uGok+uGun*0.35); cikti=vec4(c,1.0); }
