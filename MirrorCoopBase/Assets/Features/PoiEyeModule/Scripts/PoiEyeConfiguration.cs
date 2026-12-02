using Features.ExplosionModule.Configuration;
using Features.PoiEyeModule.Core;
using UnityEngine;

namespace Features.PoiEyeModule {
    [CreateAssetMenu(fileName = nameof(PoiEyeConfiguration) + "_Default", menuName = "Configurations/PoiEyeModule/" + nameof(PoiEyeConfiguration))]
    public sealed class PoiEyeConfiguration : ScriptableObject {
        [Header("Signals, s")]
        [SerializeField, Min(0f)] private float _greenMinSeconds = 3f;
        [SerializeField, Min(0f)] private float _greenMaxSeconds = 6f;
        [SerializeField, Min(0f)] private float _yellowSeconds = 1.5f;
        [SerializeField, Min(0f)] private float _redMinSeconds = 2f;
        [SerializeField, Min(0f)] private float _redMaxSeconds = 3f;
        [Tooltip("With nobody on the start, the bridge or the finish this long the eye falls asleep, s.")]
        [SerializeField, Min(0f)] private float _sleepAfterSeconds = 5f;

        [Header("Circles")]
        [Tooltip("How long after red begins the server gives the circles, s. Each player is checked by their own peer from the moment their circle shows there, so the ping needs no delay.")]
        [SerializeField, Min(0f)] private float _circleDelaySeconds = 0.3f;
        [Tooltip("A player who moves farther than this along the floor from where they stood when their circle showed (on their own peer) is shot, m.")]
        [SerializeField, Min(0.1f)] private float _circleRadius = 1.25f;

        [Header("Shot")]
        [Tooltip("How long the eye aims at a player on the bridge without the mark before it shoots, s.")]
        [SerializeField, Min(0f)] private float _aimSeconds = 1f;
        [Tooltip("From the choice of a target to the shot leaving the eye (the eye turns and flashes), s.")]
        [SerializeField, Min(0f)] private float _flashSeconds = 0.25f;
        [Tooltip("The laser's speed, m/s.")]
        [SerializeField, Min(1f)] private float _shotSpeed = 200f;
        [Tooltip("The blast goes off this far in front of the target, on the eye's side, so it throws them back to the start, m.")]
        [SerializeField, Min(0f)] private float _blastAheadDistance = 1f;
        [Tooltip("The blast that throws the target.")]
        [SerializeField] private ExplosionPreset _explosion;
        [Tooltip("Players this much farther than the blast's radius from its centre still count as reached by its wave, m (a wave reaches a body by its middle).")]
        [SerializeField, Min(0f)] private float _waveReachMargin = 1f;
        [Tooltip("How long the laser's burning trail stays and fades, s.")]
        [SerializeField, Min(0f)] private float _trailSeconds = 1.2f;
        [Tooltip("How long the flying laser bolt looks, m.")]
        [SerializeField, Min(0f)] private float _boltLength = 4f;

        [Header("Look")]
        [Tooltip("How fast the open eye turns to its target, degrees/s.")]
        [SerializeField, Min(1f)] private float _turnDegreesPerSecond = 540f;

        public PoiEyeSignalTimes SignalTimes =>
            new(_greenMinSeconds, _greenMaxSeconds, _yellowSeconds, _redMinSeconds, _redMaxSeconds, _sleepAfterSeconds);

        public PoiEyeSettings Settings =>
            new(_circleDelaySeconds, _aimSeconds, _flashSeconds, _shotSpeed, _blastAheadDistance, _explosion.Radius + _waveReachMargin);

        public ExplosionPreset Explosion =>
            _explosion;

        public float CircleRadius =>
            _circleRadius;

        public float ShotSpeed =>
            _shotSpeed;

        public float TrailSeconds =>
            _trailSeconds;

        public float BoltLength =>
            _boltLength;

        public float TurnDegreesPerSecond =>
            _turnDegreesPerSecond;
    }
}
