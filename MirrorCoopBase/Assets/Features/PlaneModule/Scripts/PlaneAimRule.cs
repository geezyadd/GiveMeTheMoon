using UnityEngine;

namespace Features.PlaneModule {
    // Where a gun or a rocket of the plane goes: at the point under the crosshair, but never farther off the nose than the
    // guns turn. Until the plane has turned after the view, the shots go as near to it as they can.
    public static class PlaneAimRule {
        public static Vector3 Direction(Vector3 nose, Vector3 origin, Vector3 aimPoint, float maxDegrees) {
            Vector3 toPoint = aimPoint - origin;
            if (toPoint.sqrMagnitude < 0.0001f)
                return nose;

            return Vector3.RotateTowards(nose, toPoint.normalized, maxDegrees * Mathf.Deg2Rad, 0f).normalized;
        }
    }
}
