using Features.CameraModule.Contracts;
using Features.VfxModule;
using FMODUnity;
using UnityEngine;

namespace Features.WeaponModule.Scripts.Definitions {
    // The look and feel numbers of one weapon. Data only: the client-side IWeaponFeel of the weapon presents them.
    [CreateAssetMenu(menuName = "Game/Weapon Feel Profile", fileName = "WeaponFeelProfile")]
    public sealed class WeaponFeelProfile : ScriptableObject {
        [Header("Barrels")]
        [Tooltip("Barrel spin at full readiness; it follows the fire mode's spin-up and spin-down.")]
        [SerializeField, Min(0f)] private float _barrelSpinDegreesPerSecond;

        [Header("Muzzle flash")]
        [SerializeField] private Color _muzzleFlashColor = Color.white;
        [SerializeField, Min(0f)] private float _muzzleFlashSize;
        [Tooltip("Random share of the flash size and light that changes on every shot (0 = steady).")]
        [SerializeField, Range(0f, 1f)] private float _muzzleFlashFlicker;
        [Tooltip("How long one shot's flash and light last.")]
        [SerializeField, Min(0f)] private float _muzzleFlashSeconds;
        [SerializeField, Min(0f)] private float _muzzleLightIntensity;
        [SerializeField, Min(0f)] private float _muzzleLightRange;

        [Header("Casings")]
        [SerializeField, Min(0)] private int _casingPoolSize;
        [SerializeField, Min(0f)] private float _casingLifetimeSeconds;
        [SerializeField, Min(0f)] private float _casingFadeSeconds;
        [Tooltip("Eject direction in the weapon's local space (right and a bit up for the minigun).")]
        [SerializeField] private Vector3 _casingEjectDirection;
        [SerializeField, Min(0f)] private float _casingEjectSpeed;
        [SerializeField, Range(0f, 1f)] private float _casingEjectSpeedVariation;
        [SerializeField, Min(0f)] private float _casingEjectSpreadDegrees;
        [SerializeField, Min(0f)] private float _casingSpinDegreesPerSecond;
        [Tooltip("Each casing spins at a random share of the spin speed between these two.")]
        [SerializeField, Min(0f)] private float _casingSpinMinShare;
        [SerializeField, Min(0f)] private float _casingSpinMaxShare;
        [Tooltip("Share of the vertical speed a casing keeps when it bounces off the floor.")]
        [SerializeField, Range(0f, 1f)] private float _casingBounciness;
        [Tooltip("Share of the sliding speed a casing keeps on every bounce.")]
        [SerializeField, Range(0f, 1f)] private float _casingFloorFriction;
        [Tooltip("Below this bounce speed a casing comes to rest on the floor.")]
        [SerializeField, Min(0f)] private float _casingRestSpeed;
        [Tooltip("Half the thickness of a casing: how high its middle rests above the floor.")]
        [SerializeField, Min(0f)] private float _casingRestHeight;
        [Tooltip("Random extra rest height, so resting casings lie on each other as a pile.")]
        [SerializeField, Min(0f)] private float _casingPileJitter;

        [Header("Recoil")]
        [SerializeField, Min(0f)] private float _recoilPositionNoiseMeters;
        [SerializeField, Min(0f)] private float _recoilRotationNoiseDegrees;
        [SerializeField, Min(0f)] private float _recoilNoiseFrequency;
        [Tooltip("Seconds the recoil takes to settle after the fire stops.")]
        [SerializeField, Min(0f)] private float _recoilSettleSeconds;
        [Tooltip("How far a single shot kicks the gun back; it springs back over the settle seconds.")]
        [SerializeField, Min(0f)] private float _recoilKickMeters;
        [Tooltip("How far a single shot tips the gun's muzzle up.")]
        [SerializeField, Min(0f)] private float _recoilKickDegrees;

        [Header("Camera shake")]
        [Tooltip("The holder's view shake while firing, continuous at intensity 1.")]
        [SerializeField] private CameraShakeProfile _fireShake;
        [Tooltip("The holder's view shake from an impact close by, at strength 1 for an impact right at the view.")]
        [SerializeField] private CameraShakeProfile _nearImpactShake;
        [Tooltip("Impacts closer than this shake the view, stronger the closer they are.")]
        [SerializeField, Min(0f)] private float _nearImpactDistanceMeters;
        [Tooltip("The holder's view kick on every shot of a single-shot weapon, at strength 1.")]
        [SerializeField] private CameraShakeProfile _shotShake;

        [Header("Tracers")]
        [Tooltip("Every Nth shot draws a tracer (3 = every third shot).")]
        [SerializeField, Min(1)] private int _tracerEveryNthShot = 1;
        [SerializeField, Min(0f)] private float _tracerSpeedMetersPerSecond;
        [SerializeField, Min(0f)] private float _tracerWidthMeters;
        [SerializeField, Min(0f)] private float _tracerLengthMeters;
        [Tooltip("Tracers in flight at once; the oldest is reused when they run out.")]
        [SerializeField, Min(0)] private int _tracerPoolSize;

