// The look of the drone pack's own shader (Global/Packages/PLX/DronesRC2/Arcade.shader, the same properties) with the depth
// passes that one lacks: without them the space haze takes a drone for the far background and paints over it, and the drone
// looks see-through.
Shader "GiveMeTheMoon/Drone Body" {
    Properties {
        _MainTex("Paint and decals", 2D) = "black" {}
        _Mask("Emission / eyes", 2D) = "white" {}
        _Gain("Emission strength", Range(0, 10)) = 0
        [HDR] _Glow("Signal", Color) = (0, 0, 0, 1)
        [HideInInspector] _Tile("Tile", Vector) = (1, 1, 0, 0)
        [HideInInspector] _Channel("Channel", Vector) = (1, 0, 0, 0)
        [HideInInspector] _Params("Texture, hose, eyes, roughness", Vector) = (0, 0, 0, 0.5)
        _Base("Screen base", Color) = (0, 0, 0, 1)
        _Opacity("Opacity", Range(0, 1)) = 1
        [HideInInspector] _Src("Src", Float) = 1
        [HideInInspector] _Dst("Dst", Float) = 0
        [HideInInspector] _Write("Write", Float) = 1
    }

    SubShader {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" }

        HLSLINCLUDE
        #pragma target 3.0
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

        TEXTURE2D(_MainTex);
        SAMPLER(sampler_MainTex);
        TEXTURE2D(_Mask);
        SAMPLER(sampler_Mask);

        CBUFFER_START(UnityPerMaterial)
        float4 _MainTex_ST;
        float4 _Mask_ST;
        float4 _Glow;
        float4 _Tile;
        float4 _Channel;
        float4 _Params;
        float4 _Base;
        float _Gain;
        float _Opacity;
        float _Src;
        float _Dst;
        float _Write;
        CBUFFER_END

        struct Attributes {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
            float4 color : COLOR;
            float2 uv : TEXCOORD0;
        };

        struct Varyings {
            float4 positionCS : SV_POSITION;
            float2 uv : TEXCOORD0;
            float3 normalWS : TEXCOORD1;
            float3 viewWS : TEXCOORD2;
            float4 color : COLOR;
        };

        Varyings Vert(Attributes input) {
            Varyings output;
            float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
            output.positionCS = TransformWorldToHClip(positionWS);
            output.normalWS = TransformObjectToWorldNormal(input.normalOS);
            output.viewWS = GetWorldSpaceViewDir(positionWS);
            output.color = input.color;
            output.uv = input.uv;
            return output;
        }
        ENDHLSL

        Pass {
            Name "Forward"
            Tags { "LightMode" = "UniversalForwardOnly" }
            Blend [_Src] [_Dst]
            ZWrite [_Write]

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            float4 Frag(Varyings input) : SV_Target {
                float2 uv = input.uv;
                if (_Params.y > 0.5)
                    uv.y = frac(uv.y * 2.0);
                uv = uv * _Tile.xy + _Tile.zw;

                float4 paint = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv);
                float3 color = lerp(input.color.rgb, paint.rgb, paint.a * _Params.x) * lerp(1.0, 2.3, _Params.y);
                color = lerp(color, _Base.rgb, _Params.z);

                float3 normal = normalize(input.normalWS);
                float3 view = normalize(input.viewWS);
                Light sun = GetMainLight();
                float3 light = SampleSH(normal) + sun.color * saturate(dot(normal, sun.direction));
                float shine = pow(saturate(dot(normal, normalize(sun.direction + view))), 32.0) * 0.22 * (1.0 - _Params.w);
                float signal = dot(SAMPLE_TEXTURE2D(_Mask, sampler_Mask, uv), _Channel);
                return float4(color * max(light, 0.13) + shine + _Glow.rgb * _Gain * signal, _Opacity);
            }
            ENDHLSL
        }

        Pass {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment DepthFrag

            float DepthFrag(Varyings input) : SV_Target {
                return input.positionCS.z;
            }
            ENDHLSL
        }

        Pass {
            Name "DepthNormalsOnly"
            Tags { "LightMode" = "DepthNormalsOnly" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment DepthNormalsFrag

            float4 DepthNormalsFrag(Varyings input) : SV_Target {
                return float4(normalize(input.normalWS), 0.0);
            }
            ENDHLSL
        }
    }
}
