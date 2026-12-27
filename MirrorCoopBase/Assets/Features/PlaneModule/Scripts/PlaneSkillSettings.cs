using System;
using Features.UpgradeModule;
using UnityEngine;

namespace Features.PlaneModule {
    // The plane as a skill: its tile on the HUD, how long a ride and a boost last and how long the next ride has to wait.
    [Serializable]
    public sealed class PlaneSkillSettings {
        [Tooltip("The HUD tile's white icon.")]
        [SerializeField] private Sprite _icon;
        [SerializeField] private Color _accent = Color.white;
        [Tooltip("The upgrade whose value is how long the player flies, seconds, from the moment they sit in the cabin; 0: they have not bought the plane.")]
        [SerializeField] private UpgradeDefinition _timeUpgrade;
        [Tooltip("After the ride, however it ended, the plane cannot be called for this long, seconds.")]
        [SerializeField, Min(0f)] private float _cooldownSeconds = 30f;
        [Header("Boost")]
        [Tooltip("The upgrade whose value is how long a full boost lasts, seconds; 0: there is none.")]
        [SerializeField] private UpgradeDefinition _boostUpgrade;
        [Tooltip("How many seconds of the boost come back every second it is not held.")]
        [SerializeField, Min(0f)] private float _boostBackPerSecond = 0.35f;
        [Tooltip("It begins to come back this long after it was let go, seconds.")]
        [SerializeField, Min(0f)] private float _boostBackAfterSeconds = 0.6f;

        public Sprite Icon => _icon;
        public Color Accent => _accent;
        public UpgradeDefinition TimeUpgrade => _timeUpgrade;
        public float CooldownSeconds => _cooldownSeconds;
        public UpgradeDefinition BoostUpgrade => _boostUpgrade;
        public float BoostBackPerSecond => _boostBackPerSecond;
        public float BoostBackAfterSeconds => _boostBackAfterSeconds;
    }
}
