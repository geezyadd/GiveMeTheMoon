using UnityEngine;

namespace Features.GrappleModule {
    // The tilt a planted body and its view show: the body's up turned smoothly to the surface's normal, the least turn
    // from where it is (so standing under a rock never flips round), and smoothly back upright with no normal.
    public static class GrapplePlantTurn {
        public static Quaternion Step(Quaternion current, bool isPlanted, Vector3 normal, float turnSeconds,
            float deltaTime) {
            Quaternion target = Target(current, isPlanted, normal);
            float share = 1f - Mathf.Exp(-deltaTime / Mathf.Max(turnSeconds, 0.0001f));
            return Quaternion.Slerp(current, target, share);
        }

        // The same turn for the view, eased: it starts slowly, speeds up and settles softly (a critically damped
        // approach, Mathf.SmoothDamp on the angle left), so the view never jerks into a turn. Speed carries between
        // frames, degrees a second.
        public static Quaternion EasedStep(Quaternion current, bool isPlanted, Vector3 normal, ref float speed,
            float smoothSeconds, float deltaTime) {
            Quaternion target = Target(current, isPlanted, normal);
            float left = Quaternion.Angle(current, target);
            if (left < 0.01f) {
                speed = 0f;
                return target;
            }

            float nextLeft = Mathf.SmoothDamp(left, 0f, ref speed, Mathf.Max(smoothSeconds, 0.0001f), Mathf.Infinity,
                deltaTime);
            return Quaternion.Slerp(current, target, 1f - nextLeft / left);
        }

        private static Quaternion Target(Quaternion current, bool isPlanted, Vector3 normal) =>
            isPlanted ? Quaternion.FromToRotation(current * Vector3.up, normal) * current : Quaternion.identity;
    }
}
