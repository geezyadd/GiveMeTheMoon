// The flame under a drone's turbine, on the tube of DroneFlame.asset (1 m wide in radius, 1 m down): it narrows to its end,
// is hot in the middle, soft at its edges, and waves run down it. DroneThrusters sets its length.
Shader "GiveMeTheMoon/Drone Flame" {
    Properties {
        [HDR] _Color("Color", Color) = (0.3, 1.6, 3, 1)
        [HDR] _Core("Hot middle", Color) = (3, 4, 4.5, 1)
        _Tip("Width at the end", Range(0, 1)) = 0.1
        _Edge("Softness of the edges", Range(0.5, 6)) = 2
        _Waves("Waves along it", Float) = 9
        _Speed("Waves per second", Float) = 7
    }

    SubShader {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent" }

        Pass {
            Tags { "LightMode" = "UniversalForwardOnly" }
            Blend One One
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
            float4 _Color;
            float4 _Core;
            float _Tip;
            float _Edge;
            float _Waves;
            float _Speed;
            CBUFFER_END

            struct Attributes {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 viewWS : TEXCOORD2;
            };

            Varyings Vert(Attributes input) {
                Varyings output;
                float along = input.uv.y;
                float swell = 1.0 + 0.5 * sin(along * 3.14159) * (1.0 - along);
                input.positionOS.xz *= lerp(1.0, _Tip, along * along) * swell;
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.viewWS = GetWorldSpaceViewDir(positionWS);
                output.uv = input.uv;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target {
                float along = input.uv.y;
                float facing = saturate(dot(normalize(input.normalWS), normalize(input.viewWS)));
                float body = pow(facing, _Edge) * (1.0 - along) * (1.0 - along);
                float wave = 0.8 + 0.2 * sin((along * _Waves - _Time.y * _Speed) * 6.28318);
                float hot = pow(facing, _Edge * 3.0) * saturate(1.0 - along * 2.2);
                return half4((_Color.rgb * wave + _Core.rgb * hot) * body, 1.0);
            }
            ENDHLSL
        }
    }
}
