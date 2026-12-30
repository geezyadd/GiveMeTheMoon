// Adds one colour over a model drawn a second time in its own place: a flash that looks like an emission.
Shader "PlayerBody/BodyFlash" {
    Properties {
        [HDR] _Color ("Color", Color) = (0, 0, 0, 1)
    }
    SubShader {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent" }
        Pass {
            Tags { "LightMode" = "UniversalForward" }
            Blend One One
            ZWrite Off
            ZTest LEqual
            // The same surface as the model's: a little nearer, so the two do not fight.
            Offset -1, -1

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
            CBUFFER_END

            float4 Vert(float3 position : POSITION) : SV_POSITION {
                return TransformObjectToHClip(position);
            }

            half4 Frag() : SV_Target {
                return half4(_Color.rgb, 0);
            }
            ENDHLSL
        }
    }
}
