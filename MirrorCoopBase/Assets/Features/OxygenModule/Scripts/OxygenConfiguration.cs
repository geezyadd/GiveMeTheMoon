using Features.UpgradeModule;
using FMODUnity;
using UnityEngine;

namespace Features.OxygenModule.Scripts {
    // The air a player carries off the platforms: how long a full tank lasts, how fast a platform refills it and how
    // hard a player with no air left is hurt.
    [CreateAssetMenu(menuName = "Configurations/Oxygen/OxygenConfiguration", fileName = "OxygenConfiguration")]
    public sealed class OxygenConfiguration : ScriptableObject {
        [Tooltip("The upgrade whose value is how long a full tank lasts off the platforms, seconds.")]
        [SerializeField] private UpgradeDefinition _tankUpgrade;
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

        [Tooltip("The air for the first flight, from the start of a run to the shop, seconds; then the tank is the upgrade's.")]
        [SerializeField, Min(1f)] private float _firstFlightSeconds = 150f;
        [Header("What the local player sees and hears as the air runs out")]
        [SerializeField] private AirLossView _airLossView;
        [Tooltip("The edges start to close in with this much air left, seconds.")]
        [SerializeField, Min(0.1f)] private float _darkenFromSeconds = 10f;
        [Tooltip("How far the whole view fades before the death; dead is 1, black.")]
        [SerializeField, Range(0f, 1f)] private float _mostBlackoutAlive = 0.35f;
        [Tooltip("The view starts to go black this long after the death, seconds: until then the limp body is seen. Black before " +
            "the player is moved back (PlayerLifeConfiguration's respawn delay).")]
        [SerializeField, Min(0f)] private float _deathBlackoutDelay = 1.3f;
        [Tooltip("How fast the view darkens and clears, shares per second.")]
        [SerializeField, Min(0.1f)] private float _darkenPerSecond = 1.2f;
        [Tooltip("The heartbeat, a looped 2D event; it starts when the edges start to close in.")]
        [SerializeField] private EventReference _heartSound;
        [Tooltip("The heartbeat's volume as it starts; it grows to 1 at no air.")]
        [SerializeField, Range(0f, 1f)] private float _heartStartVolume = 0.25f;

        public UpgradeDefinition TankUpgrade => _tankUpgrade;
        public float FirstFlightSeconds => _firstFlightSeconds;
        public AirLossView AirLossView => _airLossView;
        public float DarkenFromSeconds => _darkenFromSeconds;
        public float MostBlackoutAlive => _mostBlackoutAlive;
        public float DeathBlackoutDelay => _deathBlackoutDelay;
        public float DarkenPerSecond => _darkenPerSecond;
        public EventReference HeartSound => _heartSound;
        public float HeartStartVolume => _heartStartVolume;
        public bool SpendsAir => _spendsAir;
        public float RefillSeconds => _refillSeconds;
        public float SuffocationDamage => _suffocationDamage;
        public float SuffocationTickSeconds => _suffocationTickSeconds;
        public float LowShare => _lowShare;
    }
}
