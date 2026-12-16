using UnityEngine;

namespace Features.GrappleModule {
    // The tilt a planted body and its view show: the body's up turned smoothly to the surface's normal, the least turn
    // from where it is (so standing under a rock never flips round), and smoothly back upright with no normal.
    public static class GrapplePlantTurn {
        public static Quaternion Step(Quaternion current, bool isPlanted, Vector3 normal, float turnSeconds,
            float deltaTime) {
            Quaternion target = isPlanted
                ? Quaternion.FromToRotation(current * Vector3.up, normal) * current
                : Quaternion.identity;
            float share = 1f - Mathf.Exp(-deltaTime / Mathf.Max(turnSeconds, 0.0001f));
            return Quaternion.Slerp(current, target, share);
        }
    }
}
