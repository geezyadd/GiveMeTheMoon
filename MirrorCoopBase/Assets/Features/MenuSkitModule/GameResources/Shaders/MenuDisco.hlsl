// Shared by the disco set of the television: its colours and the spots the mirror ball throws around.
#ifndef MENU_DISCO_INCLUDED
#define MENU_DISCO_INCLUDED

float DiscoHash(float2 p) {
    float3 q = frac(float3(p.xyx) * 0.1031);
    q += dot(q, q.yzx + 33.33);
    return frac((q.x + q.y) * q.z);
}

half3 DiscoColour(float pick) {
    float i = floor(frac(pick) * 4);
    return i < 1 ? half3(1, 0.06, 0.5) : i < 2 ? half3(0.05, 0.55, 1) : i < 3 ? half3(1, 0.5, 0.04) : half3(0.42, 0.1, 1);
}

// place and ball are in the studio's space, metres.
float BallSpots(float3 place, float3 ball, float beat) {
    float3 way = normalize(place - ball);
    float2 turn = float2(atan2(way.x, way.z) + beat * 0.22, asin(clamp(way.y, -1, 1))) * 4.2;
    float2 cell = floor(turn);
    float2 spot = (frac(turn) - 0.5) + (float2(DiscoHash(cell), DiscoHash(cell + 9)) - 0.5) * 0.5;
    return smoothstep(0.17, 0.08, length(spot)) * step(0.35, DiscoHash(cell + 4));
}
#endif
