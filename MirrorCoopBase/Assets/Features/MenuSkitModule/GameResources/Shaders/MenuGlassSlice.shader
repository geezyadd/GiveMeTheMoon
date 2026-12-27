// The slice of bodies by the television's glass, looked at along the glass's normal. Red counts behind the glass: every far side
// adds one and every near side takes one away, so what is left is how many bodies the glass goes through in that place.
// Green counts the same in front of it. Only where both agree does a body cross the glass: the heroes' models have holes,
// and through them one count alone sees bodies that are wholly on its side.
Shader "MenuSkits/Glass Slice" {
    SubShader {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        Pass {
            Cull Off
            ZTest Always
            ZWrite Off
            Blend One One
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float4 _MenuSkitGlassPlane;
            // Where the body's bones cross the glass, w is how far around it is looked for the slice.
            float4 _MenuSkitCrossings[8];

            struct Varyings { float4 position : SV_POSITION; float3 world : TEXCOORD0; };

            Varyings Vert(float4 position : POSITION) {
                Varyings output;
                output.world = TransformObjectToWorld(position.xyz);
                output.position = TransformWorldToHClip(output.world);
                return output;
            }

            float4 Frag(Varyings input, bool isNear : SV_IsFrontFace) : SV_Target {
                // Along the glass only: the sides that are counted may be far in front of it or behind it.
                bool isAtCrossing = false;
                for (int i = 0; i < 8; i++) {
                    float3 off = input.world - _MenuSkitCrossings[i].xyz;
                    off -= _MenuSkitGlassPlane.xyz * dot(off, _MenuSkitGlassPlane.xyz);
                    isAtCrossing = isAtCrossing || dot(off, off) < _MenuSkitCrossings[i].w * _MenuSkitCrossings[i].w;
                }
                clip(isAtCrossing ? 1 : -1);
                float side = isNear ? -1 : 1;
                bool isBehind = dot(_MenuSkitGlassPlane.xyz, input.world) + _MenuSkitGlassPlane.w < 0;
                return isBehind ? float4(side, 0, 0, 0) : float4(0, -side, 0, 0);
            }
            ENDHLSL
        }
    }
}
