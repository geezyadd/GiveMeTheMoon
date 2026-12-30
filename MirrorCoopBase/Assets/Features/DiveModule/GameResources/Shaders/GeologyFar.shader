Shader "Dive/GeologyFar" {
    // A geology rock seen from far away, stone and crystals in one simple mesh: the colour is in the vertices, the glow's
    // share in their alpha. The veins still burn on it.
    Properties {
        [NoScaleOffset] _SF06C("Fracture depth", 2D) = "black" {}
        _GlowShare("Glow of the lit parts", Range(0, 6)) = 1
        _LeastHeight("Gone when lower on the screen, the last LOD's height", Float) = 0
        [Header(Veins)]
        [HDR] _VeinColor("Vein colour", Color) = (6, 1.5, 0.12, 1)
        _VeinHalo("Warm stone around the cracks", Range(0, 1)) = 0.07
        _VeinFrequency("Cracks across the rock", Float) = 1.4
        [HideInInspector] _VeinReach("Vein reach, a share of the rock", Float) = 0.25
        [HideInInspector] _Vein0("Vein 0", Vector) = (0, 0, 0, 0)
        [HideInInspector] _Vein1("Vein 1", Vector) = (0, 0, 0, 0)
        [HideInInspector] _Vein2("Vein 2", Vector) = (0, 0, 0, 0)
        [HideInInspector] _Vein3("Vein 3", Vector) = (0, 0, 0, 0)
        [HideInInspector] _Vein4("Vein 4", Vector) = (0, 0, 0, 0)
    }

    SubShader {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "DisableBatching" = "True" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        // The same in every pass, or the SRP batcher leaves the shader out.
        CBUFFER_START(UnityPerMaterial)
        float4 _VeinColor;
        float4 _Vein0, _Vein1, _Vein2, _Vein3, _Vein4;
        float _VeinHalo, _VeinFrequency, _VeinReach;
        float _GlowShare;
        float _LeastHeight;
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
            #include "GeologyVeins.hlsl"

            TEXTURE2D(_SF06C);
            SAMPLER(sampler_SF06C);

            struct Attributes {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 colour : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 rock : TEXCOORD2;
                float3 normalOS : TEXCOORD3;
                float4 colour : TEXCOORD4;
                float fog : TEXCOORD5;
                nointerpolation float kept : TEXCOORD6;
            };

            Varyings Vertex(Attributes input) {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.normalOS = input.normalOS;
                output.rock = input.positionOS.xyz;
                output.colour = input.colour;
                output.fog = ComputeFogFactor(output.positionCS.z);
                output.kept = GeologyVanishKept(_LeastHeight);
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target {
                ApplyViewFade(input.positionCS);
                ApplyGeologyVanish(input.positionCS, input.kept);
                float3 glow = input.colour.rgb * input.colour.a * _GlowShare;
                float nearness = 0, heat = 0;
                GEOLOGY_VEINS(input.rock, nearness, heat)
                float vein = GeologyVeinCrack(TEXTURE2D_ARGS(_SF06C, sampler_SF06C), input.rock, ddx(input.rock),
                    ddy(input.rock), input.normalOS, _VeinFrequency, nearness, heat);
                glow += _VeinColor.rgb * heat * (GeologyVeinLit(vein, heat) + _VeinHalo * nearness * nearness);
                float3 colour = GeologyLit(input.colour.rgb, normalize(input.normalWS), input.positionWS,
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
            #define GEOLOGY_VANISHES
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
            #define GEOLOGY_VANISHES
            #include "GeologyDepthPasses.hlsl"
            ENDHLSL
        }
    }
}
