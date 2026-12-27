// The floor of the living room in the television's runaway programme: planks and a round rug.
Shader "MenuSkits/Room Floor" {
    Properties {
        _Place ("Middle in the studio", Vector) = (0, 0, 0, 0)
        _Size ("Size", Vector) = (1, 1, 0, 0)
        _Lamp ("Lamp light (x, z, radius)", Vector) = (-2.1, -2.2, 2.6, 0)
        _Rug ("Rug (x, z, radius)", Vector) = (0.1, -0.6, 1.7, 0)
    }
    SubShader {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }
        Cull Off
        Pass {
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Place, _Size;
                float4 _Lamp, _Rug;
            CBUFFER_END
            struct Attributes { float4 position : POSITION; };
            struct Varyings { float4 position : SV_POSITION; float2 place : TEXCOORD0; };
            Varyings Vert(Attributes input) {
                Varyings output;
                output.position = TransformObjectToHClip(input.position.xyz);
                output.place = input.position.xy * _Size.xy;
                return output;
            }
            float Hash(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5); }

            half4 Frag(Varyings input) : SV_Target {
                float2 p = input.place + _Place.xz;
                float row = floor(p.x / 0.34);
                float along = p.y / 1.9 + Hash(float2(row, 1));
                float2 gap = float2(abs(frac(p.x / 0.34) - 0.5) * 0.34, abs(frac(along) - 0.5) * 1.9);
                half3 colour = half3(0.30, 0.13, 0.055) * (0.75 + 0.5 * Hash(float2(row, floor(along))));
                colour *= 1 - 0.6 * max(smoothstep(0.158, 0.168, gap.x), smoothstep(0.935, 0.948, gap.y));

                float away = length(p - _Rug.xy);
                float band = frac(away / 0.42);
                half3 rug = lerp(half3(0.05, 0.30, 0.32), half3(0.72, 0.52, 0.28), smoothstep(0.72, 0.74, band));
                colour = lerp(colour, rug, smoothstep(_Rug.z, _Rug.z - 0.015, away));
                colour *= 1 - 0.45 * smoothstep(_Rug.z + 0.12, _Rug.z, away) * step(_Rug.z, away);

                float warm = exp(-dot(p - _Lamp.xy, p - _Lamp.xy) / (_Lamp.z * _Lamp.z));
                // The cool light in front is the television he looks at us through.
                float cool = exp(-dot(p - float2(0, 3.2), p - float2(0, 3.2)) * 0.12);
                colour *= half3(0.26, 0.26, 0.42) + warm * half3(2.0, 1.3, 0.65) + cool * half3(0.35, 0.6, 0.8);
                return half4(colour, 1);
            }
            ENDHLSL
        }
    }
}
