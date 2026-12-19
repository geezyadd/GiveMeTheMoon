Shader "Living/Blue Drift Macro MT01" {
 Properties {
 _Slate("Offset XYZ and contrast W",Vector)=(0,0,0,1)
 _Density("Cell density",Float)=.05
 _Cold("Cool rock",Vector)=(.66,.97,1.34,1)
 _Warm("Warm rock",Vector)=(1.34,1.04,.69,1)
 _Layer("Shade and haze",Vector)=(1,1,0,0)
 _Haze("Blue Drift haze",Range(0,1))=1
 _Detail("Stone variation",Range(0,1.5))=1
 }
 SubShader {
 Tags { "Queue"="Geometry" "RenderType"="Opaque" }
 HLSLINCLUDE
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 CBUFFER_START(UnityPerMaterial)
 float4 _Slate,_Warm,_Cold,_Layer;
 float _Density,_Haze,_Detail;
 CBUFFER_END
 struct Input {float4 p:POSITION;float3 n:NORMAL;float4 c:COLOR;};
 struct Vary {float4 pos:SV_POSITION;float3 w:TEXCOORD0;float3 local:TEXCOORD1;float3 col:TEXCOORD2;};
 float ramp(float x,float a,float b){return saturate((x-a)/(b-a));}
 Vary vert(Input i){
 Vary o;
 o.w=TransformObjectToWorld(i.p.xyz);o.pos=TransformWorldToHClip(o.w);
 o.local=i.p.xzy*_Density+_Slate.xyz;
 float3 n=TransformObjectToWorldNormal(i.n).xzy;
 float h=saturate(.52+.41*dot(n,float3(-.45,-.41,.68))+.305*(i.c.r-.5));
 float value=.22+.18*ramp(h,0,.34)+.25*ramp(h,.34,.58)+.50*ramp(h,.58,.87)+.8*ramp(h,.87,1);
 float3 tint=lerp(_Cold.rgb,_Warm.rgb,ramp(i.c.b,.18,.86));
 float3 stone=float3(.0486,.0594,.1053)*value*lerp(1,tint,.17)*(1-.275*i.c.g+.58*(i.c.r-.5));
 // Art-directed illumination in the original Blender basis. Does not add lights to the host scene.
 float3 light=float3(1,.49,.28)*4.05*saturate(dot(n,normalize(float3(-.809,-.128,.574))));
 light+=float3(.36,.48,1)*1.4*saturate(dot(n,normalize(float3(.827,.404,.391))));
 light+=float3(.48,.51,1)*.67*saturate(dot(n,normalize(float3(.052,.983,-.174))));
 o.col=stone*(light*.287+.139)+float3(.022,.024,.054)*_Layer.x*.861*lerp(1,tint,.095);
 return o;
 }
 float3 hash3(float3 cell){
 float3 p=frac(cell*float3(.1031,.103,.0973));
 p+=dot(p,p.yxz+33.33);return frac((p.xxy+p.yxx)*p.zyx);
 }
 float2 patch(float3 p){
 float3 cell=floor(p),q=frac(p),id=0;float best=10;
 [loop]for(int z=-1;z<=1;z++)
 [loop]for(int y=-1;y<=1;y++)
 [loop]for(int x=-1;x<=1;x++){
 float3 j=float3(x,y,z);float3 d=j+hash3(cell+j)-q;float s=dot(d,d);
 if(s<best){best=s;id=cell+j;}
 }
 return hash3(id+float3(1.73,7.27,16.95)).xy;
 }
 float slate(float3 p){
 float3 axis=normalize(float3(.77,.56,.3));
 float3 q=p*cos(.51)+cross(axis,p)*sin(.51)+axis*dot(axis,p)*(1-cos(.51));
 float2 a=patch(q*float3(.72,.98,2.35));
 float b=patch(p*3.7).x;
 float coarseVal=.64+.345*ramp(a.x,0,.31)+.03*ramp(a.x,.31,.71)+.325*ramp(a.x,.71,1);
 float fineVal=.56+.43*ramp(b,0,.17)+.02*ramp(b,.17,.83)+.50*ramp(b,.83,1);
 return lerp(1,coarseVal+a.y*(fineVal-1),_Slate.w*_Detail);
 }
 float depthFade(float d){
 return .012*ramp(d,10,40)+.098*ramp(d,40,90)+.26*ramp(d,90,170)+.19*ramp(d,170,300)+.13*ramp(d,300,550)+.09*ramp(d,550,900)+.07*ramp(d,900,1500)+.07*ramp(d,1500,2600)+.04*ramp(d,2600,4500);
 }
 half4 frag(Vary i):SV_Target{
 float3 eye=_WorldSpaceCameraPos-i.w;float d=max(length(eye),.01);
 float sky=saturate(.5+.57*dot(eye.xzy/d,float3(-.42,-.59,.38)));
 float3 mist=float3(.022,.047,.106)*(.78+.48*sky)*_Layer.y;
 float fog=depthFade(d)*_Haze;
 float3 rgb=lerp(i.col*slate(i.local),mist,fog);
 #ifdef UNITY_COLORSPACE_GAMMA
 rgb=LinearToSRGB(rgb);
 #endif
 return half4(rgb,1);
 }
 ENDHLSL
 Pass {
 Name "BlueDrift" Tags { "LightMode"="SRPDefaultUnlit" }
 HLSLPROGRAM
 #pragma target 4.5
 #pragma vertex vert
 #pragma fragment frag
 ENDHLSL
 }
 Pass {
 Name "DepthOnly" Tags { "LightMode"="DepthOnly" }
 ZWrite On ColorMask 0
 HLSLPROGRAM
 #pragma vertex depthVert
 #pragma fragment depthFrag
 float4 depthVert(Input i):SV_POSITION{return TransformObjectToHClip(i.p.xyz);}
 half4 depthFrag():SV_Target{return 0;}
 ENDHLSL
 }
 }
}
