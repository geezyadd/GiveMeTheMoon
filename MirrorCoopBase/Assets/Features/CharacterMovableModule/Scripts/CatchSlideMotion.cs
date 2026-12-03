using UnityEngine;

namespace Features.CharacterMovableModule.Scripts {
    // One step of the planar velocity while a caught body slides. The velocity is split into what the walk wants to
    // keep (along the wish, up to the wished speed) and the excess (the sideways part and the speed above the wished
    // one). The kept part reaches the wish at the walk's own acceleration, so walking, turning against the slide and
    // stopping it with a back key work as usual; only the excess is braked softly. A walk key therefore cannot kill the
    // slide at once through the walk's acceleration, and with no key the whole velocity is excess.
    public static class CatchSlideMotion {
        private const float NO_WISH_SQR = 0.0001f;
        private const float NO_EXCESS = 0.01f;

        // desired: the walk's wished planar velocity (zero with no key). accelerationStep and brakeStep: the speed the
        // walk and the soft brake may change in this step.
        public static Vector3 Step(Vector3 planar, Vector3 desired, float accelerationStep, float brakeStep) {
            Vector3 kept = Kept(planar, desired);
            Vector3 excess = planar - kept;
            return Vector3.MoveTowards(kept, desired, accelerationStep) + Vector3.MoveTowards(excess, Vector3.zero, brakeStep);
        }

        // Whether the body moves faster than the walk wants: sideways to the wish, or along it above the wished speed.
        public static bool HasExcess(Vector3 planar, Vector3 desired) =>
            (planar - Kept(planar, desired)).magnitude > NO_EXCESS;

        // The part of the velocity along the wish, at most the wished speed (zero with no wish). Moving against the
        // wish counts as kept: turning back is the walk's acceleration, not a brake.
        private static Vector3 Kept(Vector3 planar, Vector3 desired) {
            if (desired.sqrMagnitude < NO_WISH_SQR)
                return Vector3.zero;

            Vector3 direction = desired.normalized;
            float along = Vector3.Dot(planar, direction);
            return direction * Mathf.Min(along, desired.magnitude);
        }
    }
}
