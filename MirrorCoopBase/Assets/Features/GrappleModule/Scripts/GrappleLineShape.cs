using UnityEngine;

namespace Features.GrappleModule {
    // Where a point of the drawn rope lies: on the straight line from its start to its end, bent off it by the sag (a
    // parabola, deepest in the middle) and by a shake (a sine along it that swings in time).
    public static class GrappleLineShape {
        // How deep a rope this much longer than the gap between its ends hangs in the middle, metres (a parabola's sag
        // for its extra length: slack ≈ 8 · sag² / (3 · gap)).
        public static float Sag(float gap, float slack) =>
            gap <= 0f || slack <= 0f ? 0f : Mathf.Sqrt(0.375f * gap * slack);

        public static Vector3 Point(Vector3 start, Vector3 end, float along, Vector3 sagDirection, float sag,
            Vector3 waveDirection, float wave, int bends, float phase) {
            Vector3 onLine = Vector3.Lerp(start, end, along);
            float sagHere = 4f * sag * along * (1f - along);
            float waveHere = wave * Mathf.Sin(Mathf.PI * bends * along) * Mathf.Sin(phase);
            return onLine + sagDirection * sagHere + waveDirection * waveHere;
        }

        // Down off the rope's line (sideways when the rope hangs straight down), turned around the line by the sway.
        public static Vector3 SagDirection(Vector3 along, float swayDegrees) {
            Vector3 axis = along.sqrMagnitude > 0.000001f ? along.normalized : Vector3.forward;
            Vector3 down = Vector3.ProjectOnPlane(Vector3.down, axis);
            if (down.sqrMagnitude < 0.0001f)
                down = Vector3.ProjectOnPlane(Vector3.right, axis);

            return Quaternion.AngleAxis(swayDegrees, axis) * down.normalized;
        }
    }
}
