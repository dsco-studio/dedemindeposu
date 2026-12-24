# GLSL ilk ornekleri -> Unity HLSL. Kullanim: python3 cevir.py <cikis klasoru> <onek>
import re,sys,os
CIK=sys.argv[1]; ON=sys.argv[2]; KAY=sys.argv[3] if len(sys.argv)>3 else '/home/claude/h3/gl/'; os.makedirs(CIK,exist_ok=True)
def tex(s):   # texture(a,b) -> SAMPLE_TEXTURE2D(a, sampler_a, b)
    out='';i=0
    while True:
        j=s.find('texture(',i)
        if j<0: return out+s[i:]
        out+=s[i:j]; k=j+8; d=1
        while d: d+= {'(':1,')':-1}.get(s[k],0); k+=1
        ic=s[j+8:k-1]; v=ic.index(','); ad=ic[:v].strip(); out+=f'SAMPLE_TEXTURE2D({ad}, sampler_{ad}, {tex(ic[v+1:].strip())})'; i=k
def guvenli(s):   # pow(x,2.0) -> kare(x); diger pow -> gpow: Apple ekran kartlarinda pow(eksi, ..) NaN (siyah nokta) verir
    out='';i=0
    while True:
        m=re.search(r'\bpow\(',s[i:])
        if not m: return out+s[i:]
        j=i+m.start(); k=i+m.end(); bas=k; d=1; v=-1; out+=s[i:j]
        while d:
            if s[k]==',' and d==1: v=k
            d+={'(':1,')':-1}.get(s[k],0); k+=1
        a,b=s[bas:v],s[v+1:k-1]; out+=(f'kare({guvenli(a)})' if re.fullmatch(r'\s*2\.0*\s*',b) else f'gpow({guvenli(a)},{guvenli(b)})'); i=k
def cev(s):
    s=re.sub(r'//[^\n]*','',s); s=tex(s)
    for a,b in (('vec2','float2'),('vec3','float3'),('vec4','float4'),('mix','lerp'),('fract','frac')): s=re.sub(rf'\b{a}\b',b,s)
    return guvenli(s)
def govde(ad):
    s=open(KAY+ad).read(); uni=re.findall(r'uniform[^;]*;',s); s=re.sub(r'uniform[^;]*;','',s); s=re.sub(r'\bin (vec\d|float) [^;]*;','',s).replace('out vec4 cikti;',''); return cev(s),uni
o,_=govde('ortak.glsl'); o=re.sub(r'float golge\(.*?\n','',o,count=1)
ORT='''// URETILDI: h3/cevir.py (kaynak: tools/art/golge/*.glsl). Elle duzenleme.
#ifndef %s_ORTAK
#define %s_ORTAK
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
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
'''%(ON,ON)
o=re.sub(r'float3 kareT\(.*?\}','float3 kareT(float3 c){ return c; }',o); open(f'{CIK}/{ON}Ortak.hlsl','w').write(ORT.replace('ShaderLibrary/Lighting.hlsl"','ShaderLibrary/Lighting.hlsl"\n#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"')+o+'\n#endif\n')
def frag(ad,var):
    s,_=govde(ad); s=re.sub(r'void main\(\)\s*\{','{ float4 cikti;',s,count=1); s=s.rstrip(); assert s.endswith('}'); s=s[:-1]+' return float4(bitir(cikti.rgb),1.0); }'
    for v in var: s=re.sub(rf'\b{v}\b','gir.'+v,s)
    return s.strip()
LMB='''#pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH'''
NESNE='''// URETILDI (h3/cevir.py). Nesne: uc nokta rengi (a = ton maskesi), e = (pismis golge, sallanma, parlaklik, malzeme)
Shader "%(ON)s/Nesne"
{
    Properties { uTon ("Ton", Color) = (1,1,1,1) _Salla ("Sallanma", Float) = 0 _Yat ("Kil yatmasi", Vector) = (0,0,0,0) _Isi ("Vurgu", Float) = 0 _Cull ("Yuz", Float) = 2 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "%(ON)sOrtak.hlsl"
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
            %(LMB)s
            #pragma multi_compile_instancing
            struct V2F { float4 h : SV_POSITION; float3 vW : TEXCOORD0; float3 vN : TEXCOORD1; float3 vM : TEXCOORD2; float3 vNo : TEXCOORD3; float4 vC : COLOR0; float4 vE : TEXCOORD4; };
            V2F vert(Giris i) { V2F o; UNITY_SETUP_INSTANCE_ID(i); o.vW=Canlan(i.p,i.e); o.h=TransformWorldToHClip(o.vW); o.vN=TransformObjectToWorldNormal(i.n); o.vM=i.p; o.vNo=i.n; o.vC=i.c; o.vE=i.e; return o; }
            float4 frag(V2F gir) : SV_Target %(NF)s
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
'''
nf=frag('nesne.glsl',['vW','vN','vM','vNo','vC','vE']); nf=nf.replace('return float4(bitir(cikti.rgb),1.0);','cikti.rgb+=cikti.rgb*_Isi; return float4(bitir(cikti.rgb),1.0);')
open(f'{CIK}/{ON}Nesne.shader','w').write(NESNE%dict(ON=ON,LMB=LMB,NF=nf))
if ON=='PH':
    ZEM='''// URETILDI (h3/cevir.py). Tas avlu: islanir, uzerinde kopuk ve su yurur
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
            %(LMB)s
            #include "PHOrtak.hlsl"
            TEXTURE2D(tTas); SAMPLER(sampler_tTas); TEXTURE2D(tTasN); SAMPLER(sampler_tTasN);
            struct V2F { float4 h : SV_POSITION; float3 vW : TEXCOORD0; };
            V2F vert(float3 p : POSITION) { V2F o; o.vW=TransformObjectToWorld(p); o.h=TransformWorldToHClip(o.vW); return o; }
            float4 frag(V2F gir) : SV_Target %(F)s
            ENDHLSL
        }
    }
}
'''
    open(f'{CIK}/PHZemin.shader','w').write(ZEM%dict(LMB=LMB,F=frag('zemin.glsl',['vW'])))
    HAL=open('/home/claude/h3/hali_kalip.shader').read()
    open(f'{CIK}/PHHali.shader','w').write(HAL.replace('%LMB%',LMB).replace('%F%',frag('hali.glsl',['vW','vN','vU'])))
print(os.listdir(CIK))
