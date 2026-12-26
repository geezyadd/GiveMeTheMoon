using UnityEngine;

namespace Features.CharacterMovableModule.Scripts.Landing {
    // The brakes of a landing and what it ends in.
    public static class FloorLandingRule {
        // The fastest the body may fly this far from its touchdown to reach it at the touch speed under that braking.
        public static float AllowedSpeed(float distance, float touchSpeed, float braking) =>
            Mathf.Sqrt(touchSpeed * touchSpeed + 2f * braking * Mathf.Max(distance, 0f));

        // What a body landing at this speed along the floor does with it.
        public static FloorLandingEnd EndAt(float speed, float runOutMinSpeed, float slideMinSpeed) {
            if (speed >= slideMinSpeed)
                return FloorLandingEnd.Slide;

            return speed >= runOutMinSpeed ? FloorLandingEnd.Run : FloorLandingEnd.Stand;
        }

        // The brake of a slide that has lasted this long: weak at first, so the body glides, then harder and harder, so the
        // slide ends at once instead of dying away.
        public static float SlideBraking(float seconds, float startBraking, float endBraking, float rampSeconds) {
            float share = Mathf.Clamp01(seconds / Mathf.Max(rampSeconds, 0.01f));
            return Mathf.Lerp(startBraking, endBraking, share * share);
        }

        // How much of the velocity the brake takes this step.
        public static Vector3 Brake(Vector3 velocity, float allowedSpeed, float maxBraking, float deltaTime) {
            float excess = velocity.magnitude - allowedSpeed;
            return excess > 0f ? -velocity.normalized * Mathf.Min(excess, maxBraking * deltaTime) : Vector3.zero;
        }
    }
}
