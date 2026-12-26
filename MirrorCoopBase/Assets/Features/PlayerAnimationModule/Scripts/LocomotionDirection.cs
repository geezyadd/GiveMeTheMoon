using UnityEngine;

namespace Features.PlayerAnimationModule {
    // Where the walk goes as the body sees it: the world walk input turned into the body's facing, x to the right and
    // y forward, as long as the input (0..1). A walk input weaker than the idle cutoff is standing still.
    public static class LocomotionDirection {
        public static Vector2 Local(Vector3 worldWish, float facingYawDegrees, float idleCutoff) {
            Vector3 flat = new Vector3(worldWish.x, 0f, worldWish.z);
            float strength = Mathf.Clamp01(flat.magnitude);
            if (strength < idleCutoff || strength <= 0f)
                return Vector2.zero;

            Vector3 local = Quaternion.Euler(0f, -facingYawDegrees, 0f) * flat.normalized;
            return new Vector2(local.x, local.z) * strength;
        }

        // The speed along the floor as the body sees it, meters per second.
        public static Vector2 LocalVelocity(Vector3 velocity, float facingYawDegrees) {
            Vector3 local = Quaternion.Euler(0f, -facingYawDegrees, 0f) * new Vector3(velocity.x, 0f, velocity.z);
            return new Vector2(local.x, local.z);
        }
    }
}
