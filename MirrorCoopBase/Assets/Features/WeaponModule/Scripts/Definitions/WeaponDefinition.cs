using System;
using System.Collections.Generic;
using Features.UpgradeModule;
using Features.WeaponModule.Scripts.Parts.Delivery;
using Features.WeaponModule.Scripts.Parts.Effects;
using Features.WeaponModule.Scripts.Parts.FireModes;
using UnityEngine;

namespace Features.WeaponModule.Scripts.Definitions {
    // One weapon as data: its numbers and its swappable parts. A new weapon is a new asset (and, if needed, one new
    // part type), never a branch on a weapon type in code.
    [CreateAssetMenu(menuName = "Game/Weapon Definition", fileName = "WeaponDefinition")]
    public sealed class WeaponDefinition : ScriptableObject {
        [Tooltip("Stable id used on the network and in saves; never rename it once used.")]
        [SerializeField] private string _id;
        [SerializeField] private string _displayName;
        [Tooltip("Shots per second at full readiness; the server's fire rate budget is built from it.")]
        [SerializeField, Min(0f)] private float _shotsPerSecond;
        [SerializeField, Min(0f)] private float _damagePerHit;
        [Tooltip("The crew upgrade whose value the damage per hit is multiplied by; empty: none.")]
        [SerializeField] private UpgradeDefinition _damageUpgrade;
        [SerializeField, Min(0f)] private float _rangeMeters;
        [Header("Beam")]
        [Tooltip("The holder's upgrade whose value is how far the weapon reaches, metres, when that is more than its own range: " +
            "a shot past its own range is a beam. Empty: none.")]
        [SerializeField] private UpgradeDefinition _beamUpgrade;
        [Tooltip("A strike farther from the hand than this is the beam's alone, metres: a little over the weapon's own range. Nearer, the bit strikes too.")]
        [SerializeField, Min(0f)] private float _beamFromMeters;
        [Tooltip("The share of its damage a dive rock's plain stone takes from the beam; its veins take all of it.")]
        [SerializeField, Range(0f, 1f)] private float _beamPlainDamageShare = 1f;
        [Header("Parts")]
        [SerializeReference, WeaponPartPicker] private IWeaponFireModeDefinition _fireMode;
        [SerializeReference, WeaponPartPicker] private IShotDeliveryDefinition _delivery;
        [SerializeReference, WeaponPartPicker] private IHitEffect[] _hitEffects = Array.Empty<IHitEffect>();
        [SerializeField] private WeaponFeelProfile _feelProfile;
        [Header("Magazine")]
        [Tooltip("Rounds in a full magazine; 0: the weapon never runs out and never reloads (a turret).")]
        [SerializeField, Min(0)] private int _magazineCapacity;
        [SerializeField, Min(0f)] private float _reloadSeconds;
        [Header("Bodies struck")]
        [Tooltip("Velocity change a struck body part gets along the shot, m/s (a player's ragdoll limb).")]
        [SerializeField, Min(0f)] private float _impactPushSpeed;
        [Tooltip("How long a struck body goes limp, s; 0 only pushes it.")]
        [SerializeField, Min(0f)] private float _impactKnockdownSeconds;
        [Header("Landing on a rock")]
        [Tooltip("A holder who flies in on the rope and plants on a rock at least this fast, m/s, breaks it at the landing; 0: never.")]
        [SerializeField, Min(0f)] private float _landingBreakSpeed;
        [Tooltip("The holder's upgrade that switches the landing break on (a value over 0); empty: always on.")]
        [SerializeField] private UpgradeDefinition _landingBreakUpgrade;
        [Header("Breaking a target by time")]
        [Tooltip("Each hit takes at least this share of the target's whole durability, whatever its size, on targets " +
            "that count it (the dive rocks): 0.25 breaks any of them in four hits. 0: only the damage per hit.")]
        [SerializeField, Range(0f, 1f)] private float _durabilitySharePerHit;
        [Tooltip("The holder's upgrade that switches the share on (a value over 0); empty: always on.")]
        [SerializeField] private UpgradeDefinition _crushUpgrade;
        [Tooltip("The upgrade whose value is how many rocks the beam hops on to from the one it burns (the laser's ricochet). None: no hops.")]
        [SerializeField] private UpgradeDefinition _ricochetUpgrade;
        [Tooltip("The upgrade whose value is how many rocks the beam hops on to at once from the one it burns. None: one.")]
        [SerializeField] private UpgradeDefinition _ricochetSplitUpgrade;
        [Tooltip("The air such a hit burns off the platforms when the share is more than its damage, seconds of the tank (OxygenModule).")]
        [SerializeField, Min(0f)] private float _airPerCrushingHit;
        [Tooltip("The share of its damage a dive rock's plain stone takes; its veins take all of it. 1: the same everywhere.")]
        [SerializeField, Range(0f, 1f)] private float _plainDamageShare = 1f;
        [Header("Projectile")]
        [Tooltip("The projectile each shot launches; empty for a weapon whose shots land at once (hitscan).")]
        [SerializeField] private ProjectileDefinition _projectile;

        public string Id => _id;
        public string DisplayName => _displayName;
        public float ShotsPerSecond => _shotsPerSecond;
        public float DamagePerHit => _damagePerHit;
        public UpgradeDefinition DamageUpgrade => _damageUpgrade;
        public float RangeMeters => _rangeMeters;
        public IWeaponFireModeDefinition FireMode => _fireMode;
        public IShotDeliveryDefinition Delivery => _delivery;
        public IReadOnlyList<IHitEffect> HitEffects => _hitEffects;
        public WeaponFeelProfile FeelProfile => _feelProfile;
        public int MagazineCapacity => _magazineCapacity;
        public float ReloadSeconds => _reloadSeconds;
        public float ImpactPushSpeed => _impactPushSpeed;
        public float ImpactKnockdownSeconds => _impactKnockdownSeconds;
        public float LandingBreakSpeed => _landingBreakSpeed;
        public float DurabilitySharePerHit => _durabilitySharePerHit;
        public float PlainDamageShare => _plainDamageShare;
        public float AirPerCrushingHit => _airPerCrushingHit;
        public UpgradeDefinition BeamUpgrade => _beamUpgrade;
        public float BeamFromMeters => _beamFromMeters;
        public float BeamPlainDamageShare => _beamPlainDamageShare;
        public UpgradeDefinition LandingBreakUpgrade => _landingBreakUpgrade;
        public UpgradeDefinition CrushUpgrade => _crushUpgrade;
        public UpgradeDefinition RicochetUpgrade => _ricochetUpgrade;
        public UpgradeDefinition RicochetSplitUpgrade => _ricochetSplitUpgrade;
        public bool HasUpgrades => _damageUpgrade != null || _beamUpgrade != null || _landingBreakUpgrade != null || _crushUpgrade != null
            || _ricochetUpgrade != null || _ricochetSplitUpgrade != null;
        public ProjectileDefinition Projectile => _projectile;
    }
}
