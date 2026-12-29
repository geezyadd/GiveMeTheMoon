using UnityEngine;

namespace Features.BackpackFlightModule {
    // The jetpack's fuel, counted in bursts: a burst takes one, near the shop it comes back over time.
    public static class JetpackFuel {
        // The refill adds up in small steps, a hair under a whole burst is a whole one.
        private const float TOLERANCE = 0.001f;

        public static bool HasJump(float fuel) =>
            fuel >= 1f - TOLERANCE;

        public static int JumpsLeft(float fuel) =>
            Mathf.FloorToInt(fuel + TOLERANCE);

        public static float Share(float fuel, int jumps) =>
            jumps > 0 ? Mathf.Clamp01(fuel / jumps) : 0f;

        public static float Spend(float fuel) =>
            Mathf.Max(0f, fuel - 1f);

        public static float Step(float fuel, int jumps, bool isRefilling, float secondsPerJump, float deltaTime) =>
            Mathf.Min(jumps, isRefilling ? fuel + deltaTime / secondsPerJump : fuel);
    }
}
