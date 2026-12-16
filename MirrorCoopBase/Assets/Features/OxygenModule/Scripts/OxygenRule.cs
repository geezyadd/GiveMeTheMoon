using UnityEngine;

namespace Features.OxygenModule.Scripts {
    // The air in a tank, in seconds of breathing: off the platforms it runs down a second per second, on a platform an
    // empty tank fills up over the refill time.
    public static class OxygenRule {
        public static float Step(float oxygen, float tankSeconds, bool isOffPlatform, float refillSeconds, float deltaTime) {
            if (isOffPlatform)
                return Mathf.Max(0f, oxygen - deltaTime);

            return Mathf.Min(tankSeconds, oxygen + tankSeconds / refillSeconds * deltaTime);
        }

        public static float Share(float oxygen, float tankSeconds) =>
            tankSeconds > 0f ? Mathf.Clamp01(oxygen / tankSeconds) : 0f;

        public static bool IsEmpty(float oxygen) =>
            oxygen <= 0f;
    }
}
