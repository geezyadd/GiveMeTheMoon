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
        _LeastShadow ("Smaller things cut no shadow, a share of the screen's height", Range(0, 0.2)) = 0.025
        _ShadowReach ("Length of the shadows, a share of the screen's height", Range(0.1, 2)) = 0.9
        [Header(Rays and shadows melt away from the light. Degrees from it)]
        _MeltFrom ("Begin to melt", Range(0, 180)) = 95
        _MeltFull ("Gone from", Range(0, 180)) = 145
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

            // Fewer leave a grain in the shadows.
            #define STEPS 80

            // The open black holes (DiveBlackHoleShaderFeed, the same arrays as BlackHole.shader): they swallow this light.
            #define MAX_HOLES 8
            // Lengths in the hole's own radii: all the light is gone up to the first, all of it is there from the second.
            #define HOLE_SWALLOWS 3.2
            #define HOLE_LEAVES 8.0
            // The sphere's radius in horizon radii, _Reach of BlackHole.mat.
            #define HOLE_REACH 12.0
            int _DiveHoleCount;
            float4 _DiveHoleSphere[MAX_HOLES];
            float4 _DiveHoleStage[MAX_HOLES];

            // The whole planet before it blows up (DivePlanetView): middle and radius, radius 0 when there is none.
            float4 _DivePlanetSphere;
            // 1 during the dive's opening shot (DiveFieldReveal): no shadows and rays, 0 all of them.
            float _DiveStreaksHidden;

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
                float _LeastShadow;
                float _ShadowReach;
                float _MeltFrom;
                float _MeltFull;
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

            // 1 where nothing stands before the light, 0 behind a thing.
            float OpenAt(float2 uv) {
                float depth = LinearEyeDepth(SAMPLE_TEXTURE2D_X_LOD(_CameraDepthTexture, sampler_PointClamp, uv, 0).r, _ZBufferParams);
                return depth > _Source ? 1.0 : 1.0 - smoothstep(_BlockFrom * 0.5, _BlockFrom, depth);
            }

            // How far along the way a side of the screen is; the way is a plain lerp, so is the distance to a side.
            float UntilSide(float from, float to) {
                return to < 0.0 ? from / max(from - to, 1e-5) : 1.0;
            }

            // How much light comes to this pixel past the things between it and the light. Only what is on the screen is
            // known, so the way ends at its side; the nearer to the pixel a thing is, the darker its shadow.
            float OpenWay(float3 way, float3 sun, float2 pixel) {
                float4 from = ScreenOf(way);
                float4 to = ScreenOf(sun);
                float end = min(min(UntilSide(from.x, to.x), UntilSide(from.w - from.x, to.w - to.x)),
                    min(UntilSide(from.y, to.y), UntilSide(from.w - from.y, to.w - to.y)));
                float4 last = lerp(from, to, end * 0.999);
                float2 start = from.xy / max(from.w, 1e-4);
                float2 path = last.xy / max(last.w, 1e-4) - start;
                float2 aspect = float2(_ScreenParams.x / _ScreenParams.y, 1.0);
                float pathLength = max(length(path * aspect), 1e-4);
                float share = min(1.0, _ShadowReach / pathLength);
                float2 aside = float2(-path.y * aspect.y, path.x * aspect.x) / pathLength * (_LeastShadow * 0.5) / aspect;

                float shift = InterleavedGradientNoise(pixel, 0);
                float shut = 0.0;
                for (int i = 0; i < STEPS; i++) {
                    float t = (i + shift) / STEPS;
                    float2 uv = start + path * (t * share);
                    // Only what covers both sides of the way is a shadow, so small things cut none.
                    float open = max(OpenAt(uv - aside), OpenAt(uv + aside));
                    shut += (1.0 - open) * (1.0 - t);
                }
                // A shorter way holds less of the shadow than a full one.
                return saturate(1.0 - shut * 2.0 / STEPS * saturate(pathLength * share / _ShadowReach));
            }

            // Rays of uneven width and brightness round the light; they belong to the sky, not to the screen.
            float RaysAt(float3 way, float3 sun, float angle) {
                float3 across = normalize(cross(sun, abs(sun.y) < 0.9 ? float3(0, 1, 0) : float3(1, 0, 0)));
                float2 side = float2(dot(way, across), dot(way, cross(sun, across)));
                side /= max(length(side), 1e-4);
                float drift = _Time.y * _RayDrift;
                float noise = Noise(side * _RayCount + drift + 11.3) * 0.6 + Noise(side * _RayCount * 2.7 - drift * 1.7 + 47.9) * 0.4;
                float rays = smoothstep(0.25, 0.8, noise) * 1.8;
                return lerp(1.0, rays, _RayContrast * smoothstep(0.0, _CoreSize * 2.0, angle));
            }

            // 0 where the light would lie over a hole and wash its shadow and disc out; it dies toward the hole softly.
            float PastHoles(float3 way, float distance) {
                float left = 1.0;
                for (int i = 0; i < min(_DiveHoleCount, MAX_HOLES); i++) {
                    float3 toHole = _DiveHoleSphere[i].xyz - _WorldSpaceCameraPos;
                    float middle = dot(toHole, way);
                    if (middle <= 0.0 || middle > distance)
                        continue;

                    float core = _DiveHoleSphere[i].w / HOLE_REACH * max(_DiveHoleStage[i].x, 0.0001);
                    left *= smoothstep(HOLE_SWALLOWS, HOLE_LEAVES, length(toHole - way * middle) / core);
                }

                return left;
            }

            // 0 on the planet's disc: the light would lie over it like a veil.
            float PastPlanet(float3 way) {
                float3 toPlanet = _DivePlanetSphere.xyz - _WorldSpaceCameraPos;
                float middle = dot(toPlanet, way);
                if (_DivePlanetSphere.w <= 0.0 || middle <= 0.0)
                    return 1.0;

                return smoothstep(0.97, 1.0, length(toPlanet - way * middle) / _DivePlanetSphere.w);
            }

            half4 Frag(Varyings input) : SV_Target {
                float3 sun = normalize(_MainLightPosition.xyz);
                float2 uv = GetNormalizedScreenSpaceUV(input.positionCS);
                float3 seen = ComputeWorldSpacePosition(uv, SampleSceneDepth(uv), UNITY_MATRIX_I_VP) - _WorldSpaceCameraPos;
                float distance = length(seen);
                float3 way = seen / distance;
                float angle = degrees(acos(clamp(dot(way, sun), -1.0, 1.0)));
                float far = smoothstep(_Start, _Full, distance);
                far *= PastHoles(way, distance) * PastPlanet(way);
                if (far <= 0.0)
                    discard;

                // Straight away from the light all rays and shadows meet in a point, like a second light: they melt before it.
                float streaks = 1.0 - smoothstep(_MeltFrom, _MeltFull, angle);
                streaks *= 1.0 - _DiveStreaksHidden;
                float open = lerp(1.0, pow(saturate(OpenWay(way, sun, input.positionCS.xy)), _ShadowContrast), streaks);
                float halo = _Ambient + (1.0 - _Ambient) * exp(-angle * angle / (_Spread * _Spread));
                float light = halo * lerp(1.0, RaysAt(way, sun, angle), streaks) * open * far * _Strength;
                float core = exp(-angle * angle / (_CoreSize * _CoreSize)) * open * far;
                return half4(_Color.rgb * light + _CoreColor.rgb * core, 0);
            }
            ENDHLSL
        }
    }
}
