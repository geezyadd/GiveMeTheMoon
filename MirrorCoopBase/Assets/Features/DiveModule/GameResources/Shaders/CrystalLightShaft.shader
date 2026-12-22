// Light rising out of a crystal rock's emissive parts (DiveCrystalRockShaftBaker bakes the mesh from the emission map):
// unlit and added onto what is behind it, never writes depth. Each shaft is the four sides of a box; a vertex carries
// the shaft's root on the surface (position), its axis (normal), its side's direction (tangent), uv0 = across the side
// and root to tip, uv1 = the glow it comes out at and its share of the full length. The box is put together here, so
// its length and width are the material's, as shares of the rock's width.
// A rock with veins (DiveRockVeinLight) shows only the shafts near one, whatever the glow, as long and bright as its strength.
// _Glow (how near the break), _Brightness (the flicker) and _LengthShare (smaller on a bigger rock) are set per rock by DiveCrystalRockGlow.
Shader "Features/DiveModule/CrystalLightShaft" {
    Properties {
        [HDR] _Color ("Color", Color) = (0.9, 1.7, 0.1, 1)
        [HDR] _VeinColor ("Vein Color", Color) = (0.05, 1.05, 0.6, 1)
        _Glow ("Glow", Range(0, 1)) = 1
        _Brightness ("Brightness", Float) = 1
        _LengthShare ("Length Share", Float) = 1
        _Length ("Length (share of the rock)", Float) = 0.55
        _Width ("Width (share of the rock)", Float) = 0.07
        _Sink ("Sink (share of the rock)", Float) = 0.02
        _TipWidening ("Tip Widening", Float) = 1.8
        _EdgePower ("Edge-on Fade Power", Float) = 2.5
        _TipPower ("Tip Fade Power", Float) = 2.2
        _VeinFan ("Vein Fan (how far a vein's shafts spread)", Float) = 0.8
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
            // The far rocks' shafts are drawn many at a time.
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            // How much of the glow a shaft takes to come out in full.
            #define RISE 0.4

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half4 _VeinColor;
                float _Glow;
                float _Brightness;
                float _LengthShare;
                float _Length;
                float _Width;
                float _Sink;
                float _TipWidening;
                float _EdgePower;
                float _TipPower;
                float _VeinFan;
            CBUFFER_END

            // Set per rock; none on a rock without veins. A vein: its place in the rock's space and its strength.
            #define MAX_VEINS 4
            float _VeinCount;
            float _VeinReach;
            float4 _Veins[MAX_VEINS];

            // The strongest vein this near the shaft's root, fading toward the edge of its reach. The shaft leans away from the
            // vein's middle, so the vein is a burst of light from the front too, where straight shafts are seen end-on.
            float VeinStrength(float3 rootOS, inout float3 axisOS) {
                float strength = 0.0;
                float3 lean = 0.0;
                for (int i = 0; i < MAX_VEINS; i++) {
                    float isVein = step(i + 0.5, _VeinCount);
                    float near = 1.0 - smoothstep(_VeinReach * 0.5, _VeinReach, distance(rootOS, _Veins[i].xyz));
                    float shaftStrength = isVein * near * _Veins[i].w;
                    lean = shaftStrength > strength ? (rootOS - _Veins[i].xyz) / _VeinReach : lean;
                    strength = max(strength, shaftStrength);
                }
                axisOS = normalize(axisOS + lean * _VeinFan);
                return strength;
            }

            struct Attributes {
                float3 rootOS : POSITION;
                float3 axisOS : NORMAL;
                float4 sideOS : TANGENT;
                float2 uv : TEXCOORD0;
                float2 shaft : TEXCOORD1;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 viewWS : TEXCOORD1;
                float3 uvShown : TEXCOORD2;
            };

            Varyings Vert(Attributes input) {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                float shown = smoothstep(0.0, 1.0, saturate((_Glow - input.shaft.x * (1.0 - RISE)) / RISE));
                float3 axisOS = input.axisOS;
                if (_VeinCount > 0.5)
                    shown = VeinStrength(input.rootOS, axisOS);
                float3 sideOS = normalize(input.sideOS.xyz - axisOS * dot(input.sideOS.xyz, axisOS));
                float halfWidth = _Width * 0.5 * lerp(1.0, _TipWidening, input.uv.y);
                float3 across = cross(axisOS, sideOS);
                float3 positionOS = input.rootOS
                    + axisOS * lerp(-_Sink, _Length * _LengthShare * input.shaft.y * shown, input.uv.y)
                    + sideOS * halfWidth
                    + across * ((input.uv.x * 2.0 - 1.0) * halfWidth);
                float3 positionWS = TransformObjectToWorld(positionOS);
                output.positionCS = TransformWorldToHClip(positionWS);
                output.normalWS = TransformObjectToWorldNormal(sideOS);
                output.viewWS = GetWorldSpaceViewDir(positionWS);
                output.uvShown = float3(input.uv, shown);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target {
                float facing = abs(dot(normalize(input.normalWS), normalize(input.viewWS)));
                float edgeOn = pow(saturate(facing), _EdgePower);
                float across = sin(saturate(input.uvShown.x) * PI);
                float along = pow(saturate(1.0 - input.uvShown.y), _TipPower);
                half3 color = _VeinCount > 0.5 ? _VeinColor.rgb : _Color.rgb;
                return half4(color * (edgeOn * across * along * input.uvShown.z * _Brightness), 1);
            }
            ENDHLSL
        }
    }
}
