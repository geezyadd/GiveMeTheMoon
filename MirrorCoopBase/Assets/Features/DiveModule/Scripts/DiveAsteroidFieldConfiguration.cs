using System;
using UnityEngine;

namespace Features.DiveModule {
    [CreateAssetMenu(
        fileName = nameof(DiveAsteroidFieldConfiguration) + "_Default",
        menuName = "Configurations/DiveModule/" + nameof(DiveAsteroidFieldConfiguration))]
    public sealed class DiveAsteroidFieldConfiguration : ScriptableObject {
        [Tooltip("The same seed lays the same field out.")]
        [SerializeField] private int _seed = 1;
        [Tooltip("The field is a ring around the platform's centre: no asteroid nearer than this, metres.")]
        [SerializeField, Min(0f)] private float _innerRadius = 15f;
        [Tooltip("No asteroid farther than this from the platform's centre, metres.")]
        [SerializeField, Min(0f)] private float _outerRadius = 60f;
        [Tooltip("Asteroids lie at most this far above or below the platform, metres.")]
        [SerializeField, Min(0f)] private float _heightSpread = 15f;
        [Tooltip("Two asteroids keep at least this gap between their sizes' spheres, metres.")]
        [SerializeField, Min(0f)] private float _minGap = 1f;
        [Tooltip("Health per metre of an asteroid's size: a 1 m rock has this much, a 6 m one six times as much.")]
        [SerializeField, Min(0.1f)] private float _healthPerMeter = 30f;
        [Tooltip("How dark a rock gets as it loses health: its colour is multiplied toward this at no health left.")]
        [SerializeField] private Color _brokenTint = new(0.3f, 0.3f, 0.3f, 1f);
        [Header("Cracks")]
        [Tooltip("A rock shows at most this many cracks; later hits away from them deepen the nearest one.")]
        [SerializeField, Min(1)] private int _maxCracks = 8;
        [Tooltip("A hit nearer than this to a crack's start deepens that crack, as a share of the rock's size.")]
        [SerializeField, Min(0f)] private float _crackMergeShare = 0.3f;
        [Tooltip("A crack is fully grown once this share of the rock's health went into it.")]
        [SerializeField, Min(0.01f)] private float _crackFullDamageShare = 0.35f;
        [Tooltip("How grown a crack shows from its first hit, 0 to 1.")]
        [SerializeField, Range(0f, 1f)] private float _crackLeastGrowth = 0.25f;
        [Tooltip("How long a fully grown crack's arm is, as a share of the rock's size.")]
        [SerializeField, Min(0f)] private float _crackArmShare = 0.45f;
        [Tooltip("How long one zigzag step of a crack is, as a share of the rock's size.")]
        [SerializeField, Min(0.005f)] private float _crackStepShare = 0.06f;
        [Tooltip("How wide a fully grown crack is at its start, metres per metre of the rock's size.")]
        [SerializeField, Min(0f)] private float _crackWidthPerMeter = 0.03f;
        [Tooltip("How far the crack lies over the surface, metres, so the rock does not hide it.")]
        [SerializeField, Min(0f)] private float _crackLift = 0.01f;
        [Header("Idle spin")]
        [Tooltip("A free rock (no rope on it) turns slowly around a random axis at a random speed in this range, degrees " +
            "a second. A rope on it stops this and the drift's spin damping calms it.")]
        [SerializeField] private Vector2 _idleSpinDegreesPerSecond = new(4f, 12f);
        [Tooltip("How fast a free rock's spin comes back to its idle spin, degrees a second per second (above the drift's " +
            "spin damping, which takes about 5 x the spin: 60 at 12 deg/s).")]
        [SerializeField, Min(0f)] private float _idleSpinRecovery = 80f;
        [SerializeField] private DiveAsteroidSizeClass[] _sizeClasses = Array.Empty<DiveAsteroidSizeClass>();

        public int Seed => _seed;
        public float InnerRadius => _innerRadius;
        public float OuterRadius => _outerRadius;
        public float HeightSpread => _heightSpread;
        public float MinGap => _minGap;
        public float HealthPerMeter => _healthPerMeter;
        public Color BrokenTint => _brokenTint;
        public int MaxCracks => _maxCracks;
        public float CrackMergeShare => _crackMergeShare;
        public float CrackFullDamageShare => _crackFullDamageShare;
        public float CrackLeastGrowth => _crackLeastGrowth;
        public float CrackArmShare => _crackArmShare;
        public float CrackStepShare => _crackStepShare;
        public float CrackWidthPerMeter => _crackWidthPerMeter;
        public float CrackLift => _crackLift;
        public float MinIdleSpinDegreesPerSecond => Mathf.Min(_idleSpinDegreesPerSecond.x, _idleSpinDegreesPerSecond.y);
        public float MaxIdleSpinDegreesPerSecond => Mathf.Max(_idleSpinDegreesPerSecond.x, _idleSpinDegreesPerSecond.y);
        public float IdleSpinRecovery => _idleSpinRecovery;
        public DiveAsteroidSizeClass[] SizeClasses => _sizeClasses;
    }
}
