// The place an ability being aimed will go off at, on a sphere mesh round it: a dot in a small ring, of the same size on the
// screen however far it is, drawn over the scene.
Shader "GiveMeTheMoon/Ability Aim Mark" {
    Properties {
        [HDR] _Color ("Colour", Color) = (0.6, 0.4, 1, 1)
        _Shown ("Shown", Range(0, 1)) = 1
        _Mark ("Light", Range(0, 6)) = 2.2
    }
    SubShader {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+50" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass {
            Name "AimMark"
            Tags { "LightMode" = "UniversalForward" }
            Blend One One
            ZWrite Off
            ZTest Always
            // The far side, so it is drawn with the camera inside too.
            Cull Front

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half _Shown;
                half _Mark;
            CBUFFER_END

            struct Varyings {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
            };

            Varyings Vert(float4 positionOS : POSITION) {
                Varyings output;
                output.positionWS = TransformObjectToWorld(positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target {
                float3 center = TransformObjectToWorld(float3(0, 0, 0));
                float3 eye = GetCameraPositionWS();
                float3 ray = normalize(input.positionWS - eye);
                float off = length(cross(center - eye, ray)) / max(distance(center, eye), 0.01);
                float ringOff = (off - 0.017) / 0.0016;
                float light = _Mark * (exp(-off * off / 0.00002) + 0.7 * exp(-ringOff * ringOff));
                return half4(_Color.rgb * light * _Shown, 0.0);
            }
            ENDHLSL
        }
    }
}
