using System;
using UnityEngine;

namespace Features.DiveModule.Binding {
    // The numbers of a jerk by ropes: they fly out and go taut, the jerk, the blow and the bounce off it.
    [Serializable]
    public sealed class DiveBindingSlamShape {
        // The rocks are clear of each other this long after the bounce began, seconds.
        public const float PASSING_SECONDS = 0.3f;

        [Tooltip("The ropes fly out to the rocks in this time, seconds.")]
        [SerializeField, Min(0.01f)] private float _reachSeconds = 0.14f;
        [Tooltip("Then they are taut this long before the jerk, seconds.")]
        [SerializeField, Min(0f)] private float _tautSeconds = 0.1f;
        [Tooltip("The jerk brings every rock in within this time, seconds.")]
        [SerializeField, Min(0.05f)] private float _tugSeconds = 0.2f;
        [Tooltip("No rock is jerked faster than this, m/s.")]
        [SerializeField, Min(1f)] private float _maxTugSpeed = 260f;
        [Tooltip("The rocks stand pressed together this long after the blow, before they break or bounce, seconds.")]
        [SerializeField, Min(0f)] private float _squeezeSeconds = 0.05f;
        [Tooltip("The rocks' balls are this share of their size, so uneven rocks really touch.")]
        [SerializeField, Range(0.3f, 1f)] private float _rockShare = 0.8f;
        [SerializeField, Min(0f)] private float _orbRadius = 0.4f;
        [Header("Bounce")]
        [Tooltip("A rock that did not break flies back off the blow at this speed, m/s; big ones slower.")]
        [SerializeField, Min(0f)] private float _bounceSpeed = 26f;
        [Tooltip("The bounce is braked this hard, per second (on top of the drift's damping).")]
        [SerializeField, Min(0f)] private float _bounceBrake = 3f;
        [SerializeField, Min(0.05f)] private float _bounceSeconds = 1.4f;
        [Tooltip("How fast it tumbles off the blow, degrees a second; it dies down over the bounce.")]
        [SerializeField, Min(0f)] private float _bounceSpin = 260f;
        [Tooltip("The size up to which a rock bounces at the full speed, metres.")]
        [SerializeField, Min(0.1f)] private float _fullBounceSize = 3f;
        [Tooltip("The pieces of a rock that broke go off the blow with this speed, m/s.")]
        [SerializeField, Min(0f)] private float _brokenSpeed = 8f;

        public float ReachSeconds => _reachSeconds;
        public float TugStart => _reachSeconds + _tautSeconds;
        public float TugSeconds => _tugSeconds;
        public float BlowTime => TugStart + _tugSeconds;
        public float BounceStart => BlowTime + _squeezeSeconds;
        public float Seconds => BounceStart + _bounceSeconds;
        public float BounceSeconds => _bounceSeconds;
        public float MaxTugSpeed => _maxTugSpeed;
        public float OrbRadius => _orbRadius;
        public float BrokenSpeed => _brokenSpeed;

        public float RadiusOf(float size) =>
            size * 0.5f * _rockShare;

        public float BounceSpeedOf(float size) =>
            _bounceSpeed / HeavinessOf(size);

        // Radians a second.
        public float BounceSpinOf(float size) =>
            _bounceSpin * Mathf.Deg2Rad / HeavinessOf(size);

        public float BrakeOver(float deltaTime) =>
            Mathf.Exp(-_bounceBrake * deltaTime);

        // What is left of the tumbling this long after the blow.
        public float SpinLeftAt(float seconds) {
            float left = 1f - Mathf.Clamp01(seconds / _bounceSeconds);
            return left * left;
        }

        private float HeavinessOf(float size) =>
            Mathf.Sqrt(Mathf.Max(1f, size / _fullBounceSize));
    }
}
