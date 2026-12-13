using Mirror;
using UnityEngine;

namespace Features.WatcherModule.Configuration {
    // The director's parcel thieves: the watcher prefab, how many come, their health, flight, the hull edges they gnaw,
    // the parcel they steal and the slap that knocks them off. The card's weight and its boost while a parcel is on
    // board are the director's (DirectorConfiguration, card "ship_watcher_thieves").
    [CreateAssetMenu(fileName = nameof(WatcherConfiguration) + "_Default", menuName = "Configurations/Watcher/" + nameof(WatcherConfiguration))]
    public sealed class WatcherConfiguration : ScriptableObject {
        [Tooltip("The watcher's networked prefab (WatcherModule/GameResources/Prefabs/Watcher).")]
        [SerializeField] private NetworkIdentity _prefab;

        [Header("Swarm")]
        [Tooltip("The fewest watchers in a swarm.")]
        [SerializeField, Min(1)] private int _swarmSizeMin = 3;
        [Tooltip("The most watchers in a swarm.")]
        [SerializeField, Min(1)] private int _swarmSizeMax = 5;
        [Tooltip("How far from the ship's middle they appear, meters (ship space, out of the haze's near part).")]
        [SerializeField, Min(5f)] private float _spawnDistance = 45f;
        [Tooltip("How far above the deck they appear, meters.")]
        [SerializeField] private float _spawnHeight = 6f;
        [Tooltip("They appear on an arc this wide around the ship's bow, degrees (360: from anywhere).")]
        [SerializeField, Range(0f, 360f)] private float _spawnArcDegrees = 200f;
        [Tooltip("A watcher that is still around this long after it appeared gives up and flies away, seconds.")]
        [SerializeField, Min(5f)] private float _giveUpSeconds = 100f;

        [Header("Health")]
        [Tooltip("A watcher's health: a pistol shot does 12, a heavy turret gun 8, a slap the slap damage below.")]
        [SerializeField, Min(1f)] private float _health = 48f;
        [Tooltip("What one slap does.")]
        [SerializeField, Min(0f)] private float _slapDamage = 15f;
        [Tooltip("A dead watcher plays its death and sinks this long before it is removed, seconds.")]
        [SerializeField, Min(0f)] private float _deathSeconds = 2.5f;
        [Tooltip("How fast a dead watcher sinks, m/s.")]
        [SerializeField, Min(0f)] private float _deathSinkSpeed = 1.5f;

        [Header("Flight")]
        [Tooltip("Top speed on the way to the ship and around it, m/s (ship space: on top of the ship's own speed).")]
        [SerializeField, Min(0.5f)] private float _flySpeed = 12f;
        [Tooltip("Top speed with a parcel in its claws, m/s.")]
        [SerializeField, Min(0.5f)] private float _carrySpeed = 6f;
        [Tooltip("How fast the speed changes, m/s².")]
        [SerializeField, Min(0.5f)] private float _acceleration = 14f;
        [Tooltip("How fast the course turns, degrees a second: no snapping, it curves into a new course.")]
        [SerializeField, Min(10f)] private float _turnRateDegrees = 200f;
        [Tooltip("It slows down this far from where it stops, meters.")]
        [SerializeField, Min(0.1f)] private float _slowDownDistance = 4f;
        [Tooltip("A point counts as reached this close, meters.")]
        [SerializeField, Min(0.05f)] private float _arriveDistance = 0.4f;
        [Tooltip("The weave: how far the course swings to the side, as a share of the way ahead (0 = straight).")]
        [SerializeField, Range(0f, 1f)] private float _weaveShare = 0.35f;
        [Tooltip("The weave's beat, swings a second.")]
        [SerializeField, Min(0f)] private float _weaveFrequency = 0.45f;
        [Tooltip("The weave fades out over this last stretch before a stop, meters, so it never weaves into the hull.")]
        [SerializeField, Min(0.1f)] private float _weaveFadeDistance = 8f;
        [Tooltip("How quickly the body turns to its course (or to the hull it gnaws), 1/s: higher is snappier.")]
        [SerializeField, Min(0.1f)] private float _faceSharpness = 5f;
        [Tooltip("Bank into turns: degrees of roll per degree the body still has to turn.")]
        [SerializeField, Min(0f)] private float _bankPerDegree = 0.4f;
        [Tooltip("The most it banks, degrees.")]
        [SerializeField, Range(0f, 80f)] private float _maxBankDegrees = 35f;
        [Tooltip("The most it pitches up or down along a climbing or diving course, degrees.")]
        [SerializeField, Range(0f, 80f)] private float _maxPitchDegrees = 30f;

