// The part of a hero that has come out of the television's screen: everything behind the glass is cut off
// (_MenuSkitGlassPlane, set by MenuSkitWindowCamera), there the picture on the screen shows the same body.
Shader "MenuSkits/Hero Through Glass" {
    Properties {
        _BaseMap ("Base map", 2D) = "white" {}
        _BaseColor ("Colour", Color) = (1, 1, 1, 1)
        _Smoothness ("Smoothness", Range(0, 1)) = 0.3
        _ScreenLight ("Light of the picture on what is near the glass", Color) = (0.55, 0.4, 0.35, 1)
        [HDR] _EdgeLight ("Glow where the glass cuts the body", Color) = (0.12, 1.0, 2.0, 1)
    }
    SubShader {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            half4 _ScreenLight;
            half4 _EdgeLight;
            half _Smoothness;
        CBUFFER_END
        float4 _MenuSkitGlassPlane;
        // Set by MenuSkitGlassContact.
        float _MenuSkitContactGlow;
        float4x4 _MenuSkitPictureFromWorld;
        TEXTURE2D(_MenuSkitContact);
        SAMPLER(sampler_linear_clamp);

        struct Attributes { float4 position : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; };
        struct Varyings { float4 position : SV_POSITION; float3 world : TEXCOORD0; float3 normal : TEXCOORD1; float2 uv : TEXCOORD2; };

        Varyings Vert(Attributes input) {
            Varyings output;
            output.world = TransformObjectToWorld(input.position.xyz);
            output.position = TransformWorldToHClip(output.world);
            output.normal = TransformObjectToWorldNormal(input.normal);
            output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
            return output;
        }

        float InFrontOfGlass(float3 world) { return dot(_MenuSkitGlassPlane.xyz, world) + _MenuSkitGlassPlane.w; }

        // 1 where the glass cuts the body right beside, 0 for a part that is only near the glass (a hand on the frame).
        float IsCutBeside(float3 world) {
            float2 uv = mul(_MenuSkitPictureFromWorld, float4(world, 1)).xy;
            float most = 0;
            for (int i = 0; i < 8; i++) {
                float2 beside = float2(cos(i * 0.7854) * 0.75, sin(i * 0.7854)) * (i % 2 ? 0.045 : 0.09);
                float2 cut = SAMPLE_TEXTURE2D_LOD(_MenuSkitContact, sampler_linear_clamp, uv + beside, 0).rg;
                most = max(most, min(cut.r, cut.g));
            }
            return saturate(most) * all(abs(uv - 0.5) < 0.5);
        }
        ENDHLSL

        Pass {
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _FORWARD_PLUS

            half4 Frag(Varyings input) : SV_Target {
                float front = InFrontOfGlass(input.world);
                clip(front);
                half3 base = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv).rgb * _BaseColor.rgb;

                InputData data = (InputData)0;
                data.positionWS = input.world;
                data.normalWS = normalize(input.normal);
                data.viewDirectionWS = GetWorldSpaceNormalizeViewDir(input.world);
                data.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.position);
                data.bakedGI = SampleSH(data.normalWS) + _ScreenLight.rgb * exp(-front * 5);
                data.shadowMask = 1;
                SurfaceData surface = (SurfaceData)0;
                surface.albedo = base;
                surface.smoothness = _Smoothness;
                surface.occlusion = 1;
                surface.alpha = 1;
                half3 lit = UniversalFragmentPBR(data, surface).rgb;
                // Never brighter than the picture beside it: the white eyes would glow.
                lit /= max(1, max(lit.r, max(lit.g, lit.b)) / 0.9);
                lit += _EdgeLight.rgb * _MenuSkitContactGlow * IsCutBeside(input.world) * (exp(-front * 90) * 1.3 + exp(-front * 22) * 0.35);
                return half4(lit, 1);
            }
            ENDHLSL
        }
        Pass {
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            half4 Frag(Varyings input) : SV_Target {
                clip(InFrontOfGlass(input.world));
                return input.position.z;
            }
            ENDHLSL
        }
        Pass {
            Tags { "LightMode" = "DepthNormals" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            half4 Frag(Varyings input) : SV_Target {
                clip(InFrontOfGlass(input.world));
                return half4(NormalizeNormalPerPixel(input.normal), 0);
            }
            ENDHLSL
        }
    }
}
