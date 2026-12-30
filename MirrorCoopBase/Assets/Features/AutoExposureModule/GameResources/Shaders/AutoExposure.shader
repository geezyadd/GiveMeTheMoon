// The auto exposure (AutoExposureRenderPass): measures the picture, moves the exposure, multiplies the picture by it.
// Brightness and exposure are in stops (log2).
Shader "Hidden/AutoExposure/AutoExposure" {
    SubShader {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        ZWrite Off
        ZTest Always
        Cull Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

        // The size of the brightness texture, the same as in AutoExposureRenderPass.
        #define CELLS int2(32, 18)
        // Points measured in a cell, a side.
        #define TAPS 6

        // x: the usual brightness, y: strength, z: how far from the usual a point is counted.
        float4 _AutoExposureShape;
        // x: the darkest, y: the lightest exposure; z, w: the share of the way to go this frame, darker and lighter.
        float4 _AutoExposureLimits;
        TEXTURE2D(_AutoExposurePrevious);
        ENDHLSL

        Pass {
            Name "Measure"
            Blend Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            float4 Frag(Varyings input) : SV_Target {
                float sum = 0.0;
                for (int y = 0; y < TAPS; y++)
                    for (int x = 0; x < TAPS; x++) {
                        float2 uv = input.texcoord + ((float2(x, y) + 0.5) / TAPS - 0.5) / CELLS;
                        float3 color = SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_LinearClamp, uv, 0).rgb;
                        // Every point is held in the counted range by itself, so a small bright thing weighs little.
                        float stops = log2(max(Luminance(color), 1e-5));
                        sum += clamp(stops, _AutoExposureShape.x - _AutoExposureShape.z, _AutoExposureShape.x + _AutoExposureShape.z);
                    }
                return sum / (TAPS * TAPS);
            }
            ENDHLSL
        }

        Pass {
            Name "Adapt"
            Blend Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            float4 Frag(Varyings input) : SV_Target {
                float sum = 0.0;
                float weights = 0.0;
                for (int y = 0; y < CELLS.y; y++)
                    for (int x = 0; x < CELLS.x; x++) {
                        // The middle of the picture counts the most: the eye is used to what it looks at.
                        float2 fromMiddle = (float2(x, y) + 0.5) / CELLS * 2.0 - 1.0;
                        float weight = exp(-3.0 * dot(fromMiddle, fromMiddle));
                        sum += LOAD_TEXTURE2D_X(_BlitTexture, int2(x, y)).r * weight;
                        weights += weight;
                    }

                float wanted = (_AutoExposureShape.x - sum / weights) * _AutoExposureShape.y;
                wanted = clamp(wanted, _AutoExposureLimits.x, _AutoExposureLimits.y);
                float previous = LOAD_TEXTURE2D(_AutoExposurePrevious, int2(0, 0)).r;
                float share = wanted < previous ? _AutoExposureLimits.z : _AutoExposureLimits.w;
                // On the first frame the share is 1 and what was kept before is of no use.
                return share >= 1.0 ? wanted : lerp(previous, wanted, share);
            }
            ENDHLSL
        }

        Pass {
            Name "Expose"
            Blend DstColor Zero, Zero One

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            float4 Frag(Varyings input) : SV_Target {
                return float4(exp2(LOAD_TEXTURE2D_X(_BlitTexture, int2(0, 0)).rrr), 1.0);
            }
            ENDHLSL
        }
    }
}
