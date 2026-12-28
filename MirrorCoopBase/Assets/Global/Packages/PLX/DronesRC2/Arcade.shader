Shader "PLX/Space Drones RC2/Arcade" {
Properties {
_MainTex("Paint and decals",2D)="black"{}
_Mask("Emission / replace eyes here",2D)="white"{}
_Gain("Emission strength",Range(0,10))=0
[HDR]_Glow("Signal",Color)=(0,0,0,1)
[HideInInspector]_Tile("Tile",Vector)=(1,1,0,0)
[HideInInspector]_Channel("Channel",Vector)=(1,0,0,0)
[HideInInspector]_Params("Texture, hose, eyes, roughness",Vector)=(0,0,0,0.5)
_Base("Screen base",Color)=(0,0,0,1)
_Opacity("Opacity",Range(0,1))=1
[HideInInspector]_Src("Src",Float)=1
[HideInInspector]_Dst("Dst",Float)=0
[HideInInspector]_Write("Write",Float)=1
}
SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass {
 Tags {"LightMode"="UniversalForwardOnly"}
 Blend [_Src] [_Dst]
 ZWrite [_Write]
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.0
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 sampler2D _MainTex,_Mask;
 float4 _Glow,_Tile,_Channel,_Params,_Base;
 float _Gain,_Opacity;
 struct InputDataPLX {float4 vertex:POSITION; float3 normal:NORMAL; float4 color:COLOR;float2 uv:TEXCOORD0;};
 struct V {float4 pos:SV_POSITION;float3 norm:TEXCOORD1;float3 view:TEXCOORD2;float4 color:COLOR;float2 uv:TEXCOORD0;};
 V vert(InputDataPLX i){
 V o;o.pos=TransformObjectToHClip(i.vertex.xyz);o.norm=TransformObjectToWorldNormal(i.normal);o.view=GetWorldSpaceViewDir(TransformObjectToWorld(i.vertex.xyz));o.color=i.color;o.uv=i.uv;return o;}
 float4 frag(V i):SV_Target{
 float2 p=i.uv;if(_Params.y>0.5)p.y=frac(p.y*2);
 float2 uv=p*_Tile.xy+_Tile.zw;
 float4 a=tex2D(_MainTex,uv);
 float3 col=lerp(i.color.rgb,a.rgb,a.a*_Params.x)*lerp(1.0,2.3,_Params.y);
 col=lerp(col,_Base.rgb,_Params.z);
 float3 n=normalize(i.norm),v=normalize(i.view);
 Light sun=GetMainLight();float3 l=sun.direction;
 float3 light=SampleSH(n)+sun.color*saturate(dot(n,l));
 float spec=pow(saturate(dot(n,normalize(l+v))),32)*.22*(1-_Params.w);
 float signal=dot(tex2D(_Mask,uv),_Channel);
 return float4(col*max(light,.13)+spec+_Glow.rgb*_Gain*signal,_Opacity);
 }
 ENDHLSL
 }
}
}
