using Features.UpgradeModule;
using FMODUnity;
using UnityEngine;

namespace Features.OxygenModule.Scripts {
    // The air a player carries off the platforms: how long a full tank lasts, how fast a platform refills it and how
    // long a player with no air left holds on.
    [CreateAssetMenu(menuName = "Configurations/Oxygen/OxygenConfiguration", fileName = "OxygenConfiguration")]
    public sealed class OxygenConfiguration : ScriptableObject {
        [Tooltip("The upgrade whose value is how long a full tank lasts off the platforms, seconds.")]
        [SerializeField] private UpgradeDefinition _tankUpgrade;
        [Tooltip("Off: the air is never spent, off a platform too (the tank stays full, no suffocation).")]
        [SerializeField] private bool _spendsAir;
        [Tooltip("How long a platform takes to refill an empty tank, seconds.")]
        [SerializeField, Min(0.1f)] private float _refillSeconds = 3f;
        [Tooltip("A player with an empty tank holds on this long, whatever their health, then faints, seconds.")]
        [SerializeField, Min(0f)] private float _graceSeconds = 3f;
        [Tooltip("The same with no crewmate to help: they do not faint, they die, so there is more time to reach the air, seconds.")]
        [SerializeField, Min(0f)] private float _aloneGraceSeconds = 6f;
        [Tooltip("The share of a full tank below which the air is running out: the HUD turns red, the view's edges go dark and the heart beats.")]
        [SerializeField, Range(0f, 1f)] private float _lowShare = 0.3f;

        [Tooltip("The air for the first flight, from the start of a run to the shop, seconds; then the tank is the upgrade's.")]
        [SerializeField, Min(1f)] private float _firstFlightSeconds = 150f;
        [Header("Fainting and a crewmate's help")]
        [Tooltip("With a crewmate to help, a player the lack of air would kill lies unconscious this long first, seconds. 0: they die at once.")]
        [SerializeField, Min(0f)] private float _faintSeconds = 15f;
        [Tooltip("How long a crewmate holds the button to share air, seconds.")]
        [SerializeField, Min(0.1f)] private float _shareHoldSeconds = 1.2f;
        [Tooltip("How much of their air the helper gives away.")]
        [SerializeField, Range(0.05f, 0.95f)] private float _sharedAirShare = 0.5f;
        [Header("What the local player sees and hears as the air runs out")]
        [SerializeField] private AirLossView _airLossView;
        [Tooltip("How dark the edges are as soon as the air is low (Low Share); from there they close in to 1 at no air.")]
        [SerializeField, Range(0f, 1f)] private float _lowEdges = 0.35f;
        [Tooltip("How far the whole view fades before the death; dead is 1, black.")]
        [SerializeField, Range(0f, 1f)] private float _mostBlackoutAlive = 0.35f;
        [Tooltip("How dark the whole view is as the player faints; black is 1.")]
        [SerializeField, Range(0f, 1f)] private float _faintBlackoutStart = 0.35f;
        [Tooltip("How dark it is by the end of the faint.")]
        [SerializeField, Range(0f, 1f)] private float _faintBlackoutEnd = 0.85f;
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
        public float LowEdges => _lowEdges;
        public float MostBlackoutAlive => _mostBlackoutAlive;
        public float DeathBlackoutDelay => _deathBlackoutDelay;
        public float DarkenPerSecond => _darkenPerSecond;
        public float FaintSeconds => _faintSeconds;
        public float ShareHoldSeconds => _shareHoldSeconds;
        public float SharedAirShare => _sharedAirShare;
        public float FaintBlackoutStart => _faintBlackoutStart;
        public float FaintBlackoutEnd => _faintBlackoutEnd;
        public EventReference HeartSound => _heartSound;
        public float HeartStartVolume => _heartStartVolume;
        public bool SpendsAir => _spendsAir;
        public float RefillSeconds => _refillSeconds;
        public float GraceSeconds => _graceSeconds;
        public float AloneGraceSeconds => _aloneGraceSeconds;
        public float LowShare => _lowShare;
    }
}
