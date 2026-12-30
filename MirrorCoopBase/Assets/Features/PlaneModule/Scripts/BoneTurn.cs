using UnityEngine;

namespace Features.PlaneModule {
    // How fast a bone turns between two frames, and how it goes on turning by itself and comes to a soft stop, so that a
    // pose taken over in the middle of a movement does not freeze at once. A speed is an axis times degrees a second.
    public static class BoneTurn {
        public static Vector3 Speed(Quaternion from, Quaternion to, float seconds) {
            if (seconds <= 0f)
                return Vector3.zero;

            (to * Quaternion.Inverse(from)).ToAngleAxis(out float degrees, out Vector3 axis);
            if (degrees > 180f)
                degrees -= 360f;

            return Mathf.Abs(degrees) < 0.001f ? Vector3.zero : axis * (degrees / seconds);
        }

        // The turn made by this time: it begins at the speed and is spent over about the stop time, sooner for a fast one,
        // so that it never goes farther than the limit.
        public static Quaternion Carried(Vector3 speed, float seconds, float stopSeconds, float maxDegrees) {
            float degreesPerSecond = speed.magnitude;
            if (degreesPerSecond < 0.01f || seconds <= 0f)
                return Quaternion.identity;

            float stop = Mathf.Min(stopSeconds, maxDegrees / degreesPerSecond);
            return Quaternion.AngleAxis(degreesPerSecond * stop * (1f - Mathf.Exp(-seconds / stop)), speed / degreesPerSecond);
        }
    }
}
