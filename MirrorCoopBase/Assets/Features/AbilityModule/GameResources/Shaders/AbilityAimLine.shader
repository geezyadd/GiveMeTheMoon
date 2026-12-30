// The way an ability being aimed will fly: dashes of light running along a line to the place. Adds its light.
Shader "GiveMeTheMoon/Ability Aim Line" {
    Properties {
        [HDR] _Color ("Colour", Color) = (0.6, 0.4, 1, 1)
        _Shown ("Shown", Range(0, 1)) = 1
        _Light ("Light", Range(0, 6)) = 1.3
        _DashMeters ("A dash and its gap, metres", Float) = 1.6
        _Speed ("Speed, metres a second", Float) = 9
    }
    SubShader {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+40" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass {
            Name "AimLine"
            Tags { "LightMode" = "UniversalForward" }
            Blend One One
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half _Shown;
                half _Light;
                float _DashMeters;
                float _Speed;
            CBUFFER_END

            struct Attributes {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            struct Varyings {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            Varyings Vert(Attributes input) {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target {
                float dash = frac((input.uv.x - _Time.y * _Speed) / _DashMeters);
                half shape = smoothstep(0.0, 0.45, dash) * smoothstep(0.62, 0.55, dash);
                half middle = 1.0 - abs(input.uv.y * 2.0 - 1.0);
                return half4(_Color.rgb * (_Light * shape * smoothstep(0.0, 0.7, middle) * input.color.a * _Shown), 0.0);
            }
            ENDHLSL
        }
    }
}
