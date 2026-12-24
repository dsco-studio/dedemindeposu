uniform vec4 uTon; in vec3 vW, vN, vM, vNo; in vec4 vC, vE; out vec4 cikti;
void main(){
  int m=int(vE.w*255.0+0.5); vec3 alb=kare(vC.rgb)*mix(vec3(1.0,1.0,1.0),kareT(uTon.rgb),vC.a); float ao=vE.x, par=vE.z; vec3 an=abs(vNo); vec2 uv; vec3 T1,T2;
  if(an.y>max(an.x,an.z)){ uv=vM.xz; T1=vec3(1.0,0.0,0.0); T2=vec3(0.0,0.0,1.0); } else if(an.x>an.z){ uv=vM.zy; T1=vec3(0.0,0.0,1.0); T2=vec3(0.0,1.0,0.0); } else { uv=vM.xy; T1=vec3(1.0,0.0,0.0); T2=vec3(0.0,1.0,0.0); }
  vec3 N=normalize(vN), V=normalize(uGoz-vW); float met=0.0, bmp=0.0, sar=0.32, kad=0.0; vec4 g=vec4(0.5,0.5,0.5,0.5), h=g;
  if(m==1){ g=texture(tGur,uv*0.33); h=texture(tGur,uv*1.15+0.2); alb*=0.70+0.34*g.r+0.26*h.g; alb=mix(alb,alb*vec3(1.06,1.0,0.88),g.b); float del=smoothstep(0.70,0.80,h.b); alb*=1.0-0.30*del; bmp=0.55; }
  else if(m==2||m==3||m==13){ vec2 q=m==2?vec2(vM.x,vM.y+vM.z):m==3?vec2(vM.y,vM.x+vM.z):vec2(vM.z,vM.x+vM.y); g=texture(tGur,q*vec2(0.06,0.95)); h=texture(tGur,q*vec2(0.16,3.1)+0.3); alb*=0.66+0.42*g.r+0.26*h.g; bmp=0.28; }
  else if(m==4){ g=texture(tGur,uv*0.5); h=texture(tGur,uv*2.1); alb*=0.76+0.28*g.r+0.20*h.a; bmp=0.22; }
  else if(m==5){ g=texture(tGur,uv*0.8); alb*=0.90+0.2*g.r; bmp=0.05; }
  else if(m==6){ met=1.0; g=texture(tGur,uv*0.9); alb*=0.85+0.3*g.r; bmp=0.10; sar=0.0; }
  else if(m==7){ g=texture(tIlmek,uv*0.55); h=g; alb*=0.62+0.52*g.b; N=normalize(N+(T1*(g.r-0.5)+T2*(g.g-0.5))*0.9); kad=0.45; }
  else if(m==8){ g=texture(tGur,uv*1.6); alb*=0.80+0.36*g.g; sar=0.55; }
  else if(m==9){ g=texture(tGur,uv*0.13); h=texture(tGur,uv*0.62+0.4); alb*=0.86+0.16*g.r+0.10*h.g; float dok=smoothstep(0.83,0.86,g.b+h.r*0.10); alb=mix(alb,vec3(0.47,0.36,0.25),dok*0.55); bmp=0.35; }
  else if(m==11){ g=texture(tGur,uv*vec2(1.3,1.3)); h=texture(tGur,uv*3.7); alb*=0.86+0.10*g.r+0.12*h.g; bmp=0.45; kad=0.75; sar=0.55; }
  else if(m==12){ g=texture(tGur,uv*vec2(4.0,0.3)); h=g; alb*=0.62+0.62*g.a; kad=0.3; sar=0.5; }
  N=normalize(N+(T1*((g.r-0.5)*0.4+(h.r-0.5)*0.6)+T2*((g.g-0.5)*0.4+(h.g-0.5)*0.6))*bmp);
  vec3 L=uGunY; float nl=dot(N,L); float gol=golge(vW,normalize(vN)); float d=doy((nl+sar)/(1.0+sar)); d*=d>0.0?mix(gol,1.0,0.0):1.0; float nv=max(dot(N,V),0.0); float f=1.0-nv;
  vec3 ort=mix(uYer,uGok,N.y*0.5+0.5)*mix(0.35,1.0,ao); vec3 c=alb*(uGun*d+ort)*(1.0-met*0.72); vec3 H=normalize(L+V); float nh=max(dot(N,H),0.0);
  c+=uGun*pow(nh,mix(14.0,320.0,par*par))*mix(0.03,1.5,par*par)*max(nl,0.0)*gol*mix(vec3(1.0,1.0,1.0),alb*1.6,met); float fr=mix(0.04,1.0,pow(f,5.0)); vec3 Rr=reflect(-V,N); c+=gokyuzu(Rr)*mix(vec3(fr,fr,fr)*par*0.75,alb*(0.55+0.45*fr),met)*mix(0.45,1.0,ao)*mix(0.55,1.0,gol);
  if(m==20){ float y=N.y*0.5+0.5; c=mix(vec3(0.62,0.74,0.92),vec3(1.02,1.02,1.03),smoothstep(0.10,0.75,y)); c+=vec3(0.10,0.08,0.05)*max(dot(N,L),0.0); }
  else if(m==21){ float w=doy((nl+0.75)/1.75); float g2=mix(0.55,1.0,gol); vec3 b=mix(vec3(0.66,0.80,0.95),vec3(1.0,1.0,1.0),smoothstep(0.10,0.80,w*g2)); c=b*(0.50+0.52*w*g2)*mix(0.72,1.0,ao); vec3 ir=0.5+0.5*cos(6.28318*(f*1.4+vM.x*0.35+vM.z*0.2+vec3(0.0,0.33,0.67))); c+=ir*f*f*0.16; c+=vec3(1.0)*pow(nh,180.0)*0.9*gol+vec3(1.0)*pow(nh,20.0)*0.06; }
  c+=alb*f*f*kad*(uGok+uGun*0.4)*ao*1.1; cikti=vec4(c,1.0);
}
