using Features.UpgradeModule;
using UnityEngine;

namespace Features.BackpackFlightModule {
    // The jetpack's bursts in open space: how fast they throw the player is the upgrade's value, the rest is here.
    [CreateAssetMenu(menuName = "Configurations/BackpackFlight/BackpackFlightConfiguration", fileName = "BackpackFlightConfiguration_Default")]
    public sealed class BackpackFlightConfiguration : ScriptableObject {
        [Tooltip("The upgrade whose value is the speed one burst gives, metres per second; 0 (its first level): no bursts.")]
        [SerializeField] private UpgradeDefinition _burstUpgrade;
        [Tooltip("How many bursts a full jetpack holds at each level of the upgrade; the first is for no jetpack.")]
        [SerializeField] private int[] _jumpsPerLevel = { 0, 3, 6, 10, 10 };
        [Tooltip("How long the fuel of one burst takes to come back near the shop, seconds.")]
        [SerializeField, Min(0.01f)] private float _refillSecondsPerJump = 0.2f;
        [Tooltip("Below this share of the fuel the HUD's line turns to the low colour and pulses.")]
        [SerializeField, Range(0f, 1f)] private float _lowShare = 0.3f;
        [Tooltip("How long a burst pushes, seconds.")]
        [SerializeField, Min(0.02f)] private float _burstSeconds = 0.3f;
        [Tooltip("The least time from one burst to the next, seconds.")]
        [SerializeField, Min(0f)] private float _burstGapSeconds = 0.5f;
        [Tooltip("Bursts one after another add up to at most this many times the speed of one.")]
        [SerializeField, Min(1f)] private float _mostSpeedShare = 1.5f;

        public UpgradeDefinition BurstUpgrade => _burstUpgrade;
        public float RefillSecondsPerJump => _refillSecondsPerJump;
        public float LowShare => _lowShare;
        public float BurstSeconds => _burstSeconds;
        public float BurstGapSeconds => _burstGapSeconds;
        public float MostSpeedShare => _mostSpeedShare;

        public int Jumps(int level) =>
            _jumpsPerLevel.Length == 0 ? 0 : _jumpsPerLevel[Mathf.Clamp(level, 0, _jumpsPerLevel.Length - 1)];
    }
}
