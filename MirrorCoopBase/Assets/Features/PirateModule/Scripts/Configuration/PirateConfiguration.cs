using System.Collections.Generic;
using Features.HandWeaponModule.Scripts;
using Mirror;
using UnityEngine;

namespace Features.PirateModule.Configuration {
    // The lobby pirates: their prefab, how many the server spawns on the pirate island, the colour of their body and
    // the numbers of their brain (walking on an island, resting, flying to the next one) and of their weapons.
    [CreateAssetMenu(fileName = nameof(PirateConfiguration) + "_Default", menuName = "Configurations/Pirate/" + nameof(PirateConfiguration))]
    public sealed class PirateConfiguration : ScriptableObject {
        [Tooltip("The pirate's body: the player's body, movement, ragdoll and animator without the human player's parts.")]
        [SerializeField] private NetworkIdentity _prefab;
        [Tooltip("Pirates the server spawns on the island, each at its own walk point; at most as many as the island has points.")]
        [SerializeField, Min(0)] private int _count = 3;
        [Tooltip("The colour of the pirate's body, so it does not look like a player.")]
        [SerializeField] private Color _bodyColor = new Color(0.55f, 0.12f, 0.1f);

        [Header("Health")]
        [Tooltip("A pirate's health when it appears.")]
        [SerializeField, Min(1f)] private float _health = 100f;
        [Tooltip("What an explosion does to a pirate at full strength (a player's weapons do their WeaponDefinition damage).")]
        [SerializeField, Min(0f)] private float _explosionDamage = 60f;
        [Tooltip("The wave speed at the pirate, m/s, from which an explosion does its full damage; a slower wave (farther, "
            + "smaller) does less in proportion. The presets' centre speeds: small 15, medium 22, large 32.")]
        [SerializeField, Min(0f)] private float _explosionFullDamageSpeed = 20f;

        [Header("Death")]
        [Tooltip("A dead pirate lies limp this long before it is removed, seconds.")]
        [SerializeField, Min(0f)] private float _corpseSeconds = 10f;
        [Tooltip("A new pirate appears this long after a dead one was removed, seconds, at a free walk point nobody sees.")]
        [SerializeField, Min(0f)] private float _respawnSeconds = 30f;

        [Header("Weapons")]
        [Tooltip("Hand weapons a pirate may get, one at random for each new pirate (lobby items players can hold too).")]
        [SerializeField] private HandWeaponDefinition[] _weapons = System.Array.Empty<HandWeaponDefinition>();
        [Tooltip("A pirate shoots at the player it watches only this close, meters.")]
        [SerializeField, Min(0f)] private float _shootRange = 30f;
        [Tooltip("The shortest pause after a shot before the next one, seconds; 0 fires on the weapon's cooldown.")]
        [SerializeField, Min(0f)] private float _shotPauseMinSeconds = 0f;
        [Tooltip("The longest pause after a shot before the next one, seconds.")]
        [SerializeField, Min(0f)] private float _shotPauseMaxSeconds = 0f;
        [Tooltip("A shot goes off the line to the player's chest by up to this angle, degrees, so not every shot lands.")]
        [SerializeField, Range(0f, 30f)] private float _aimSpreadDegrees = 4f;

        [Header("Brain")]
        [Tooltip("How often the pirate's behaviour tree thinks, times a second (0 = every frame).")]
        [SerializeField, Min(0f)] private float _thinksPerSecond = 10f;
        [Tooltip("Walking pace: the share of the player's walk speed (0..1). The walk animation follows the same share, "
            + "like a player's stick: below 1 the pirate walks slower and its legs play the slower walk of the blend.")]
        [SerializeField, Range(0.1f, 1f)] private float _walkSpeedShare = 1f;
        [Tooltip("A walk point counts as reached this close, meters (flat distance).")]
        [SerializeField, Min(0.1f)] private float _arriveDistance = 0.8f;
        [Tooltip("A walk that has not reached its point by then gives up, seconds (something is in the way).")]
        [SerializeField, Min(1f)] private float _walkGiveUpSeconds = 15f;
        [Tooltip("Shortest rest at a point, seconds.")]
        [SerializeField, Min(0f)] private float _restMinSeconds = 2f;
        [Tooltip("Longest rest at a point, seconds.")]
        [SerializeField, Min(0f)] private float _restMaxSeconds = 5f;
        [Tooltip("On the way back, a pirate rises this far above the island's top rock before it goes over it, meters.")]
        [SerializeField, Min(0f)] private float _returnClearance = 1f;
        [Tooltip("A living player closer than this, meters, makes the pirate stop and look at them.")]
        [SerializeField, Min(0f)] private float _watchDistance = 50f;
        [Tooltip("Patrol: the shortest time a pirate stays on an island before it flies on, seconds.")]
        [SerializeField, Min(0f)] private float _stayMinSeconds = 10f;
        [Tooltip("Patrol: the longest time a pirate stays on an island before it flies on, seconds.")]
        [SerializeField, Min(0f)] private float _stayMaxSeconds = 20f;
        [Tooltip("Flight speed: the player's overboard push (acceleration and top speed) times this.")]
        [SerializeField, Min(0f)] private float _flightSpeedScale = 2f;
        [Tooltip("A pirate blown off the island drifts back toward this height above its nearest walk point, meters.")]
        [SerializeField, Min(0f)] private float _returnHeight = 2f;

        public NetworkIdentity Prefab => _prefab;
        public int Count => _count;
        public Color BodyColor => _bodyColor;
        public float Health => _health;
        public float ExplosionDamage => _explosionDamage;
        public float ExplosionFullDamageSpeed => _explosionFullDamageSpeed;
        public float CorpseSeconds => _corpseSeconds;
        public float RespawnSeconds => _respawnSeconds;
        public IReadOnlyList<HandWeaponDefinition> Weapons => _weapons;
        public float ShootRange => _shootRange;
        public float ShotPauseMinSeconds => _shotPauseMinSeconds;
        public float ShotPauseMaxSeconds => Mathf.Max(_shotPauseMinSeconds, _shotPauseMaxSeconds);
        public float AimSpreadDegrees => _aimSpreadDegrees;
        public float ThinksPerSecond => _thinksPerSecond;
        public float WalkSpeedShare => _walkSpeedShare;
        public float ArriveDistance => _arriveDistance;
        public float WalkGiveUpSeconds => _walkGiveUpSeconds;
        public float RestMinSeconds => _restMinSeconds;
        public float RestMaxSeconds => Mathf.Max(_restMinSeconds, _restMaxSeconds);
        public float ReturnHeight => _returnHeight;
        public float WatchDistance => _watchDistance;
        public float StayMinSeconds => _stayMinSeconds;
        public float StayMaxSeconds => Mathf.Max(_stayMinSeconds, _stayMaxSeconds);
        public float FlightSpeedScale => _flightSpeedScale;
        public float ReturnClearance => _returnClearance;
    }
}
