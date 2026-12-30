#ifndef DIVE_GEOLOGY_VEINS_INCLUDED
#define DIVE_GEOLOGY_VEINS_INCLUDED

// A rock's veins: points its stone is already cracked around, hot inside. Each is a point in the rock's own space (1 wide)
// with a strength in w: 1 untouched, up to 2 about to open, 0 no vein, -1 an open one, burnt out.

// How near a vein the stone is, 0 to 1, and how hot, 0 to 2.
void GeologyVein(float3 rock, float4 vein, float reach, inout float nearness, inout float heat) {
    if (vein.w == 0.0)
        return;

    float near = saturate(1.0 - length(rock - vein.xyz) / reach);
    nearness = max(nearness, near);
    heat = max(heat, smoothstep(0.0, 0.35, near) * max(vein.w, 0.0));
}

#define GEOLOGY_VEINS(rock, nearness, heat) \
    GeologyVein(rock, _Vein0, _VeinReach, nearness, heat); \
    GeologyVein(rock, _Vein1, _VeinReach, nearness, heat); \
    GeologyVein(rock, _Vein2, _VeinReach, nearness, heat); \
    GeologyVein(rock, _Vein3, _VeinReach, nearness, heat); \
    GeologyVein(rock, _Vein4, _VeinReach, nearness, heat);

// How deep a vein's cracks are here on the simple model for far away, 0 to 1: the pack's crack map laid from the side the face looks to, the same size
// against a rock of any tier. They run out toward the vein's edge, so it has no outline. rockDx, rockDy: how the point changes
// over a pixel.
float GeologyVeinCrack(TEXTURE2D_PARAM(cracks, cracksSampler), float3 rock, float3 rockDx, float3 rockDy, float3 normal,
    float frequency, float nearness, float heat) {
    float3 side = abs(normal);
    float3 at = side.x > max(side.y, side.z) ? rock.zyx : side.y > side.z ? rock.xzy : rock;
    float3 dx = side.x > max(side.y, side.z) ? rockDx.zyx : side.y > side.z ? rockDx.xzy : rockDx;
    float3 dy = side.x > max(side.y, side.z) ? rockDy.zyx : side.y > side.z ? rockDy.xzy : rockDy;
    float3 map = SAMPLE_TEXTURE2D_GRAD(cracks, cracksSampler, at.xy * frequency + 0.37, dx.xy * frequency, dy.xy * frequency).rgb;
    float depth = max(map.r, max(map.g, map.b * saturate(heat - 1.0)));
    return saturate(depth - 0.75 * (1.0 - smoothstep(0.0, 0.6, nearness))) * step(0.0001, nearness);
}

// How much of a crack's hot floor is seen: more of it the hotter the vein.
float GeologyVeinLit(float crack, float heat) {
    float edge = lerp(0.12, 0.01, saturate(heat - 1.0));
    return smoothstep(edge, edge + 0.18, crack);
}

#endif
