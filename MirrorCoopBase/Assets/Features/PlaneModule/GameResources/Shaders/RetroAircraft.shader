// The look of the AircraftRetro01 pack: a colour palette (UV0) with printed graphics over it (UV2, which one is in the vertex
// colour's red). Made after the pack's own shader, with one variant for the body and the glass, and with the dissolve
// (Dissolve.hlsl), so PlaneDissolve needs no other material for it.
Shader "GiveMeTheMoon/Retro Aircraft"
{
    Properties
    {
        [NoScaleOffset] _BaseP("Palette", 2D) = "white" {}
        [NoScaleOffset] _MS("Metal (R), smoothness (A)", 2D) = "black" {}
        [NoScaleOffset] _Art("Graphics", 2D) = "black" {}
        _Alpha("Alpha", Range(0.0, 1.0)) = 1.0
        [Enum(UnityEngine.Rendering.BlendMode)] _SrcBlend("Source blend", Float) = 1.0
        [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend("Destination blend", Float) = 0.0
        [Enum(UnityEngine.Rendering.CullMode)] _Cull("Cull", Float) = 2.0
        [ToggleUI] _ZWrite("Depth write", Float) = 1.0

        [Header(Dissolve)]
        _Dissolve("Gone (0 whole, 1 gone)", Range(0.0, 1.0)) = 0.0
        _DissolveScale("Holes per metre", Float) = 1.6
        _DissolveEdge("Glowing edge", Range(0.0, 0.5)) = 0.12
        [HDR] _DissolveColor("Edge color", Color) = (0.2, 2.4, 3.2, 1)
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" }

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForwardOnly" }
            Blend [_SrcBlend] [_DstBlend]
            ZWrite [_ZWrite]
            Cull [_Cull]

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vertex
            #pragma fragment Fragment
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _FORWARD_PLUS
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Assets/Features/PlaneModule/GameResources/Shaders/Dissolve.hlsl"

            TEXTURE2D(_BaseP); SAMPLER(sampler_BaseP);
            TEXTURE2D(_MS); SAMPLER(sampler_MS);
            TEXTURE2D(_Art); SAMPLER(sampler_Art);
            half _Alpha;

            struct Attributes
            {
                float4 position : POSITION;
                float3 normal : NORMAL;
                float2 palette : TEXCOORD0;
                float2 print : TEXCOORD2;
                float4 mask : COLOR;
            };

            struct Varyings
            {
                float4 position : SV_POSITION;
                float3 normal : TEXCOORD0;
                float3 world : TEXCOORD1;
                float2 palette : TEXCOORD2;
                float2 print : TEXCOORD3;
                float4 mask : TEXCOORD4;
                float3 dissolvePosition : TEXCOORD5;
                float fog : TEXCOORD6;
            };

            Varyings Vertex(Attributes input)
            {
                Varyings output;
                output.world = TransformObjectToWorld(input.position.xyz);
                output.position = TransformWorldToHClip(output.world);
                output.normal = TransformObjectToWorldNormal(input.normal);
                output.palette = input.palette;
                output.print = input.print;
                output.mask = input.mask;
                output.dissolvePosition = DissolvePosition(input.position.xyz);
                output.fog = ComputeFogFactor(output.position.z);
                return output;
            }

            // The graphics' places in the atlas: two wide ones in rows of their own, then four in a row.
            float4 PrintRect(int id)
            {
                if (id <= 2)
                    return float4(0.00390625, 0.0078125 + (id - 1) * 0.25, 0.9921875, 0.234375);

                int small = id - 3;
                return float4(0.00390625 + (small % 4) * 0.25, 0.5078125 + (small / 4) * 0.25, 0.2421875, 0.234375);
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                half glow = ApplyDissolve(input.dissolvePosition);
                half3 albedo = SAMPLE_TEXTURE2D(_BaseP, sampler_BaseP, input.palette).rgb;
                int id = (int)round(input.mask.r * 15);
                float4 rect = PrintRect(max(id, 1));
                half4 print = SAMPLE_TEXTURE2D(_Art, sampler_Art, rect.xy + saturate(input.print) * rect.zw);
                bool isPrinted = id > 0 && all(input.print >= 0) && all(input.print <= 1);
                half4 metal = SAMPLE_TEXTURE2D(_MS, sampler_MS, input.palette);

                InputData lighting = (InputData)0;
                lighting.positionWS = input.world;
                lighting.normalWS = normalize(input.normal);
                lighting.viewDirectionWS = GetWorldSpaceNormalizeViewDir(input.world);
                lighting.bakedGI = SampleSH(lighting.normalWS);
                lighting.shadowCoord = TransformWorldToShadowCoord(input.world);
                lighting.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.position);
                lighting.shadowMask = half4(1, 1, 1, 1);

                SurfaceData surface = (SurfaceData)0;
                surface.albedo = isPrinted ? lerp(albedo, print.rgb, print.a) : albedo;
                surface.metallic = metal.r;
                surface.smoothness = metal.a;
                surface.emission = input.mask.g * half3(2, 1.32, 0.5);
                surface.occlusion = 1;
                surface.alpha = _Alpha;
                surface.normalTS = half3(0, 0, 1);

                half4 color = UniversalFragmentPBR(lighting, surface);
                color.rgb = MixFog(color.rgb + _DissolveColor.rgb * glow * glow, input.fog);
                color.a = _Alpha;
                return color;
            }
            ENDHLSL
        }

        // Without these two the haze and the occlusion are drawn over the plane as if it were not there: it looks see-through.
        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormalsOnly" }
            ZWrite On
            Cull [_Cull]

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Assets/Features/PlaneModule/GameResources/Shaders/Dissolve.hlsl"

            struct Varyings
            {
                float4 position : SV_POSITION;
                float3 normal : TEXCOORD0;
                float3 dissolvePosition : TEXCOORD1;
            };

            Varyings Vertex(float4 position : POSITION, float3 normal : NORMAL)
            {
                Varyings output;
                output.position = TransformObjectToHClip(position.xyz);
                output.normal = TransformObjectToWorldNormal(normal);
                output.dissolvePosition = DissolvePosition(position.xyz);
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                ApplyDissolve(input.dissolvePosition);
                return half4(normalize(input.normal), 0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R
            Cull [_Cull]

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Assets/Features/PlaneModule/GameResources/Shaders/Dissolve.hlsl"

            struct Varyings
            {
                float4 position : SV_POSITION;
                float3 dissolvePosition : TEXCOORD0;
            };

            Varyings Vertex(float4 position : POSITION)
            {
                Varyings output;
                output.position = TransformObjectToHClip(position.xyz);
                output.dissolvePosition = DissolvePosition(position.xyz);
                return output;
            }

            half Fragment(Varyings input) : SV_Target
            {
                ApplyDissolve(input.dissolvePosition);
                return input.position.z;
            }
            ENDHLSL
        }

        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
    }
}
