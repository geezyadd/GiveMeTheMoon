// The fir pack's shader with a DepthNormals pass added: without it the space haze takes the tree for empty space.
Shader "GiveMeTheMoon/NewYearTree"
{
    Properties
    {
        _BaseMap ("Base Color + Alpha", 2D) = "white" {}
        [Normal] _NormalMap ("Tangent Normal", 2D) = "bump" {}
        _MaskMap ("Emission / Tint / Crest Mask", 2D) = "black" {}
        _AuxMap ("Radial Veins", 2D) = "black" {}
        _Mode ("Material family", Float) = 4
        _Cutoff ("Alpha threshold", Range(0,1)) = 0.46
        _NormalStrength ("Normal strength", Range(0,2)) = 1
        _Roughness ("Roughness", Range(0,1)) = 0.77
        _Specular ("Specular IOR level", Range(0,1)) = 0.15
        _EmissionMin ("Emission input minimum", Float) = 0
        _EmissionMax ("Emission input maximum", Float) = 1
        _EmissionLow ("Emission output minimum", Float) = 0
        _EmissionHigh ("Emission output maximum", Float) = 1
        _EmissionMultiplier ("Emission multiplier", Float) = 1
        _EmissionAdd ("Emission offset", Float) = 0
        _Glow ("Global emission", Float) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        Cull Off
        ZWrite On
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
        TEXTURE2D(_NormalMap); SAMPLER(sampler_NormalMap);
        TEXTURE2D(_MaskMap); SAMPLER(sampler_MaskMap);
        TEXTURE2D(_AuxMap); SAMPLER(sampler_AuxMap);
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            float _Mode, _Cutoff, _NormalStrength, _Roughness, _Specular;
            float _EmissionMin, _EmissionMax, _EmissionLow, _EmissionHigh;
            float _EmissionMultiplier, _EmissionAdd, _Glow;
        CBUFFER_END

        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
            float4 tangentOS : TANGENT;
            float2 uv : TEXCOORD0;
            float2 veinsUV : TEXCOORD1;
            float2 plxRG : TEXCOORD2;
            float2 plxBE : TEXCOORD3;
            float2 lumenRG : TEXCOORD4;
            float2 lumenBE : TEXCOORD5;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };

        void FloraClip(float2 uv)
        {
            if (_Mode <= 3.5)
                clip(SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv).a - _Cutoff);
        }

        // UV2/UV3 carry linear RGB and HDR emission. For the crown, RGB is
        // the baked direct illumination of the local festive point lights.
        void FloraSurface(float2 uv, float2 veinsUV, float4 front, float4 back,
                          bool isFront, float facing, out float3 albedo, out float3 emission)
        {
            if (_Mode <= 3.5)
            {
                float4 tex = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv);
                clip(tex.a - _Cutoff);
                float v = max(tex.r, max(tex.g, tex.b));
                albedo = lerp(v.xxx, tex.rgb, .83) * .93;
                emission = albedo * max(front.rgb, 0) * _Glow;
            }
            else
            {
                albedo = max(front.rgb, 0);
                emission = albedo * max(front.a, 0) * _Glow;
            }
        }
        ENDHLSL

        Pass
        {
            Name "Forward"
            Tags { "LightMode"="UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex FloraVertex
            #pragma fragment FloraFragment
            #pragma multi_compile_instancing
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile _ _FORWARD_PLUS
            #pragma multi_compile_fog

            #define _SPECULAR_SETUP 1
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
                half4 tangentWS : TEXCOORD2;
                float2 uv : TEXCOORD3;
                float2 veinsUV : TEXCOORD4;
                float4 frontData : TEXCOORD5;
                float4 backData : TEXCOORD6;
                half fog : TEXCOORD7;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings FloraVertex(Attributes v)
            {
                Varyings o = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v,o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                VertexPositionInputs p = GetVertexPositionInputs(v.positionOS.xyz);
                VertexNormalInputs n = GetVertexNormalInputs(v.normalOS,v.tangentOS);
                o.positionCS=p.positionCS; o.positionWS=p.positionWS;
                o.normalWS=n.normalWS; o.tangentWS=half4(n.tangentWS,v.tangentOS.w*GetOddNegativeScale());
                o.uv=v.uv; o.veinsUV=v.veinsUV; o.frontData=float4(v.plxRG,v.plxBE); o.backData=float4(v.lumenRG,v.lumenBE);
                o.fog=ComputeFogFactor(p.positionCS.z);
                return o;
            }

            half4 FloraFragment(Varyings i, FRONT_FACE_TYPE face : FRONT_FACE_SEMANTIC) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                bool isFront=IS_FRONT_VFACE(face,true,false);
                half3 n=NormalizeNormalPerPixel(i.normalWS);

                n *= isFront ? 1 : -1;
                float3 viewDirection=GetWorldSpaceNormalizeViewDir(i.positionWS);
                float3 albedo, emission;
                FloraSurface(i.uv,i.veinsUV,i.frontData,i.backData,isFront,abs(dot(n,viewDirection)),albedo,emission);
                SurfaceData surf=(SurfaceData)0;
                surf.albedo=albedo; surf.emission=emission; surf.alpha=1; surf.occlusion=1;
                float metal = _Mode > 3.5 ? saturate(i.veinsUV.x) : 0; surf.specular = _Mode > 3.5 ? lerp(float3(.04,.04,.04),albedo,metal) : float3(.0064,.0064,.0064); surf.albedo = albedo * (1-metal); surf.smoothness = 1 - (_Mode > 3.5 ? saturate(i.veinsUV.y) : _Roughness); surf.normalTS=half3(0,0,1);
                InputData input=(InputData)0;
                input.positionWS=i.positionWS; input.normalWS=n; input.viewDirectionWS=viewDirection;
                input.shadowCoord=TransformWorldToShadowCoord(i.positionWS); input.fogCoord=i.fog;
                input.vertexLighting=VertexLighting(i.positionWS,n); input.bakedGI=SampleSH(n);
                input.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(i.positionCS); input.shadowMask=half4(1,1,1,1);
                half4 c=UniversalFragmentPBR(input,surf);

                c.rgb=MixFog(c.rgb,i.fog);
                return c;
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On ZTest LEqual ColorMask 0
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex FloraShadowVertex
            #pragma fragment FloraShadowFragment
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            float3 _LightPosition;
            struct ShadowVaryings { float4 positionCS:SV_POSITION; float2 uv:TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            ShadowVaryings FloraShadowVertex(Attributes v)
            {
                ShadowVaryings o=(ShadowVaryings)0;
                UNITY_SETUP_INSTANCE_ID(v); UNITY_TRANSFER_INSTANCE_ID(v,o);
                float3 pos=TransformObjectToWorld(v.positionOS.xyz); float3 normal=TransformObjectToWorldNormal(v.normalOS);
                #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                    float3 light=normalize(_LightPosition-pos);
                #else
                    float3 light=_LightDirection;
                #endif
                o.positionCS=ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(pos,normal,light)));
                o.uv=v.uv;return o;
            }
            half4 FloraShadowFragment(ShadowVaryings i):SV_Target
            { UNITY_SETUP_INSTANCE_ID(i); FloraClip(i.uv); return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ZWrite On ColorMask R
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex FloraDepthVertex
            #pragma fragment FloraDepthFragment
            #pragma multi_compile_instancing
            struct DepthVaryings
            {
                float4 positionCS:SV_POSITION; float2 uv:TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };
            DepthVaryings FloraDepthVertex(Attributes v)
            {
                DepthVaryings o=(DepthVaryings)0;
                UNITY_SETUP_INSTANCE_ID(v); UNITY_TRANSFER_INSTANCE_ID(v,o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.positionCS=TransformObjectToHClip(v.positionOS.xyz);o.uv=v.uv;return o;
            }
            half4 FloraDepthFragment(DepthVaryings i):SV_Target
            { UNITY_SETUP_INSTANCE_ID(i); UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i); FloraClip(i.uv);return i.positionCS.z; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormalsOnly"
            Tags { "LightMode"="DepthNormalsOnly" }
            ZWrite On
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex FloraNormalsVertex
            #pragma fragment FloraNormalsFragment
            #pragma multi_compile_instancing
            struct NormalsVaryings
            {
                float4 positionCS:SV_POSITION; float2 uv:TEXCOORD0; float3 normalWS:TEXCOORD1;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };
            NormalsVaryings FloraNormalsVertex(Attributes v)
            {
                NormalsVaryings o=(NormalsVaryings)0;
                UNITY_SETUP_INSTANCE_ID(v); UNITY_TRANSFER_INSTANCE_ID(v,o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.positionCS=TransformObjectToHClip(v.positionOS.xyz); o.uv=v.uv;
                o.normalWS=TransformObjectToWorldNormal(v.normalOS); return o;
            }
            float4 FloraNormalsFragment(NormalsVaryings i, FRONT_FACE_TYPE face : FRONT_FACE_SEMANTIC):SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i); UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                FloraClip(i.uv);
                return float4(normalize(i.normalWS)*IS_FRONT_VFACE(face,1,-1),0);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
