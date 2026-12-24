// What is left of the planet: the pack's own look and passes, plus the DepthNormals pass the pack leaves out. Without it the
// remains are not in the scene's depth texture while anything asks for normals (the ambient occlusion does), and whatever
// reads that texture (the sun rays) sees the rocks behind them.
Shader "Features/DiveModule/Planet Remains" {
    Properties {
        _Slate("Offset XYZ and contrast W", Vector) = (0, 0, 0, 1)
        _Density("Cell density", Float) = .05
        _Cold("Cool rock", Vector) = (.66, .97, 1.34, 1)
        _Warm("Warm rock", Vector) = (1.34, 1.04, .69, 1)
        _Layer("Shade and haze", Vector) = (1, 1, 0, 0)
        _Haze("Blue Drift haze", Range(0, 1)) = 1
        _Detail("Stone variation", Range(0, 1.5)) = 1
    }
    SubShader {
        Tags { "Queue" = "Geometry" "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }

        UsePass "Living/Blue Drift Macro MT01/BLUEDRIFT"
        UsePass "Living/Blue Drift Macro MT01/DEPTHONLY"

        Pass {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }

            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            // The same as the pack's passes have, or the SRP batcher leaves the shader out.
            CBUFFER_START(UnityPerMaterial)
                float4 _Slate, _Warm, _Cold, _Layer;
                float _Density, _Haze, _Detail;
            CBUFFER_END

            struct Attributes {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
            };

            Varyings Vertex(Attributes input) {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target {
                return half4(NormalizeNormalPerPixel(input.normalWS), 0.0);
            }
            ENDHLSL
        }
    }
}
