using UnityEngine;

namespace Features.RockFocusModule {
    // Where the blur starts and is full, as depths along the view. Everything nearer than the start is sharp.
    public static class RockFocusDistance {
        // Behind the far side of the rock, and never nearer than the nearest start.
        public static float Start(Ray view, Vector3 rockCentre, float rockRadius, float sharpBehind, float nearestStart) =>
            Mathf.Max(nearestStart, Vector3.Dot(rockCentre - view.origin, view.direction) + rockRadius + sharpBehind);

        // The focus goes from 0 (none: the blur is full so far away that nothing is blurred) to 1.
        public static float End(float start, float blurRange, float focus) =>
            start + blurRange / (focus * focus);
    }
}
