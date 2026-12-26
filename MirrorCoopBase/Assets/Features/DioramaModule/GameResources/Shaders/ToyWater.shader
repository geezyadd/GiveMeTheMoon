// Water of a toy level, like a block of cast resin: seen from above and from its cut side. Opaque on purpose: the depth of
// field takes what a see-through surface covers for the surface's own distance and blurs it wrongly. Moving lines on
// the top, foam along its edges and around what stands in it (_Standing: middle and half size, metres).
Shader "Features/DioramaModule/ToyWater" {
    Properties {
        _Shallow ("Shallow", Color) = (0.1, 0.7, 0.9, 1)
        _Middle ("Middle", Color) = (0.03, 0.4, 0.8, 1)
        _Deep ("Deep", Color) = (0.05, 0.1, 0.45, 1)
        _Foam ("Foam", Color) = (0.85, 0.97, 1, 1)
        _LineStrength ("Line Strength", Range(0, 1)) = 0.4
        _CellSize ("Line Cell Metres", Float) = 1.3
        _LineWidth ("Line Width", Range(0.01, 0.4)) = 0.08
        _FlowSpeed ("Flow Speed", Float) = 0.7
        _FoamMetres ("Foam Metres", Float) = 0.22
        _ShoreMetres ("Shallow Shore Metres", Float) = 1.6
        _SideMetres ("Side To Deep Metres", Float) = 3
        [HideInInspector] _Standing ("Standing", Vector) = (0, 0, 0, 0)
    }
    SubShader {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _Shallow;
            half4 _Middle;
            half4 _Deep;
            half4 _Foam;
            float4 _Standing;
            float _LineStrength;
            float _CellSize;
            float _LineWidth;
            float _FlowSpeed;
            float _FoamMetres;
            float _ShoreMetres;
            float _SideMetres;
        CBUFFER_END

        struct Attributes {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
        };

        struct Varyings {
            float4 positionCS : SV_POSITION;
            float3 metres : TEXCOORD0;
            float3 halfSize : TEXCOORD1;
            float3 normalWS : TEXCOORD2;
        };

        Varyings Vert(Attributes input) {
            Varyings output;
            float4x4 m = GetObjectToWorldMatrix();
            float3 size = float3(length(m._m00_m10_m20), length(m._m01_m11_m21), length(m._m02_m12_m22));
            output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
            output.metres = input.positionOS.xyz * size;
            output.halfSize = size * 0.5;
            output.normalWS = TransformObjectToWorldNormal(input.normalOS);
            return output;
        }
        ENDHLSL

        Pass {
            Name "ToyWater"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            float2 Scatter(float2 cell) {
                float2 p = float2(dot(cell, float2(127.1, 311.7)), dot(cell, float2(269.5, 183.3)));
                return frac(sin(p) * 43758.5453);
            }

            // How far the second nearest moving point is behind the nearest: zero on thin wandering lines.
            float Lines(float2 p, float time) {
                float2 cell = floor(p);
                float2 inside = frac(p);
                float nearest = 8.0;
                float second = 8.0;
                for (int y = -1; y <= 1; y++) {
                    for (int x = -1; x <= 1; x++) {
                        float2 offset = float2(x, y);
                        float2 spot = 0.5 + 0.42 * sin(time + 6.2831 * Scatter(cell + offset));
                        float d = length(offset + spot - inside);
                        second = min(second, max(nearest, d));
                        nearest = min(nearest, d);
                    }
                }
                return second - nearest;
            }

            half4 Frag(Varyings input) : SV_Target {
                float time = _Time.y * _FlowSpeed;
                float2 spot = input.metres.xz;
                float wobble = 0.06 * sin(spot.x * 2.1 + time * 3.0) + 0.05 * sin(spot.y * 2.7 - time * 2.2);

                float2 toEdge = input.halfSize.xz - abs(spot);
                float shore = min(toEdge.x, toEdge.y);
                float2 outside = abs(spot - _Standing.xy) - _Standing.zw;
                float standing = length(max(outside, 0.0)) + min(max(outside.x, outside.y), 0.0);
                shore = _Standing.z > 0.0 ? min(shore, standing) : shore;

                half3 top = lerp(_Shallow.rgb, _Middle.rgb, smoothstep(0.0, _ShoreMetres, shore + wobble));
                float lines = 1.0 - smoothstep(_LineWidth * 0.4, _LineWidth, Lines(spot / _CellSize + wobble, time * 1.6));
                top = lerp(top, _Foam.rgb, lines * _LineStrength);
                top = lerp(top, _Foam.rgb, 1.0 - smoothstep(_FoamMetres * 0.7, _FoamMetres, shore + wobble));

                float below = input.halfSize.y - input.metres.y;
                half3 side = lerp(_Middle.rgb, _Deep.rgb, saturate(below / _SideMetres));
                side = lerp(side, _Foam.rgb, 1.0 - smoothstep(0.12, 0.17, below + wobble * 0.5));
                return half4(lerp(side, top, step(0.5, input.normalWS.y)), 1.0);
            }
            ENDHLSL
        }

        Pass {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            half4 Frag(Varyings input) : SV_Target { return input.positionCS.z; }
            ENDHLSL
        }

        Pass {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            half4 Frag(Varyings input) : SV_Target { return half4(normalize(input.normalWS), 0.0); }
            ENDHLSL
        }
    }
}
