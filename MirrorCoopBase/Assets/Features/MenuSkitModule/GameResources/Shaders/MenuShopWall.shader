// The back wall of the television's drill advert: slowly turning rays and a printed sun behind the goods.
Shader "MenuSkits/Shop Wall" {
    Properties {
        _Beat ("Beat", Float) = 0
        _Place ("Middle in the studio", Vector) = (0, 0, 0, 0)
        _Size ("Size", Vector) = (1, 1, 0, 0)
        _Sun ("Sun (x, y, radius)", Vector) = (-1.4, 0.35, 0.95, 0)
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
                float4 _Sun;
                float _Beat;
            CBUFFER_END
            struct Attributes { float4 position : POSITION; };
            struct Varyings { float4 position : SV_POSITION; float2 place : TEXCOORD0; float3 world : TEXCOORD1; };
            Varyings Vert(Attributes input) {
                Varyings output;
                output.position = TransformObjectToHClip(input.position.xyz);
                output.world = TransformObjectToWorld(input.position.xyz);
                output.place = input.position.xy * _Size.xy;
                return output;
            }
            half4 Frag(Varyings input) : SV_Target {
                float2 p = input.place + _Place.xy;
                float2 fromSun = p - _Sun.xy;
                float away = length(fromSun);
                float ray = abs(frac(atan2(fromSun.y, fromSun.x) / TWO_PI * 14 + _Beat * 0.05) - 0.5) * 2;
                float soft = fwidth(ray) + 0.02;
                half3 colour = lerp(half3(0.008, 0.10, 0.13), half3(0.03, 0.27, 0.29), smoothstep(0.5 - soft, 0.5 + soft, ray) * step(0.2, away));

                // Printed dots around the sun, smaller farther from it.
                float2 turned = float2(p.x + p.y, p.y - p.x) * 7;
                float dots = length(frac(turned) - 0.5);
                float size = 0.62 * saturate(1 - (away - _Sun.z) / 0.75);
                colour = lerp(colour, half3(0.72, 0.24, 0.03), smoothstep(size, size - 0.12, dots) * step(0.05, size));

                float pulse = exp(-frac(_Beat) * 3);
                half3 sun = lerp(half3(0.85, 0.50, 0.10), half3(0.72, 0.16, 0.02), saturate(-fromSun.y / _Sun.z * 0.6 + 0.4));
                colour = lerp(colour, sun * (0.85 + 0.15 * pulse), smoothstep(_Sun.z, _Sun.z - 0.02, away));

                // Darker toward the floor and the sides, as a lit paper backdrop is.
                colour *= smoothstep(-1.1, 0.5, p.y) * 0.65 + 0.35;
                colour *= 1 - 0.7 * smoothstep(1.4, 4, abs(p.x));
                return half4(colour, 1);
            }
            ENDHLSL
        }
    }
}
