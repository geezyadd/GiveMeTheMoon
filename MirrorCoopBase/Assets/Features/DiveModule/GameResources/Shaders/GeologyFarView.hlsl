#ifndef DIVE_GEOLOGY_FAR_VIEW_INCLUDED
#define DIVE_GEOLOGY_FAR_VIEW_INCLUDED

// How a geology rock goes out of sight far away: the scene's fog never swallows its shape, and at the end of its last
// LOD it dissolves in dots instead of vanishing at once. DiveFarRockDrawer sets the values; unset they are zero and
// change nothing. Include after ViewFade.hlsl.

float4 _DiveRockFarView; // x: a rock's height on the screen times its distance over its size; y: the most fog, 0 to 1;
                         // z: the dissolve begins at this many times the least height.

float3 GeologyFog(float3 colour, float fogFactor) {
    float3 fogged = MixFog(colour, fogFactor);
    return _DiveRockFarView.y > 0.0 ? lerp(colour, fogged, _DiveRockFarView.y) : fogged;
}

// The share of the dots kept, for the vertex shader. leastHeight: the last LOD's, a share of the screen's height.
float GeologyVanishKept(float leastHeight) {
    if (_DiveRockFarView.x <= 0.0 || leastHeight <= 0.0)
        return 1.0;

    float3 center = float3(UNITY_MATRIX_M._m03, UNITY_MATRIX_M._m13, UNITY_MATRIX_M._m23);
    float size = length(float3(UNITY_MATRIX_M._m00, UNITY_MATRIX_M._m10, UNITY_MATRIX_M._m20));
    float height = size * _DiveRockFarView.x / max(distance(center, _WorldSpaceCameraPos), 0.01);
    return smoothstep(leastHeight, leastHeight * max(_DiveRockFarView.z, 1.01), height);
}

void ApplyGeologyVanish(float4 positionCS, float kept) {
    uint2 dotCell = uint2(positionCS.xy) % 4;
    clip(kept - VIEW_FADE_BAYER[dotCell.y * 4 + dotCell.x]);
}

#endif
