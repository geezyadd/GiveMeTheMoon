// A black hole on a sphere mesh: every pixel's view ray is bent round the hole step by step. A ray that falls in is
// black, one that crosses the disc of hot gas takes its light, the rest show the scene behind, bent. Lengths inside are
// in horizon radii of the fully open hole. Every open hole is in the _DiveHole arrays (DiveBlackHoleShaderFeed): a ray is
// bent by all of them, so a hole behind another is seen, bent round it. A pixel under several holes is drawn once, by the
// nearest one, and the others leave it alone.
Shader "GiveMeTheMoon/Black Hole" {
    Properties {
        [Header(Shape)]
        _Reach ("Sphere radius, in horizon radii", Float) = 12
        _DiscInner ("Disc inner radius", Float) = 2.6
        _DiscOuter ("Disc outer radius", Float) = 8
        _Bend ("How strongly light bends", Range(0, 2)) = 1
        [Header(Colours)]
        [HDR] _HotColor ("Disc inner colour", Color) = (5, 3.4, 6.5, 1)
        [HDR] _MidColor ("Disc middle colour", Color) = (2.2, 0.6, 4.4, 1)
        [HDR] _ColdColor ("Disc outer colour", Color) = (0.25, 0.05, 1, 1)
        [HDR] _RimColor ("Light round the shadow", Color) = (2.6, 1.4, 4.5, 1)
        [HDR] _FlashColor ("Flash and wave colour", Color) = (3, 1.6, 6, 1)
        [Header(Wave)]
        _WaveLight ("Light of its front", Range(0, 6)) = 2.6
        _WaveWidth ("Width of its front, a share of the sphere", Range(0.002, 0.05)) = 0.008
        _WaveTail ("Length of the streaks behind it, a share of the sphere", Range(0.02, 0.6)) = 0.2
        _WaveRagged ("How uneven its front is", Range(0, 0.2)) = 0.05
        _WaveBend ("How far it moves the picture behind", Range(0, 0.3)) = 0.09
        [Header(Motion)]
        _Spin ("Disc speed", Float) = 9
        _Doppler ("Brighter on the side that comes nearer", Range(0, 1)) = 0.45
        [Header(Set by code)]
        _HoleIndex ("Place in the open holes, -1 for none", Float) = -1
    }
    SubShader {
        // Before the other transparents: beams and trails near the hole are drawn over it.
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-50" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass {
            Name "BlackHole"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            // The far side of the sphere, so it is drawn with the camera inside too; the scene's depth is read by hand.
            ZTest Always
            Cull Front

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"

            // For one hole; a ray that meets more of them gets as many again for each, up to MAX_RAY_STEPS.
            #define STEPS_PER_HOLE 80
            #define MAX_RAY_STEPS 240
            // The same number as DiveBlackHoleShaderFeed.MAX_HOLES.
            #define MAX_HOLES 8
            // The mesh is a little smaller than the round sphere it stands for: past this share nothing is drawn.
            #define DRAWN_SHARE 0.97
            #define FAR_AWAY 1e6

            int _DiveHoleCount;
            // Centre, sphere radius in metres.
            float4 _DiveHoleSphere[MAX_HOLES];
            // The disc's axis, the disc's time.
            float4 _DiveHoleAxis[MAX_HOLES];
            // Horizon size, disc size, bending, flash.
            float4 _DiveHoleStage[MAX_HOLES];
            // Wave radius (share of the sphere), wave light, 1 when it runs out and -1 when it falls in.
            float4 _DiveHoleRing[MAX_HOLES];

            CBUFFER_START(UnityPerMaterial)
                float _Reach;
                float _DiscInner;
                float _DiscOuter;
                float _Bend;
                half4 _HotColor;
                half4 _MidColor;
                half4 _ColdColor;
                half4 _RimColor;
                half4 _FlashColor;
                float _Spin;
                float _Doppler;
                float _HoleIndex;
                float _WaveLight;
                float _WaveWidth;
                float _WaveTail;
                float _WaveRagged;
                float _WaveBend;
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

            float Hash(float3 p) {
                p = frac(p * 0.3183099 + 0.1);
                p *= 17.0;
                return frac(p.x * p.y * p.z * (p.x + p.y + p.z));
            }

            float Noise(float3 p) {
                float3 cell = floor(p);
                float3 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(
                    lerp(lerp(Hash(cell), Hash(cell + float3(1, 0, 0)), f.x),
                         lerp(Hash(cell + float3(0, 1, 0)), Hash(cell + float3(1, 1, 0)), f.x), f.y),
                    lerp(lerp(Hash(cell + float3(0, 0, 1)), Hash(cell + float3(1, 0, 1)), f.x),
                         lerp(Hash(cell + float3(0, 1, 1)), Hash(cell + float3(1, 1, 1)), f.x), f.y), f.z);
            }

            // The gas where a ray crosses the disc: light and how much it hides. Inner gas turns faster, which draws
            // the clouds out into streaks.
            half4 DiscAt(int hole, float3 hit, float3 ray) {
                float core = _DiveHoleStage[hole].x;
                float disc = _DiveHoleStage[hole].y;
                float inner = _DiscInner * core;
                float outer = inner + (_DiscOuter - _DiscInner) * disc;
                float radius = length(hit);
                float share = (radius - inner) / max(outer - inner, 0.001);
                if (share <= 0.0 || share >= 1.0)
                    return 0;

                float3 up = _DiveHoleAxis[hole].xyz;
                float3 right = normalize(cross(up, abs(up.z) < 0.9 ? float3(0, 0, 1) : float3(1, 0, 0)));
                float3 forward = cross(right, up);
                float turn = _DiveHoleAxis[hole].w * _Spin * pow(max(radius, 0.5), -1.5);
                float s, c;
                sincos(turn, s, c);
                float2 flat2 = float2(dot(hit, right), dot(hit, forward)) / radius;
                flat2 = float2(flat2.x * c - flat2.y * s, flat2.x * s + flat2.y * c);
                float streaks = Noise(float3(flat2 * 2.2, radius * 2.4)) * 0.55
                    + Noise(float3(flat2 * 4.5 + 7.0, radius * 6.0)) * 0.3
                    + Noise(float3(flat2 * 9.0 + 3.0, radius * 13.0)) * 0.15;
                float gas = smoothstep(0.22, 0.75, streaks);

                float edge = smoothstep(0.0, 0.1, share) * pow(1.0 - share, 1.4);
                float3 along = cross(up, hit / radius);
                float nearing = 1.0 - _Doppler * dot(along, ray);
                half3 color = share < 0.35
                    ? lerp(_HotColor.rgb, _MidColor.rgb, share / 0.35)
                    : lerp(_MidColor.rgb, _ColdColor.rgb, (share - 0.35) / 0.65);
                float light = edge * (0.25 + 1.5 * gas) * nearing * nearing * saturate(disc * 4.0);
                return half4(color * light, saturate(edge * (0.35 + gas)) * saturate(disc * 4.0));
            }

            // The scene where a bent ray leaves for: what is that way, far off. Off the screen the picture is mirrored.
            half3 SceneToward(float3 direction, float2 ownUv, float holeDepth) {
                float4 clip = mul(UNITY_MATRIX_VP, float4(direction, 0.0));
                float2 ndc = clip.xy / max(clip.w, 0.05);
                ndc.y *= _ProjectionParams.x;
                float2 uv = abs(ndc * 0.5 + 0.5);
                uv = saturate(1.0 - abs(1.0 - fmod(uv, 2.0)));
                // A thing nearer than the hole is not behind it.
                if (LinearEyeDepth(SampleSceneDepth(uv), _ZBufferParams) < holeDepth)
                    uv = ownUv;
                return SampleSceneColor(uv);
            }

            // Uneven rays round a hole, 0 to 1; around: from its middle to where the view ray passes it.
            float StreaksAt(float3 around, float detail) {
                float streaks = Noise(around * detail + 5.0) * 0.65 + Noise(around * detail * 2.3 + 31.0) * 0.35;
                return smoothstep(0.38, 0.78, streaks);
            }

            // The wave that falls into an opening hole and runs out of a closed one: rays with
            // bright tips and pieces of a thin front between them, drawn out behind it. moved: how far it pushes the picture along around.
            half3 WaveAt(int hole, float share, float3 around, out float moved) {
                moved = 0.0;
                float strength = _DiveHoleRing[hole].y;
                if (strength <= 0.001)
                    return 0;

                float streaks = StreaksAt(around, 26.0);
                float patches = smoothstep(0.35, 0.8, Noise(around * 2.6 + 23.0));
                // The rays reach unevenly far, so their tips make no closed line.
                float ragged = (Noise(around * 2.0 + 3.0) - 0.5) + (streaks - 0.5) * 0.45;
                float ahead = _DiveHoleRing[hole].z;
                float radius = _DiveHoleRing[hole].x * (0.9 + ahead * ragged * _WaveRagged * 2.0);
                // Positive behind the front, where it has already been.
                float behind = (radius - share) * ahead;
                float rim = smoothstep(1.0, 0.88, share);
                // Sharp ahead, drawn out behind.
                float tip = behind > 0.0 ? exp(-behind / (_WaveWidth * 5.0)) : exp(-behind * behind / (_WaveWidth * _WaveWidth * 9.0));
                float front = tip * (streaks * (0.25 + 0.75 * patches) + 0.35 * patches * patches);
                float tail = behind > 0.0 ? exp(-behind / _WaveTail) * streaks * (0.3 + 0.6 * patches) : 0.0;
                float wide = behind / 0.06;
                moved = strength * _WaveBend * wide * exp(-wide * wide) * rim;
                half3 light = lerp(_FlashColor.rgb, _HotColor.rgb, 0.45) * front * _WaveLight + _FlashColor.rgb * tail;
                return light * strength * rim;
            }

            // How a straight ray from the eye paths one hole. Lengths in metres along the ray, passing in horizon radii.
            struct HolePath {
                float unit;
                float middle;
                float passing;
                float enter;
                float leave;
                // A camera close to the middle sees through the hole.
                float nearFade;
            };

            HolePath PathOf(int hole, float3 eye, float3 ray) {
                HolePath path;
                float radius = _DiveHoleSphere[hole].w;
                float3 from = eye - _DiveHoleSphere[hole].xyz;
                path.unit = max(radius / _Reach, 0.0001);
                path.middle = -dot(from, ray);
                float off = length(from + ray * path.middle);
                path.passing = off / path.unit;
                float halfChord = sqrt(max(radius * radius - off * off, 0.0));
                path.enter = max(path.middle - halfChord, 0.0);
                path.leave = path.middle + halfChord;
                path.nearFade = smoothstep(1.2, 3.6, length(from) / path.unit);
                return path;
            }

            bool IsDrawnAt(HolePath path, float seen) {
                return path.passing < _Reach * DRAWN_SHARE && path.leave > 0.0 && seen > path.enter;
            }

            bool IsNearer(int hole, int other, float3 eye) {
                float own = distance(_DiveHoleSphere[hole].xyz, eye);
                float others = distance(_DiveHoleSphere[other].xyz, eye);
                return own < others || (own == others && hole < other);
            }

            half4 Frag(Varyings input) : SV_Target {
                int self = (int)round(_HoleIndex);
                int count = min(_DiveHoleCount, MAX_HOLES);
                if (self < 0 || self >= count)
                    discard;

                float3 eye = GetCameraPositionWS();
                float3 ray = normalize(input.positionWS - eye);
                float2 uv = GetNormalizedScreenSpaceUV(input.positionCS);
                float3 cameraForward = -UNITY_MATRIX_V[2].xyz;
                float sceneDepth = LinearEyeDepth(SampleSceneDepth(uv), _ZBufferParams);
                float seen = sceneDepth / max(dot(ray, cameraForward), 0.01);

                HolePath own = PathOf(self, eye, ray);
                if (IsDrawnAt(own, seen) == false)
                    discard;

                // A hole the camera is inside of fades out: it is drawn alone, over the others.
                bool alone = own.nearFade < 1.0;
                HolePath paths[MAX_HOLES];
                bool counts[MAX_HOLES];
                float nearest[MAX_HOLES];
                float bends[MAX_HOLES];
                int met = 0;
                int h;
                [loop] for (h = 0; h < count; h++) {
                    paths[h] = PathOf(h, eye, ray);
                    counts[h] = h == self || (alone == false && paths[h].nearFade >= 1.0);
                    nearest[h] = FAR_AWAY;
                    bends[h] = 0.0;
                    if (counts[h] == false)
                        continue;

                    met++;
                    if (h != self && IsDrawnAt(paths[h], seen) && IsNearer(h, self, eye))
                        discard;
                }

                float3 p = eye;
                float3 v = ray;
                float travelled = 0.0;
                half3 light = 0;
                float through = 1.0;
                int fellInto = -1;
                int steps = min(STEPS_PER_HOLE * met, MAX_RAY_STEPS);

                [loop] for (int i = 0; i < steps; i++) {
                    float stepLength = FAR_AWAY;
                    float jump = FAR_AWAY;
                    float3 turnBy = 0;
                    int h1;
                    [loop] for (h1 = 0; h1 < count; h1++) {
                        // A thing in front of the middle of a hole is not bent by it, only the disc's near part lies over it.
                        bool blocked = seen < paths[h1].middle;
                        if (counts[h1] == false || (blocked && travelled > seen))
                            continue;

                        float unit = paths[h1].unit;
                        float3 q = (p - _DiveHoleSphere[h1].xyz) / unit;
                        float r = length(q);
                        if (r > _Reach) {
                            // Outside this sphere: how far along the ray it begins, if it is met at all.
                            float ahead = -dot(q, v);
                            float off2 = dot(q, q) - ahead * ahead;
                            if (ahead > 0.0 && off2 < _Reach * _Reach)
                                jump = min(jump, (ahead - sqrt(_Reach * _Reach - off2) + 0.02) * unit);
                            continue;
                        }

                        nearest[h1] = min(nearest[h1], r);
                        if (r < max(_DiveHoleStage[h1].x, 0.0001)) {
                            fellInto = h1;
                            break;
                        }

                        stepLength = min(stepLength, clamp(0.14 * r, 0.05, 1.2) * unit);
                        if (blocked)
                            continue;

                        // The bend dies out toward the sphere's edge, so the picture has no seam there.
                        float fade = saturate(1.0 - r / _Reach);
                        float3 spin = cross(q, v);
                        float3 turn = q * (1.5 * _DiveHoleStage[h1].z * _Bend * dot(spin, spin) * fade / (pow(r, 5.0) * unit));
                        turnBy += turn;
                        bends[h1] += length(turn);
                    }

                    if (fellInto >= 0 || through < 0.02)
                        break;

                    // A sphere that begins within the step is not stepped over.
                    stepLength = min(stepLength, jump);
                    if (stepLength >= FAR_AWAY)
                        break;

                    v = normalize(v - turnBy * stepLength);
                    float3 next = p + v * stepLength;

                    int h2;
                    [loop] for (h2 = 0; h2 < count; h2++) {
                        if (counts[h2] == false || (seen < paths[h2].middle && travelled > seen))
                            continue;

                        float3 center = _DiveHoleSphere[h2].xyz;
                        float before = dot(p - center, _DiveHoleAxis[h2].xyz);
                        float after = dot(next - center, _DiveHoleAxis[h2].xyz);
                        if (before * after < 0.0) {
                            float3 hit = (lerp(p, next, before / (before - after)) - center) / paths[h2].unit;
                            half4 gas = DiscAt(h2, hit, v);
                            light += gas.rgb * through;
                            through *= 1.0 - gas.a;
                        }
                    }

                    p = next;
                    travelled += stepLength;
                }

                bool fell = fellInto >= 0;
                float bent = fell ? 1.0 : saturate((1.0 - dot(v, ray)) * 400.0);
                int strongest = self;
                float strongestBend = 0.0;
                half3 glow = 0;
                float3 moved = 0;
                [loop] for (h = 0; h < count; h++) {
                    if (counts[h] == false)
                        continue;

                    if (bends[h] > strongestBend) {
                        strongestBend = bends[h];
                        strongest = h;
                    }

                    float4 stage = _DiveHoleStage[h];
                    // The thin bright line round the shadow: rays that nearly went round.
                    if (h != fellInto && seen >= paths[h].middle)
                        glow += _RimColor.rgb * exp(-max(nearest[h] / max(stage.x, 0.0001) - 1.5, 0.0) * 5.0)
                            * saturate(stage.x * 3.0) * through * saturate(stage.z);

                    bool behindShadow = fell && h != fellInto && paths[h].middle > paths[max(fellInto, 0)].middle;
                    if (seen <= paths[h].middle || behindShadow || paths[h].leave <= 0.0)
                        continue;

                    float passing = paths[h].passing;
                    float share = passing / _Reach;
                    float flash = stage.w * smoothstep(1.0, 0.75, share)
                        * (0.25 / (passing * passing + 0.12) + 0.9 * exp(-passing * 0.9));
                    float3 aside = eye + ray * paths[h].middle - _DiveHoleSphere[h].xyz;
                    float3 around = aside / max(length(aside), 0.0001);
                    float waveMoves;
                    glow += WaveAt(h, share, around, waveMoves);
                    glow += _FlashColor.rgb * flash * (0.65 + 0.7 * StreaksAt(around, 9.0));
                    moved += around * waveMoves;
                }

                if (fell == false && dot(moved, moved) > 0.0) {
                    bent = max(bent, saturate(length(moved) * 300.0));
                    v = normalize(v + moved);
                }

                half3 behind = 0;
                if (fell == false)
                    behind = SceneToward(v, uv, dot(_DiveHoleSphere[strongest].xyz - eye, cameraForward));
                float cover = 1.0 - through * (1.0 - bent);
                half3 color = light + behind * (through * bent) + glow;

                return half4(color, cover) * own.nearFade;
            }
            ENDHLSL
        }
    }
}
