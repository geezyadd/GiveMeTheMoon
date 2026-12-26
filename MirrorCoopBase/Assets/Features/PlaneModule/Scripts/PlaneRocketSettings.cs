using System;
using Features.WeaponModule.Scripts.Definitions;
using FMODUnity;
using UnityEngine;

namespace Features.PlaneModule {
    [Serializable]
    public sealed class PlaneRocketSettings {
        [Tooltip("How the rocket flies and what blast it goes off with. The blast must be the plane's own preset: the damage to the rocks goes by it.")]
        [SerializeField] private ProjectileDefinition _projectile;
        [Tooltip("Rockets a second while the button is held.")]
        [SerializeField, Min(0.1f)] private float _shotsPerSecond = 2.5f;
        [Tooltip("The damage to a rock the rocket goes off at; less to the ones farther from the blast.")]
        [SerializeField, Min(0f)] private float _rockDamage = 600f;
        [Tooltip("Rocks whose surface is this close to the blast are damaged, metres.")]
        [SerializeField, Min(0.1f)] private float _rockRadius = 9f;
        [SerializeField] private EventReference _launchSound;

        public ProjectileDefinition Projectile => _projectile;
        public float SecondsBetweenShots => 1f / _shotsPerSecond;
        public float RockDamage => _rockDamage;
        public float RockRadius => _rockRadius;
        public EventReference LaunchSound => _launchSound;
    }
}
