#ifndef DIVE_GEOLOGY_LIGHTING_INCLUDED
#define DIVE_GEOLOGY_LIGHTING_INCLUDED

// The matte light all parts of a geology rock share: the scene's sun with its shadows, the ambient light and the lamps.
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

float3 GeologyLit(float3 albedo, float3 normalWS, float3 positionWS, float2 screenUV) {
    float occlusion = 1.0;
    #if defined(_SCREEN_SPACE_OCCLUSION)
    occlusion = SampleAmbientOcclusion(screenUV);
    #endif

    Light sun = GetMainLight(TransformWorldToShadowCoord(positionWS));
    float3 light = SampleSH(normalWS) * occlusion
        + sun.color * (saturate(dot(normalWS, sun.direction)) * sun.shadowAttenuation * sun.distanceAttenuation);

    #if defined(_ADDITIONAL_LIGHTS)
    InputData inputData = (InputData)0;
    inputData.positionWS = positionWS;
    inputData.normalizedScreenSpaceUV = screenUV;
    uint pixelLightCount = GetAdditionalLightsCount();
    #if USE_FORWARD_PLUS
    for (uint first = 0; first < min(URP_FP_DIRECTIONAL_LIGHTS_COUNT, MAX_VISIBLE_LIGHTS); first++) {
        Light directional = GetAdditionalLight(first, positionWS, half4(1, 1, 1, 1));
        light += directional.color * (saturate(dot(normalWS, directional.direction)) * directional.distanceAttenuation);
    }
    #endif
    LIGHT_LOOP_BEGIN(pixelLightCount)
        Light lamp = GetAdditionalLight(lightIndex, positionWS, half4(1, 1, 1, 1));
        light += lamp.color * (saturate(dot(normalWS, lamp.direction)) * lamp.distanceAttenuation * lamp.shadowAttenuation);
    LIGHT_LOOP_END
    #endif

    return albedo * light;
}

#endif
