using System;
using UnityEngine;

namespace Features.DiveModule.BlackHole {
    // How rocks go round the black hole: each on a tilted orbit of its own, winding in to a small circle round the
    // middle, faster the nearer it is, and tumbling evenly. Offsets are from the hole's centre.
    [Serializable]
    public sealed class DiveBlackHoleSwirl {
        private const float MIN_LENGTH = 0.01f;

        [Tooltip("How fast a rock comes in, m/s; near the middle up to Near Boost times more.")]
        [SerializeField, Min(0f)] private float _pullSpeed = 8f;
        [Tooltip("The reach at which Pull Speed counts as it is, metres: a wider hole pulls as many times faster, so its far rocks are in the core as soon.")]
        [SerializeField, Min(1f)] private float _pullReach = 12f;
        [Tooltip("How fast it goes round near the middle, m/s; half of it at the pull's edge.")]
        [SerializeField, Min(0f)] private float _orbitSpeed = 10f;
        [SerializeField, Min(1f)] private float _nearBoost = 1.6f;
        [Tooltip("A rock's way turns from its own to the hole's over this time, seconds.")]
        [SerializeField, Min(0.05f)] private float _easeSeconds = 0.8f;
        [Tooltip("How far the orbits are tilted from the disc and from each other: 0 all lie in the disc, 1 any way.")]
        [SerializeField, Range(0f, 1f)] private float _tilt = 0.6f;
        [Tooltip("The circle a rock ends on round the middle, metres, and what each metre of its size adds.")]
        [SerializeField, Min(0.1f)] private float _innerRadius = 2f;
        [SerializeField, Min(0f)] private float _innerRadiusPerMeter = 0.3f;
        [Tooltip("The coming in slows down over this last way to the circle, metres.")]
        [SerializeField, Min(0.1f)] private float _settleMeters = 3f;
        [Tooltip("How fast a small rock tumbles at the pull's edge and near the middle, degrees a second; big ones slower.")]
        [SerializeField, Min(0f)] private float _farSpin = 60f;
        [SerializeField, Min(0f)] private float _nearSpin = 170f;
        [Tooltip("The size up to which a rock tumbles at the full speed, metres.")]
        [SerializeField, Min(0.1f)] private float _fullSpinSize = 2.5f;
        [Tooltip("After the hole has closed the tumbling dies down over this time, seconds.")]
        [SerializeField, Min(0.05f)] private float _calmSeconds = 1.8f;

        public float CalmSeconds => _calmSeconds;

        // How many times faster than Pull Speed a hole of this reach pulls.
        public float PullTimesOf(float reach) =>
            Mathf.Max(1f, reach / _pullReach);

        // How much the hole has a rock by now: 0 its own way, 1 the hole's.
        public float HoldAt(float seconds) =>
            Mathf.SmoothStep(0f, 1f, seconds / _easeSeconds);

        // What is left of the tumbling this long after the hole let go.
        public float SpinLeftAt(float seconds) =>
            Mathf.SmoothStep(1f, 0f, seconds / _calmSeconds);

        // The axis a rock goes round; random is a point in the unit ball.
        public Vector3 OrbitAxis(Vector3 offset, Vector3 up, Vector3 random) {
            Vector3 axis = KeptAcross(Vector3.Lerp(up, random.normalized, _tilt), offset);
            return axis != Vector3.zero ? axis : AnyAcross(offset);
        }

        // The same axis for where the rock is now: always across its offset, so it stays on its orbit.
        public static Vector3 KeptAcross(Vector3 axis, Vector3 offset) =>
            Vector3.ProjectOnPlane(axis, offset).normalized;

        public Vector3 VelocityAt(Vector3 offset, Vector3 axis, float size, float reach, float maxInnerRadius,
            float pullTimes = 1f) {
            float distance = offset.magnitude;
            if (distance < MIN_LENGTH)
                return Vector3.zero;

            Vector3 outward = offset / distance;
            float near = NearnessAt(distance, reach);
            float inner = Mathf.Min(_innerRadius + _innerRadiusPerMeter * size, maxInnerRadius);
            float inward = _pullSpeed * pullTimes * Mathf.Lerp(1f, _nearBoost, near)
                * Mathf.Clamp((distance - inner) / _settleMeters, -1f, 1f);
            return Vector3.Cross(axis, outward) * (_orbitSpeed * Mathf.Lerp(0.5f, 1f, near)) - outward * inward;
        }

        // Radians a second.
        public float SpinAt(float distance, float size, float reach) =>
            Mathf.Lerp(_farSpin, _nearSpin, NearnessAt(distance, reach)) * Mathf.Deg2Rad
            / Mathf.Sqrt(Mathf.Max(1f, size / _fullSpinSize));

        private static float NearnessAt(float distance, float reach) =>
            1f - Mathf.Clamp01(distance / Mathf.Max(reach, MIN_LENGTH));

        private static Vector3 AnyAcross(Vector3 offset) {
            Vector3 across = Vector3.Cross(offset, Vector3.right);
            return across.sqrMagnitude > MIN_LENGTH ? across.normalized : Vector3.Cross(offset, Vector3.forward).normalized;
        }
    }
}
