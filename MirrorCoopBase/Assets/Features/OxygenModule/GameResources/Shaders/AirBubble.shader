// The bubble of air round a platform: a thin film seen from inside and outside, brighter edge-on, with slow streaks like on
// soap and a bright line where it cuts through rock. It breathes slowly, and waves run over it from where a player went
// through (AirBubbleRipples). Adds its light, writes no depth. On a sphere 1 m across, scaled.
Shader "Features/OxygenModule/AirBubble" {
    Properties {
        [HDR] _Color ("Color", Color) = (0.25, 0.8, 1, 1)
        _Film ("Film (everywhere)", Range(0, 0.3)) = 0.025
        _Edge ("Edge-on glow", Range(0, 2)) = 0.5
        _EdgePower ("Edge-on tightness", Range(0.5, 8)) = 3
        _Streaks ("Streaks", Range(0, 1)) = 0.14
        _InsideShare ("Streaks and film from inside, share", Range(0, 1)) = 0.4
        _StreakScale ("Streaks over the sphere", Range(1, 20)) = 5
        _StreakSpeed ("Streak speed", Range(0, 1)) = 0.08
        _Cut ("Glow where it cuts rock", Range(0, 2)) = 0.6
        _CutMeters ("Width of that glow, meters", Range(0.05, 4)) = 0.7
        _Pulse ("Breathing, share of the brightness", Range(0, 1)) = 0.35
        _PulseSeconds ("One breath, seconds", Range(0.5, 10)) = 3.5
        _Ripple ("Wave brightness", Range(0, 2)) = 0.45
        _RippleSpeed ("Wave speed, m/s", Range(1, 60)) = 16
        _RippleWidth ("Wave width, meters", Range(0.1, 6)) = 1.1
        _RippleSeconds ("Wave life, seconds", Range(0.1, 5)) = 1.4
    }
    SubShader {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass {
            Name "AirBubble"
            Tags { "LightMode" = "UniversalForward" }
            Blend One One
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half _Film;
                half _Edge;
                half _EdgePower;
                half _Streaks;
                half _InsideShare;
                float _StreakScale;
                float _StreakSpeed;
                half _Cut;
                float _CutMeters;
                half _Pulse;
                float _PulseSeconds;
                half _Ripple;
                float _RippleSpeed;
                float _RippleWidth;
                float _RippleSeconds;
            CBUFFER_END

            // xyz: where on the bubble a wave began (a world direction from the centre), w: its age.
            float4 _Ripples[6];
            float _RippleStrengths[6];

            struct Attributes {
                float4 positionOS : POSITION;
            };

            struct Varyings {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 positionOS : TEXCOORD1;
            };

            Varyings Vert(Attributes input) {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.positionOS = input.positionOS.xyz;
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
                return lerp(lerp(lerp(Hash(cell), Hash(cell + float3(1, 0, 0)), f.x),
                                 lerp(Hash(cell + float3(0, 1, 0)), Hash(cell + float3(1, 1, 0)), f.x), f.y),
                            lerp(lerp(Hash(cell + float3(0, 0, 1)), Hash(cell + float3(1, 0, 1)), f.x),
                                 lerp(Hash(cell + float3(0, 1, 1)), Hash(cell + float3(1, 1, 1)), f.x), f.y), f.z);
            }

            // Rings widening from each start, with a fainter one behind; they fade out over their life.
            half Waves(float3 fromCenter) {
                float radius = length(fromCenter);
                float3 direction = fromCenter / radius;
                half waves = 0;
                for (int i = 0; i < 6; i++) {
                    float age = _Ripples[i].w;
                    float left = saturate(1.0 - age / _RippleSeconds);
                    float away = acos(clamp(dot(direction, _Ripples[i].xyz), -1.0, 1.0)) * radius;
                    float front = (away - age * _RippleSpeed) / _RippleWidth;
                    float behind = front + 2.6;
                    waves += _RippleStrengths[i] * left * left * (exp(-front * front) + 0.45 * exp(-behind * behind));
                }
                return waves;
            }

            half4 Frag(Varyings input) : SV_Target {
                float3 direction = normalize(input.positionOS);
                float3 normal = normalize(TransformObjectToWorldDir(direction));
                float3 viewRay = normalize(input.positionWS - GetCameraPositionWS());
                half edge = pow(1.0 - saturate(abs(dot(normal, viewRay))), _EdgePower);

                float time = _Time.y * _StreakSpeed;
                float3 p = direction * _StreakScale;
                float warp = Noise(p * 0.7 + time);
                float film = Noise(p + float3(warp * 2.5, -time * 2.0, warp * 1.5));
                half streak = smoothstep(0.09, 0.0, abs(film - 0.5));

                float2 screen = GetNormalizedScreenSpaceUV(input.positionCS);
                float behind = LinearEyeDepth(SampleSceneDepth(screen), _ZBufferParams);
                float here = -TransformWorldToView(input.positionWS).z;
                half cut = saturate(1.0 - (behind - here) / _CutMeters);

                // Quieter for a camera inside.
                float3 center = TransformObjectToWorld(float3(0, 0, 0));
                bool isInside = distance(GetCameraPositionWS(), center) < distance(input.positionWS, center);
                half share = isInside ? _InsideShare : 1.0;
                half breath = 1.0 + _Pulse * sin(_Time.y * TWO_PI / _PulseSeconds);
                half light = breath * (share * (_Film + _Streaks * streak) + _Edge * edge + _Cut * cut * cut)
                    + _Ripple * Waves(input.positionWS - center);
                return half4(_Color.rgb * light, 1.0);
            }
            ENDHLSL
        }
    }
}
