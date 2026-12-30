// The trail of a thrown ability: a hot head that cools down and is torn to wisps toward the end. For a trail or a line
// with stretched texture coordinates, U 0 at the head; the renderer's own colour multiplies it. Adds its light.
Shader "GiveMeTheMoon/Ability Trail" {
    Properties {
        [HDR] _HeadColor ("At the head", Color) = (4, 3, 6, 1)
        [HDR] _TailColor ("At the end", Color) = (0.7, 0.15, 2.4, 1)
        _Wisps ("Wisps along it", Float) = 5
        _Speed ("Speed of the wisps", Float) = 2.5
        _Tear ("How torn the end is", Range(0, 1)) = 0.8
        _Edge ("How soft the sides are", Range(0.5, 6)) = 1.6
    }
    SubShader {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass {
            Name "Trail"
            Tags { "LightMode" = "UniversalForward" }
            Blend One One
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _HeadColor;
                half4 _TailColor;
                float _Wisps;
                float _Speed;
                half _Tear;
                half _Edge;
            CBUFFER_END

            struct Attributes {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            struct Varyings {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            Varyings Vert(Attributes input) {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }

            float Hash(float2 p) {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float Noise(float2 p) {
                float2 cell = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(Hash(cell), Hash(cell + float2(1, 0)), f.x),
                    lerp(Hash(cell + float2(0, 1)), Hash(cell + float2(1, 1)), f.x), f.y);
            }

            half4 Frag(Varyings input) : SV_Target {
                float along = saturate(input.uv.x);
                float2 p = float2(along * _Wisps - _Time.y * _Speed, input.uv.y * 3.0);
                float noise = 0.65 * Noise(p) + 0.35 * Noise(p * 2.7 + 11.0);
                half whole = smoothstep(along * _Tear - 0.12, along * _Tear + 0.22, noise);
                half middle = saturate(1.0 - abs(input.uv.y * 2.0 - 1.0));
                half shape = pow(middle, _Edge) * whole * (1.0 - along);
                half3 color = lerp(_HeadColor.rgb, _TailColor.rgb, saturate(along * 2.2));
                return half4(color * input.color.rgb * (shape * input.color.a), 0.0);
            }
            ENDHLSL
        }
    }
}
