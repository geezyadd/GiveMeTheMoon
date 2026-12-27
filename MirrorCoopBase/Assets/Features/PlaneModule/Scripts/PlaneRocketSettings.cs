using System;
using Features.UpgradeModule;
using Features.WeaponModule.Scripts.Definitions;
using FMODUnity;
using UnityEngine;

namespace Features.PlaneModule {
    [Serializable]
    public sealed class PlaneRocketSettings {
        [Tooltip("How the rocket flies and what blast it goes off with. The blast must be the plane's own preset: the damage to the rocks goes by it.")]
        [SerializeField] private ProjectileDefinition _projectile;
        [Tooltip("The upgrade whose value is how many rockets hang under the wings; 0: the plane has none.")]
        [SerializeField] private UpgradeDefinition _countUpgrade;
        [Tooltip("The upgrade whose value is the damage to a rock the rocket goes off at; less to the ones farther from the blast.")]
        [SerializeField] private UpgradeDefinition _damageUpgrade;
        [Tooltip("The upgrade whose value is how long it takes until another rocket hangs in the place of a launched one, seconds.")]
        [SerializeField] private UpgradeDefinition _reloadUpgrade;
        [Tooltip("Rockets a second while the button is held and there are loaded ones.")]
        [SerializeField, Min(0.1f)] private float _shotsPerSecond = 2.5f;
        [Tooltip("Rocks whose surface is this close to the blast are damaged, metres.")]
        [SerializeField, Min(0.1f)] private float _rockRadius = 9f;
        [SerializeField] private EventReference _launchSound;

        public ProjectileDefinition Projectile => _projectile;
        public float SecondsBetweenShots => 1f / _shotsPerSecond;
        public UpgradeDefinition CountUpgrade => _countUpgrade;
        public UpgradeDefinition DamageUpgrade => _damageUpgrade;
        public UpgradeDefinition ReloadUpgrade => _reloadUpgrade;
        public float RockRadius => _rockRadius;
        public EventReference LaunchSound => _launchSound;
    }
}
