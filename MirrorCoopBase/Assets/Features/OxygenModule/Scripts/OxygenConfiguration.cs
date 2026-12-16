using UnityEngine;

namespace Features.OxygenModule.Scripts {
    // The air a player carries off the platforms: how long a full tank lasts, how fast a platform refills it and how
    // hard a player with no air left is hurt.
    [CreateAssetMenu(menuName = "Configurations/Oxygen/OxygenConfiguration", fileName = "OxygenConfiguration")]
    public sealed class OxygenConfiguration : ScriptableObject {
        [Tooltip("How long a full tank lasts off the platforms, seconds.")]
        [SerializeField, Min(1f)] private float _tankSeconds = 30f;
        [Tooltip("Off: the air is never spent, off a platform too (the tank stays full, no suffocation).")]
        [SerializeField] private bool _spendsAir;
        [Tooltip("How long a platform takes to refill an empty tank, seconds.")]
        [SerializeField, Min(0.1f)] private float _refillSeconds = 3f;
        [Tooltip("The damage a player with an empty tank takes every suffocation tick.")]
        [SerializeField, Min(0f)] private float _suffocationDamage = 20f;
        [Tooltip("How often a player with an empty tank takes the suffocation damage, seconds.")]
        [SerializeField, Min(0.1f)] private float _suffocationTickSeconds = 1f;
        [Tooltip("The share of a full tank below which the HUD shows the air as running out.")]
        [SerializeField, Range(0f, 1f)] private float _lowShare = 0.3f;

        public float TankSeconds => _tankSeconds;
        public bool SpendsAir => _spendsAir;
        public float RefillSeconds => _refillSeconds;
        public float SuffocationDamage => _suffocationDamage;
        public float SuffocationTickSeconds => _suffocationTickSeconds;
        public float LowShare => _lowShare;
    }
}
