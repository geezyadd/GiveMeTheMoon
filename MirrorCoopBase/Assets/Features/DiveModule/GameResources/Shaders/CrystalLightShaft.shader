// Light rising out of a crystal rock's emissive parts (DiveCrystalRockShaftBaker bakes the mesh from the emission map):
// unlit and added onto what is behind it, never writes depth. Each shaft is the four sides of a box; a vertex carries
// the shaft's root on the surface (position), its axis (normal), its side's direction (tangent), uv0 = across the side
// and root to tip, uv1 = the glow it comes out at and its share of the full length. The box is put together here, so
// its length and width are the material's, as shares of the rock's width.
// _Glow (how near the break), _Brightness (the flicker) and _LengthShare (smaller on a bigger rock) are set per rock by DiveCrystalRockGlow.
Shader "Features/DiveModule/CrystalLightShaft" {
    Properties {
        [HDR] _Color ("Color", Color) = (0.9, 1.7, 0.1, 1)
        _Glow ("Glow", Range(0, 1)) = 1
        _Brightness ("Brightness", Float) = 1
        _LengthShare ("Length Share", Float) = 1
        _Length ("Length (share of the rock)", Float) = 0.55
        _Width ("Width (share of the rock)", Float) = 0.07
        _Sink ("Sink (share of the rock)", Float) = 0.02
        _TipWidening ("Tip Widening", Float) = 1.8
        _EdgePower ("Edge-on Fade Power", Float) = 2.5
        _TipPower ("Tip Fade Power", Float) = 2.2
    }
    SubShader {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+1" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        ZWrite Off
        ZTest LEqual
        Cull Off
        Blend One One

        Pass {
            Name "CrystalLightShaft"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            // How much of the glow a shaft takes to come out in full.
            #define RISE 0.4

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float _Glow;
                float _Brightness;
                float _LengthShare;
                float _Length;
                float _Width;
                float _Sink;
                float _TipWidening;
                float _EdgePower;
                float _TipPower;
            CBUFFER_END

            struct Attributes {
                float3 rootOS : POSITION;
                float3 axisOS : NORMAL;
                float4 sideOS : TANGENT;
                float2 uv : TEXCOORD0;
                float2 shaft : TEXCOORD1;
            };

            struct Varyings {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 viewWS : TEXCOORD1;
                float3 uvShown : TEXCOORD2;
            };

            Varyings Vert(Attributes input) {
                Varyings output;
                float shown = smoothstep(0.0, 1.0, saturate((_Glow - input.shaft.x * (1.0 - RISE)) / RISE));
                float halfWidth = _Width * 0.5 * lerp(1.0, _TipWidening, input.uv.y);
                float3 across = cross(input.axisOS, input.sideOS.xyz);
                float3 positionOS = input.rootOS
                    + input.axisOS * lerp(-_Sink, _Length * _LengthShare * input.shaft.y * shown, input.uv.y)
                    + input.sideOS.xyz * halfWidth
                    + across * ((input.uv.x * 2.0 - 1.0) * halfWidth);
                float3 positionWS = TransformObjectToWorld(positionOS);
                output.positionCS = TransformWorldToHClip(positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.sideOS.xyz);
                output.viewWS = GetWorldSpaceViewDir(positionWS);
                output.uvShown = float3(input.uv, shown);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target {
                float facing = abs(dot(normalize(input.normalWS), normalize(input.viewWS)));
                float edgeOn = pow(saturate(facing), _EdgePower);
                float across = sin(saturate(input.uvShown.x) * PI);
                float along = pow(saturate(1.0 - input.uvShown.y), _TipPower);
                return half4(_Color.rgb * (edgeOn * across * along * input.uvShown.z * _Brightness), 1);
            }
            ENDHLSL
        }
    }
}
