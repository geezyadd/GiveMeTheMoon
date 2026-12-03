using System;
using Features.MeteorModule.Scripts.View;
using UnityEngine;

namespace Features.MeteorModule.Scripts.Configuration {
    // One size of meteor: how it looks, how big it hits and how much shooting it takes.
    [Serializable]
    public sealed class MeteorSizeSettings {
        [SerializeField] private MeteorView _prefab;
        [Tooltip("The meteor's hit sphere against the hull, metres.")]
        [SerializeField, Min(0.1f)] private float _radius = 1.5f;
        [Tooltip("Hull damage of a hit, before armor.")]
        [SerializeField, Min(0f)] private float _damage = 4f;
        [Tooltip("The impact's strength 0..1: how likely it breaks a module or opens a breach, and the shake.")]
        [SerializeField, Range(0f, 1f)] private float _impactStrength = 0.35f;
        [Tooltip("Weapon damage it takes to shoot it down (1: any hit breaks it).")]
        [SerializeField, Min(0.01f)] private float _health = 1f;
        [Tooltip("The shower's trail is this many times as wide on a meteor of this size.")]
        [SerializeField, Min(0.01f)] private float _trailWidthScale = 1f;

        public MeteorView Prefab => _prefab;
        public float Radius => _radius;
        public float Damage => _damage;
        public float ImpactStrength => _impactStrength;
        public float Health => _health;
        public float TrailWidthScale => _trailWidthScale;
    }
}
