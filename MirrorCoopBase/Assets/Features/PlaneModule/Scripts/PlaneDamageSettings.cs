using System;
using Features.ExplosionModule.Configuration;
using Features.ScreenShakeModule;
using Features.VfxModule;
using UnityEngine;

namespace Features.PlaneModule {
    [Serializable]
    public sealed class PlaneDamageSettings {
        [Header("What it flies into")]
        [Tooltip("A rock up to this size, metres, breaks against the plane; a bigger one kills the pilot.")]
        [SerializeField, Min(0f)] private float _smallRockSize = 6f;
        [Tooltip("An unbreakable rock or prop up to this size, metres, is shoved aside; a bigger one kills the pilot.")]
        [SerializeField, Min(0f)] private float _smallUnbreakableSize = 3.5f;
        [Tooltip("The plane has to fly straight at something big at least this fast, metres a second; slower it only scrapes along.")]
        [SerializeField, Min(0f)] private float _directHitSpeed = 12f;
        [Tooltip("The share of the plane's speed that a shoved rock flies off with.")]
        [SerializeField, Range(0f, 1f)] private float _shoveShare = 0.6f;
        [Tooltip("What goes off where the plane crashes.")]
        [SerializeField] private ExplosionPreset _crashExplosion;
        [Header("Wings")]
        [Tooltip("What each wing can take. It is shown only by the smoke of a worn wing.")]
        [SerializeField, Min(1f)] private float _wingHealth = 100f;
        [Tooltip("What a small rock takes off the wing on its side, for every metre of the rock's size.")]
        [SerializeField, Min(0f)] private float _wingDamagePerMetre = 9f;
        [Tooltip("The pieces a broken rock leaves in the way do no more damage to the wing for this long, seconds.")]
        [SerializeField, Min(0f)] private float _wingSafeSeconds = 0.3f;
        [Tooltip("A wing smokes once this share of its health is gone, the more the less is left.")]
        [SerializeField, Range(0f, 1f)] private float _wingSmokeFrom = 0.35f;
        [Tooltip("Its smoke just before it comes off, as a share of the smoke of a torn off one.")]
        [SerializeField, Range(0f, 1f)] private float _wingSmokeMost = 0.7f;
        [Tooltip("The pilot's screen as a wing comes off.")]
        [SerializeField] private ScreenShakeProfile _wingLossShake;
        [Tooltip("Played where a wing comes off.")]
        [SerializeField] private VfxDefinition _wingLossEffect;
        [SerializeField, Min(0.01f)] private float _wingLossEffectScale = 0.4f;
        [Tooltip("How fast a lost wing flies off sideways, metres a second.")]
        [SerializeField, Min(0f)] private float _wingThrowSpeed = 16f;
        [Tooltip("How fast it tumbles, degrees a second.")]
        [SerializeField, Min(0f)] private float _wingTumbleDegrees = 220f;
        [Tooltip("How long it is seen, seconds; at the end it dissolves.")]
        [SerializeField, Min(0.1f)] private float _wingSeconds = 5f;
        [Tooltip("A wing lost in flight loses its speed this fast, a share a second, so it falls behind the plane.")]
        [SerializeField, Min(0f)] private float _wingSlowDown = 0.6f;
        [Tooltip("The plane blows up: its wings go on with this share of its speed.")]
        [SerializeField, Range(0f, 1f)] private float _burstSpeedShare = 1f;
        [Tooltip("And lose it this fast, a share a second.")]
        [SerializeField, Min(0f)] private float _burstSlowDown = 0.1f;
        [Tooltip("A pilot still climbing out as it blows up is thrown back with this share of its speed.")]
        [SerializeField, Range(0f, 1f)] private float _blownOffShare = 0.25f;
        [Header("Without a wing")]
        [Tooltip("The plane blows up by itself this long after the first wing came off, seconds; a pilot still in it dies.")]
        [SerializeField, Min(0.1f)] private float _wingLossBurstSeconds = 6f;
        [Tooltip("The plane rolls over to the lost wing this fast, degrees a second.")]
        [SerializeField, Min(0f)] private float _spiralRollDegrees = 130f;
        [Tooltip("Its nose pulls up this fast, degrees a second: with the roll this makes the corkscrew. 0: it spins on a straight line.")]
        [SerializeField, Min(0f)] private float _spiralPitchDegrees = 70f;
        [Tooltip("How long the corkscrew takes to build up, seconds.")]
        [SerializeField, Min(0.01f)] private float _spiralBuildUpSeconds = 1.2f;
        [Tooltip("The view gets behind the plane, to turn with it, over this time, seconds.")]
        [SerializeField, Min(0.01f)] private float _spiralViewSeconds = 0.7f;
        [Tooltip("The shot of the pilot climbing out: where the camera is, from the seat along the plane's own axes, metres.")]
        [SerializeField] private Vector3 _exitShotEye = new(-4.9f, 2.6f, -2.6f);
        [Tooltip("What it looks at, from the seat, metres.")]
        [SerializeField] private Vector3 _exitShotTarget = new(-0.5f, 1f, 0.4f);
        [Tooltip("The camera glides there over this time, seconds.")]
        [SerializeField, Min(0.01f)] private float _exitShotSeconds = 0.8f;
        [Tooltip("After the push-off the camera flies on beside the player and comes level over this time, seconds; then it goes over to them.")]
        [SerializeField, Min(0.01f)] private float _exitShotSettleSeconds = 1.2f;

        public float SmallRockSize => _smallRockSize;
        public float SmallUnbreakableSize => _smallUnbreakableSize;
        public float DirectHitSpeed => _directHitSpeed;
        public float ShoveShare => _shoveShare;
        public ExplosionPreset CrashExplosion => _crashExplosion;
        public float WingHealth => _wingHealth;
        public float WingDamagePerMetre => _wingDamagePerMetre;
        public float WingSafeSeconds => _wingSafeSeconds;
        public float WingSmokeFrom => _wingSmokeFrom;
        public float WingSmokeMost => _wingSmokeMost;
        public ScreenShakeProfile WingLossShake => _wingLossShake;
        public VfxDefinition WingLossEffect => _wingLossEffect;
        public float WingLossEffectScale => _wingLossEffectScale;
        public float WingThrowSpeed => _wingThrowSpeed;
        public float WingTumbleDegrees => _wingTumbleDegrees;
        public float WingSeconds => _wingSeconds;
        public float WingSlowDown => _wingSlowDown;
        public float BurstSpeedShare => _burstSpeedShare;
        public float BurstSlowDown => _burstSlowDown;
        public float BlownOffShare => _blownOffShare;
        public float WingLossBurstSeconds => _wingLossBurstSeconds;
        public float SpiralRollDegrees => _spiralRollDegrees;
        public float SpiralPitchDegrees => _spiralPitchDegrees;
        public float SpiralBuildUpSeconds => _spiralBuildUpSeconds;
        public float SpiralViewSeconds => _spiralViewSeconds;
        public Vector3 ExitShotEye => _exitShotEye;
        public Vector3 ExitShotTarget => _exitShotTarget;
        public float ExitShotSeconds => _exitShotSeconds;
        public float ExitShotSettleSeconds => _exitShotSettleSeconds;
    }
}