        [Header("Hull")]
        [Tooltip("It keeps this far off the hull's box while it flies around it, meters.")]
        [SerializeField, Min(0.2f)] private float _hullMargin = 1.2f;
        [Tooltip("To cross the ship it climbs this far above the deck first, meters (over the helm and the modules).")]
        [SerializeField, Min(0.5f)] private float _overTopClearance = 4f;
        [Tooltip("A gnawing watcher hangs this far out of the hull's side, meters.")]
        [SerializeField, Min(0.3f)] private float _gnawStandOff = 0.45f;
        [Tooltip("A gnawing watcher's middle hangs this far above the deck's surface, meters: beside the rim at a standing player's chest, where an ordinary slap reaches it (the slap reaches 1.3 m from the head).")]
        [SerializeField] private float _gnawHeightAboveDeck = 1.1f;

        [Header("Bites")]
        [Tooltip("One bite every this many seconds while it gnaws.")]
        [SerializeField, Min(0.2f)] private float _biteSeconds = 2.5f;
        [Tooltip("Hull HP one bite takes (ShipDamageCause.Gnaw).")]
        [SerializeField, Min(0f)] private float _biteHullDamage = 0.15f;
        [Tooltip("A bite's impact strength (0..1) for the ship's damage rule: a chance to break the module beside it or open a breach.")]
        [SerializeField, Range(0f, 1f)] private float _biteImpactStrength = 0.01f;

        [Header("Parcel")]
        [Tooltip("No watcher goes for the parcel earlier than this after the swarm appeared, seconds.")]
        [SerializeField, Min(0f)] private float _stealDelaySeconds = 20f;
        [Tooltip("It hovers this far above the parcel to grab it, meters.")]
        [SerializeField, Min(0.2f)] private float _parcelHover = 0.9f;
        [Tooltip("It grabs the parcel this close to the hover point, meters.")]
        [SerializeField, Min(0.1f)] private float _grabDistance = 0.6f;
        [Tooltip("Over the parcel it gnaws at it this long before it lifts it, seconds: the crew's moment to slap it off.")]
        [SerializeField, Min(0f)] private float _grabHoldSeconds = 1.5f;
        [Tooltip("A parcel counts as on the deck up to this high above its surface, meters.")]
        [SerializeField, Min(0.5f)] private float _parcelMaxHeightAboveDeck = 2.5f;
        [Tooltip("A thief lets the parcel go this far from the ship's middle and is gone, meters: the parcel drifts there and is lost.")]
        [SerializeField, Min(10f)] private float _escapeDistance = 120f;
        [Tooltip("A thief climbs this far above the deck on its way out, meters.")]
        [SerializeField, Min(0f)] private float _escapeClimb = 10f;

        [Header("Slap")]
        [Tooltip("A slap throws it off at this speed, m/s, away from the ship.")]
        [SerializeField, Min(0f)] private float _knockbackSpeed = 14f;
        [Tooltip("Stunned this long after a slap, seconds; then it flies back.")]
        [SerializeField, Min(0f)] private float _stunSeconds = 2.2f;
        [Tooltip("How fast a stunned watcher's throw slows down, 1/s.")]
        [SerializeField, Min(0f)] private float _stunDrag = 2f;

