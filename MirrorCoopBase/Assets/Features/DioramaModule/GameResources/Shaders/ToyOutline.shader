// An outline that writes depth: a shell a little bigger than the mesh, only its far faces. The depth of field then blurs it
// as much as the thing it goes round. The mesh needs smooth normals, or the shell tears at the edges.
Shader "Features/DioramaModule/ToyOutline" {
    Properties {
        [HDR] _Color ("Color", Color) = (1, 1, 1, 1)
        _Width ("Width Metres", Float) = 0.1
    }
    SubShader {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }
        Cull Front

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _Color;
            float _Width;
        CBUFFER_END

        struct Attributes {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
        };

        float4 Vert(Attributes input) : SV_POSITION {
            float3 outward = TransformObjectToWorldNormal(input.normalOS);
            return TransformWorldToHClip(TransformObjectToWorld(input.positionOS.xyz) + outward * _Width);
        }
        ENDHLSL

        Pass {
            Name "ToyOutline"
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            half4 Frag() : SV_Target { return _Color; }
            ENDHLSL
        }

        // The ambient occlusion makes the renderer take the depth texture from this pass, not from the colour one: without it
        // the outline has the depth of the sky.
        Pass {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            half4 Frag() : SV_Target { return half4(-GetViewForwardDir(), 0); }
            ENDHLSL
        }

        Pass {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            half4 Frag(float4 position : SV_POSITION) : SV_Target { return position.z; }
            ENDHLSL
        }
    }
}
