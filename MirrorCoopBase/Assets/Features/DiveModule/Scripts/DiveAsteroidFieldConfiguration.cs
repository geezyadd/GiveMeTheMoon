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
        [Tooltip("Mass per cubic metre of an asteroid's size (its width cubed), kg.")]
        [SerializeField, Min(0f)] private float _density = 30f;
        [Tooltip("Health per metre of an asteroid's size: a 1 m rock has this much, a 6 m one six times as much.")]
        [SerializeField, Min(0.1f)] private float _healthPerMeter = 30f;
        [Tooltip("How dark a rock gets as it loses health: its colour is multiplied toward this at no health left.")]
        [SerializeField] private Color _brokenTint = new(0.3f, 0.3f, 0.3f, 1f);
        [SerializeField] private DiveAsteroidSizeClass[] _sizeClasses = Array.Empty<DiveAsteroidSizeClass>();

        public int Seed => _seed;
        public float InnerRadius => _innerRadius;
        public float OuterRadius => _outerRadius;
        public float HeightSpread => _heightSpread;
        public float MinGap => _minGap;
        public float Density => _density;
        public float HealthPerMeter => _healthPerMeter;
        public Color BrokenTint => _brokenTint;
        public DiveAsteroidSizeClass[] SizeClasses => _sizeClasses;
    }
}
