using UnityEngine;

namespace Features.ContractModule.Scripts.Core {
    // The sky's turn that keeps a constellation toward the next point: the yaw (Quaternion.Euler(0, yaw, 0)) that turns
    // the constellation's direction on the ground plane onto the way from the ship to the point, and a step toward it
    // no faster than the allowed rate.
    public static class ContractSkyGuideRule {
        private const float MIN_GROUND_LENGTH = 0.001f;

        // Keeps the current yaw when either direction has no ground part.
        public static float TargetYaw(Vector3 constellationDirection, Vector3 shipPosition, Vector3 pointPosition, float currentYaw) {
            Vector3 from = Ground(constellationDirection);
            Vector3 to = Ground(pointPosition - shipPosition);
            if (from.sqrMagnitude < MIN_GROUND_LENGTH || to.sqrMagnitude < MIN_GROUND_LENGTH)
                return currentYaw;

            return Vector3.SignedAngle(from, to, Vector3.up);
        }

        public static float Step(float currentYaw, float targetYaw, float maxDegrees) =>
            Mathf.MoveTowardsAngle(currentYaw, targetYaw, maxDegrees);

        // 0 outside the beckon angle, rising to 1 at the sight angle and within it.
        public static float BeckonStrength(float viewAngle, float beckonAngle, float sightAngle) =>
            viewAngle >= beckonAngle ? 0f : Mathf.Clamp01((beckonAngle - viewAngle) / Mathf.Max(beckonAngle - sightAngle, 0.001f));

        public static Vector3 Turn(Vector3 direction, float yaw) =>
            Quaternion.Euler(0f, yaw, 0f) * direction;

        private static Vector3 Ground(Vector3 direction) =>
            new(direction.x, 0f, direction.z);
    }
}
