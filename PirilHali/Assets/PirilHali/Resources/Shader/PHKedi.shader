// Pamuk: oyunun kendi cizimi kukla gibi oynatilir (PHPamuk). Doku duz alfa; cikis on carpimli. Goz kapali parcasi ayni kareye bindirilir.
Shader "PH/Kedi"
{
    Properties { _Doku ("Cizim", 2D) = "black" {} _Goz ("Kapali goz", 2D) = "black" {} _GozKutu ("Goz kutusu (u, v, 1/en, 1/boy)", Vector) = (0,0,0,0) _Kap ("Kapali: sol, sag", Vector) = (0,0,0,0) _Ton ("Isik", Vector) = (1,1,1,1) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        TEXTURE2D(_Doku); SAMPLER(sampler_Doku); TEXTURE2D(_Goz); SAMPLER(sampler_Goz);
        CBUFFER_START(UnityPerMaterial) float4 _GozKutu; float4 _Kap; float4 _Ton; CBUFFER_END
        struct V2F { float4 h : SV_POSITION; float2 u : TEXCOORD0; };
        V2F vert(float3 p : POSITION, float2 u : TEXCOORD0) { V2F o; o.h=TransformObjectToHClip(p); o.u=u; return o; }
        ENDHLSL
        Pass
        {
            Tags { "LightMode"="UniversalForward" } Blend One OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            half4 frag(V2F i) : SV_Target
            {
                half4 t=SAMPLE_TEXTURE2D(_Doku,sampler_Doku,i.u); float2 q=(i.u-_GozKutu.xy)*_GozKutu.zw; half4 g=SAMPLE_TEXTURE2D(_Goz,sampler_Goz,q); float k=lerp(_Kap.x,_Kap.y,step(0.5,q.x));
                half3 c=lerp(t.rgb,g.rgb,g.a*k)*_Ton.rgb; return half4(c*t.a,t.a);
            }
            ENDHLSL
        }
        Pass
        {
            Tags { "LightMode"="ShadowCaster" } ZWrite On ZTest LEqual ColorMask 0 Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            half4 frag(V2F i) : SV_Target { clip(SAMPLE_TEXTURE2D(_Doku,sampler_Doku,i.u).a-0.5); return 0; }
            ENDHLSL
        }
    }
}
