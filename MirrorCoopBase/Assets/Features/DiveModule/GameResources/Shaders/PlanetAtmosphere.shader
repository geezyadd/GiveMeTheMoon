// The air round a far planet, on a sphere a little larger than it: thickest along the planet's edge, thinning out to
// nothing at the sphere's own edge and toward the middle of the disc, and only where the sun is. Adds its light; no fog.
Shader "GiveMeTheMoon/Planet Atmosphere" {
    Properties {
        [HDR] _Color ("Color", Color) = (0.35, 0.65, 1, 1)
        _Strength ("Strength", Range(0, 3)) = 0.9
        _PlanetShare ("Planet radius as a share of this sphere's", Range(0.5, 1)) = 0.926
        _InnerPower ("How tight it hugs the edge over the planet", Range(0.5, 12)) = 3.5
        _OuterPower ("How fast it thins out outside", Range(0.5, 8)) = 2
        _NightShare ("What is left of it on the night side", Range(0, 1)) = 0.08
    }
    SubShader {
        // Before the other transparents: a blast on the planet is drawn over it.
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-100" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass {
            Name "Atmosphere"
            Tags { "LightMode" = "UniversalForward" }
            Blend One One
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half _Strength;
                float _PlanetShare;
                half _InnerPower;
                half _OuterPower;
                half _NightShare;
            CBUFFER_END

            struct Attributes {
                float4 positionOS : POSITION;
            };

            struct Varyings {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
            };

            Varyings Vert(Attributes input) {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target {
                float3 center = TransformObjectToWorld(float3(0, 0, 0));
                // The mesh is 1 m across.
                float radius = 0.5 * length(TransformObjectToWorldDir(float3(1, 0, 0), false));
                float3 fromCenter = input.positionWS - center;
                float3 viewRay = normalize(input.positionWS - GetCameraPositionWS());

                // How far from the centre the view ray passes: 1 at the planet's edge.
                float reach = length(cross(viewRay, fromCenter)) / (radius * _PlanetShare);
                float edge = 1.0 / _PlanetShare;
                half inside = pow(saturate(reach), _InnerPower);
                half outside = pow(saturate((edge - reach) / (edge - 1.0)), _OuterPower);
                half thickness = reach < 1.0 ? inside : outside;

                half sun = smoothstep(-0.35, 0.6, dot(normalize(fromCenter), GetMainLight().direction));
                return half4(_Color.rgb * (_Strength * thickness * lerp(_NightShare, 1.0, sun)), 1.0);
            }
            ENDHLSL
        }
    }
}
