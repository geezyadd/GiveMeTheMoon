// The light on a rock that an ability being aimed will take: the rock's mesh drawn once more over itself, brighter toward
// its edges, with a slow beat.
Shader "GiveMeTheMoon/Ability Aim Rock" {
    Properties {
        [HDR] _Color ("Colour", Color) = (0.6, 0.4, 1, 1)
        _Shown ("Shown", Range(0, 1)) = 1
        _Fill ("Light all over", Range(0, 2)) = 0.3
        _Edges ("Light on the edges", Range(0, 6)) = 1.8
        _Beat ("Beat", Range(0, 1)) = 0.25
    }
    SubShader {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+40" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass {
            Name "AimRock"
            Tags { "LightMode" = "UniversalForward" }
            Blend One One
            ZWrite Off
            ZTest LEqual
            Offset -1, -1

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half _Shown;
                half _Fill;
                half _Edges;
                half _Beat;
            CBUFFER_END

            struct Attributes {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
            };

            Varyings Vert(Attributes input) {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target {
                float3 toEye = normalize(GetCameraPositionWS() - input.positionWS);
                half grazing = 1.0 - saturate(dot(normalize(input.normalWS), toEye));
                half beat = 1.0 + _Beat * sin(_Time.y * 7.0);
                half light = (_Fill + _Edges * grazing * grazing * grazing) * beat;
                return half4(_Color.rgb * light * _Shown, 0.0);
            }
            ENDHLSL
        }
    }
}
