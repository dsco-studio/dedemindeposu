// URETILDI: h3/cevir.py (kaynak: tools/art/golge/*.glsl). Elle duzenleme.
#ifndef PH_ORTAK
#define PH_ORTAK
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
float3 uGunY, uGun, uGok, uYer; float uZaman;
#define uGoz _WorldSpaceCameraPos
TEXTURE2D(tGur); SAMPLER(sampler_tGur); TEXTURE2D(tKopuk); SAMPLER(sampler_tKopuk); TEXTURE2D(tIz); SAMPLER(sampler_tIz); TEXTURE2D(tIlmek); SAMPLER(sampler_tIlmek);
float golge(float3 w, float3 n){ return MainLightRealtimeShadow(TransformWorldToShadowCoord(w)); }
float3 bitir(float3 c){ c=max(c,0.0); float m=max(c.r,max(c.g,c.b)); float k=m>0.70?(0.70+(1.0-exp(-(m-0.70)/0.36))*0.30)/m:1.0; return lerp(c*k,min(m,1.0).xxx,smoothstep(1.0,2.6,m)*0.45); }
float3 _LightDirection;
float4 golgeYer(float3 w, float3 n){ float4 h=TransformWorldToHClip(ApplyShadowBias(w,n,_LightDirection));
#if UNITY_REVERSED_Z
  h.z=min(h.z,UNITY_NEAR_CLIP_VALUE);
#else
  h.z=max(h.z,UNITY_NEAR_CLIP_VALUE);
#endif
  return h; }
float kare(float x){ return x*x; }
float gpow(float a, float b){ return pow(max(abs(a),1e-6),b); }
float3 gpow(float3 a, float3 b){ return pow(max(abs(a),1e-6),b); }
  
  
float doy(float x){ return clamp(x,0.0,1.0); }
float3 kare(float3 c){ return c*(c*(c*0.305306011+0.682171111)+0.012522878); }
float3 kareT(float3 c){ return c; }
float3 gokyuzu(float3 r){ float y=r.y; float3 c=lerp(float3(0.93,0.90,0.84),float3(0.36,0.62,0.93),doy(y*1.15+0.05)); c=lerp(float3(0.50,0.42,0.34),c,smoothstep(-0.12,0.10,y)); float g=max(dot(r,uGunY),0.0); return c+float3(1.0,0.88,0.66)*(gpow(g,48.0)*1.1+gpow(g,900.0)*14.0); }
float3 rast3(float2 p){ float3 q=frac(float3(p.xyx)*float3(0.1031,0.1030,0.0973)); q+=dot(q,q.yxz+33.33); return frac((q.xxy+q.yzz)*q.zyx); }

float4 kopukHesap(float kal, float2 p, out float yuks, out float kim){
  float4 a=SAMPLE_TEXTURE2D(tKopuk, sampler_tKopuk, p*0.55), b=SAMPLE_TEXTURE2D(tKopuk, sampler_tKopuk, p*1.35+float2(0.37,0.11)), g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, p*0.29+0.13); float kalin=smoothstep(0.42,0.85,kal);
  float yama=(g.g-0.5)*0.85+(g.b-0.5)*0.45; float h=lerp(b.b,a.b*0.6+b.b*0.4,0.25+0.6*kalin); kim=lerp(b.a,a.a,0.35*kalin);
  float e=kal*1.45-(1.0-h)*0.80-0.10+yama*(0.62-0.50*kalin); float o=smoothstep(0.0,0.16,e); yuks=doy(e*0.75+h*0.40-0.08);
  float kenar=1.0-smoothstep(0.50,0.93,b.b); float say=lerp(0.40+0.60*kenar,1.0,smoothstep(0.10,0.62,e));
  float2 n=(a.rg*2.0-1.0)*lerp(0.30,0.55,kalin)+(b.rg*2.0-1.0)*lerp(0.85,0.55,kalin)+(float2(g.r,g.b)-0.5)*1.9*kalin; yuks=lerp(yuks,doy(yuks*0.55+0.25+(g.g-0.5)*0.9),kalin); float w=o*say;
  float2 q=p*2.1, hc=floor(q); float3 r=rast3(hc); float2 of=(q-hc)-0.5-(r.xy-0.5)*0.42; float yr=0.10+0.20*r.z*r.z; float d=length(of)/yr; float iri=(1.0-smoothstep(0.90,1.0,d))*smoothstep(0.0,0.03,kal-0.06-0.30*r.x)*step(0.55*kalin,r.y); iri*=1.0-0.55*kalin; if(iri>0.0){ float k2=smoothstep(0.45,0.98,d); w=max(w*(1.0-0.60*iri*(1.0-kalin)),(0.14+0.74*k2)*iri); n=lerp(n,of/yr*1.5,iri); kim=lerp(kim,r.y,iri); yuks=lerp(yuks,0.9,iri); }
  return float4(n,1.0,w);
}

float sabunluSu(float kal){ return smoothstep(0.02,0.42,kal)*0.42; }
float3 kopukRenk(float3 N, float3 V, float h, float kal, float pis, float gol, float kim){
  float nl=dot(N,uGunY); float d=doy(nl*0.62+0.38); float3 alb=lerp(float3(0.90,0.93,0.96),float3(0.60,0.48,0.35),doy(pis)); float oy=lerp(0.42,1.0,smoothstep(0.0,0.75,h));
  float3 c=alb*(uGun*d*lerp(0.30,1.0,gol)*0.52*lerp(0.75,1.0,oy)+lerp(uYer,uGok,N.y*0.5+0.5)*oy*0.78+float3(0.05,0.07,0.10)*oy); float3 H=normalize(uGunY+V); float s=gpow(max(dot(N,H),0.0),140.0)*1.1*gol+gpow(max(dot(N,H),0.0),24.0)*0.10*gol; float f=gpow(1.0-max(dot(N,V),0.0),2.5);
  float3 ren=0.5+0.5*cos(6.28318*(kim*1.7+f*1.5+float3(0.0,0.33,0.67))); return c+float3(s,s,s)+f*0.24*lerp(float3(0.9,0.95,1.0),ren,0.45)*lerp(0.4,1.0,gol);
}

#endif
