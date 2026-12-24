// Hortum jeti ve cesme suyu: yan yuzu parlak, icinde akan cizgiler
Shader "PH/SuJet"
{
    Properties { _Hiz ("Hiz", Float) = 3 _Guc ("Guc", Float) = 1 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent-5" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" } Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "PHOrtak.hlsl"
            CBUFFER_START(UnityPerMaterial) float _Hiz; float _Guc; CBUFFER_END
            struct V2F { float4 h : SV_POSITION; float2 u : TEXCOORD0; float3 n : TEXCOORD1; float3 w : TEXCOORD2; };
            V2F vert(float3 p : POSITION, float3 n : NORMAL, float2 u : TEXCOORD0) { V2F o; o.w=TransformObjectToWorld(p); o.h=TransformWorldToHClip(o.w); o.n=TransformObjectToWorldNormal(n); o.u=u; return o; }
            float4 frag(V2F i) : SV_Target
            {
                float3 V=normalize(uGoz-i.w), N=normalize(i.n); float a=SAMPLE_TEXTURE2D(tGur,sampler_tGur,float2(i.u.x*1.0,i.u.y*0.55-uZaman*_Hiz*0.35)).g, b=SAMPLE_TEXTURE2D(tGur,sampler_tGur,float2(i.u.x*2.0+0.3,i.u.y*0.9-uZaman*_Hiz*0.55)).a; float f=1.0-abs(dot(N,V)); float s=smoothstep(0.45,0.75,a*0.7+b*0.45);
                float3 c=lerp(float3(0.42,0.74,0.90),float3(1,1,1),saturate(s*0.9+f*f*0.8)); float al=saturate(0.34+0.42*s+0.45*f*f)*_Guc*smoothstep(0.0,0.06,i.u.y)*(0.75+0.25*b); return float4(bitir(c*1.05),al);
            }
            ENDHLSL
        }
    }
}
