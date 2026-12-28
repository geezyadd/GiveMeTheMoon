// The space ship's glass: the look of the pack's own shader (PLX/Sparrow/Glass, compare them again when the pack is updated) with the
// dissolve (Dissolve.hlsl), so PlaneDissolve needs no other material for it.
Shader "GiveMeTheMoon/Space Ship Glass" {
Properties {
_Dissolve("Gone (0 whole, 1 gone)", Range(0.0, 1.0)) = 0.0
_DissolveScale("Holes per metre", Float) = 1.6
_DissolveEdge("Glowing edge", Range(0.0, 0.5)) = 0.12
[HDR] _DissolveColor("Edge color", Color) = (0.2, 2.4, 3.2, 1)
_Opacity("Amber glass",Range(0,1))=0.145
}
SubShader { Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" } Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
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

 rgb=float3(.94,.33,.04)*gradientRGB;
 opacity=_Opacity;
 if(dot(viewDir,n)<0)n=-n;
Light key=GetMainLight();float3 L=key.direction, powerRGB=key.color;float3 ambientRGB=SampleSH(n);
 float lit=saturate(dot(n,L));
 float spec=pow(saturate(dot(n,normalize(L+viewDir))),24)*.065*lit;
 float3 result=rgb*(max(ambientRGB,float3(.24,.25,.29))+lit*powerRGB*.72)+powerRGB*spec+emissionRGB;
 result=lerp(result,_DissolveColor.rgb,edge);
 #ifdef UNITY_COLORSPACE_GAMMA
 result=pow(max(result,0),1.0/2.2);
 #endif
 return float4(result,max(opacity,edge));
}
ENDHLSL
}
}
Fallback Off
}
