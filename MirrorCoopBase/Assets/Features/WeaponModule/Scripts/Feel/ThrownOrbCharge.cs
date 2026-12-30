using UnityEngine;

namespace Features.WeaponModule.Scripts.Feel {
    // How big a thrown orb is in the hand after a throw, as a share of its full size: gone at once, growing back
    // small while the cooldown runs, and popping to its full size when the next throw is ready.
    public static class ThrownOrbCharge {
        // How big it gets before it is ready, so a charging orb never looks like a ready one.
        public const float CHARGING_SIZE = 0.55f;

        public static float SizeAt(float secondsSinceThrow, float cooldownSeconds, float popSeconds) {
            if (secondsSinceThrow < cooldownSeconds)
                return CHARGING_SIZE * Mathf.Clamp01(secondsSinceThrow / cooldownSeconds);

            float pop = popSeconds > 0f ? Mathf.Clamp01((secondsSinceThrow - cooldownSeconds) / popSeconds) : 1f;
            return Mathf.Lerp(CHARGING_SIZE, 1f, pop);
        }
    }
}
