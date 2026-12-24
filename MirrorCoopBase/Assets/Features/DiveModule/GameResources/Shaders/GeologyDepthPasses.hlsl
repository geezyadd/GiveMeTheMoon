#ifndef DIVE_GEOLOGY_DEPTH_PASSES_INCLUDED
#define DIVE_GEOLOGY_DEPTH_PASSES_INCLUDED

// The passes without colour, the same for all parts of a geology rock.
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
#include "Assets/Features/CameraModule/GameResources/Shaders/ViewFade.hlsl"
#include "GeologyFarView.hlsl"

float3 _LightDirection;

struct DepthAttributes {
    float4 positionOS : POSITION;
    float3 normalOS : NORMAL;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

struct DepthVaryings {
    float4 positionCS : SV_POSITION;
    float3 normalWS : TEXCOORD0;
    #if defined(GEOLOGY_VANISHES)
    nointerpolation float kept : TEXCOORD1;
    #endif
};

DepthVaryings DepthVertex(DepthAttributes input) {
    DepthVaryings output;
    UNITY_SETUP_INSTANCE_ID(input);
    output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
    output.normalWS = TransformObjectToWorldNormal(input.normalOS);
    #if defined(GEOLOGY_VANISHES)
    output.kept = GeologyVanishKept(_LeastHeight);
    #endif
    return output;
}

DepthVaryings ShadowVertex(DepthAttributes input) {
    DepthVaryings output;
    UNITY_SETUP_INSTANCE_ID(input);
    float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
    output.normalWS = TransformObjectToWorldNormal(input.normalOS);
    output.positionCS = ApplyShadowClamping(
        TransformWorldToHClip(ApplyShadowBias(positionWS, output.normalWS, _LightDirection)));
    return output;
}

half4 ShadowFragment(DepthVaryings input) : SV_Target {
    return 0;
}

half4 DepthFragment(DepthVaryings input) : SV_Target {
    ApplyViewFade(input.positionCS);
    #if defined(GEOLOGY_VANISHES)
    ApplyGeologyVanish(input.positionCS, input.kept);
    #endif
    return input.positionCS.z;
}

half4 DepthNormalsFragment(DepthVaryings input) : SV_Target {
    ApplyViewFade(input.positionCS);
    #if defined(GEOLOGY_VANISHES)
    ApplyGeologyVanish(input.positionCS, input.kept);
    #endif
    return half4(NormalizeNormalPerPixel(input.normalWS), 0.0);
}

#endif
