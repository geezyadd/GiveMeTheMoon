// A black hole on a sphere mesh: every pixel's view ray is bent round the hole step by step. A ray that falls in is
// black, one that crosses the disc of hot gas takes its light, the rest show the scene behind, bent. Lengths inside are
// in horizon radii of the fully open hole. DiveBlackHoleView opens and closes it through the "Stage" properties.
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
        [HDR] _FlashColor ("Flash and ring colour", Color) = (3, 1.6, 6, 1)
        [Header(Motion)]
        _Spin ("Disc speed", Float) = 9
        _Doppler ("Brighter on the side that comes nearer", Range(0, 1)) = 0.45
        [Header(Stage)]
        _Core ("Horizon size", Float) = 1
        _Disc ("Disc size", Range(0, 1)) = 1
        _Lens ("Bending", Range(0, 1.5)) = 1
        _Flash ("Flash", Range(0, 1)) = 0
        _Ring ("Ring radius, share of the sphere", Range(0, 1)) = 0
        _RingLight ("Ring light", Range(0, 1)) = 0
        _Phase ("Disc time", Float) = 0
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

            #define MAX_STEPS 80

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
                float _Core;
                float _Disc;
                float _Lens;
                float _Flash;
                float _Ring;
                float _RingLight;
                float _Phase;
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
            half4 DiscAt(float3 hit, float3 ray, float3 right, float3 forward, float3 up) {
                float inner = _DiscInner * _Core;
                float outer = inner + (_DiscOuter - _DiscInner) * _Disc;
                float radius = length(hit);
                float share = (radius - inner) / max(outer - inner, 0.001);
                if (share <= 0.0 || share >= 1.0)
                    return 0;

                float turn = _Phase * _Spin * pow(max(radius, 0.5), -1.5);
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
                float light = edge * (0.25 + 1.5 * gas) * nearing * nearing * saturate(_Disc * 4.0);
                return half4(color * light, saturate(edge * (0.35 + gas)) * saturate(_Disc * 4.0));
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

            half4 Frag(Varyings input) : SV_Target {
                float3 center = TransformObjectToWorld(float3(0, 0, 0));
                // The mesh is 1 m across.
                float unit = 0.5 * length(TransformObjectToWorldDir(float3(1, 0, 0), false)) / _Reach;
                float3 up = normalize(TransformObjectToWorldDir(float3(0, 1, 0)));
                float3 right = normalize(TransformObjectToWorldDir(float3(1, 0, 0)));
                float3 forward = cross(right, up);

                float3 eye = GetCameraPositionWS();
                float3 ray = normalize(input.positionWS - eye);
                float3 from = (eye - center) / unit;
                float middle = -dot(from, ray);
                float passing = length(from + ray * middle);
                float halfChord = sqrt(max(_Reach * _Reach - passing * passing, 0.0));
                float start = max(middle - halfChord, 0.0);

                float2 uv = GetNormalizedScreenSpaceUV(input.positionCS);
                float3 cameraForward = -UNITY_MATRIX_V[2].xyz;
                float sceneDepth = LinearEyeDepth(SampleSceneDepth(uv), _ZBufferParams);
                float seen = sceneDepth / max(dot(ray, cameraForward), 0.01) / unit;
                if (seen <= start)
                    discard;

                // A thing in front of the middle of the hole is not bent, only the disc's near part lies over it.
                bool blocked = seen < middle;
                float pull = blocked ? 0.0 : _Lens * _Bend;
                float horizon = max(_Core, 0.0001);

                float3 p = from + ray * start;
                float3 v = ray;
                float travelled = start;
                float nearest = passing;
                half3 light = 0;
                float through = 1.0;
                bool fell = false;

                for (int i = 0; i < MAX_STEPS; i++) {
                    float r = length(p);
                    nearest = i == 0 ? r : min(nearest, r);
                    if (r < horizon) {
                        fell = true;
                        break;
                    }
                    if ((r > _Reach && dot(p, v) > 0.0) || (blocked && travelled > seen) || through < 0.02)
                        break;

                    float stepLength = clamp(0.14 * r, 0.05, 1.2);
                    // The bend dies out toward the sphere's edge, so the picture has no seam there.
                    float fade = saturate(1.0 - r / _Reach);
                    float3 spin = cross(p, v);
                    v = normalize(v - p * (1.5 * pull * dot(spin, spin) * fade / pow(r, 5.0)) * stepLength);
                    float3 next = p + v * stepLength;

                    float before = dot(p, up);
                    float after = dot(next, up);
                    if (before * after < 0.0) {
                        half4 gas = DiscAt(lerp(p, next, before / (before - after)), v, right, forward, up);
                        light += gas.rgb * through;
                        through *= 1.0 - gas.a;
                    }

                    p = next;
                    travelled += stepLength;
                }

                float open = saturate(_Core * 3.0);
                float bent = fell ? 1.0 : saturate((1.0 - dot(v, ray)) * 400.0);
                half3 behind = 0;
                if (fell == false && blocked == false)
                    behind = SceneToward(v, uv, dot(center - eye, cameraForward));
                float cover = blocked ? 1.0 - through : 1.0 - through * (1.0 - bent);
                half3 color = light + behind * (through * bent);

                // The thin bright line round the shadow: rays that nearly went round.
                if (fell == false && blocked == false)
                    color += _RimColor.rgb * exp(-max(nearest / horizon - 1.5, 0.0) * 5.0) * open * through * saturate(_Lens);

                float visible = seen > middle ? 1.0 : 0.0;
                float edgeFade = smoothstep(1.0, 0.75, passing / _Reach);
                float flash = _Flash * edgeFade * (0.25 / (passing * passing + 0.12) + 0.9 * exp(-passing * 0.9));
                float ringOff = (passing / _Reach - _Ring * 0.95) / 0.03;
                float ring = _RingLight * exp(-ringOff * ringOff) * smoothstep(1.0, 0.9, passing / _Reach);
                color += _FlashColor.rgb * (flash + ring) * visible;

                // A player inside the hole still sees where they are.
                float nearFade = smoothstep(1.2, 3.6, length(from));
                return half4(color, cover) * nearFade;
            }
            ENDHLSL
        }
    }
}
