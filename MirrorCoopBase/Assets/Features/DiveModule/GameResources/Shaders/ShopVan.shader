// The shop's van: the look of the van's own shader, with the view fade (ViewFade.hlsl) in what the camera draws.
Shader "GiveMeTheMoon/Shop Van" {
 Properties{
  _Atlas("Graphics mask",2D)="white"{}
  _Mode("Surface", Float)=0
  _Price("Price",Float)=84
  _Glow("Neon",Float)=1
 }
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry"}
 HLSLINCLUDE
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 #include "Assets/Features/CameraModule/GameResources/Shaders/ViewFade.hlsl"
 CBUFFER_START(UnityPerMaterial)
 float _Mode,_Price,_Glow;
 CBUFFER_END
 TEXTURE2D(_Atlas); SAMPLER(sampler_Atlas);
 struct Vert {float4 p:POSITION; float3 n:NORMAL; float4 c:COLOR; float2 uv:TEXCOORD0; float2 id:TEXCOORD1; float2 ink:TEXCOORD2; float2 extra:TEXCOORD3;};
 struct Vary {float4 p:SV_POSITION; float3 w:TEXCOORD0; half3 n:TEXCOORD1; half3 c:COLOR; float2 uv:TEXCOORD2; float2 id:TEXCOORD3; float3 ink:TEXCOORD4; float h:TEXCOORD5;};
 Vary vert(Vert i){
  Vary o;
  if(_Mode==1 && i.ink.y>.999 && i.id.y>=0)
    i.p.z+=i.ink.x*(_Price<100?1:(_Price<1000?.5:0));
  o.w=TransformObjectToWorld(i.p.xyz);o.p=TransformWorldToHClip(o.w);
  o.n=TransformObjectToWorldNormal(i.n);o.c=i.c.rgb;o.id=i.id;
  o.ink=float3(i.ink,i.extra.x);o.h=i.extra.y;o.uv=i.uv;
  if(i.id.y>.5){
    float place=round(i.id.y);
    float tile=fmod(floor(_Price/place),10);
    if(_Price<place && place>1)tile=max(_Price,1)<place*.1?13:10;
    o.uv.x+=tile*.0703125;
  }
  return o;
 }
 half coverage(Vary i){
   if(_Mode!=1)return 1;
   half mask=SAMPLE_TEXTURE2D(_Atlas,sampler_Atlas,i.uv).r;
   // The source atlas uses a solid rectangle for 1. Shape it inside its own cell.
   if(i.id.y>.5 && i.uv.x>72./1024 && i.uv.x<144./1024){
    float2 px=i.uv*1024-float2(72,192);
    float stem=8-abs(px.x-37);
    float foot=min(20-abs(px.x-36),16-px.y);
    float flag=min(12-abs(px.x-27),8-abs(px.y-51-.72*px.x));
    mask*=saturate(.5+max(stem,max(foot,flag))/max(1.,fwidth(px.x)));
   }
   if(i.id.y>-.5)clip(mask-.42);
   return mask;
 }
 half4 depthOnly(Vary i):SV_Target {coverage(i);return 0;}
 half4 fadedDepthOnly(Vary i):SV_Target {ApplyViewFade(i.p);coverage(i);return 0;}
 half4 fadedDepthNormals(Vary i, FRONT_FACE_TYPE side:FRONT_FACE_SEMANTIC):SV_Target {
  ApplyViewFade(i.p);coverage(i);
  return half4(normalize(i.n)*IS_FRONT_VFACE(side,1,-1),0);
 }
 ENDHLSL
 Pass {
 Tags {"LightMode"="UniversalForwardOnly"}
 Cull Off
 HLSLPROGRAM
 #pragma target 3.5
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
 #pragma multi_compile _ _ADDITIONAL_LIGHTS
 #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
 #pragma multi_compile_fragment _ _SHADOWS_SOFT
 #pragma multi_compile_fog
 static const float4 neon[23]={float4(0.90755,0.36859,0.04299,0),
float4(0.59894,0.05459,0.02899,0),
float4(0.00503,0.01518,0.03423,0),
float4(1,0.74453,0.40983,0),
float4(0.03288,0.49362,0.37362,0),
float4(0.07176,0.96581,0.9743,2.60001),
float4(0.03561,0.01518,0.02776,0),
float4(0.22714,0.30663,0.33446,0),
float4(1,0.52952,0.0869,3),
float4(1,0.04943,0.13035,2.19999),
float4(0.07176,0.96581,0.9743,0.57999),
float4(1,0.37,0.06,0.7599899999999999),
float4(1,0.59,0.15,0.7599899999999999),
float4(0.95,0.17,0.035,0.7599899999999999),
float4(1,0.094,0.048,2.55),
float4(0.01188,0.05459,0.09627,0),
float4(0.81996,0.10616,0.1361,0),
float4(1,0.043,0.038,1.16001),
float4(1,0.08,0.033,0.26000999999999996),
float4(0.53,0.47,0.345,0.14001000000000002),
float4(0.102,0.257,0.33,0.29001),
float4(1,0.34,0.088,1.13001),
float4(0.96,0.51,0.18,0.65001)};
 half4 frag(Vary i, FRONT_FACE_TYPE side:FRONT_FACE_SEMANTIC):SV_Target {
  ApplyViewFade(i.p);
  half a=coverage(i);
  int k=clamp((int)round(i.id.x),0,22);
  SurfaceData s=(SurfaceData)0;
  s.albedo=i.id.y<-.5?lerp(i.c,i.ink,a):i.c;
  s.metallic=k==15?.35:((k==7||k==19||k==20)?.46:0);
  s.smoothness=.66;s.occlusion=1;s.alpha=1;
  s.emission=neon[k].rgb*neon[k].a*_Glow;
  if(_Mode==2){
   float z=i.h;
   half3 c=lerp(half3(.015,.026,.064),half3(.023,.064,.122),saturate(z/.42));
   c=lerp(c,half3(.063,.146,.26),saturate((z-.42)/.26));
   c=lerp(c,half3(.116,.244,.38),saturate((z-.68)/.03));
   c=lerp(c,half3(.079,.137,.25),saturate((z-.71)/.17));
   s.albedo=lerp(c,half3(.014,.032,.085),saturate((z-.88)/.12));s.smoothness=.755;s.metallic=.35;
  }
  InputData d=(InputData)0;
  d.positionWS=i.w;d.normalWS=normalize(i.n)*IS_FRONT_VFACE(side,1,-1);
  d.viewDirectionWS=GetWorldSpaceNormalizeViewDir(i.w);
  d.bakedGI=SampleSH(d.normalWS);d.shadowCoord=TransformWorldToShadowCoord(i.w);
  d.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(i.p);d.shadowMask=1;
  half4 col=UniversalFragmentPBR(d,s);
  col.rgb=MixFog(col.rgb,ComputeFogFactor(TransformWorldToHClip(i.w).z));
  return col;
 }
 ENDHLSL
 }
 Pass {
 Tags {"LightMode"="ShadowCaster"}
 ColorMask 0
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment depthOnly
 ENDHLSL
 }
 Pass {
 Tags {"LightMode"="DepthOnly"}
 ColorMask 0
 Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment fadedDepthOnly
 ENDHLSL
 }
 // The scene's depth comes from this one while anything asks for normals (the ambient occlusion does): without it the
 // light of the background is drawn over the van.
 Pass {
 Tags {"LightMode"="DepthNormalsOnly"}
 Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment fadedDepthNormals
 ENDHLSL
 }
 }
}