        [Header("Brain and look")]
        [Tooltip("How often a watcher's behaviour tree thinks, times a second (0 = every frame). Its flight is smooth every frame.")]
        [SerializeField, Min(0f)] private float _thinksPerSecond = 10f;
        [Tooltip("Below this speed it plays idle, m/s.")]
        [SerializeField, Min(0f)] private float _walkClipSpeed = 1f;
        [Tooltip("From this speed it plays run, between the two walk, m/s.")]
        [SerializeField, Min(0f)] private float _runClipSpeed = 7f;
        [Tooltip("The cross-fade between clips, seconds.")]
        [SerializeField, Min(0f)] private float _crossFadeSeconds = 0.2f;
        [Tooltip("The tail's spring: how hard its tip is pulled back to its rest place on the body, 1/s².")]
        [SerializeField, Min(0f)] private float _tailStiffness = 60f;
        [Tooltip("The tail's spring damping, 1/s: lower swings longer.")]
        [SerializeField, Min(0f)] private float _tailDamping = 7f;
        [Tooltip("The tail's tip trails its rest place by at most this, meters.")]
        [SerializeField, Min(0f)] private float _tailMaxLag = 0.45f;

        public NetworkIdentity Prefab => _prefab;
        public int SwarmSizeMin => _swarmSizeMin;
        public int SwarmSizeMax => _swarmSizeMax;
        public float SpawnDistance => _spawnDistance;
        public float SpawnHeight => _spawnHeight;
        public float SpawnArcDegrees => _spawnArcDegrees;
        public float GiveUpSeconds => _giveUpSeconds;
        public float Health => _health;
        public float SlapDamage => _slapDamage;
        public float DeathSeconds => _deathSeconds;
        public float DeathSinkSpeed => _deathSinkSpeed;
        public float FlySpeed => _flySpeed;
        public float CarrySpeed => _carrySpeed;
        public float Acceleration => _acceleration;
        public float TurnRateDegrees => _turnRateDegrees;
        public float SlowDownDistance => _slowDownDistance;
        public float ArriveDistance => _arriveDistance;
        public float WeaveShare => _weaveShare;
        public float WeaveFrequency => _weaveFrequency;
        public float WeaveFadeDistance => _weaveFadeDistance;
        public float FaceSharpness => _faceSharpness;
        public float BankPerDegree => _bankPerDegree;
        public float MaxBankDegrees => _maxBankDegrees;
        public float MaxPitchDegrees => _maxPitchDegrees;
        public float HullMargin => _hullMargin;
        public float OverTopClearance => _overTopClearance;
        public float GnawStandOff => _gnawStandOff;
        public float GnawHeightAboveDeck => _gnawHeightAboveDeck;
        public float BiteSeconds => _biteSeconds;
        public float BiteHullDamage => _biteHullDamage;
        public float BiteImpactStrength => _biteImpactStrength;
        public float StealDelaySeconds => _stealDelaySeconds;
        public float ParcelHover => _parcelHover;
        public float GrabDistance => _grabDistance;
        public float GrabHoldSeconds => _grabHoldSeconds;
        public float ParcelMaxHeightAboveDeck => _parcelMaxHeightAboveDeck;
        public float EscapeDistance => _escapeDistance;
        public float EscapeClimb => _escapeClimb;
        public float KnockbackSpeed => _knockbackSpeed;
        public float StunSeconds => _stunSeconds;
        public float StunDrag => _stunDrag;
        public float ThinksPerSecond => _thinksPerSecond;
        public float WalkClipSpeed => _walkClipSpeed;
        public float RunClipSpeed => _runClipSpeed;
        public float CrossFadeSeconds => _crossFadeSeconds;
        public float TailStiffness => _tailStiffness;
        public float TailDamping => _tailDamping;
        public float TailMaxLag => _tailMaxLag;
    }
}
