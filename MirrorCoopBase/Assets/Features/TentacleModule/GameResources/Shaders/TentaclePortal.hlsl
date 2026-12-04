#ifndef TENTACLE_PORTAL_INCLUDED
#define TENTACLE_PORTAL_INCLUDED

// The portal the tentacle grows out of, set per renderer (a property block): xyz its normal (up out of the hole), w
// minus the dot of the normal and a point on it. Everything below it is pressed flat onto it, so only what has come
// out of the hole shows. Zero (unset): nothing is pressed.
float4 _PortalPlane;

float3 PressBelowPortal(float3 positionOS)
{
    float3 positionWS = TransformObjectToWorld(positionOS);
    float side = dot(_PortalPlane.xyz, positionWS) + _PortalPlane.w;
    positionWS -= _PortalPlane.xyz * min(side, 0.0);
    return TransformWorldToObject(positionWS);
}

#endif
