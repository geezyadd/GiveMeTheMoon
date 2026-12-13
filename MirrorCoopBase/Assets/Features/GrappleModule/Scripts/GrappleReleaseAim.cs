using UnityEngine;

namespace Features.GrappleModule {
    // Whether the player looks at a rope's hook closely enough for the release button to let go of it: the hook is in
    // front of the view and at most the given angle off the crosshair.
    public static class GrappleReleaseAim {
        public static bool IsAimed(Vector3 viewPosition, Vector3 viewForward, Vector3 hookPoint, float maxAngle) {
            Vector3 toHook = hookPoint - viewPosition;
            if (toHook.sqrMagnitude <= Mathf.Epsilon)
                return true;

            return Vector3.Angle(viewForward, toHook) <= maxAngle;
        }
    }
}
