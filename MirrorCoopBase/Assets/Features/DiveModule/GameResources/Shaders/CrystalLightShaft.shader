// Light rising out of a crystal rock's cracks (DiveCrystalRockShaftBaker bakes the mesh where the cracks open): unlit and
// added onto what is behind it, never writes depth. Each shaft is the four sides of a box; a vertex carries the shaft's
// root on the surface (position), its axis (normal), its side's direction (tangent), uv0 = across the side and root to
// tip, uv1 = the glow it comes out at and its share of the full length. The box is put together here, so its length and
// width are the material's, as shares of the rock's width.
// A bigger rock has them smaller against it. The ones near a vein burn in its colour all the time, whatever the rock's glow, so
// the crew sees from afar where to drill. _Glow (how near the break), _Brightness (the flicker) and the veins are set per rock by
// DiveGeologyRockSkin.
Shader "Features/DiveModule/CrystalLightShaft" {
    Properties {
        [HDR] _Color ("Color", Color) = (0.9, 1.7, 0.1, 1)
        _Glow ("Glow", Range(0, 1)) = 0
        _Brightness ("Brightness", Float) = 1
        _ReferenceSize ("Biggest rock with full shafts, m", Float) = 3
        _SizeFalloff ("How much smaller on a bigger rock (0 the same share, 1 the same metres)", Range(0, 1)) = 0.44
        _Length ("Length (share of the rock)", Float) = 0.55
        _Width ("Width (share of the rock)", Float) = 0.07
        _Sink ("Sink (share of the rock)", Float) = 0.02
        _TipWidening ("Tip Widening", Float) = 1.8
        _EdgePower ("Edge-on Fade Power", Float) = 2.5
        _TipPower ("Tip Fade Power", Float) = 2.2
        [Header(Veins)]
        [HDR] _VeinColor ("Vein Color", Color) = (2.5, 0.75, 0.08, 1)
        _VeinLength ("Vein Length (share of the rock)", Float) = 0.42
        _VeinSizeFalloff ("How much smaller on a bigger rock", Range(0, 1)) = 0.2
        _VeinFan ("How far a vein's shafts spread", Float) = 0.8
        [HideInInspector] _VeinReach ("Vein reach, a share of the rock", Float) = 0.25
        [HideInInspector] _Vein0 ("Vein 0", Vector) = (0, 0, 0, 0)
        [HideInInspector] _Vein1 ("Vein 1", Vector) = (0, 0, 0, 0)
        [HideInInspector] _Vein2 ("Vein 2", Vector) = (0, 0, 0, 0)
        [HideInInspector] _Vein3 ("Vein 3", Vector) = (0, 0, 0, 0)
        [HideInInspector] _Vein4 ("Vein 4", Vector) = (0, 0, 0, 0)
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
            #pragma multi_compile_fog

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            // How much of the glow a shaft takes to come out in full.
            #define RISE 0.4

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float _Glow;
                float _Brightness;
                float _ReferenceSize;
                float _SizeFalloff;
                float _Length;
                float _Width;
                float _Sink;
                float _TipWidening;
                float _EdgePower;
                float _TipPower;
                half4 _VeinColor;
                float _VeinLength;
                float _VeinSizeFalloff;
                float _VeinFan;
                float _VeinReach;
                float4 _Vein0, _Vein1, _Vein2, _Vein3, _Vein4;
            CBUFFER_END

            // The strongest vein this near the shaft's root, fading toward the edge of its reach, and the way from its middle.
            void NearVein(float3 rootOS, float4 vein, inout float strength, inout float3 lean) {
                float3 away = (rootOS - vein.xyz) / _VeinReach;
                float here = max(vein.w, 0.0) * (1.0 - smoothstep(0.3, 0.9, length(away)));
                lean = here > strength ? away : lean;
                strength = max(strength, here);
            }

            // How big the shafts are against the rock, as DiveRockGlowSize.
            float SizeShare(float falloff) {
                float size = length(float3(UNITY_MATRIX_M._m00, UNITY_MATRIX_M._m10, UNITY_MATRIX_M._m20));
                return pow(saturate(_ReferenceSize / max(size, 0.01)), falloff);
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
                float2 uv : TEXCOORD2;
                half3 color : TEXCOORD3;
            };

            Varyings Vert(Attributes input) {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                float shown = smoothstep(0.0, 1.0, saturate((_Glow - input.shaft.x * (1.0 - RISE)) / RISE));
                float shaftLength = _Length * SizeShare(_SizeFalloff) * shown;
                output.color = _Color.rgb * (shown * _Brightness);

                float vein = 0.0;
                float3 lean = 0.0;
                NearVein(input.rootOS, _Vein0, vein, lean);
                NearVein(input.rootOS, _Vein1, vein, lean);
                NearVein(input.rootOS, _Vein2, vein, lean);
                NearVein(input.rootOS, _Vein3, vein, lean);
                NearVein(input.rootOS, _Vein4, vein, lean);
                float share = SizeShare(_SizeFalloff);
                float3 axisOS = input.axisOS;
                if (vein > 0.0) {
                    // Leaning away from the vein's middle, they are a burst of light from the front too, where straight ones are
                    // seen end-on.
                    axisOS = normalize(axisOS + lean * _VeinFan);
                    share = SizeShare(_VeinSizeFalloff);
                    shaftLength = _VeinLength * share * (0.4 + 0.6 * vein);
                    output.color = _VeinColor.rgb * vein;
                }

                float3 sideOS = normalize(input.sideOS.xyz - axisOS * dot(input.sideOS.xyz, axisOS));
                // One that is not out is folded into a point.
                float halfWidth = _Width * share * 0.5 * lerp(1.0, _TipWidening, input.uv.y) * step(0.0001, shaftLength);
                float3 across = cross(axisOS, sideOS);
                float3 positionOS = input.rootOS
                    + axisOS * lerp(-_Sink, shaftLength * input.shaft.y, input.uv.y) * step(0.0001, shaftLength)
                    + sideOS * halfWidth
                    + across * ((input.uv.x * 2.0 - 1.0) * halfWidth);
                float3 positionWS = TransformObjectToWorld(positionOS);
                output.positionCS = TransformWorldToHClip(positionWS);
                // The haze takes them with the rock, so none hangs in the void where the rock is no longer seen.
                output.color *= saturate(ComputeFogIntensity(ComputeFogFactor(output.positionCS.z)));
                output.normalWS = TransformObjectToWorldNormal(sideOS);
                output.viewWS = GetWorldSpaceViewDir(positionWS);
                output.uv = input.uv;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target {
                float facing = abs(dot(normalize(input.normalWS), normalize(input.viewWS)));
                float edgeOn = pow(saturate(facing), _EdgePower);
                float across = sin(saturate(input.uv.x) * PI);
                float along = pow(saturate(1.0 - input.uv.y), _TipPower);
                return half4(input.color * (edgeOn * across * along), 1);
            }
            ENDHLSL
        }
    }
}
