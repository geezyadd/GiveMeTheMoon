using Features.UpgradeModule;
using UnityEngine;

namespace Features.BackpackFlightModule {
    // The backpack's bursts in open space: how fast they throw the player is the upgrade's value, the rest is here.
    [CreateAssetMenu(menuName = "Configurations/BackpackFlight/BackpackFlightConfiguration", fileName = "BackpackFlightConfiguration_Default")]
    public sealed class BackpackFlightConfiguration : ScriptableObject {
        [Tooltip("The upgrade whose value is the speed one burst gives, metres per second; 0 (its first level): no bursts.")]
        [SerializeField] private UpgradeDefinition _burstUpgrade;
        [Tooltip("The air one burst burns at each level of the upgrade, seconds of the tank; the first is for no backpack.")]
        [SerializeField] private float[] _airPerBurst = { 0f, 3f, 2.5f, 2f };
        [Tooltip("How long a burst pushes, seconds.")]
        [SerializeField, Min(0.02f)] private float _burstSeconds = 0.3f;
        [Tooltip("The least time from one burst to the next, seconds.")]
        [SerializeField, Min(0f)] private float _burstGapSeconds = 0.5f;
        [Tooltip("Bursts one after another add up to at most this many times the speed of one.")]
        [SerializeField, Min(1f)] private float _mostSpeedShare = 1.5f;

        public UpgradeDefinition BurstUpgrade => _burstUpgrade;
        public float BurstSeconds => _burstSeconds;
        public float BurstGapSeconds => _burstGapSeconds;
        public float MostSpeedShare => _mostSpeedShare;

        public float AirPerBurst(int level) =>
            _airPerBurst.Length == 0 ? 0f : _airPerBurst[Mathf.Clamp(level, 0, _airPerBurst.Length - 1)];
    }
}
