// The lit floor of the television's disco: tiles that change colour on the beat, half clear, so the mirrored set under the
// floor is seen as its reflection.
Shader "MenuSkits/Disco Floor" {
    Properties {
        _Beat ("Beat", Float) = 0
        _Place ("Middle in the studio", Vector) = (0, -0.9, 0, 0)
        _Size ("Size", Vector) = (14, 9, 0, 0)
        _Ball ("Mirror ball", Vector) = (0, 1.62, -1.5, 0)
        _Light ("Light", Range(0, 4)) = 1
        _Feet0 ("Dancer 1 (x, z, radius)", Vector) = (0, 0.3, 0.55, 0)
        _Feet1 ("Dancer 2 (x, z, radius)", Vector) = (1.35, -0.6, 0.45, 0)
        _Feet2 ("Dancer 3 (x, z, radius)", Vector) = (-1.35, -0.6, 0.45, 0)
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
            #include "MenuDisco.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Place, _Size, _Ball, _Feet0, _Feet1, _Feet2;
                float _Beat, _Light;
            CBUFFER_END
            struct Attributes { float4 position : POSITION; };
            struct Varyings { float4 position : SV_POSITION; float2 place : TEXCOORD0; float3 world : TEXCOORD1; };
            Varyings Vert(Attributes input) {
                Varyings output;
                output.position = TransformObjectToHClip(input.position.xyz);
                output.world = TransformObjectToWorld(input.position.xyz);
                output.place = _Place.xz + input.position.xy * _Size.xy;
                return output;
            }
            half3 Tile(float2 cell, float beat) {
                float pick = DiscoHash(cell + floor(beat) * 3.7);
                float lit = step(0.38, DiscoHash(cell * 1.7 + floor(beat) * 5.1));
                return DiscoColour(pick) * lerp(0.08, 1, lit);
            }
            float Shade(float2 place, float4 feet) { return smoothstep(0, feet.z, length(place - feet.xy)); }
            half4 Frag(Varyings input) : SV_Target {
                const float TILE = 0.72;
                float2 at = input.place / TILE;
                float2 cell = floor(at);
                float2 side = 0.5 - abs(frac(at) - 0.5);
                float edge = min(side.x, side.y);
                float inTile = smoothstep(0.025, 0.05, edge);
                half3 colour = lerp(Tile(cell, _Beat - 1), Tile(cell, _Beat), smoothstep(0, 0.18, frac(_Beat)));
                // A lamp in the middle of each tile and a brighter bevel.
                colour *= 0.55 + 0.75 * smoothstep(0.1, 0.5, edge) + 0.5 * smoothstep(0.1, 0.05, edge);
                colour *= 0.75 + 0.45 * exp(-frac(_Beat) * 3);
                float shade = min(Shade(input.place, _Feet0), min(Shade(input.place, _Feet1), Shade(input.place, _Feet2)));
                colour *= (0.3 + 0.7 * shade) * inTile * _Light;
                colour += BallSpots(float3(input.place.x, _Place.y, input.place.y), _Ball.xyz, _Beat) * 0.35 * inTile;
                colour *= smoothstep(6.5, 2.5, length(input.place));

                float3 up = normalize(TransformObjectToWorldDir(float3(0, 0, -1)));
                float grazing = pow(1 - saturate(abs(dot(up, normalize(_WorldSpaceCameraPos - input.world)))), 2);
                float mirror = lerp(0.25, 0.6, grazing) * lerp(0.5, 1, inTile);
                return half4(colour * (1 - mirror * 0.5), 1 - mirror);
            }
            ENDHLSL
        }
    }
}
