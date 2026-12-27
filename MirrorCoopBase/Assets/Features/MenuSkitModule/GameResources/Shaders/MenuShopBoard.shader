// The price board of the television's drill advert: a red sign with lamps running around its edge.
Shader "MenuSkits/Shop Board" {
    Properties {
        _Beat ("Beat", Float) = 0
        _Place ("Middle in the studio", Vector) = (0, 0, 0, 0)
        _Size ("Size", Vector) = (1, 1, 0, 0)
        _Flash ("Flash of a new price", Range(0, 1)) = 0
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
                float _Flash;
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
            float Box(float2 p, float2 half_, float radius) {
                float2 d = abs(p) - half_ + radius;
                return length(max(d, 0)) + min(max(d.x, d.y), 0) - radius;
            }
            half4 Frag(Varyings input) : SV_Target {
                float2 p = input.place;
                float2 half_ = _Size.xy * 0.5;
                float edge = Box(p, half_, 0.1);
                clip(-edge);
                float ray = abs(frac(atan2(p.y, p.x) / TWO_PI * 16 + _Beat * 0.03) - 0.5) * 2;
                half3 colour = lerp(half3(0.40, 0.012, 0.02), half3(0.56, 0.03, 0.03), smoothstep(0.45, 0.55, ray));
                colour = lerp(colour, half3(0.75, 0.2, 0.05), _Flash);
                float inner = Box(p, half_ - 0.115, 0.05);
                colour = lerp(colour, half3(0.10, 0.015, 0.03), smoothstep(-0.005, 0.0, inner));
                colour += half3(0.75, 0.5, 0.15) * smoothstep(0.012, 0.004, abs(inner)) * 0.8;

                // Lamps on the rim: one along each side per step, every third one bright and running.
                float2 rim = half_ - 0.058;
                bool onSide = abs(abs(p.x) - rim.x) < abs(abs(p.y) - rim.y);
                float along = onSide ? p.y : p.x;
                float across = onSide ? abs(p.x) - rim.x : abs(p.y) - rim.y;
                float side = onSide ? rim.y : rim.x;
                float count = round(side * 2 / 0.125);
                float cell = (along / (side * 2) + 0.5) * count;
                float lampAt = clamp(round(cell), 0, count);
                float2 offset = float2((cell - lampAt) * side * 2 / count, across);
                float way = onSide ? (p.x > 0 ? 1 : -1) : (p.y > 0 ? -1 : 1);
                float lit = max(step(0.6, frac((lampAt * way + floor(_Beat * 4)) / 3)), _Flash);
                float lamp = smoothstep(0.034, 0.022, length(offset));
                half3 bulb = lerp(half3(0.35, 0.16, 0.04), half3(1.7, 1.15, 0.45), lit);
                colour = lerp(colour, bulb, lamp);
                colour += half3(1, 0.5, 0.12) * lit * exp(-length(offset) * 28) * 0.55;
                return half4(colour, 1);
            }
            ENDHLSL
        }
    }
}
