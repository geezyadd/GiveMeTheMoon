// The polished checked floor of the television's drill advert, half clear, so the mirrored set under it is its reflection.
Shader "MenuSkits/Shop Floor" {
    Properties {
        _Beat ("Beat", Float) = 0
        _Place ("Middle in the studio", Vector) = (0, 0, 0, 0)
        _Size ("Size", Vector) = (1, 1, 0, 0)
        _Feet0 ("Shadow 1 (x, z, radius)", Vector) = (1.05, 0.15, 0.55, 0)
        _Feet1 ("Shadow 2 (x, z, radius)", Vector) = (-1.4, 0, 0.85, 0)
    }
    SubShader {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent" }
        Cull Off
        ZWrite Off
        Blend One OneMinusSrcAlpha
        Pass {
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Place, _Size;
                float4 _Feet0, _Feet1;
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
            float Shade(float2 place, float4 feet) { return smoothstep(0, feet.z, length(place - feet.xy)); }
            half4 Frag(Varyings input) : SV_Target {
                float2 p = input.place + _Place.xz;
                float2 at = float2(p.x + p.y, p.y - p.x) / 0.8;
                float2 side = 0.5 - abs(frac(at) - 0.5);
                float2 soft = fwidth(at) + 0.005;
                float2 toEdge = smoothstep(0, soft, side) * 0.5;
                float2 odd = frac(floor(at) * 0.5) * 2;
                float2 sign2 = lerp(-toEdge, toEdge, odd);
                float check = 0.5 + 2 * sign2.x * sign2.y;
                half3 colour = lerp(half3(0.55, 0.17, 0.03), half3(0.62, 0.45, 0.24), check);
                float pool = exp(-dot(p - float2(-0.1, 0.4), p - float2(-0.1, 0.4)) * 0.16);
                colour *= (0.12 + 0.75 * pool) * (0.3 + 0.7 * min(Shade(p, _Feet0), Shade(p, _Feet1)));
                float3 up = normalize(TransformObjectToWorldDir(float3(0, 0, -1)));
                float grazing = pow(1 - saturate(abs(dot(up, normalize(_WorldSpaceCameraPos - input.world)))), 3);
                float mirror = lerp(0.12, 0.5, grazing);
                return half4(colour * (1 - mirror), 1 - mirror);
            }
            ENDHLSL
        }
    }
}
