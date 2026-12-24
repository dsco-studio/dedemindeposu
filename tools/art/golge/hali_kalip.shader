// URETILDI (h3/cevir.py + hali_kalip.shader). Hali: ilmek kabartmasi, kir katmanlari, kopuk, islaklik; rulo ve ipte asili hali
Shader "PH/Hali"
{
    Properties
    {
        tHali ("Desen", 2D) = "white" {} tKirA ("Kir A", 2D) = "black" {} tKirB ("Kir B", 2D) = "black" {} tYon ("Hav yonu", 2D) = "gray" {} tTel ("Tuy", 2D) = "black" {} tCamur ("Camur", 2D) = "gray" {}
        uTuyR ("Tuy rengi", Vector) = (0.93,0.91,0.88,0) uBoyaR ("Boya rengi", Vector) = (0.19,0.47,0.82,0)
        _Rulo ("Rulo: s, R, kat, acik", Vector) = (99,1,0.16,0) _Bas ("Basinc: x, z, yaricap, guc", Vector) = (0,0,1,0) _As ("Asili: acik, ruzgar", Vector) = (0,0,0,0) uParla ("Gunes seridi", Vector) = (-9,0.2,0,0) uKirli ("Kirli", Float) = 1 _Cull ("Yuz", Float) = 2
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry+5" }
        HLSLINCLUDE
        #include "PHOrtak.hlsl"
        CBUFFER_START(UnityPerMaterial) float4 uTuyR; float4 uBoyaR; float4 _Rulo; float4 _Bas; float4 _As; float4 uParla; float uKirli; CBUFFER_END
        struct Giris { float3 p : POSITION; float3 n : NORMAL; float2 u : TEXCOORD0; };
        #define PH_L 11.0
        void Sekil(inout float3 p, inout float3 n, float2 u)
        {
            if (_As.x > 0.5)      // ipte asili: ustte mandallar arasi hafif sarkma, asagi dogru buyuyen ruzgar dalgasi
            {
                float x=(u.x-0.5)*8.0, a=(1.0-u.y)*PH_L, k=1.0-u.y, t=uZaman, f=_As.z; float r=_As.y;
                float d1=x*0.55+t*1.25+f, d2=x*1.9-t*0.8+a*0.35+f; float z=(sin(d1-a*0.22)*0.42*k*k+sin(d2)*0.13*k)*r+sin(x*2.3+f)*0.10*k; float zx=(cos(d1-a*0.22)*0.55*0.42*k*k+cos(d2)*1.9*0.13*k)*r+cos(x*2.3+f)*2.3*0.10*k;
                float ka=0.42*k*k; float za=(-0.22*cos(d1-a*0.22)*ka+sin(d1-a*0.22)*0.84*k*(-1.0/PH_L)*-1.0)*r; float sar=0.16*pow(abs(sin(u.x*9.42478)),2.0)*exp(-a*1.6);
                float h=p.y; p=float3(x,-a-sar,z); n=normalize(float3(zx,-za,-1.0)); p+=n*h; return;
            }
            float s=PH_L*0.5-p.z;
            if (_Rulo.w > 0.5 && s > _Rulo.x)
            {
                float R=_Rulo.y, t=_Rulo.z, d=s-_Rulo.x; float q=sqrt(max(R*R-d*t/3.14159265,0.0004)); float th=(R-q)*6.2831853/t; float h=p.y; float sn=sin(th), cs=cos(th); float r=q-h;
                p.z=PH_L*0.5-_Rulo.x-sn*r; p.y=R-cs*r; n=normalize(float3(n.x,n.y*cs+0.0001,n.y*sn)); return;
            }
            float2 e=p.xz-_Bas.xy; float m=dot(e,e)/(_Bas.z*_Bas.z); float ez=exp(-m*2.2)*_Bas.w; float hal=exp(-(m-1.7)*(m-1.7)*1.6)*_Bas.w*0.45; p.y+=(hal-ez)*0.10; n.xz+=e*(ez*1.4-hal*0.8)*0.10;
        }
        ENDHLSL
        Pass
        {
            Name "Ileri" Tags { "LightMode"="UniversalForward" } Cull [_Cull]
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            %LMB%
            TEXTURE2D(tHali); SAMPLER(sampler_tHali); TEXTURE2D(tKirA); SAMPLER(sampler_tKirA); TEXTURE2D(tKirB); SAMPLER(sampler_tKirB); TEXTURE2D(tYon); SAMPLER(sampler_tYon); TEXTURE2D(tTel); SAMPLER(sampler_tTel); TEXTURE2D(tCamur); SAMPLER(sampler_tCamur);
            struct V2F { float4 h : SV_POSITION; float3 vW : TEXCOORD0; float3 vN : TEXCOORD1; float2 vU : TEXCOORD2; };
            V2F vert(Giris i) { V2F o; float3 p=i.p, n=i.n; Sekil(p,n,i.u); o.vW=TransformObjectToWorld(p); o.vN=TransformObjectToWorldNormal(n); o.h=TransformWorldToHClip(o.vW); o.vU=i.u; return o; }
            float4 On(V2F gir) %F%
            float4 Arka(V2F gir)     // halinin sirti: dokuma izi, soluk desen
            {
                float3 c=SAMPLE_TEXTURE2D(tHali,sampler_tHali,gir.vU).rgb; float l=dot(c,float3(0.3,0.59,0.11)); float4 il=SAMPLE_TEXTURE2D(tIlmek,sampler_tIlmek,gir.vU*float2(14.0,19.0)); c=lerp(c,float3(l,l,l)*float3(1.05,0.96,0.82)+0.10,0.55)*(0.72+0.36*il.b);
                float3 N=normalize(-gir.vN); float d=saturate(dot(N,uGunY)*0.8+0.2)*golge(gir.vW,N); return float4(bitir(c*(uGun*d+lerp(uYer,uGok,N.y*0.5+0.5))),1.0);
            }
            float4 frag(V2F gir, bool on : SV_IsFrontFace) : SV_Target { if (!on) return Arka(gir); return On(gir); }
            ENDHLSL
        }
        Pass
        {
            Name "Golge" Tags { "LightMode"="ShadowCaster" } ZWrite On ZTest LEqual ColorMask 0 Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            float4 vert(Giris i) : SV_POSITION { float3 p=i.p, n=i.n; Sekil(p,n,i.u); return golgeYer(TransformObjectToWorld(p),TransformObjectToWorldNormal(n)); }
            half4 frag() : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
