using UnityEngine;

namespace Features.PlayerAnimationModule {
    // Where a weightless body's head should turn. The body may lie any way round (it flies head first), so the look is
    // taken against the body itself and not against the horizon.
    public static class WeightlessLook {
        // Past this the look is behind the body, degrees: the head comes back to the middle on the way to straight
        // behind, so it does not whip from one shoulder to the other there.
        private const float BEHIND_FROM = 120f;
        // Nearer to straight over the head or under the feet than this (the look's part along the body's front and side)
        // there is no side to turn to.
        private const float LEAST_SIDEWAYS = 0.35f;

        // Degrees: X down (minus: up), Y to the right, as HeadLook takes them. lookPitch is from the horizon, plus down.
        public static Vector2 From(Quaternion body, float lookYaw, float lookPitch) {
            Vector3 look = Quaternion.Inverse(body) * (Quaternion.Euler(lookPitch, lookYaw, 0f) * Vector3.forward);
            float yaw = Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg;
            float pitch = -Mathf.Asin(Mathf.Clamp(look.y, -1f, 1f)) * Mathf.Rad2Deg;
            float ahead = Mathf.InverseLerp(180f, BEHIND_FROM, Mathf.Abs(yaw));
            float sideways = Mathf.Clamp01(new Vector2(look.x, look.z).magnitude / LEAST_SIDEWAYS);
            return new Vector2(pitch, yaw * ahead * sideways);
        }
    }
}
