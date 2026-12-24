Shader "Dive/GeologyRock" {
    // The stone of a geology rock: the pack's own surface (Surface.cginc, Impact.cginc) in the scene's light. A vein is a hit
    // the rock came with: its own cracks open around that point, hot inside.
    Properties {
        _Glow("Mineral emission", Range(0, 2)) = 0.87
        [NoScaleOffset] _Palette("Palette", 2D) = "white" {}
        [NoScaleOffset] _Rock("Rock", 2D) = "white" {}
        [NoScaleOffset] _Ore("Ore", 2D) = "white" {}
        [NoScaleOffset] _Lodes("Lodes", 2D) = "white" {}
        [NoScaleOffset] _Chips("Chips", 2D) = "white" {}
        [NoScaleOffset] _Cup("Cup", 2D) = "white" {}
        [NoScaleOffset] _Mining("Mining", 2D) = "white" {}
        [NoScaleOffset] _SF06C("Fracture depth", 2D) = "black" {}
        [Header(Of the tier)]
        [NoScaleOffset] _Index("Index", 2D) = "black" {}
        [NoScaleOffset] _Frames("Frames", 2D) = "black" {}
        _Tier("Scale, frequency, richness, palette row", Vector) = (1, 1, 0.4, 0)
        _Address("Address in Frames", Vector) = (0, 0, 0, 0)
        _State("-, health lost in percent, width of the mesh, cracks on", Vector) = (0, 0, 1, 1)
        [HideInInspector] _Hit0("Hit 0", Vector) = (0, 0, 0, 0)
        [HideInInspector] _Hit1("Hit 1", Vector) = (0, 0, 0, 0)
        [HideInInspector] _Hit2("Hit 2", Vector) = (0, 0, 0, 0)
        [HideInInspector] _Hit3("Hit 3", Vector) = (0, 0, 0, 0)
        [HideInInspector] _Hit4("Hit 4", Vector) = (0, 0, 0, 0)
        [HideInInspector] _Hit5("Hit 5", Vector) = (0, 0, 0, 0)
        [Header(Veins)]
        [HDR] _VeinColor("Vein colour", Color) = (6, 1.5, 0.12, 1)
        _VeinHalo("Warm stone around the cracks", Range(0, 1)) = 0.07
        [HideInInspector] _VeinReach("Vein reach, a share of the rock", Float) = 0.25
        [HideInInspector] _Vein0("Vein 0", Vector) = (0, 0, 0, 0)
        [HideInInspector] _Vein1("Vein 1", Vector) = (0, 0, 0, 0)
        [HideInInspector] _Vein2("Vein 2", Vector) = (0, 0, 0, 0)
        [HideInInspector] _Vein3("Vein 3", Vector) = (0, 0, 0, 0)
        [HideInInspector] _Vein4("Vein 4", Vector) = (0, 0, 0, 0)
    }

    SubShader {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "DisableBatching" = "True" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        // The same in every pass, or the SRP batcher leaves the shader out.
        CBUFFER_START(UnityPerMaterial)
        float4 _Tier, _Address, _State;
        float4 _Hit0, _Hit1, _Hit2, _Hit3, _Hit4, _Hit5;
        float4 _VeinColor;
        float4 _Vein0, _Vein1, _Vein2, _Vein3, _Vein4;
        float _VeinHalo, _VeinReach;
        float _Glow;
        CBUFFER_END
        ENDHLSL

        Pass {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vertex
            #pragma fragment Fragment
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _FORWARD_PLUS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #include "GeologyLighting.hlsl"
            #include "Assets/Features/CameraModule/GameResources/Shaders/ViewFade.hlsl"
            #include "GeologyFarView.hlsl"
            #include "GeologyVeins.hlsl"

            TEXTURE2D(_Palette);
            TEXTURE2D(_Rock);
            TEXTURE2D(_Ore);
            TEXTURE2D(_Lodes);
            TEXTURE2D(_Chips);
            TEXTURE2D(_Cup);
            TEXTURE2D(_Mining);
            TEXTURE2D(_SF06C);
            TEXTURE2D(_Index);
            TEXTURE2D(_Frames);
            SAMPLER(sampler_Rock);
            SAMPLER(sampler_Index);
            // The pack asks for a sampler per map; there are only 16 and these are alike.
            #define sampler_Palette sampler_Rock
            #define sampler_Ore sampler_Rock
            #define sampler_Lodes sampler_Rock
            #define sampler_Chips sampler_Rock
            #define sampler_Cup sampler_Rock
            #define sampler_Mining sampler_Rock
            #define sampler_SF06C sampler_Rock
            #define sampler_Frames sampler_Index

            struct Attributes {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 u0 : TEXCOORD0;
                float2 u1 : TEXCOORD1;
                float2 u2 : TEXCOORD2;
                float3 attr : TEXCOORD3;
                float4 rgba : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            // The names the pack's surface reads.
            struct Varyings {
                float4 positionCS : SV_POSITION;
                float3 p : TEXCOORD0;
                float3 n : TEXCOORD1;
                float2 u0 : TEXCOORD2;
                float2 u1 : TEXCOORD3;
                float2 u2 : TEXCOORD4;
                float3 attr : TEXCOORD5;
                float4 rgba : TEXCOORD6;
                float3 positionWS : TEXCOORD7;
                float fog : TEXCOORD8;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            Varyings Vertex(Attributes input) {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.fog = ComputeFogFactor(output.positionCS.z);
                output.p = input.positionOS.xzy / max(_Tier.x, 1e-6);
                output.n = input.normalOS.xzy;
                output.u0 = input.u0;
                output.u1 = input.u1;
                output.u2 = input.u2;
                output.attr = input.attr;
                output.rgba = input.rgba;
                return output;
            }

            // What the pack's surface calls.
            float safeDiv(float a, float b) {
                return b == 0 ? 0 : a / b;
            }

            float smoother(float a, float b, float c) {
                float x = saturate(safeDiv(c - a, b - a));
                return x * x * x * (x * (x * 6 - 15) + 10);
            }

            float4 linearMap(float4 c) {
                return float4(SRGBToLinear(c.rgb), c.a);
            }

            // Which way the cracks deepen here (CrackSlope).
            static float3 crackSlope = 0;
            static bool isCrackBump = true;

            // The pack leans the normal by the height's change between screen pixels, which gives the cracks ragged edges two
            // pixels wide. Its first call is for the cracks: their slope is taken from the map instead.
            float3 bump(float3 p, float3 n, float h, float scale) {
                float3 q;
                if (isCrackBump) {
                    isCrackBump = false;
                    q = n - scale * (crackSlope - n * dot(crackSlope, n));
                } else {
                    float3 dx = ddx(p), dy = ddy(p), r = cross(dy, n), s = cross(n, dx);
                    q = n - scale * (r * ddx(h) + s * ddy(h)) * safeDiv(1, dot(dx, r));
                }
                return q * rsqrt(max(dot(q, q), 1e-12));
            }

            // The end of the pack's surface: its colour, normal and glow into the scene's light, and the veins' fire. vein: how
            // deep the vein's cracks are here.
            float4 Finish(Varyings i, float3 albedo, float3 normal, float3 glow, float vein, float nearness, float heat) {
                float isVein = saturate(heat * 4.0);
                float lit = GeologyVeinLit(vein, heat) * isVein;
                // Deep in the crack it is the hottest, at its edges a darker orange.
                float3 inside = _VeinColor.rgb * heat * (0.3 + 1.2 * smoothstep(0.3, 0.8, vein));
                glow = lerp(glow, inside, lit) + _VeinColor.rgb * (heat * _VeinHalo * nearness * nearness);
                // The stone between the cracks is scorched.
                albedo *= 1.0 - 0.55 * smoothstep(0.1, 0.7, nearness);

                float3 normalWS = TransformObjectToWorldNormal(normal.xzy);
                float3 colour = GeologyLit(albedo, normalWS, i.positionWS, GetNormalizedScreenSpaceUV(i.positionCS));
                return float4(GeologyFog(max(0, colour) + glow, i.fog), 1);
            }

            #include "Assets/Global/Packages/PLX/Geology01/Impact.cginc"

            // The damage at a point of the mesh, in percent, and the pit of a hit there.
            float DamageAt(float3 p, out float chipDepth) {
                chipDepth = 0;
                if (_State.y <= 0)
                    return 0;

                float remain = 1;
                impact(p, _Hit0, remain, chipDepth);
                impact(p, _Hit1, remain, chipDepth);
                impact(p, _Hit2, remain, chipDepth);
                impact(p, _Hit3, remain, chipDepth);
                impact(p, _Hit4, remain, chipDepth);
                impact(p, _Hit5, remain, chipDepth);
                return max(globalLoss(_State.y), min(95.0, 100 * (1 - remain)));
            }

            // The crack map as the pack lays it on the stone: red opens first, then green, then blue.
            float3 CrackMapAt(Varyings i, float3 p, float3 dx, float3 dy) {
                float frequency = _Tier.y * 0.364;
                float3 at = p.xzy * frequency, atDx = dx.xzy * frequency, atDy = dy.xzy * frequency;
                float3 weights = float3(i.rgba.rg, 0.5) * 4;
                float3 lost = (max(weights.x, max(weights.y, weights.z)) - weights) * 2.5;
                float3 map = SAMPLE_TEXTURE2D_GRAD(_SF06C, sampler_Rock, at.yz + float2(0.25517359, 0.73992574), atDx.yz, atDy.yz).rgb - lost.x;
                map = max(map, SAMPLE_TEXTURE2D_GRAD(_SF06C, sampler_Rock, at.zx + float2(0.11873851, 0.73151439), atDx.zx, atDy.zx).rgb - lost.y);
                map = max(map, SAMPLE_TEXTURE2D_GRAD(_SF06C, sampler_Rock, at.xy + float2(0.36479276, 0.67211246), atDx.xy, atDy.xy).rgb - lost.z);
                return max(map, 0) * smoothstep(0.0166667, 0.0229167, distance(i.rgba.ba, 0.5));
            }

            // How deep the cracks are at this damage: the same sum as the pack's surface does (its v81 to v132).
            float CrackDepth(float3 map, float damage) {
                float3 stage = saturate(float3(damage / 25, (damage - 25) / 50, (damage - 75) / 20));
                float depth = stage.x * map.r;
                depth += stage.y * saturate(saturate(map.g - (1 - stage.y) * 0.33) - depth);
                depth += stage.z * saturate(saturate(map.b - (1 - stage.z) * 0.21) - depth);
                return depth;
            }

            // How hard the hit a vein stands for is, in percent of the rock's health: harder the hotter it is, the hardest burnt out.
            void VeinHit(float3 p, float4 vein, inout float remain, inout float pit) {
                if (vein.w != 0)
                    impact(p, float4(vein.xyz * _State.z, vein.w < 0 ? 80 : lerp(38, 80, saturate(vein.w - 1))), remain, pit);
            }

            // How deep the veins' cracks are at a point of the mesh.
            float VeinDepth(float3 p, float3 map) {
                float remain = 1, pit = 0;
                VeinHit(p, _Vein0, remain, pit);
                VeinHit(p, _Vein1, remain, pit);
                VeinHit(p, _Vein2, remain, pit);
                VeinHit(p, _Vein3, remain, pit);
                VeinHit(p, _Vein4, remain, pit);
                return remain < 1 ? max(pit, CrackDepth(map, min(95.0, 100 * (1 - remain)))) : 0;
            }

            // How deep all cracks are at a point of the mesh.
            float CrackDepthAt(Varyings i, float3 p, float3 dx, float3 dy) {
                float chipDepth;
                float damage = DamageAt(p, chipDepth);
                float3 map = CrackMapAt(i, p, dx, dy);
                return max(max(CrackDepth(map, damage), chipDepth), VeinDepth(p, map));
            }

            // The slope along the surface, over a texel of the crack map or a pixel, whichever is bigger. In the pack's space.
            float3 CrackSlope(Varyings i, float3 p, float3 dx, float3 dy) {
                float3 normal = normalize(i.n.xzy);
                float3 along = normalize(cross(normal, abs(normal.y) < 0.9 ? float3(0, 1, 0) : float3(1, 0, 0)));
                float3 across = cross(normal, along);
                float texel = 1.0 / (1536.0 * _Tier.y * 0.364);
                float reach = max(texel, 0.5 * max(length(dx), length(dy)));
                float2 change = float2(
                    CrackDepthAt(i, p + along * reach, dx, dy) - CrackDepthAt(i, p - along * reach, dx, dy),
                    CrackDepthAt(i, p + across * reach, dx, dy) - CrackDepthAt(i, p - across * reach, dx, dy));
                return ((along * change.x + across * change.y) / (2 * reach) * _Tier.x).xzy;
            }

            float4 Fragment(Varyings i) : SV_Target {
                UNITY_SETUP_INSTANCE_ID(i);
                ApplyViewFade(i.positionCS);

                float3 p = i.p.xzy * _Tier.x;
                float3 dx = ddx(p), dy = ddy(p);
                float chipDepth, nearness = 0, heat = 0;
                float damage = DamageAt(p, chipDepth);
                float3 rock = p / _State.z;
                GEOLOGY_VEINS(rock, nearness, heat)
                float vein = VeinDepth(p, CrackMapAt(i, p, dx, dy));
                chipDepth = max(chipDepth, vein);
                [branch]
                if (_State.y > 0 || vein > 0 || nearness > 0)
                    crackSlope = CrackSlope(i, p, dx, dy);

                // The surface ends with a call of shade().
                #define shade(albedo, normal, glow) Finish(i, albedo, normal, glow, vein, nearness, heat)
                #include "Assets/Global/Packages/PLX/Geology01/Surface.cginc"
                #undef shade
            }
            ENDHLSL
        }

        Pass {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ColorMask 0

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex ShadowVertex
            #pragma fragment ShadowFragment
            #pragma multi_compile_instancing
            #include "GeologyDepthPasses.hlsl"
            ENDHLSL
        }

        Pass {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex DepthVertex
            #pragma fragment DepthFragment
            #pragma multi_compile_instancing
            #include "GeologyDepthPasses.hlsl"
            ENDHLSL
        }

        Pass {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex DepthVertex
            #pragma fragment DepthNormalsFragment
            #pragma multi_compile_instancing
            #include "GeologyDepthPasses.hlsl"
            ENDHLSL
        }
    }
}
