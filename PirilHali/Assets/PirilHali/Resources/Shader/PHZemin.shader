// URETILDI (h3/cevir.py). Tas avlu: islanir, uzerinde kopuk ve su yurur
Shader "PH/Zemin"
{
    Properties { tTas ("Tas", 2D) = "white" {} tTasN ("Kabartma", 2D) = "bump" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry+10" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include "PHOrtak.hlsl"
            TEXTURE2D(tTas); SAMPLER(sampler_tTas); TEXTURE2D(tTasN); SAMPLER(sampler_tTasN);
            struct V2F { float4 h : SV_POSITION; float3 vW : TEXCOORD0; };
            V2F vert(float3 p : POSITION) { V2F o; o.vW=TransformObjectToWorld(p); o.h=TransformWorldToHClip(o.vW); return o; }
            float4 frag(V2F gir) : SV_Target { float4 cikti; float2 p=gir.vW.xz; float3 c=kareT(SAMPLE_TEXTURE2D(tTas, sampler_tTas, p/9.6).rgb); float4 tn=SAMPLE_TEXTURE2D(tTasN, sampler_tTasN, p/9.6); float4 g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, p*0.055+0.1); c*=0.80+0.36*g.r; float4 iz=SAMPLE_TEXTURE2D(tIz, sampler_tIz, float2((gir.vW.x+7.0)/14.0,(gir.vW.z+12.0)/24.0)); float3 V=normalize(uGoz-gir.vW);
  float gol=golge(gir.vW,float3(0.0,1.0,0.0)); float2 d2=max(abs(p)-float2(4.0,5.5),0.0); float ao=lerp(0.42,1.0,smoothstep(0.0,0.55,length(d2))); ao*=lerp(0.72,1.0,smoothstep(0.0,1.6,9.0-gir.vW.z));
  float su=smoothstep(0.06,0.50,iz.g+(tn.a-0.45)*0.35)*step(0.02,iz.g); c*=lerp(1.0,0.50,su); float film=smoothstep(0.42,0.80,iz.g*0.95+(tn.a-0.4)*0.75); float2 dal=(SAMPLE_TEXTURE2D(tGur, sampler_tGur, p*0.23+float2(uZaman*0.02,-uZaman*0.05)).rg-0.5)+(SAMPLE_TEXTURE2D(tGur, sampler_tGur, p*0.37-uZaman*0.03).gr-0.5);
  float3 n=float3(tn.r*2.0-1.0,1.0,tn.g*2.0-1.0); n.xz=lerp(n.xz*1.0,n.xz*0.18+dal*0.16,film); float3 N=normalize(n); float nl=dot(N,uGunY); float3 rs=c*(uGun*doy(nl)*gol+lerp(uYer,uGok,N.y*0.5+0.5)*ao*lerp(0.70,1.0,tn.b));
  float fr=lerp(0.03,1.0,gpow(1.0-doy(dot(N,V)),5.0)); float3 R=reflect(-V,N); float3 H=normalize(uGunY+V); rs+=(gokyuzu(R)*fr*1.6+uGun*gpow(max(dot(N,H),0.0),lerp(60.0,420.0,film))*lerp(0.25,1.6,film)*gol)*su*lerp(0.5,1.0,film)*ao; rs+=uGun*gpow(max(dot(N,H),0.0),22.0)*0.05*gol*(1.0-su);
  if(iz.r>0.015){ rs=lerp(rs,float3(0.60,0.66,0.72)*(uGun*0.42*gol+uGok*0.75),sabunluSu(iz.r)*0.8); } float yk,kim; float4 ko=kopukHesap(iz.r,p*0.5,yk,kim); if(iz.r<=0.015) ko.w=0.0; if(ko.w>0.0){ float3 KN=normalize(float3(ko.x,1.05,ko.y)); rs=lerp(rs,kopukRenk(KN,V,yk,iz.r,iz.b*0.55,gol,kim),ko.w); } cikti=float4(rs,1.0);  return float4(bitir(cikti.rgb),1.0); }
            ENDHLSL
        }
    }
}
