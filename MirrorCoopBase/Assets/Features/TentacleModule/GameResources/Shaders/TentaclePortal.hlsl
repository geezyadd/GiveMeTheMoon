#ifndef TENTACLE_PORTAL_INCLUDED
#define TENTACLE_PORTAL_INCLUDED

// The portal the tentacle grows out of, set per renderer (a property block): xyz its normal (up out of the hole), w
// minus the dot of the normal and a point on it. Everything below it is pressed flat onto it, so only what has come
// out of the hole shows. Zero (unset): nothing is pressed.
float4 _PortalPlane;
// The void's centre (xyz) and radius (w): what is pressed is also drawn in to within the radius of the centre, so
// nothing goes flat outside the void.
float4 _PortalCenter;

float3 PressBelowPortal(float3 positionOS)
{
    float3 positionWS = TransformObjectToWorld(positionOS);
    float side = dot(_PortalPlane.xyz, positionWS) + _PortalPlane.w;
    if (side < 0.0)
    {
        positionWS -= _PortalPlane.xyz * side;
        float3 fromCenter = positionWS - _PortalCenter.xyz;
        float distance = length(fromCenter);
        if (distance > _PortalCenter.w)
            positionWS = _PortalCenter.xyz + fromCenter * (_PortalCenter.w / distance);
    }

    return TransformWorldToObject(positionWS);
}

#endif