        [Header("Impact")]
        [Tooltip("An effect played where a shot strikes, turned up along the surface normal, in place of the sparks, chips, dust and flash below. Empty: those are shown.")]
        [SerializeField] private VfxDefinition _impactEffect;
        [Tooltip("The impact effect's size; 1 is its prefab's own.")]
        [SerializeField, Min(0.01f)] private float _impactEffectScale = 1f;
        [SerializeField, Min(0)] private int _impactSparkCount;
        [SerializeField, Min(0f)] private float _impactSparkSpeed;
        [SerializeField, Min(0)] private int _impactDebrisCount;
        [SerializeField, Min(0f)] private float _impactDebrisSpeed;
        [Tooltip("How far a spray direction may lean away from the surface normal.")]
        [SerializeField, Min(0f)] private float _impactSprayLean;
        [Tooltip("Slowest spark or chip, as a share of its speed.")]
        [SerializeField, Range(0f, 1f)] private float _impactMinSpeedShare;
        [SerializeField, Min(0f)] private float _impactDustDriftSpeed;
        [SerializeField, Min(0f)] private float _impactDustSizeMeters;
        [Tooltip("A short bright flash on the struck point, so a far hit still reads.")]
        [SerializeField, Min(0f)] private float _impactFlashSizeMeters;
        [SerializeField, Min(0f)] private float _impactFlashSeconds;
        [Tooltip("Smallest impact flash, as a share of its size.")]
        [SerializeField, Range(0f, 1f)] private float _impactFlashMinSizeShare;
        [SerializeField, Min(0f)] private float _targetFlashSeconds;

        [Header("Sound")]
        [Tooltip("The FMOD event every peer plays at the muzzle on each shot. Empty: no sound.")]
        [SerializeField] private EventReference _shotSound;
        [Tooltip("The FMOD event every peer plays where a shot strikes a surface. Empty: no sound (a projectile's explosion has its own).")]
        [SerializeField] private EventReference _impactSound;
        [Tooltip("The looped FMOD event every peer hears at the weapon while its trigger is held (the drills). Empty: no sound.")]
        [SerializeField] private EventReference _firingLoopSound;

        public float BarrelSpinDegreesPerSecond => _barrelSpinDegreesPerSecond;
        public Color MuzzleFlashColor => _muzzleFlashColor;
        public float MuzzleFlashSize => _muzzleFlashSize;
        public float MuzzleFlashFlicker => _muzzleFlashFlicker;
        public float MuzzleFlashSeconds => _muzzleFlashSeconds;
        public float MuzzleLightIntensity => _muzzleLightIntensity;
        public float MuzzleLightRange => _muzzleLightRange;
        public int CasingPoolSize => _casingPoolSize;
        public float CasingLifetimeSeconds => _casingLifetimeSeconds;
        public float CasingFadeSeconds => _casingFadeSeconds;
        public Vector3 CasingEjectDirection => _casingEjectDirection;
        public float CasingEjectSpeed => _casingEjectSpeed;
        public float CasingEjectSpeedVariation => _casingEjectSpeedVariation;
        public float CasingEjectSpreadDegrees => _casingEjectSpreadDegrees;
        public float CasingSpinDegreesPerSecond => _casingSpinDegreesPerSecond;
        public float CasingSpinMinShare => _casingSpinMinShare;
        public float CasingSpinMaxShare => _casingSpinMaxShare;
        public float CasingBounciness => _casingBounciness;
        public float CasingFloorFriction => _casingFloorFriction;
        public float CasingRestSpeed => _casingRestSpeed;
        public float CasingRestHeight => _casingRestHeight;
        public float CasingPileJitter => _casingPileJitter;
        public float RecoilPositionNoiseMeters => _recoilPositionNoiseMeters;
        public float RecoilRotationNoiseDegrees => _recoilRotationNoiseDegrees;
        public float RecoilNoiseFrequency => _recoilNoiseFrequency;
        public float RecoilSettleSeconds => _recoilSettleSeconds;
        public float RecoilKickMeters => _recoilKickMeters;
        public float RecoilKickDegrees => _recoilKickDegrees;
        public CameraShakeProfile FireShake => _fireShake;
        public CameraShakeProfile NearImpactShake => _nearImpactShake;
        public float NearImpactDistanceMeters => _nearImpactDistanceMeters;
        public CameraShakeProfile ShotShake => _shotShake;
        public int TracerEveryNthShot => _tracerEveryNthShot;
        public float TracerSpeedMetersPerSecond => _tracerSpeedMetersPerSecond;
        public float TracerWidthMeters => _tracerWidthMeters;
        public float TracerLengthMeters => _tracerLengthMeters;
        public int TracerPoolSize => _tracerPoolSize;
        public VfxDefinition ImpactEffect => _impactEffect;
        public float ImpactEffectScale => _impactEffectScale;
        public int ImpactSparkCount => _impactSparkCount;
        public float ImpactSparkSpeed => _impactSparkSpeed;
        public int ImpactDebrisCount => _impactDebrisCount;
        public float ImpactDebrisSpeed => _impactDebrisSpeed;
        public float ImpactSprayLean => _impactSprayLean;
        public float ImpactMinSpeedShare => _impactMinSpeedShare;
        public float ImpactDustDriftSpeed => _impactDustDriftSpeed;
        public float ImpactDustSizeMeters => _impactDustSizeMeters;
        public float ImpactFlashSizeMeters => _impactFlashSizeMeters;
        public float ImpactFlashSeconds => _impactFlashSeconds;
        public float ImpactFlashMinSizeShare => _impactFlashMinSizeShare;
        public float TargetFlashSeconds => _targetFlashSeconds;
        public EventReference ShotSound => _shotSound;
        public EventReference ImpactSound => _impactSound;
        public EventReference FiringLoopSound => _firingLoopSound;
    }
}
