// URETILDI (h3/cevir.py). Nesne: uc nokta rengi (a = ton maskesi), e = (pismis golge, sallanma, parlaklik, malzeme)
Shader "PH/Nesne"
{
    Properties { uTon ("Ton", Color) = (1,1,1,1) _Salla ("Sallanma", Float) = 0 _Yat ("Kil yatmasi", Vector) = (0,0,0,0) _Isi ("Vurgu", Float) = 0 _Cull ("Yuz", Float) = 2 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "PHOrtak.hlsl"
        CBUFFER_START(UnityPerMaterial) float4 uTon; float _Salla; float4 _Yat; float _Isi; CBUFFER_END
        struct Giris { float3 p : POSITION; float3 n : NORMAL; float4 c : COLOR; float4 e : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
        float3 Canlan(float3 p, float4 e)
        {
            float3 o=TransformObjectToWorld(float3(0,0,0)); float3 w=TransformObjectToWorld(p); float f=o.x*1.7+o.z*2.3;
            w.x+=sin(uZaman*1.6+f+p.y*1.3+p.x*0.6)*0.05*_Salla*e.y; w.z+=cos(uZaman*1.25+f+p.x*1.1)*0.03*_Salla*e.y; w+=_Yat.xyz*e.y*e.y; w.y+=dot(_Yat.xz,_Yat.xz)*0.35*e.y*e.y; return w;
        }
        ENDHLSL
        Pass
        {
            Name "Ileri" Tags { "LightMode"="UniversalForward" } Cull [_Cull]
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_instancing
            struct V2F { float4 h : SV_POSITION; float3 vW : TEXCOORD0; float3 vN : TEXCOORD1; float3 vM : TEXCOORD2; float3 vNo : TEXCOORD3; float4 vC : COLOR0; float4 vE : TEXCOORD4; };
            V2F vert(Giris i) { V2F o; UNITY_SETUP_INSTANCE_ID(i); o.vW=Canlan(i.p,i.e); o.h=TransformWorldToHClip(o.vW); o.vN=TransformObjectToWorldNormal(i.n); o.vM=i.p; o.vNo=i.n; o.vC=i.c; o.vE=i.e; return o; }
            float4 frag(V2F gir) : SV_Target { float4 cikti;
  int m=int(gir.vE.w*255.0+0.5); float3 alb=kare(gir.vC.rgb)*lerp(float3(1.0,1.0,1.0),kareT(uTon.rgb),gir.vC.a); float ao=gir.vE.x, par=gir.vE.z; float3 an=abs(gir.vNo); float2 uv; float3 T1,T2;
  if(an.y>max(an.x,an.z)){ uv=gir.vM.xz; T1=float3(1.0,0.0,0.0); T2=float3(0.0,0.0,1.0); } else if(an.x>an.z){ uv=gir.vM.zy; T1=float3(0.0,0.0,1.0); T2=float3(0.0,1.0,0.0); } else { uv=gir.vM.xy; T1=float3(1.0,0.0,0.0); T2=float3(0.0,1.0,0.0); }
  float3 N=normalize(gir.vN), V=normalize(uGoz-gir.vW); float met=0.0, bmp=0.0, sar=0.32, kad=0.0; float4 g=float4(0.5,0.5,0.5,0.5), h=g;
  if(m==1){ g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, uv*0.33); h=SAMPLE_TEXTURE2D(tGur, sampler_tGur, uv*1.15+0.2); alb*=0.70+0.34*g.r+0.26*h.g; alb=lerp(alb,alb*float3(1.06,1.0,0.88),g.b); float del=smoothstep(0.70,0.80,h.b); alb*=1.0-0.30*del; bmp=0.55; }
  else if(m==2||m==3||m==13){ float2 q=m==2?float2(gir.vM.x,gir.vM.y+gir.vM.z):m==3?float2(gir.vM.y,gir.vM.x+gir.vM.z):float2(gir.vM.z,gir.vM.x+gir.vM.y); g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, q*float2(0.06,0.95)); h=SAMPLE_TEXTURE2D(tGur, sampler_tGur, q*float2(0.16,3.1)+0.3); alb*=0.66+0.42*g.r+0.26*h.g; bmp=0.28; }
  else if(m==4){ g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, uv*0.5); h=SAMPLE_TEXTURE2D(tGur, sampler_tGur, uv*2.1); alb*=0.76+0.28*g.r+0.20*h.a; bmp=0.22; }
  else if(m==5){ g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, uv*0.8); alb*=0.90+0.2*g.r; bmp=0.05; }
  else if(m==6){ met=1.0; g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, uv*0.9); alb*=0.85+0.3*g.r; bmp=0.10; sar=0.0; }
  else if(m==7){ g=SAMPLE_TEXTURE2D(tIlmek, sampler_tIlmek, uv*0.55); h=g; alb*=0.62+0.52*g.b; N=normalize(N+(T1*(g.r-0.5)+T2*(g.g-0.5))*0.9); kad=0.45; }
  else if(m==8){ g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, uv*1.6); alb*=0.80+0.36*g.g; sar=0.55; }
  else if(m==9){ g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, uv*0.13); h=SAMPLE_TEXTURE2D(tGur, sampler_tGur, uv*0.62+0.4); alb*=0.86+0.16*g.r+0.10*h.g; float dok=smoothstep(0.83,0.86,g.b+h.r*0.10); alb=lerp(alb,float3(0.47,0.36,0.25),dok*0.55); bmp=0.35; }
  else if(m==11){ g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, uv*float2(1.3,1.3)); h=SAMPLE_TEXTURE2D(tGur, sampler_tGur, uv*3.7); alb*=0.86+0.10*g.r+0.12*h.g; bmp=0.45; kad=0.75; sar=0.55; }
  else if(m==12){ g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, uv*float2(4.0,0.3)); h=g; alb*=0.62+0.62*g.a; kad=0.3; sar=0.5; }
  N=normalize(N+(T1*((g.r-0.5)*0.4+(h.r-0.5)*0.6)+T2*((g.g-0.5)*0.4+(h.g-0.5)*0.6))*bmp);
  float3 L=uGunY; float nl=dot(N,L); float gol=golge(gir.vW,normalize(gir.vN)); float d=doy((nl+sar)/(1.0+sar)); d*=d>0.0?lerp(gol,1.0,0.0):1.0; float nv=max(dot(N,V),0.0); float f=1.0-nv;
  float3 ort=lerp(uYer,uGok,N.y*0.5+0.5)*lerp(0.35,1.0,ao); float3 c=alb*(uGun*d+ort)*(1.0-met*0.72); float3 H=normalize(L+V); float nh=max(dot(N,H),0.0);
  c+=uGun*gpow(nh,lerp(14.0,320.0,par*par))*lerp(0.03,1.5,par*par)*max(nl,0.0)*gol*lerp(float3(1.0,1.0,1.0),alb*1.6,met); float fr=lerp(0.04,1.0,gpow(f,5.0)); float3 Rr=reflect(-V,N); c+=gokyuzu(Rr)*lerp(float3(fr,fr,fr)*par*0.75,alb*(0.55+0.45*fr),met)*lerp(0.45,1.0,ao)*lerp(0.55,1.0,gol);
  c+=alb*f*f*kad*(uGok+uGun*0.4)*ao*1.1; cikti=float4(c,1.0);
 cikti.rgb+=cikti.rgb*_Isi; return float4(bitir(cikti.rgb),1.0); }
            ENDHLSL
        }
        Pass
        {
            Name "Golge" Tags { "LightMode"="ShadowCaster" } ZWrite On ZTest LEqual ColorMask 0 Cull [_Cull]
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            float4 vert(Giris i) : SV_POSITION { UNITY_SETUP_INSTANCE_ID(i); return golgeYer(Canlan(i.p,i.e),TransformObjectToWorldNormal(i.n)); }
            half4 frag() : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
