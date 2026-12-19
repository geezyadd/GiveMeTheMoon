using System.Collections.Generic;
using Features.ExplosionModule.Configuration;
using UnityEngine;

namespace Features.DiveModule.Planet {
    // How a planet is blown up, as data: the blasts over its surface, then the one that takes the whole planet.
    [CreateAssetMenu(fileName = "DivePlanetBlastSequence", menuName = "Dive/Planet blast sequence")]
    public sealed class DivePlanetBlastSequence : ScriptableObject {
        [Header("Blasts on the surface")]
        [SerializeField] private ExplosionPreset _surfaceBlast;
        [SerializeField, Min(0)] private int _surfaceBlastCount = 7;
        [Tooltip("The shortest pause between two blasts, seconds; each pause is random between this and the longest.")]
        [SerializeField, Min(0f)] private float _minInterval = 0.25f;
        [Tooltip("The longest pause between two blasts, seconds.")]
        [SerializeField, Min(0f)] private float _maxInterval = 0.7f;
        [Tooltip("They go off at random no farther than this from the middle of the seen side, degrees; 90 is the edge of the disc.")]
        [SerializeField, Range(0f, 90f)] private float _maxDegrees = 60f;
        [Tooltip("Two blasts are at least this far apart on the planet, degrees.")]
        [SerializeField, Range(0f, 90f)] private float _gapDegrees = 14f;
        [Tooltip("The point the planet is seen from (the platform): the blasts go off on the side that faces it.")]
        [SerializeField] private Vector3 _viewedFrom;

        [Header("The whole planet")]
        [Tooltip("What the player feels of it: the impact frame, the dark, the shakes, the sound.")]
        [SerializeField] private ExplosionPreset _planetBlast;
        [Tooltip("The explosions it is made of, all kinds mixed.")]
        [SerializeField] private DivePlanetBurst[] _bursts = new DivePlanetBurst[0];
        [Tooltip("Seconds of quiet after the last blast on the surface.")]
        [SerializeField, Min(0f)] private float _pauseSeconds = 1.4f;
        [Tooltip("The planet is gone this long after its blast, seconds: under the impact frame, so it is not seen going.")]
        [SerializeField, Min(0f)] private float _vanishSeconds = 0.15f;

        public ExplosionPreset SurfaceBlast => _surfaceBlast;
        public int SurfaceBlastCount => _surfaceBlastCount;
        public float MinInterval => _minInterval;
        public float MaxInterval => _maxInterval;
        public float MaxDegrees => _maxDegrees;
        public float GapDegrees => _gapDegrees;
        public Vector3 ViewedFrom => _viewedFrom;
        public ExplosionPreset PlanetBlast => _planetBlast;
        public IReadOnlyList<DivePlanetBurst> Bursts => _bursts;
        public float PauseSeconds => _pauseSeconds;
        public float VanishSeconds => _vanishSeconds;
    }
}
