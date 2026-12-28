using System;
using UnityEngine;

namespace Features.PlaneModule {
    // How an armoured plane goes round what it did not break.
    [Serializable]
    public sealed class PlaneSlideSettings {
        [Tooltip("It goes along the surface for as long as it touches it and this long after, seconds; then it follows the view again.")]
        [SerializeField, Min(0f)] private float _seconds = 0.5f;
        [Tooltip("How much of its way leads off the surface, as a share of the way along it.")]
        [SerializeField, Range(0f, 1f)] private float _awayShare = 0.2f;
        [Tooltip("What is left of the speed after a hit straight on; the more it only grazes, the more is left.")]
        [SerializeField, Range(0f, 1f)] private float _headOnSpeedShare = 0.6f;
        [Tooltip("It never leaves slower than this, metres a second, so it cannot get stuck.")]
        [SerializeField, Min(0f)] private float _leastSpeed = 30f;
        [Tooltip("How fast the nose swings along the surface, degrees a second.")]
        [SerializeField, Min(0f)] private float _noseDegreesPerSecond = 360f;
        [Tooltip("How fast the view can lead it another way along the surface meanwhile, degrees a second.")]
        [SerializeField, Min(0f)] private float _steerDegreesPerSecond = 90f;

        public float Seconds => _seconds;
        public float AwayShare => _awayShare;
        public float HeadOnSpeedShare => _headOnSpeedShare;
        public float LeastSpeed => _leastSpeed;
        public float NoseDegreesPerSecond => _noseDegreesPerSecond;
        public float SteerDegreesPerSecond => _steerDegreesPerSecond;
    }
}
