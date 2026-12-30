// A shaft of light coming out of an asteroid's crack (DiveAsteroidShaftMesh builds the boxes): unlit and added onto
// what is behind it, it never writes depth. Bright at the crack, fading to nothing at its tip (uv.y) and toward the
// edges of each face (uv.x); a face seen edge-on fades out too, so the box reads as a soft volume of light, not glass.
// _Intensity is set per rock from a property block (DiveAsteroidGlow).
// A shaft flies out of the rock: uv1 is its box's base, uv2 when its length last changed (in _Time.y, the time since
// the level loaded) and the share of it shown then; the box grows from its base to full over _FlySeconds, easing out
// (DiveAsteroidShaftMesh eases it the same way).
Shader "Features/DiveModule/AsteroidLightShaft" {
    Properties {
        [HDR] _Color ("Color", Color) = (2.5, 1.1, 0.35, 1)
        _Intensity ("Intensity", Float) = 1
        _EdgePower ("Edge-on Fade Power", Float) = 1.5
        _TipPower ("Tip Fade Power", Float) = 1.8
        _FlySeconds ("Fly Out Seconds", Float) = 0.35
    }
    SubShader {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        ZWrite Off
        ZTest LEqual
        Cull Off
        Blend One One

        Pass {
            Name "AsteroidLightShaft"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float _Intensity;
                float _EdgePower;
                float _TipPower;
                float _FlySeconds;
            CBUFFER_END

            struct Attributes {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
                float3 baseOS : TEXCOORD1;
                float2 growth : TEXCOORD2;
            };

            struct Varyings {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 viewWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
            };

            Varyings Vert(Attributes input) {
                Varyings output;
                float t = saturate((_Time.y - input.growth.x) / max(_FlySeconds, 0.0001));
                float eased = 1.0 - (1.0 - t) * (1.0 - t) * (1.0 - t);
                float shown = lerp(input.growth.y, 1.0, eased);
                float3 positionOS = input.baseOS + (input.positionOS.xyz - input.baseOS) * shown;
                float3 positionWS = TransformObjectToWorld(positionOS);
                output.positionCS = TransformWorldToHClip(positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.viewWS = GetWorldSpaceViewDir(positionWS);
                output.uv = input.uv;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target {
                float facing = abs(dot(normalize(input.normalWS), normalize(input.viewWS)));
                float edgeOn = pow(saturate(facing), _EdgePower);
                float across = sin(saturate(input.uv.x) * PI);
                float along = pow(saturate(1.0 - input.uv.y), _TipPower);
                float light = edgeOn * across * along * _Intensity;
                return half4(_Color.rgb * light, 1);
            }
            ENDHLSL
        }
    }
}
