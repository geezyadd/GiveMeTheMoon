// One huge light far behind the rocks, only to be looked at: it glows where the scene's sun is and spreads softly through all
// the distance, and the outlines of the rocks and the planet's remains cut long shadows into it, away from its middle.
// Drawn over the whole screen, only added, and more the farther a thing is: what is near the camera stays clear.
Shader "Features/DiveModule/BackdropSunRays" {
    Properties {
        [HDR] _Color ("Rays", Color) = (0.12, 0.38, 0.7, 1)
        [HDR] _CoreColor ("Middle", Color) = (0.7, 1.1, 1.5, 1)
        _Strength ("Strength", Range(0, 5)) = 1.6
        [Header(Angles from the middle, in degrees)]
        _CoreSize ("Middle, size", Range(0.5, 30)) = 5
        _Spread ("Light, how far it spreads", Range(5, 180)) = 60
        [Header(Light)]
        _Ambient ("Light in all directions", Range(0, 1)) = 0.25
        [Header(Rays)]
        _RayCount ("How many", Float) = 5
        _RayContrast ("How sharp", Range(0, 1)) = 0.75
        _RayDrift ("Drift", Float) = 0.03
        _ShadowContrast ("Shadows of the rocks", Range(0.5, 6)) = 2.5
        [Header(Metres from the camera)]
        _Start ("Things begin to sink in the light", Float) = 160
        _Full ("In full from", Float) = 420
        _BlockFrom ("Nearer things cut no rays", Float) = 40
        _Source ("The light, things farther cut no rays", Float) = 1300
    }
    SubShader {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-20" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        ZWrite Off
        ZTest Always
        Cull Off
        Blend One One

        Pass {
            Name "BackdropSunRays"

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            #define STEPS 24

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half4 _CoreColor;
                float _Strength;
                float _CoreSize;
                float _Spread;
                float _Ambient;
                float _RayCount;
                float _RayContrast;
                float _RayDrift;
                float _ShadowContrast;
                float _Start;
                float _Full;
                float _BlockFrom;
                float _Source;
            CBUFFER_END

            struct Attributes {
                float4 positionOS : POSITION;
            };

            struct Varyings {
                float4 positionCS : SV_POSITION;
            };

            float Hash(float2 at) {
                at = frac(at * float2(123.34, 456.21));
                at += dot(at, at + 45.32);
                return frac(at.x * at.y);
            }

            float Noise(float2 at) {
                float2 cell = floor(at);
                float2 inside = frac(at);
                inside = inside * inside * (3.0 - 2.0 * inside);
                return lerp(lerp(Hash(cell), Hash(cell + float2(1, 0)), inside.x),
                    lerp(Hash(cell + float2(0, 1)), Hash(cell + float2(1, 1)), inside.x), inside.y);
            }

            // The mesh is a square of side 2: the whole screen, wherever the camera looks.
            Varyings Vert(Attributes input) {
                Varyings output;
                output.positionCS = float4(input.positionOS.xy, UNITY_NEAR_CLIP_VALUE, 1.0);
                return output;
            }

            // Where a direction from the camera is on the screen; not divided by w, so a way between two is a plain lerp.
            float4 ScreenOf(float3 way) {
                float4 at = mul(UNITY_MATRIX_VP, float4(_WorldSpaceCameraPos + way, 1.0));
                #if UNITY_UV_STARTS_AT_TOP
                at.y = -at.y;
                #endif
                return float4(at.xy * 0.5 + at.w * 0.5, 0.0, at.w);
            }

            // How much of the way from this pixel to the light nothing stands on. Outside the screen nothing is known to.
            float OpenWay(float3 way, float3 sun, float2 pixel) {
                float4 from = ScreenOf(way);
                float4 to = ScreenOf(sun);
                float shift = InterleavedGradientNoise(pixel, 0);
                float open = 0.0;
                for (int i = 0; i < STEPS; i++) {
                    float4 at = lerp(from, to, (i + shift) / STEPS);
                    float2 uv = at.xy / max(at.w, 1e-4);
                    if (at.w <= 0.0 || any(uv < 0.0) || any(uv > 1.0)) {
                        open += 1.0;
                        continue;
                    }

                    float depth = LinearEyeDepth(SAMPLE_TEXTURE2D_X_LOD(_CameraDepthTexture, sampler_PointClamp, uv, 0).r, _ZBufferParams);
                    open += depth > _Source ? 1.0 : 1.0 - smoothstep(_BlockFrom * 0.5, _BlockFrom, depth);
                }
                return open / STEPS;
            }

            // Rays of uneven width and brightness round the light; they belong to the sky, not to the screen.
            float RaysAt(float3 way, float3 sun, float angle) {
                float3 across = normalize(cross(sun, abs(sun.y) < 0.9 ? float3(0, 1, 0) : float3(1, 0, 0)));
                float2 side = float2(dot(way, across), dot(way, cross(sun, across)));
                side /= max(length(side), 1e-4);
                float drift = _Time.y * _RayDrift;
                float noise = Noise(side * _RayCount + drift + 11.3) * 0.6 + Noise(side * _RayCount * 2.7 - drift * 1.7 + 47.9) * 0.4;
                float rays = smoothstep(0.25, 0.8, noise) * 1.8;
                return lerp(1.0, rays, _RayContrast * smoothstep(0.0, _CoreSize * 2.0, angle) * (1.0 - smoothstep(70.0, 130.0, angle)));
            }

            half4 Frag(Varyings input) : SV_Target {
                float3 sun = normalize(_MainLightPosition.xyz);
                float2 uv = GetNormalizedScreenSpaceUV(input.positionCS);
                float3 seen = ComputeWorldSpacePosition(uv, SampleSceneDepth(uv), UNITY_MATRIX_I_VP) - _WorldSpaceCameraPos;
                float distance = length(seen);
                float3 way = seen / distance;
                float angle = degrees(acos(clamp(dot(way, sun), -1.0, 1.0)));
                float far = smoothstep(_Start, _Full, distance);
                if (far <= 0.0)
                    discard;

                float open = pow(saturate(OpenWay(way, sun, input.positionCS.xy)), _ShadowContrast);
                float halo = _Ambient + (1.0 - _Ambient) * exp(-angle * angle / (_Spread * _Spread));
                float light = halo * RaysAt(way, sun, angle) * open * far * _Strength;
                float core = exp(-angle * angle / (_CoreSize * _CoreSize)) * open * far;
                return half4(_Color.rgb * light + _CoreColor.rgb * core, 0);
            }
            ENDHLSL
        }
    }
}
