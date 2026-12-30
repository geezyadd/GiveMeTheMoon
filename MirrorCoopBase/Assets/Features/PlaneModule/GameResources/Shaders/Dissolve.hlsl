#ifndef PLANE_DISSOLVE_INCLUDED
#define PLANE_DISSOLVE_INCLUDED

// The surface goes away in holes that grow through it, with a glowing edge. The holes sit on the object, not on the screen.
// 0: whole, 1: gone. Set for each renderer by PlaneDissolve.
float _Dissolve;
float _DissolveScale;
float _DissolveEdge;
half4 _DissolveColor;

float DissolveHash(float3 cell) {
    cell = frac(cell * 0.3183099 + float3(0.71, 0.113, 0.419));
    cell *= 17.0;
    return frac(cell.x * cell.y * cell.z * (cell.x + cell.y + cell.z));
}

float DissolveNoise(float3 at) {
    float3 cell = floor(at);
    float3 share = frac(at);
    share = share * share * (3.0 - 2.0 * share);
    float4 low = float4(DissolveHash(cell), DissolveHash(cell + float3(1, 0, 0)), DissolveHash(cell + float3(0, 1, 0)), DissolveHash(cell + float3(1, 1, 0)));
    float4 high = float4(DissolveHash(cell + float3(0, 0, 1)), DissolveHash(cell + float3(1, 0, 1)), DissolveHash(cell + float3(0, 1, 1)), DissolveHash(cell + float3(1, 1, 1)));
    float4 between = lerp(low, high, share.z);
    float2 line2 = lerp(between.xz, between.yw, share.x);
    return lerp(line2.x, line2.y, share.y);
}

// Object space in metres, so that parts of any scale get holes of one size.
float3 DissolvePosition(float3 positionOS) {
    float3 scale = float3(length(UNITY_MATRIX_M._m00_m10_m20), length(UNITY_MATRIX_M._m01_m11_m21), length(UNITY_MATRIX_M._m02_m12_m22));
    return positionOS * scale;
}

// Cuts the holes out and returns how much this point glows, 0 to 1.
half ApplyDissolve(float3 position) {
    float3 at = position * _DissolveScale;
    float noise = DissolveNoise(at) * 0.7 + DissolveNoise(at * 2.7 + 11.3) * 0.3;
    // The noise rarely gets near its ends: stretched, so that the holes begin and end with the dissolve.
    noise = saturate((noise - 0.15) / 0.7);
    // Below nothing at the start and above everything at the end, the glowing edge included.
    float left = noise - lerp(-_DissolveEdge, 1.0 + 0.001, _Dissolve);
    clip(left);
    return 1.0 - saturate(left / max(_DissolveEdge, 0.0001));
}

#endif
