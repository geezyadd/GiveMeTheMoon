// A lamp's beam in the haze of the television's studio: a cone, brightest at the lamp and soft at its sides.
Shader "MenuSkits/Light Beam" {
    Properties { [HDR] _Color ("Colour", Color) = (1, 1, 1, 1) }
    SubShader {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent+10" }
        Cull Off
        ZWrite Off
        Blend One One
        Pass {
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
            CBUFFER_END
            struct Attributes { float4 position : POSITION; float3 normal : NORMAL; };
            struct Varyings { float4 position : SV_POSITION; float along : TEXCOORD0; float3 normal : TEXCOORD1; float3 world : TEXCOORD2; };
            Varyings Vert(Attributes input) {
                Varyings output;
                output.position = TransformObjectToHClip(input.position.xyz);
                output.world = TransformObjectToWorld(input.position.xyz);
                output.normal = TransformObjectToWorldNormal(input.normal);
                output.along = -input.position.y;
                return output;
            }
            half4 Frag(Varyings input) : SV_Target {
                float facing = abs(dot(normalize(input.normal), normalize(_WorldSpaceCameraPos - input.world)));
                float strength = pow(facing, 2.5) * pow(saturate(1 - input.along), 1.4) * smoothstep(0, 0.03, input.along);
                return half4(_Color.rgb * strength, 0);
            }
            ENDHLSL
        }
    }
}
