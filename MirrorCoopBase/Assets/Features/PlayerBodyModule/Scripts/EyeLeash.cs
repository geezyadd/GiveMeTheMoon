using UnityEngine;

namespace Features.PlayerBodyModule {
    // An eye that follows a point on a leash: it is never farther from the point than the leash, and inside the leash
    // it closes the gap at the follow rate (exponential). Small fast moves of the point are smoothed out, large ones
    // pass through.
    public static class EyeLeash {
        public static Vector3 Step(Vector3 eye, Vector3 point, float followPerSecond, float leash, float deltaTime) {
            Vector3 held = point + Vector3.ClampMagnitude(eye - point, Mathf.Max(leash, 0f));
            return Vector3.Lerp(held, point, 1f - Mathf.Exp(-Mathf.Max(followPerSecond, 0f) * deltaTime));
        }
    }
}
