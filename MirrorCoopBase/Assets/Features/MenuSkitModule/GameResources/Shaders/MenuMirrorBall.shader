// The mirror ball of the television's disco: flat little mirrors that catch coloured lamps as it turns.
Shader "MenuSkits/Mirror Ball" {
    Properties { _Light ("Light", Range(0, 6)) = 1.6 }
    SubShader {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }
        Pass {
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "MenuDisco.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Light;
            CBUFFER_END
            struct Attributes { float4 position : POSITION; };
            struct Varyings { float4 position : SV_POSITION; float3 local : TEXCOORD0; float3 world : TEXCOORD1; };
            Varyings Vert(Attributes input) {
                Varyings output;
                output.position = TransformObjectToHClip(input.position.xyz);
                output.local = input.position.xyz;
                output.world = TransformObjectToWorld(input.position.xyz);
                return output;
            }
            half4 Frag(Varyings input) : SV_Target {
                float3 local = normalize(input.local);
                float pitch = asin(clamp(local.y, -1, 1)) / PI * 14;
                float row = floor(pitch);
                float around = max(3, round(26 * cos((row + 0.5) / 14 * PI)));
                float yaw = (atan2(local.x, local.z) / TWO_PI + 0.5) * around;
                float2 cell = float2(floor(yaw), row);
                float2 side = 0.5 - abs(frac(float2(yaw, pitch)) - 0.5);
                float a = ((cell.x + 0.5) / around - 0.5) * TWO_PI, b = (row + 0.5) / 14 * PI;
                float3 flat = float3(sin(a) * cos(b), sin(b), cos(a) * cos(b));
                flat += (float3(DiscoHash(cell), DiscoHash(cell + 3), DiscoHash(cell + 6)) - 0.5) * 0.12;
                float3 normal = normalize(TransformObjectToWorldDir(flat));
                float3 seen = reflect(normalize(input.world - _WorldSpaceCameraPos), normal);
                float2 lamp = floor(seen.xy * 3.5 + seen.z * 2);
                float bright = pow(DiscoHash(lamp), 5);
                half3 colour = half3(0.1, 0.09, 0.16) + DiscoColour(DiscoHash(lamp + 2)) * 0.25 + bright * half3(1.2, 1.1, 1.3) * 2;
                colour *= smoothstep(0.04, 0.12, min(side.x, side.y)) * 0.9 + 0.1;
                return half4(colour * _Light, 1);
            }
            ENDHLSL
        }
    }
}
