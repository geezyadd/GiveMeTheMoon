using Features.TentacleModule.Scripts.View;
using UnityEngine;

namespace Features.TentacleModule.Scripts.Configuration {
    // The tentacles' looks (prefab variants of the one base) and the tentacle cards' numbers: where the anchor grabs,
    // how it holds the ship, where the grabber comes out beside it, how hard they are to kill.
    [CreateAssetMenu(fileName = nameof(TentacleConfiguration) + "_Default", menuName = "Configurations/Tentacle/" + nameof(TentacleConfiguration))]
    public sealed class TentacleConfiguration : ScriptableObject {
        [Header("Look (PLACEHOLDER art, see GameResources/Placeholder/README.md)")]
        [Tooltip("The anchor: holds the ship's bow (Tentacle_Anchor, a variant of Tentacle_Base).")]
        [SerializeField] private TentacleAnchorGrip _anchorPrefab;
        [Tooltip("The grabber: catches a player (Tentacle_Grabber, a variant of Tentacle_Base).")]
        [SerializeField] private TentacleGrabberHand _grabberPrefab;
        [Tooltip("Seconds the tentacle takes to reach the hull and grab it.")]
        [SerializeField, Min(0.05f)] private float _grabSeconds = 0.4f;
        [Tooltip("Seconds from the spawn before the ship is held: the tentacle grows and closes on the hull first (the body's reach delay plus the grab seconds and a little), so the ship stops when it is grabbed, not before.")]
        [SerializeField, Min(0f)] private float _holdDelaySeconds = 0.6f;
        [Tooltip("Seconds the tentacle takes to let go and sink away after it dies.")]
        [SerializeField, Min(0f)] private float _goneSeconds = 1.5f;

        [Header("Where it grabs")]
        [Tooltip("The grab point (the bow, middle of the hull's front) stands this far above the deck edge, metres.")]
        [SerializeField] private float _grabHeightMeters = 0.2f;
        [Tooltip("The tentacle comes out of the void this far ahead of the bow where the ship will stop, metres. Its root stays there in the world.")]
        [SerializeField, Min(0f)] private float _rootOutMeters = 5f;
        [Tooltip("... and this far below the grab point, metres.")]
        [SerializeField, Min(0f)] private float _rootDownMeters = 5f;

        [Header("Grabber (takes a player off the ship)")]
        [Tooltip("The grabber's root stands this far out past the hull's side nearest the player, metres. It is fixed in the world: it snatches the player and keeps them there while the ship flies on.")]
        [SerializeField] private float _grabberRootOutMeters = 0.5f;
        [Tooltip("... and this far below the deck, metres.")]
        [SerializeField, Min(0f)] private float _grabberRootDownMeters = 5f;
        [Tooltip("The director picks the grabber only with at least this many players aboard: someone has to be left to knock it off (alone, nobody could). The debug window's Start ignores it.")]
        [SerializeField, Min(1)] private int _grabberMinPlayersAboard = 2;
        [Tooltip("The root is put this many seconds of the ship's cruise ahead of where the player is now, so the player rides into its reach while it comes out.")]
        [SerializeField, Min(0f)] private float _grabberLeadSeconds = 0.8f;

        [Header("Hold and drag")]
        [Tooltip("The ship's own speed brakes to 0 this fast when grabbed, m/s².")]
        [SerializeField, Min(0.1f)] private float _brakeAcceleration = 30f;
        [Tooltip("The tentacle drags the ship back at least this fast, m/s. 0: it only holds the ship still.")]
        [SerializeField, Min(0f)] private float _dragSpeed;
        [Tooltip("Seconds between jerks (min, max).")]
        [SerializeField] private Vector2 _jerkIntervalSeconds = new(3f, 5f);
        [Tooltip("A jerk throws the ship back this fast, m/s. 0: no jerks.")]
        [SerializeField, Min(0f)] private float _jerkSpeed;
        [Tooltip("A jerk's push fades over this many seconds.")]
        [SerializeField, Min(0.05f)] private float _jerkFadeSeconds = 0.8f;
        [Tooltip("The jerk's acceleration limit, m/s² (what the deck feels).")]
        [SerializeField, Min(0.1f)] private float _jerkMaxAcceleration = 20f;
        [Tooltip("How hard a jerk shakes the ship (as a rock hit's strength).")]
        [SerializeField, Min(0f)] private float _jerkShakeStrength = 0.3f;

        [Header("Health")]
        [SerializeField, Min(1f)] private float _health = 100f;
        [Tooltip("Damage of one slap.")]
        [SerializeField, Min(0f)] private float _slapDamage = 20f;
        [Tooltip("An explosion's damage per m/s of its wave's speed where it reaches the tentacle (Small 15, Medium 22, Large 32 m/s at the centre, less farther out).")]
        [SerializeField, Min(0f)] private float _explosionDamagePerSpeed = 8f;

        public TentacleAnchorGrip AnchorPrefab => _anchorPrefab;
        public TentacleGrabberHand GrabberPrefab => _grabberPrefab;
        public float GrabSeconds => _grabSeconds;
        public float HoldDelaySeconds => _holdDelaySeconds;
        public float GoneSeconds => _goneSeconds;
        public float GrabHeightMeters => _grabHeightMeters;
        public float RootOutMeters => _rootOutMeters;
        public float RootDownMeters => _rootDownMeters;
        public float GrabberRootOutMeters => _grabberRootOutMeters;
        public float GrabberRootDownMeters => _grabberRootDownMeters;
        public float GrabberLeadSeconds => _grabberLeadSeconds;
        public int GrabberMinPlayersAboard => _grabberMinPlayersAboard;
        public float BrakeAcceleration => _brakeAcceleration;
        public float DragSpeed => _dragSpeed;
        public float MinJerkIntervalSeconds => Mathf.Min(_jerkIntervalSeconds.x, _jerkIntervalSeconds.y);
        public float MaxJerkIntervalSeconds => Mathf.Max(_jerkIntervalSeconds.x, _jerkIntervalSeconds.y);
        public float JerkSpeed => _jerkSpeed;
        public float JerkFadeSeconds => _jerkFadeSeconds;
        public float JerkMaxAcceleration => _jerkMaxAcceleration;
        public float JerkShakeStrength => _jerkShakeStrength;
        public float Health => _health;
        public float SlapDamage => _slapDamage;
        public float ExplosionDamage(float waveSpeed) => waveSpeed * _explosionDamagePerSpeed;
    }
}
