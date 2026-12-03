using System;
using Features.MeteorModule.Scripts.Core;
using UnityEngine;

namespace Features.MeteorModule.Scripts.Configuration {
    // The meteor shower card's numbers: where a shower comes from, its stream of meteors and their aim.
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
        [Tooltip("The meteors come over this many seconds; the first comes at once, with no warning.")]
        [SerializeField, Min(0f)] private float _showerSeconds = 12f;
        [Tooltip("A meteor is in the air this many seconds before it reaches its aim point.")]
        [SerializeField, Min(0.1f)] private float _flightSeconds = 2.5f;
        [Tooltip("A meteor that missed flies on this many seconds past its aim point, then is gone.")]
        [SerializeField, Min(0f)] private float _flightAfterAimSeconds = 1.5f;
        [Tooltip("Meteor speed, metres per second (with the flight seconds: how far away it appears).")]
        [SerializeField, Min(1f)] private float _speed = 110f;

        [Header("Aim (at where the ship will be, by its pose and velocity at each meteor's launch)")]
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

        [Header("Trails")]
        [Tooltip("The trail looks: each shower picks one at random, every meteor of it flies with that one.")]
        [SerializeField] private GameObject[] _trails = Array.Empty<GameObject>();
        [Tooltip("The trails' lengths in seconds are scaled by this (the meteors are fast: a long trail streaks across the sky).")]
        [SerializeField, Min(0.01f)] private float _trailTimeScale = 0.5f;

        public float MaxYawDegrees => _maxYawDegrees;
        public float MinPitchDegrees => Mathf.Min(_pitchDegrees.x, _pitchDegrees.y);
        public float MaxPitchDegrees => Mathf.Max(_pitchDegrees.x, _pitchDegrees.y);
        public float MeteorJitterDegrees => _meteorJitterDegrees;
        public float ShowerSeconds => _showerSeconds;
        public float FlightSeconds => _flightSeconds;
        public float FlightAfterAimSeconds => _flightAfterAimSeconds;
        public float Speed => _speed;
        public float AimSpreadMeters => _aimSpreadMeters;
        public float MissChance => _missChance;
        public float MinMissOffsetMeters => Mathf.Min(_missOffsetMeters.x, _missOffsetMeters.y);
        public float MaxMissOffsetMeters => Mathf.Max(_missOffsetMeters.x, _missOffsetMeters.y);
        public float LargeChance => _largeChance;

        // The seconds from a meteor's launch to its end when nothing stopped it.
        public float LifeSeconds => _flightSeconds + _flightAfterAimSeconds;

        // A meteor not launched this long after its shower started never will be (the ship stopped flying).
        public float PendingSeconds => _showerSeconds + 1f;

        public MeteorSizeSettings GetSize(MeteorSize size) =>
            size == MeteorSize.Large ? _large : _small;

        public int TrailCount => _trails.Length;
        public float TrailTimeScale => _trailTimeScale;

        // The shower's trail look; null when there is none.
        public GameObject GetTrail(int index) =>
            index >= 0 && index < _trails.Length ? _trails[index] : null;
    }
}
