// Yikama izi benzetimi. iz: R kopuk kalinligi, G su, B kirlilik (zemin alani x -7..7, z -12..12). yon: RG hav yonu. buyut: 32x40 kir hucrelerini yumusak buyutur.
Shader "Hidden/PH/Iz"
{
    Properties { _MainTex ("", 2D) = "black" {} }
    CGINCLUDE
    #include "UnityCG.cginc"
    sampler2D _MainTex; float4 _MainTex_TexelSize; float4 _D[24]; float4 _E[24]; int _N; float4 _Z; float4 _Gider; sampler2D _Gur;
    struct V { float4 h : SV_POSITION; float2 u : TEXCOORD0; };
    V vert(appdata_img i) { V o; o.h=UnityObjectToClipPos(i.vertex); o.u=i.texcoord; return o; }
    float rast(float2 p) { return frac(sin(dot(p,float2(12.9898,78.233))+_Z.y*7.13)*43758.5453); }
    ENDCG
    SubShader
    {
        ZTest Always ZWrite Off Cull Off Blend Off
        Pass   // 0: iz adimi (akis + kuruma + damgalar)
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            float4 frag(V i) : SV_Target
            {
                float dt=_Z.x; float2 p=float2(i.u.x*14.0-7.0,i.u.y*24.0-12.0); float2 q=max(abs(p)-float2(4.0,5.5),0.0); float ic=step(length(q),0.02);          // hali ustunde mi
                float2 g=_Gider.xy-p; float gd=length(g)+0.001; float2 yon=g/gd; float n1=tex2D(_Gur,p*0.11).r-0.5, n2=tex2D(_Gur,p*0.13+0.4).g-0.5;
                float2 kac=normalize(p*float2(1.0,0.75)+float2(0.001,0.001)); float2 v=ic>0.5?(yon*0.35+kac*0.30)*_Gider.z:(yon*1.35+float2(n1,n2)*1.6)*saturate(gd*1.2); float4 su0=tex2D(_MainTex,i.u); v*=0.25+0.9*su0.g; v+=float2(n1,n2)*0.25*su0.g;
                float2 geri=i.u-v*dt/float2(14.0,24.0); float4 c=tex2D(_MainTex,geri); float4 kom=(tex2D(_MainTex,geri+float2(_MainTex_TexelSize.x,0))+tex2D(_MainTex,geri-float2(_MainTex_TexelSize.x,0))+tex2D(_MainTex,geri+float2(0,_MainTex_TexelSize.y))+tex2D(_MainTex,geri-float2(0,_MainTex_TexelSize.y)))*0.25;
                c.g=lerp(c.g,kom.g,saturate(dt*(ic>0.5?1.2:3.0))); c.r=lerp(c.r,kom.r,saturate(dt*0.35)); c.b=lerp(c.b,kom.b,saturate(dt*1.0)); float yut=1.0-saturate((gd-0.55)*2.5);   // gider yutar
                float kal=0.45+1.1*saturate((tex2D(_Gur,p*0.29).g-0.25)*2.0); c.r-=dt*kal*(ic>0.5?_Z.z+min(_Z.z*10.7,4.5)*c.r:0.10+0.35*c.r)+yut*dt*3.0*c.r; c.g-=dt*(ic>0.5?_Z.w:0.075)+yut*dt*1.0*c.g; c.b-=dt*(ic>0.5?0.03:0.05);
                for (int k=0;k<_N;k++)
                {
                    float4 d=_D[k], e=_E[k]; float2 r=p-d.xy; float a=1.0-saturate(dot(r,r)/(d.z*d.z)); if (a<=0.0) continue; a=a*(2.0-a); float ben=0.55+0.9*tex2Dlod(_Gur,float4(p*0.37+d.w,0,0)).g;
                    c.r=e.x>=1.0?max(c.r,(e.x-1.0)*saturate(a*ben*1.6)):e.x>=0.0?max(c.r,c.r+(e.x-c.r)*saturate(a*ben*0.34)):c.r*(1.0+e.x*a); c.g=saturate(c.g+e.y*a); c.b=lerp(c.b,e.z,saturate(a*e.w));
                }
                // hortum kopugu kenara iter: halka
                float4 s=saturate(c); s+=(rast(i.u*913.0)-0.5)/255.0*_Gider.w; s.a=1; return s;
            }
            ENDCG
        }
        Pass   // 1: hav yonu
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            float4 frag(V i) : SV_Target
            {
                float4 c=tex2D(_MainTex,i.u); float2 p=float2(i.u.x*8.0-4.0,i.u.y*11.0-5.5);
                for (int k=0;k<_N;k++) { float4 d=_D[k], e=_E[k]; float2 r=p-d.xy; float a=1.0-saturate(dot(r,r)/(d.z*d.z*1.15)); c.rg=lerp(c.rg,e.xy*0.5+0.5,saturate(a*2.4)*saturate(e.z)); }
                return c;
            }
            ENDCG
        }
        Pass   // 2: buyut (B-spline)
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            float4 frag(V i) : SV_Target
            {
                float2 b=_MainTex_TexelSize.zw, x=i.u*b-0.5, f=frac(x); x-=f; float2 w0=(1-f)*(1-f)*(1-f)/6, w1=(4-6*f*f+3*f*f*f)/6, w3=f*f*f/6, w2=1-w0-w1-w3; float2 g0=w0+w1, g1=w2+w3; float2 h0=(x+w1/g0-0.5)/b, h1=(x+w3/g1+1.5)/b;
                float4 s=(tex2D(_MainTex,float2(h0.x,h0.y))*g0.x+tex2D(_MainTex,float2(h1.x,h0.y))*g1.x)*g0.y+(tex2D(_MainTex,float2(h0.x,h1.y))*g0.x+tex2D(_MainTex,float2(h1.x,h1.y))*g1.x)*g1.y; return lerp(s,tex2D(_MainTex,i.u),0.25);
            }
            ENDCG
        }
    }
}
