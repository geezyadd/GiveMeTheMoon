using UnityEngine;

namespace Features.CharacterMovableModule.Scripts.Landing {
    // The brakes of a landing.
    public static class FloorLandingRule {
        // The fastest the body may fly this far from its touchdown to reach it at the touch speed under that braking.
        public static float AllowedSpeed(float distance, float touchSpeed, float braking) =>
            Mathf.Sqrt(touchSpeed * touchSpeed + 2f * braking * Mathf.Max(distance, 0f));

        // How much of the velocity the brake takes this step.
        public static Vector3 Brake(Vector3 velocity, float allowedSpeed, float maxBraking, float deltaTime) {
            float excess = velocity.magnitude - allowedSpeed;
            return excess > 0f ? -velocity.normalized * Mathf.Min(excess, maxBraking * deltaTime) : Vector3.zero;
        }
    }
}
