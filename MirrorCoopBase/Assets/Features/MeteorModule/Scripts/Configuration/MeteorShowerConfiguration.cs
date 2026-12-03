using Features.MeteorModule.Scripts.Core;
using Features.MeteorModule.Scripts.View;
using UnityEngine;

namespace Features.MeteorModule.Scripts.Configuration {
    // The meteor shower card's numbers: where a shower comes from, its warning, its stream of meteors and their aim.
    [CreateAssetMenu(fileName = nameof(MeteorShowerConfiguration) + "_Default", menuName = "Configurations/Meteor/" + nameof(MeteorShowerConfiguration))]
    public sealed class MeteorShowerConfiguration : ScriptableObject {
        [Header("Direction (from the ship's heading)")]
        [Tooltip("A shower comes from at most this far left or right of the heading, degrees (never from behind).")]
        [SerializeField, Range(0f, 90f)] private float _maxYawDegrees = 70f;
        [Tooltip("How far above the horizon a shower comes from, degrees (min, max).")]
        [SerializeField] private Vector2 _pitchDegrees = new(5f, 25f);
        [Tooltip("Each meteor's course turns this far at most from the shower's direction, degrees.")]
        [SerializeField, Min(0f)] private float _meteorJitterDegrees = 6f;

        [Header("Timing")]
        [Tooltip("Seconds of warning before the first meteor (min, max).")]
        [SerializeField] private Vector2 _warningSeconds = new(3f, 5f);
        [Tooltip("The meteors come over this many seconds after the first.")]
        [SerializeField, Min(0f)] private float _showerSeconds = 12f;
        [Tooltip("A meteor is in the air this many seconds before it reaches its aim point.")]
        [SerializeField, Min(0.1f)] private float _flightSeconds = 2.5f;
        [Tooltip("A meteor that missed flies on this many seconds past its aim point, then is gone.")]
        [SerializeField, Min(0f)] private float _flightAfterAimSeconds = 1.5f;
        [Tooltip("Meteor speed, metres per second (with the flight seconds: how far away it appears).")]
        [SerializeField, Min(1f)] private float _speed = 110f;

        [Header("Aim (at where the ship will be, by its velocity when the shower starts)")]
        [Tooltip("A meteor aimed at the ship lands within this many metres of the predicted point.")]
        [SerializeField, Min(0f)] private float _aimSpreadMeters = 4f;
        [Tooltip("The share of meteors that miss on purpose.")]
        [SerializeField, Range(0f, 1f)] private float _missChance = 0.3f;
        [Tooltip("How far a missing meteor passes from the predicted point, metres (min, max).")]
        [SerializeField] private Vector2 _missOffsetMeters = new(18f, 35f);

        [Header("Sizes")]
        [Tooltip("The chance a shower has one large meteor (never more than one).")]
        [SerializeField, Range(0f, 1f)] private float _largeChance = 0.5f;
        [SerializeField] private MeteorSizeSettings _small = new();
        [SerializeField] private MeteorSizeSettings _large = new();

        [Header("Warning look")]
        [SerializeField] private MeteorWarningView _warningPrefab;
        [Tooltip("How far from the ship the warning glow hangs, towards the shower, metres.")]
        [SerializeField, Min(1f)] private float _warningDistanceMeters = 260f;

        public float MaxYawDegrees => _maxYawDegrees;
        public float MinPitchDegrees => Mathf.Min(_pitchDegrees.x, _pitchDegrees.y);
        public float MaxPitchDegrees => Mathf.Max(_pitchDegrees.x, _pitchDegrees.y);
        public float MeteorJitterDegrees => _meteorJitterDegrees;
        public float MinWarningSeconds => Mathf.Min(_warningSeconds.x, _warningSeconds.y);
        public float MaxWarningSeconds => Mathf.Max(_warningSeconds.x, _warningSeconds.y);
        public float ShowerSeconds => _showerSeconds;
        public float FlightSeconds => _flightSeconds;
        public float FlightAfterAimSeconds => _flightAfterAimSeconds;
        public float Speed => _speed;
        public float AimSpreadMeters => _aimSpreadMeters;
        public float MissChance => _missChance;
        public float MinMissOffsetMeters => Mathf.Min(_missOffsetMeters.x, _missOffsetMeters.y);
        public float MaxMissOffsetMeters => Mathf.Max(_missOffsetMeters.x, _missOffsetMeters.y);
        public float LargeChance => _largeChance;
        public MeteorWarningView WarningPrefab => _warningPrefab;
        public float WarningDistanceMeters => _warningDistanceMeters;

        // The seconds from a meteor's launch to its end when nothing stopped it.
        public float LifeSeconds => _flightSeconds + _flightAfterAimSeconds;

        public MeteorSizeSettings GetSize(MeteorSize size) =>
            size == MeteorSize.Large ? _large : _small;
    }
}
