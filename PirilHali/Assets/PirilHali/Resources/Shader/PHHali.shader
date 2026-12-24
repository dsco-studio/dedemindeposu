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
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            TEXTURE2D(tHali); SAMPLER(sampler_tHali); TEXTURE2D(tKirA); SAMPLER(sampler_tKirA); TEXTURE2D(tKirB); SAMPLER(sampler_tKirB); TEXTURE2D(tYon); SAMPLER(sampler_tYon); TEXTURE2D(tTel); SAMPLER(sampler_tTel); TEXTURE2D(tCamur); SAMPLER(sampler_tCamur);
            struct V2F { float4 h : SV_POSITION; float3 vW : TEXCOORD0; float3 vN : TEXCOORD1; float2 vU : TEXCOORD2; };
            V2F vert(Giris i) { V2F o; float3 p=i.p, n=i.n; Sekil(p,n,i.u); o.vW=TransformObjectToWorld(p); o.vN=TransformObjectToWorldNormal(n); o.h=TransformWorldToHClip(o.vW); o.vU=i.u; return o; }
            float4 On(V2F gir) { float4 cikti;
  float2 p=gir.vU*float2(8.0,11.0); float4 g1=SAMPLE_TEXTURE2D(tGur, sampler_tGur, p*0.105), g2=SAMPLE_TEXTURE2D(tGur, sampler_tGur, p*0.41+0.3);
  float2 kay=(float2(g1.g,g2.g)-0.5)*0.045+(float2(g2.r,g2.b)-0.5)*0.022; float2 ku=gir.vU+kay*float2(1.0,0.8);
  float4 A=SAMPLE_TEXTURE2D(tKirA, sampler_tKirA, ku)*uKirli, B=SAMPLE_TEXTURE2D(tKirB, sampler_tKirB, ku)*uKirli; float4 iz=SAMPLE_TEXTURE2D(tIz, sampler_tIz, float2((gir.vW.x+7.0)/14.0,(gir.vW.z+12.0)/24.0))*uKirli;
  float4 il=SAMPLE_TEXTURE2D(tIlmek, sampler_tIlmek, p*float2(1.0,1.12)); float3 V=normalize(uGoz-gir.vW);
  float gt=g1.r*0.45+g2.g*0.35+g2.a*0.20;
  
  float3 hal=SAMPLE_TEXTURE2D(tHali, sampler_tHali, gir.vU).rgb; hal=kareT(hal); float lum=dot(hal,float3(0.3,0.59,0.11));
  float2 yon=SAMPLE_TEXTURE2D(tYon, sampler_tYon, gir.vU).rg*2.0-1.0; float kad=dot(yon,normalize(float2(0.55,-0.83)));
  float3 n=float3((il.rg*2.0-1.0)*0.75,1.0); float ilm=il.b; float3 c=hal*lerp(0.62,1.12,ilm)*(0.93+0.14*il.a); c*=1.0+kad*0.17; n.xy+=yon*0.16;
  float par=0.0, yan=0.0; float su=iz.g; float islak=smoothstep(0.08,0.55,su);
  
  float s=B.r; float ks=smoothstep(0.10,0.30,s+(gt-0.5)*0.35); float3 leke=float3(0.115,0.008,0.022); c=lerp(c,lerp(c*float3(0.42,0.10,0.14),leke,0.45+0.45*s),ks*0.95);
  float kf=A.b; float kk=smoothstep(0.09,0.20,kf+(gt-0.5)*0.22); float hal2=kk*(1.0-smoothstep(0.22,0.50,kf+(g2.b-0.5)*0.25)); c=lerp(c,c*float3(0.34,0.19,0.09)+float3(0.020,0.008,0.002),kk*(0.72+0.28*hal2)); c*=1.0-hal2*0.38;
  float by=B.b; float kb=smoothstep(0.16,0.24,by+(gt-0.5)*0.16); float kalB=smoothstep(0.16,0.60,by+(g2.r-0.5)*0.3);
  if(kb>0.0){ float2 e=float2(0.006,0.0); float2 gb=float2(SAMPLE_TEXTURE2D(tKirB, sampler_tKirB, ku+e.xy).b-SAMPLE_TEXTURE2D(tKirB, sampler_tKirB, ku-e.xy).b,SAMPLE_TEXTURE2D(tKirB, sampler_tKirB, ku+e.yx).b-SAMPLE_TEXTURE2D(tKirB, sampler_tKirB, ku-e.yx).b); c=lerp(c,kare(uBoyaR.rgb)*(0.80+0.35*kalB),kb); n=lerp(n,float3(-gb*2.4+(g2.rb-0.5)*0.35,1.0),kb*0.92); par=max(par,kb*0.85); }
  
  float m=B.g; float km=smoothstep(0.08,0.55,m*0.95+(g2.b-0.42)*0.95)*smoothstep(0.03,0.16,m); float4 gm=SAMPLE_TEXTURE2D(tGur, sampler_tGur, p*1.25); c=lerp(c,lerp(float3(0.055,0.105,0.040),float3(0.24,0.33,0.16),gm.b*0.8+gm.a*0.2),km*0.92); n=lerp(n,float3((gm.rg-0.5)*1.9,1.0),km*0.8);
  
  float t=A.r; float kt=smoothstep(0.03,0.40,t+(gt-0.5)*0.42); float3 toz=lerp(float3(0.225,0.165,0.100),float3(0.40,0.31,0.205),g1.r*0.65+g2.r*0.35); toz*=0.82+0.36*SAMPLE_TEXTURE2D(tGur, sampler_tGur, p*2.1).a; float2 kp=p*0.70; float4 kt4=SAMPLE_TEXTURE2D(tKopuk, sampler_tKopuk, kp); float3 kr3=rast3(floor(kp)+float2(7.0,7.0)); float kr=frac(kt4.a+kr3.x); float ben=step(0.905,kr)*smoothstep(0.60,0.74,kt4.b)*smoothstep(0.22,0.50,t+(g2.g-0.5)*0.5); toz*=0.90+0.22*g2.b; toz=lerp(toz,lerp(float3(0.120,0.080,0.048),float3(0.300,0.235,0.165),frac(kr*37.0)),ben*0.80);
  float ort=kt*(0.66+0.24*g1.b); float3 gri=lerp(c,float3(lum,lum,lum)*float3(0.75,0.66,0.53),0.65); c=lerp(c,lerp(gri,toz,ort),kt); n.xy*=1.0-0.55*kt; n.xy=lerp(n.xy,(kt4.rg*2.0-1.0)*1.1,ben*kt); float4 cm=SAMPLE_TEXTURE2D(tCamur, sampler_tCamur, p*0.55); n.xy+=(cm.rg*2.0-1.0)*0.30*kt;
  
  float q=A.g; float yq=q*1.15+(cm.b-0.5)*0.55+(g1.g-0.5)*0.30; float kq=smoothstep(0.20,0.29,yq); float isq=doy(B.a*1.4);
  if(kq>0.0){ float2 e=float2(0.007,0.0); float2 gq=float2(SAMPLE_TEXTURE2D(tKirA, sampler_tKirA, ku+e.xy).g-SAMPLE_TEXTURE2D(tKirA, sampler_tKirA, ku-e.xy).g,SAMPLE_TEXTURE2D(tKirA, sampler_tKirA, ku+e.yx).g-SAMPLE_TEXTURE2D(tKirA, sampler_tKirA, ku-e.yx).g); float ic2=smoothstep(0.22,0.62,yq);
    float3 kuru=lerp(float3(0.165,0.090,0.042),float3(0.300,0.185,0.098),cm.b*0.75+g2.r*0.25)*(1.0-0.72*cm.a*(1.0-isq)); float3 yas=lerp(float3(0.060,0.030,0.013),float3(0.120,0.066,0.032),cm.b); c=lerp(c*(1.0-0.45*smoothstep(0.08,0.20,yq)),lerp(kuru,yas,isq),kq);
    n=lerp(n,float3((cm.rg*2.0-1.0)*(1.10+0.4*ic2)-gq*3.2*(1.0-ic2*0.6),1.0),kq); par=lerp(par,0.10+0.80*isq,kq); }
  
  float h=A.a; if(h>0.02){ float4 tl=SAMPLE_TEXTURE2D(tTel, sampler_tTel, p*0.33), t2=SAMPLE_TEXTURE2D(tTel, sampler_tTel, p.yx*0.35+0.41); float o1=tl.r*smoothstep(0.0,0.12,h*1.15-tl.g), o2=t2.r*smoothstep(0.0,0.12,h*1.15-t2.g); float og=max(SAMPLE_TEXTURE2D(tTel, sampler_tTel, p*0.33+float2(-0.004,0.007)).r*step(tl.g,h*1.1),0.0); c*=1.0-(0.30*og+0.22*smoothstep(0.1,0.7,h))*h; float o=max(o1,o2); float ust=step(o2,o1), oba=SAMPLE_TEXTURE2D(tGur, sampler_tGur, p*0.16+0.3).r; c=lerp(c,kare(uTuyR.rgb)*(0.62+0.95*lerp(t2.g,tl.g,ust))*lerp(0.70,1.06,ust)*(0.72+0.56*oba),o*0.95); n.xy=lerp(n.xy,(o1>o2?tl.ba:t2.ba)*2.0-1.0,o*0.8); }
  
  c*=lerp(1.0,0.60,islak*(1.0-kb*0.6)); par=max(par,islak*0.42); float film=smoothstep(0.55,0.95,su)*(1.0-kq);
  float2 dal=(SAMPLE_TEXTURE2D(tGur, sampler_tGur, p*0.23+float2(uZaman*0.02,-uZaman*0.05)).rg-0.5)+(SAMPLE_TEXTURE2D(tGur, sampler_tGur, p*0.37+float2(-uZaman*0.03,-uZaman*0.03)).gr-0.5); n.xy=lerp(n.xy,n.xy*0.35+dal*0.55,film);
  float3 N=normalize(gir.vN+float3(n.x,0.0,n.y)*0.62); float3 L=uGunY;
  float gol=golge(gir.vW,float3(0.0,1.0,0.0)); float nl=dot(N,L); float d=doy((nl+0.18)/1.18); float ao=lerp(0.70,1.0,ilm*(1.0-kt)+kt)*lerp(0.55,1.0,smoothstep(0.0,0.012,min(min(gir.vU.x,1.0-gir.vU.x),min(gir.vU.y,1.0-gir.vU.y))));
  float3 rs=c*(uGun*d*gol+lerp(uYer,uGok,N.y*0.5+0.5)*ao); float3 H=normalize(L+V); float nh=max(dot(N,H),0.0); float fr=gpow(1.0-max(dot(N,V),0.0),5.0);
  rs+=uGun*gpow(nh,lerp(18.0,160.0,par))*lerp(0.018,0.95,par)*max(nl,0.0); float3 R=reflect(-V,N); rs+=gokyuzu(R)*(0.03+0.97*fr)*par*0.85; float tuyk=kare(1.0-max(dot(normalize(gir.vN),V),0.0)); rs+=c*tuyk*0.35;
  float bant=(gir.vU.x+gir.vU.y*0.55-uParla.x)/uParla.y; rs+=(c*2.2+float3(0.10,0.09,0.06))*exp(-bant*bant)*uParla.z*lerp(0.55,1.25,ilm);
  
  if(iz.r>0.015){ float ss=sabunluSu(iz.r)*(0.75+0.5*g2.g); rs=lerp(rs,lerp(float3(0.60,0.66,0.72),float3(0.42,0.34,0.25),doy(iz.b*0.8))*(uGun*0.42*gol+uGok*0.75),ss);
    float yk,kim; float4 ko=kopukHesap(iz.r,p*0.5,yk,kim); if(ko.w>0.0){ float2 e=float2(0.012,0.0); float2 iu=float2((gir.vW.x+7.0)/14.0,(gir.vW.z+12.0)/24.0); float2 gk=float2(SAMPLE_TEXTURE2D(tIz, sampler_tIz, iu+e.xy).r-SAMPLE_TEXTURE2D(tIz, sampler_tIz, iu-e.xy).r,SAMPLE_TEXTURE2D(tIz, sampler_tIz, iu+e.yx*0.6).r-SAMPLE_TEXTURE2D(tIz, sampler_tIz, iu-e.yx*0.6).r); float3 KN=normalize(float3(ko.x-gk.x*1.6,1.05,ko.y-gk.y*1.6)); rs=lerp(rs*(1.0-0.30*ko.w),kopukRenk(KN,V,yk,iz.r,iz.b*0.55,lerp(0.55,1.0,gol),kim),ko.w); } }
  cikti=float4(rs,1.0);
 return float4(bitir(cikti.rgb),1.0); }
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
