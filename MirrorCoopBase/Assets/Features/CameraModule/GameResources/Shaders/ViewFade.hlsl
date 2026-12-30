#ifndef FEATURES_CAMERA_VIEW_FADE_INCLUDED
#define FEATURES_CAMERA_VIEW_FADE_INCLUDED

// A surface that comes up against the camera, or stands between it and the player, is drawn as a pattern of dots: some of
// its pixels are thrown away, the rest stay solid (so nothing has to be sorted). CameraViewFade sets the values each frame;
// unset they are zero and nothing fades. Call ApplyViewFade first in a fragment of every pass the camera draws, not in
// the shadow caster: the shadow stays whole.

float4 _ViewFadeCamera; // xyz: the player's camera, w: how much the fade is on, 0 to 1.
float4 _ViewFadeBody;   // xyz: the middle of the player's body, w: how far before the body the way is cleared to, metres.
float4 _ViewFadeNear;   // x: nothing is left this near the camera, y: solid from here on, metres.
float4 _ViewFadeWay;    // x, y: the cleared way's radius at the body, inside and where it is solid again, metres;
                        // z: the share of the dots left in it; w: a dot's size, pixels.

static const float VIEW_FADE_BAYER[16] = {
    0.5 / 16.0, 8.5 / 16.0, 2.5 / 16.0, 10.5 / 16.0,
    12.5 / 16.0, 4.5 / 16.0, 14.5 / 16.0, 6.5 / 16.0,
    3.5 / 16.0, 11.5 / 16.0, 1.5 / 16.0, 9.5 / 16.0,
    15.5 / 16.0, 7.5 / 16.0, 13.5 / 16.0, 5.5 / 16.0
};

// The pixel's place in view space (the camera is the origin) from its own position alone, so every pass can use it.
float3 ViewFadePosition(float4 positionCS) {
    float2 ndc = positionCS.xy / _ScaledScreenParams.xy * 2.0 - 1.0;
    #if UNITY_UV_STARTS_AT_TOP
    ndc.y = -ndc.y;
    #endif
    float depth = positionCS.w;
    return float3(
        (ndc.x + UNITY_MATRIX_P._m02) * depth / UNITY_MATRIX_P._m00,
        (ndc.y + UNITY_MATRIX_P._m12) * depth / UNITY_MATRIX_P._m11,
        -depth);
}

// The share of the dots kept at this place: 1 solid.
float ViewFadeKept(float3 position) {
    float nearKept = smoothstep(_ViewFadeNear.x, _ViewFadeNear.y, length(position));

    float3 body = mul(UNITY_MATRIX_V, float4(_ViewFadeBody.xyz, 1.0)).xyz;
    float bodyDistance = max(length(body), 0.001);
    float3 way = body / bodyDistance;
    float along = dot(position, way);
    // A cone from the camera to the body: the same size on the screen all along it.
    float radius = length(position - way * along) * bodyDistance / max(along, 0.001);
    float inWay = 1.0 - smoothstep(_ViewFadeWay.x, _ViewFadeWay.y, radius);
    float end = bodyDistance - _ViewFadeBody.w;
    float isBefore = along > 0.0 ? 1.0 - smoothstep(end - 0.5, end, along) : 0.0;
    float wayKept = lerp(1.0, _ViewFadeWay.z, inWay * isBefore);

    return lerp(1.0, min(nearKept, wayKept), _ViewFadeCamera.w);
}

void ApplyViewFade(float4 positionCS) {
    // Another camera (a preview, a probe) sees everything solid.
    float3 offset = _WorldSpaceCameraPos - _ViewFadeCamera.xyz;
    if (_ViewFadeCamera.w <= 0.0 || dot(offset, offset) > 0.01)
        return;

    float kept = ViewFadeKept(ViewFadePosition(positionCS));
    uint2 dotCell = uint2(positionCS.xy / max(_ViewFadeWay.w, 1.0)) % 4;
    clip(kept - VIEW_FADE_BAYER[dotCell.y * 4 + dotCell.x]);
}

#endif
