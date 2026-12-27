// The wall of the living room in the television's runaway programme: wallpaper over panelling, a window with the night.
Shader "MenuSkits/Room Wall" {
    Properties {
        _Place ("Middle in the studio", Vector) = (0, 0, 0, 0)
        _Size ("Size", Vector) = (1, 1, 0, 0)
        _Lamp ("Lamp light (x, y, radius)", Vector) = (-2.1, 0.75, 1.9, 0)
        _Window ("Window (x, y, half width, half height)", Vector) = (-0.35, 1.35, 0.75, 0.85)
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
                float4 _Lamp, _Window;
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

            half3 Night(float2 p) {
                half3 sky = lerp(half3(0.02, 0.05, 0.16), half3(0.05, 0.16, 0.34), saturate(0.5 - p.y * 0.5));
                float2 cell = floor(p * 9);
                float2 star = frac(p * 9) - 0.25 - 0.5 * float2(Hash(cell), Hash(cell + 7));
                sky += step(0.72, Hash(cell + 3)) * smoothstep(0.09, 0.02, length(star)) * 0.8;
                float moon = smoothstep(0.24, 0.225, length(p - float2(0.28, 0.32)));
                return lerp(sky, half3(0.95, 0.9, 0.7), moon);
            }

            half4 Frag(Varyings input) : SV_Target {
                float2 p = input.place + _Place.xy;
                // Wallpaper: wide stripes with a small diamond in every other one.
                float stripe = frac(p.x / 0.9);
                float soft = fwidth(p.x) + 0.004;
                float wide = smoothstep(0.25 - soft, 0.25 + soft, abs(stripe - 0.5));
                half3 colour = lerp(half3(0.30, 0.09, 0.15), half3(0.22, 0.055, 0.12), wide);
                float2 diamond = float2((stripe - 0.5) * 0.9, (frac(p.y / 0.55) - 0.5) * 0.55);
                colour = lerp(colour, half3(0.62, 0.32, 0.12), smoothstep(0.085, 0.07, abs(diamond.x) + abs(diamond.y) * 0.7) * 0.8);

                // Wooden panelling below, with a rail on top.
                float panel = abs(frac(p.x / 0.7) - 0.5) * 0.7;
                half3 wood = lerp(half3(0.16, 0.065, 0.03), half3(0.23, 0.10, 0.045), smoothstep(0.27, 0.25, panel) * smoothstep(-0.72, -0.70, p.y) * smoothstep(-0.08, -0.10, p.y));
                colour = lerp(colour, wood, step(p.y, 0.04));
                colour = lerp(colour, half3(0.34, 0.16, 0.07), step(abs(p.y - 0.06), 0.045));

                float warm = exp(-dot(p - _Lamp.xy, p - _Lamp.xy) / (_Lamp.z * _Lamp.z));
                half3 light = half3(0.32, 0.34, 0.55) + warm * half3(2.6, 1.7, 0.85);
                light *= 1 - 0.6 * smoothstep(1.8, 4.2, length(p - float2(0, 0.6)));
                colour *= light;

                // The window is outside the room's light.
                float2 at = p - _Window.xy;
                float2 out2 = abs(at) - _Window.zw;
                float frame = max(out2.x, out2.y);
                float bars = min(abs(at.x), abs(at.y));
                half3 pane = lerp(half3(0.42, 0.33, 0.26), Night(at), smoothstep(0.028, 0.034, bars));
                colour = lerp(colour, half3(0.42, 0.33, 0.26) * (0.6 + warm), step(frame, 0.09));
                colour = lerp(colour, pane, step(frame, 0));
                return half4(colour, 1);
            }
            ENDHLSL
        }
    }
}
