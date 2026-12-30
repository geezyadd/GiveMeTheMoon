// The space ship's hull: the look of the pack's own shader (PLX/Sparrow/Hull, compare them again when the pack is updated) with the
// dissolve (Dissolve.hlsl), so PlaneDissolve needs no other material for it. It also writes the depth and casts a shadow.
Shader "GiveMeTheMoon/Space Ship Hull" {
Properties {
[HideInInspector] _Cull("Cull", Float) = 2.0
_Dissolve("Gone (0 whole, 1 gone)", Range(0.0, 1.0)) = 0.0
_DissolveScale("Holes per metre", Float) = 1.6
_DissolveEdge("Glowing edge", Range(0.0, 0.5)) = 0.12
[HDR] _DissolveColor("Edge color", Color) = (0.2, 2.4, 3.2, 1)
[NoScaleOffset] _Sparrow_Flight("Sparrow_Flight",2D)="black"{}
[NoScaleOffset] _Avatar("Avatar",2D)="black"{}
[NoScaleOffset] _Dash("Dash",2D)="black"{}
[NoScaleOffset] _Core("Core",2D)="black"{}
[NoScaleOffset] _Vent("Vent",2D)="black"{}
[NoScaleOffset] _Seat("Seat",2D)="black"{}
_Hue("Hue (neutral 0.5)",Range(0,1))=0.5
_Saturation("Saturation",Range(0,2))=1
_Value("Value",Range(0,2))=1
_Glow("Emission",Range(0,4))=1
}
SubShader { Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" } Cull Back
Pass { Tags { "LightMode"="UniversalForwardOnly" }
HLSLPROGRAM
#pragma target 3.5
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
#include "Assets/Features/PlaneModule/GameResources/Shaders/Dissolve.hlsl"
#define CLIPPOS(p) TransformObjectToHClip(p.xyz)
#define WNORMAL(n) TransformObjectToWorldNormal(n)
#define WPOS(p) TransformObjectToWorld(p.xyz)

CBUFFER_START(UnityPerMaterial)
float _Hue, _Saturation, _Value, _Glow, _Opacity;
CBUFFER_END
TEXTURE2D(_Sparrow_Flight); SAMPLER(sampler_Sparrow_Flight);
TEXTURE2D(_Avatar); SAMPLER(sampler_Avatar);
TEXTURE2D(_Dash); SAMPLER(sampler_Dash);
TEXTURE2D(_Core); SAMPLER(sampler_Core);
TEXTURE2D(_Vent); SAMPLER(sampler_Vent);
TEXTURE2D(_Seat); SAMPLER(sampler_Seat);
struct InputV { float4 p:POSITION; float3 n:NORMAL; float2 uv:TEXCOORD0; float2 rg:TEXCOORD1; float2 bi:TEXCOORD2; };
struct V { float4 p:SV_POSITION; float3 n:TEXCOORD0; float2 uv:TEXCOORD1; float4 paint:TEXCOORD2; float3 world:TEXCOORD3; float3 cut:TEXCOORD4; };
V vert(InputV a){
 V o; o.p=CLIPPOS(a.p); o.n=WNORMAL(a.n); o.uv=a.uv; o.paint=float4(a.rg,a.bi); o.world=WPOS(a.p);o.cut=DissolvePosition(a.p.xyz);return o;
}
// Base cobalt stays in B > G > R order throughout the master gradient.
float3 tint(float3 c){
 float h=(4+(c.r-c.g)/max(c.b-c.r,1e-6))/6+_Hue-.5;
 float sat=saturate((1-c.r/c.b)*_Saturation);
 float3 wheel=saturate(abs(frac(h+float3(0,2.0/3,1.0/3))*6-3)-1);
 return c.b*_Value*lerp(float3(1,1,1),wheel,sat);
}
float4 frag(V i):SV_Target {
 half edge=ApplyDissolve(i.cut);
 float3 n=normalize(i.n), viewDir=normalize(_WorldSpaceCameraPos.xyz-i.world);
 float3 gradientRGB=i.paint.rgb;
 float3 rgb=0, emissionRGB=0;float opacity=1;

 int id=(int)round(i.paint.w);
 float3 blue=float3(.051,.229,.87), graphite=float3(.048,.073,.142), ivory=float3(1,.884,.656);
 float ink=smoothstep(.310,.415,dot(tint(blue),float3(.2126,.7152,.0722)));
 float3 baseRGB=ivory;
 if(id==3)baseRGB=float3(.99,.43,.062);
 if(id==4){baseRGB=float3(1,.286,.03);emissionRGB=2.06*float3(1,.21,.008);}
 if(id==5)baseRGB=float3(.03,.06,.10);
 if(id==6)baseRGB=graphite;
 if(id==7)baseRGB=float3(.012,.021,.038);
 if(id==8)baseRGB=float3(.041,.06,.09);
 if(id==9)baseRGB=float3(.125,.179,.254);
 if(id==10)baseRGB=float3(.082,.118,.18);
 if(id==12){baseRGB=float3(.01,.74,1);emissionRGB=2.06*float3(.01,.72,1);}
 if(id==14)baseRGB=float3(.161,.23,.336);
 if(id==15)baseRGB=lerp(ivory,graphite,ink);
 rgb=id<=2?tint(blue*gradientRGB):baseRGB*gradientRGB;
 float2 uv=i.uv;
 float4 mark=0;
 float2 dx=ddx(uv),dy=ddy(uv);
 if(id==1)mark=SAMPLE_TEXTURE2D_GRAD(_Sparrow_Flight,sampler_Sparrow_Flight,uv,dx,dy);
 if(id==2)mark=SAMPLE_TEXTURE2D_GRAD(_Avatar,sampler_Avatar,uv,dx,dy);
 if(id==5)mark=SAMPLE_TEXTURE2D_GRAD(_Dash,sampler_Dash,uv,dx,dy);
 if(id==8)mark=SAMPLE_TEXTURE2D_GRAD(_Core,sampler_Core,uv,dx,dy);
 if(id==9)mark=SAMPLE_TEXTURE2D_GRAD(_Seat,sampler_Seat,uv,dx,dy);
 if(id==10)mark=SAMPLE_TEXTURE2D_GRAD(_Vent,sampler_Vent,uv,dx,dy);
 if(any(uv<0)||any(uv>1))mark=0;
 #ifdef UNITY_COLORSPACE_GAMMA
 mark.rgb=pow(max(mark.rgb,0),2.2);
 #endif
 if(id==1)mark.rgb=lerp(mark.rgb,graphite,ink*saturate((mark.b-.05)/.27));
 if(id==8)emissionRGB=1.75*mark.rgb;
 rgb=lerp(rgb,mark.rgb,mark.a);
 emissionRGB*=_Glow;
Light key=GetMainLight();float3 L=key.direction, powerRGB=key.color;float3 ambientRGB=SampleSH(n);
 float lit=saturate(dot(n,L));
 float spec=pow(saturate(dot(n,normalize(L+viewDir))),24)*.065*lit;
 float3 result=rgb*(max(ambientRGB,float3(.24,.25,.29))+lit*powerRGB*.72)+powerRGB*spec+emissionRGB;
 result=lerp(result,_DissolveColor.rgb,edge);
 #ifdef UNITY_COLORSPACE_GAMMA
 result=pow(max(result,0),1.0/2.2);
 #endif
 return float4(result,opacity);
}
ENDHLSL
}
// Without these two the haze and the occlusion are drawn over the ship as if it were not there: it looks see-through.
UsePass "GiveMeTheMoon/Retro Aircraft/DEPTHNORMALS"
UsePass "GiveMeTheMoon/Retro Aircraft/DEPTHONLY"
UsePass "Universal Render Pipeline/Lit/SHADOWCASTER"
}
Fallback Off
}
