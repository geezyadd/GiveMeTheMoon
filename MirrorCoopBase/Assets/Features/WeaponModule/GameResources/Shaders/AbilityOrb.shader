// The body of a thrown ability: a dark ball in a boiling skin of light, brightest round its edge.
Shader "GiveMeTheMoon/Ability Orb" {
    Properties {
        _CoreColor ("Core", Color) = (0.01, 0, 0.03, 1)
        [HDR] _SkinColor ("Skin", Color) = (1.5, 0.5, 4, 1)
        [HDR] _HotColor ("Hottest skin", Color) = (5, 3.5, 7, 1)
        _Scale ("Pattern scale", Float) = 5
        _Speed ("Pattern speed", Float) = 3
        _Rim ("How narrow the edge light is", Range(0.5, 8)) = 2.2
        _Wobble ("Boiling of the shape", Range(0, 0.4)) = 0.12
    }
    SubShader {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }
        Pass {
            Name "Orb"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _CoreColor;
                half4 _SkinColor;
                half4 _HotColor;
                float _Scale;
                float _Speed;
                half _Rim;
                half _Wobble;
            CBUFFER_END

            struct Attributes {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings {
                float4 positionCS : SV_POSITION;
                float3 positionOS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 positionWS : TEXCOORD2;
            };

            float Boil(float3 p) {
                float t = _Time.y * _Speed;
                p += 0.6 * sin(p.yzx * 1.7 + t);
                p += 0.35 * sin(p.zxy * 2.9 - t * 1.3);
                return 0.5 + 0.5 * sin(p.x + p.y * 1.3 + p.z * 0.8);
            }

            Varyings Vert(Attributes input) {
                Varyings output;
                float3 position = input.positionOS.xyz * (1.0 + _Wobble * (Boil(input.positionOS.xyz * _Scale) - 0.5) * 2.0);
                output.positionOS = input.positionOS.xyz;
                output.positionWS = TransformObjectToWorld(position);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target {
                float3 toEye = normalize(GetCameraPositionWS() - input.positionWS);
                half rim = pow(1.0 - saturate(dot(normalize(input.normalWS), toEye)), _Rim);
                half veins = pow(Boil(input.positionOS * _Scale * 1.6), 6.0);
                half3 color = _CoreColor.rgb + _SkinColor.rgb * (rim + veins * 0.7) + _HotColor.rgb * (rim * rim * rim + veins * rim);
                return half4(color, 1.0);
            }
            ENDHLSL
        }
    }
}
