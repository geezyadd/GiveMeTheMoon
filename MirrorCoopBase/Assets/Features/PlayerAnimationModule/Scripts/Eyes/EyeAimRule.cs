using UnityEngine;

namespace Features.PlayerAnimationModule.Eyes {
    // How far an eye turns toward a point, pure. Angles are in degrees from the eye's rest look: yaw to the right of
    // it, pitch up from it.
    public static class EyeAimRule {
        // The yaw and pitch that point the rest look (forward, with up) along a direction, each held within its limits.
        // A zero direction leaves the eye at rest.
        public static Vector2 Aim(Vector3 direction, Vector3 forward, Vector3 up, float maxYaw, float maxPitchUp,
            float maxPitchDown) {
            if (direction.sqrMagnitude < 0.000001f)
                return Vector2.zero;

            Vector3 right = Vector3.Cross(up, forward).normalized;
            Vector3 trueUp = Vector3.Cross(forward, right).normalized;
            float x = Vector3.Dot(direction, right);
            float y = Vector3.Dot(direction, trueUp);
            float z = Vector3.Dot(direction, forward.normalized);
            float yaw = Mathf.Atan2(x, z) * Mathf.Rad2Deg;
            float pitch = Mathf.Atan2(y, Mathf.Sqrt(x * x + z * z)) * Mathf.Rad2Deg;
            return new Vector2(Mathf.Clamp(yaw, -maxYaw, maxYaw), Mathf.Clamp(pitch, -maxPitchDown, maxPitchUp));
        }

        // The turn that takes the rest look to a yaw and pitch: yaw about the rest up, then pitch about the turned
        // right, so the eye never rolls.
        public static Quaternion Turn(Vector2 aim, Vector3 forward, Vector3 up) {
            Vector3 right = Vector3.Cross(up, forward).normalized;
            Vector3 trueUp = Vector3.Cross(forward, right).normalized;
            return Quaternion.AngleAxis(aim.x, trueUp) * Quaternion.AngleAxis(-aim.y, right);
        }

        // The shown aim moved toward the wanted one, closing most of the gap in smoothingSeconds. 0: at once.
        public static Vector2 Step(Vector2 shown, Vector2 wanted, float smoothingSeconds, float deltaTime) {
            if (smoothingSeconds <= 0f)
                return wanted;

            return Vector2.Lerp(shown, wanted, 1f - Mathf.Exp(-deltaTime / smoothingSeconds));
        }
    }
}
