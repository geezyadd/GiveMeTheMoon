// A rope of light on a line: a strand picture running along it twice at different speeds over a soft glow, brightest in the
// middle of the line's width. Adds its light.
Shader "GiveMeTheMoon/Binding Rope" {
    Properties {
        _StrandMap ("Strand (white on nothing, along U)", 2D) = "black" {}
        [HDR] _StrandColor ("Strand colour", Color) = (3.8, 1.9, 0.57, 1)
        [HDR] _GlowColor ("Glow colour", Color) = (1, 0.28, 0.05, 1)
        _Tiling ("Pictures per metre", Float) = 0.25
        _Speed ("Speed, metres a second (minus: into the orb)", Float) = -9
        _GlowPower ("How narrow the glow is", Range(1, 12)) = 4
    }
    SubShader {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass {
            Name "Rope"
            Tags { "LightMode" = "UniversalForward" }
            Blend One One
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_StrandMap);
            SAMPLER(sampler_StrandMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _StrandMap_ST;
                half4 _StrandColor;
                half4 _GlowColor;
                float _Tiling;
                float _Speed;
                half _GlowPower;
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

            half Strand(float2 uv) {
                half4 strand = SAMPLE_TEXTURE2D(_StrandMap, sampler_StrandMap, uv);
                return strand.r * strand.a;
            }

            half4 Frag(Varyings input) : SV_Target {
                float along = input.uv.x * _Tiling;
                float run = _Time.y * _Speed * _Tiling;
                half strand = Strand(float2(along - run, input.uv.y))
                    + 0.7 * Strand(float2(along * 0.63 - run * 1.7 + 0.37, 1.0 - input.uv.y));
                half middle = 1.0 - abs(input.uv.y * 2.0 - 1.0);
                half glow = pow(saturate(middle), _GlowPower);
                return half4((_StrandColor.rgb * strand + _GlowColor.rgb * glow) * input.color.rgb * input.color.a, 1.0);
            }
            ENDHLSL
        }
    }
}
