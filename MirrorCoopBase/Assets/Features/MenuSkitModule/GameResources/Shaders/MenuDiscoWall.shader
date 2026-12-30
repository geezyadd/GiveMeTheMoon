// The back wall of the television's disco: a wall of lamps showing turning rays, rings on the beat and an equalizer.
Shader "MenuSkits/Disco Wall" {
    Properties {
        _Beat ("Beat", Float) = 0
        _Place ("Middle in the studio", Vector) = (0, 1.8, -3.6, 0)
        _Size ("Size", Vector) = (14, 6, 0, 0)
        _Ball ("Mirror ball", Vector) = (0, 1.62, -1.5, 0)
        _Light ("Light", Range(0, 4)) = 0.8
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
            #include "MenuDisco.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Place, _Size, _Ball;
                float _Beat, _Light;
            CBUFFER_END
            struct Attributes { float4 position : POSITION; };
            struct Varyings { float4 position : SV_POSITION; float2 place : TEXCOORD0; };
            Varyings Vert(Attributes input) {
                Varyings output;
                output.position = TransformObjectToHClip(input.position.xyz);
                output.place = _Place.xy + input.position.xy * _Size.xy;
                return output;
            }
            half3 Show(float2 p) {
                float2 fromSun = p - float2(0, 0.55);
                float away = length(fromSun);
                float pulse = exp(-frac(_Beat) * 3.5);
                float ray = frac(atan2(fromSun.y, fromSun.x) / TWO_PI * 12 + _Beat * 0.06);
                half3 colour = lerp(half3(0.05, 0.01, 0.13), half3(0.42, 0.03, 0.4), smoothstep(0.46, 0.54, ray) * smoothstep(1, 0.92, ray));
                colour *= 0.45 + 0.55 * pulse;
                colour *= smoothstep(6, 0.8, away) + 0.15;
                float ring = abs(away - frac(_Beat * 0.5) * 5);
                colour += DiscoColour(floor(_Beat * 0.5) * 0.25 + 0.3) * smoothstep(0.3, 0, ring) * (1 - frac(_Beat * 0.5)) * 1.3;
                colour += half3(1, 0.45, 0.12) * smoothstep(1.05, 0.95, away) * (0.5 + 0.7 * pulse);

                float column = floor(p.x / 0.36);
                float loud = DiscoHash(float2(column, floor(_Beat * 2)));
                float height = (0.35 + loud * 1.5) * (1 - 0.55 * frac(_Beat * 2)) * smoothstep(0.7, 2.2, abs(p.x));
                float level = (p.y + 0.95) / 2;
                colour = lerp(colour, lerp(half3(0.05, 0.6, 1), half3(1, 0.08, 0.55), saturate(level * 1.3)) * 1.5,
                    step(p.y + 0.95, height) * step(0.02, height) * step(0.14, frac(p.x / 0.36)));
                return colour;
            }
            half4 Frag(Varyings input) : SV_Target {
                const float LAMP = 0.09;
                float2 cell = (floor(input.place / LAMP) + 0.5) * LAMP;
                float lamp = smoothstep(0.52, 0.3, length((input.place - cell) / LAMP));
                half3 colour = Show(cell) * (0.18 + 1.5 * lamp) * _Light;
                colour += BallSpots(float3(input.place, _Place.z), _Ball.xyz, _Beat) * half3(0.6, 0.55, 0.75) * 0.7;
                colour *= smoothstep(-1.0, -0.2, input.place.y) * 0.6 + 0.4;
                return half4(colour, 1);
            }
            ENDHLSL
        }
    }
}
