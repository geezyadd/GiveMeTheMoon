using UnityEngine;

namespace Features.PirateModule.Core {
    // When a pirate shoots at the player it watches and where the shot goes: never at once again (a pause after every
    // shot), never through rock, never past the range, and never dead on: the aim is off by up to the spread.
    public sealed class PirateShootRule : IPirateShootRule {
        public bool ShouldFire(float distance, float range, bool isVisible, double now, double nextShotAt) =>
            isVisible && distance <= range && now >= nextShotAt;

        public double PickNextShotAt(double now, float minPauseSeconds, float maxPauseSeconds, System.Random random) =>
            now + minPauseSeconds + random.NextDouble() * Mathf.Max(0f, maxPauseSeconds - minPauseSeconds);

        public Vector3 Spread(Vector3 direction, float spreadDegrees, System.Random random) {
            if (direction.sqrMagnitude < 1e-8f)
                return Vector3.zero;

            Vector3 forward = direction.normalized;
            if (spreadDegrees <= 0f)
                return forward;

            // An even spread over the cone's cap: the cosine of the angle off the line is uniform.
            float cosMax = Mathf.Cos(spreadDegrees * Mathf.Deg2Rad);
            float cos = 1f - (float)random.NextDouble() * (1f - cosMax);
            float sin = Mathf.Sqrt(Mathf.Max(0f, 1f - cos * cos));
            float around = (float)random.NextDouble() * 2f * Mathf.PI;
            Vector3 side = Vector3.Cross(forward, Mathf.Abs(forward.y) < 0.99f ? Vector3.up : Vector3.right).normalized;
            Vector3 up = Vector3.Cross(side, forward);
            return (forward * cos + (side * Mathf.Cos(around) + up * Mathf.Sin(around)) * sin).normalized;
        }
    }
}
