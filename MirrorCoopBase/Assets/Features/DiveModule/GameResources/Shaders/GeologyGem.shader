Shader "Dive/GeologyGem" {
    // The crystals on a geology rock: a facet map times the vertex colour, with a glow of their own.
    Properties {
        [NoScaleOffset] _Mining("Facets", 2D) = "white" {}
        _GlowColor("Glow of a crystal's lit parts", Color) = (1.07, 2.1, 0.012, 1)
        _Glow("Glow", Range(0, 6)) = 0.73
    }

    SubShader {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "DisableBatching" = "True" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        // The same in every pass, or the SRP batcher leaves the shader out.
        CBUFFER_START(UnityPerMaterial)
        float4 _GlowColor;
        float _Glow;
        CBUFFER_END
        ENDHLSL

        Pass {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vertex
            #pragma fragment Fragment
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _FORWARD_PLUS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #include "GeologyLighting.hlsl"
            #include "Assets/Features/CameraModule/GameResources/Shaders/ViewFade.hlsl"
            #include "GeologyFarView.hlsl"

            TEXTURE2D(_Mining);
            SAMPLER(sampler_Mining);

            struct Attributes {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
                float4 colour : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
                float4 colour : TEXCOORD3;
                float fog : TEXCOORD4;
            };

            Varyings Vertex(Attributes input) {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv = input.uv;
                output.colour = input.colour;
                output.fog = ComputeFogFactor(output.positionCS.z);
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target {
                ApplyViewFade(input.positionCS);
                float3 albedo = SRGBToLinear(SAMPLE_TEXTURE2D(_Mining, sampler_Mining, input.uv).rgb) * input.colour.rgb;
                float3 glow = _Glow * lerp(albedo, _GlowColor.rgb, input.colour.a);
                float3 colour = GeologyLit(albedo, normalize(input.normalWS), input.positionWS,
                    GetNormalizedScreenSpaceUV(input.positionCS)) + glow;
                return half4(GeologyFog(colour, input.fog), 1);
            }
            ENDHLSL
        }

        Pass {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ColorMask 0

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex ShadowVertex
            #pragma fragment ShadowFragment
            #pragma multi_compile_instancing
            #include "GeologyDepthPasses.hlsl"
            ENDHLSL
        }

        Pass {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex DepthVertex
            #pragma fragment DepthFragment
            #pragma multi_compile_instancing
            #include "GeologyDepthPasses.hlsl"
            ENDHLSL
        }

        Pass {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex DepthVertex
            #pragma fragment DepthNormalsFragment
            #pragma multi_compile_instancing
            #include "GeologyDepthPasses.hlsl"
            ENDHLSL
        }
    }
}
