using UnityEngine;

namespace Features.PlaneModule {
    // How fast the plane is seen to turn, from its rotation alone, so every peer has it with nothing sent.
    public sealed class PlaneTurnRate {
        private const float SmoothSeconds = 0.08f;

        private Quaternion _last;
        private bool _hasLast;

        // Around its own axes, degrees a second: x plus is nose down, y plus is nose right, z plus is over to the left.
        public Vector3 Degrees { get; private set; }

        public void Step(Quaternion rotation, float deltaTime) {
            if (deltaTime <= 0f)
                return;

            Quaternion before = _hasLast ? _last : rotation;
            _last = rotation;
            _hasLast = true;
            (Quaternion.Inverse(before) * rotation).ToAngleAxis(out float degrees, out Vector3 axis);
            degrees = Mathf.DeltaAngle(0f, degrees);
            Vector3 now = Mathf.Abs(degrees) > 0.0001f ? axis * (degrees / deltaTime) : Vector3.zero;
            Degrees = Vector3.Lerp(Degrees, now, 1f - Mathf.Exp(-deltaTime / SmoothSeconds));
        }
    }
}
