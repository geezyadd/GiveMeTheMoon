using Features.TentacleModule.Scripts.View;
using UnityEngine;

namespace Features.TentacleModule.Scripts.Configuration {
    // The anchor tentacle card's numbers: where it grabs, how it holds and drags the ship, how hard it is to kill.
    [CreateAssetMenu(fileName = nameof(TentacleConfiguration) + "_Default", menuName = "Configurations/Tentacle/" + nameof(TentacleConfiguration))]
    public sealed class TentacleConfiguration : ScriptableObject {
        [Header("Look (PLACEHOLDER art, see GameResources/Placeholder/README.md)")]
        [SerializeField] private TentacleBody _prefab;
        [Tooltip("Seconds the tentacle takes to reach the hull and grab it.")]
        [SerializeField, Min(0.05f)] private float _grabSeconds = 0.8f;
        [Tooltip("Seconds from the spawn before the ship is held: the tentacle grows and closes on the hull first (the body's reach delay plus the grab seconds and a little), so the ship stops when it is grabbed, not before.")]
        [SerializeField, Min(0f)] private float _holdDelaySeconds = 1.3f;
        [Tooltip("Seconds the tentacle takes to let go and sink away after it dies.")]
        [SerializeField, Min(0f)] private float _goneSeconds = 1.5f;

        [Header("Where it grabs (ship space)")]
        [Tooltip("The grab point lies along the hull within this share of its half length from the middle.")]
        [SerializeField, Range(0f, 1f)] private float _lengthShare = 0.6f;
        [Tooltip("The grab point stands this far above the deck edge, metres.")]
        [SerializeField] private float _grabHeightMeters = 0.2f;
        [Tooltip("The tentacle comes out of the void this far out from the hull's side, metres.")]
        [SerializeField, Min(0f)] private float _rootOutMeters = 6f;
        [Tooltip("... and this far below the grab point, metres.")]
        [SerializeField, Min(0f)] private float _rootDownMeters = 5f;
        [Tooltip("... and this far behind it, metres.")]
        [SerializeField] private float _rootBackMeters = 2f;

        [Header("Hold and drag")]
        [Tooltip("The ship's own speed brakes to 0 this fast when grabbed, m/s².")]
        [SerializeField, Min(0.1f)] private float _brakeAcceleration = 14f;
        [Tooltip("The tentacle drags the ship back at least this fast, m/s.")]
        [SerializeField, Min(0f)] private float _dragSpeed = 2.5f;
        [Tooltip("The drag's share towards the tentacle's side (0: straight back, 1: straight sideways).")]
        [SerializeField, Range(0f, 1f)] private float _dragSideShare = 0.3f;
        [Tooltip("Seconds between jerks (min, max).")]
        [SerializeField] private Vector2 _jerkIntervalSeconds = new(3f, 5f);
        [Tooltip("A jerk throws the ship along the drag this fast, m/s.")]
        [SerializeField, Min(0f)] private float _jerkSpeed = 6f;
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

        public TentacleBody Prefab => _prefab;
        public float GrabSeconds => _grabSeconds;
        public float HoldDelaySeconds => _holdDelaySeconds;
        public float GoneSeconds => _goneSeconds;
        public float LengthShare => _lengthShare;
        public float GrabHeightMeters => _grabHeightMeters;
        public float RootOutMeters => _rootOutMeters;
        public float RootDownMeters => _rootDownMeters;
        public float RootBackMeters => _rootBackMeters;
        public float BrakeAcceleration => _brakeAcceleration;
        public float DragSpeed => _dragSpeed;
        public float DragSideShare => _dragSideShare;
        public float MinJerkIntervalSeconds => Mathf.Min(_jerkIntervalSeconds.x, _jerkIntervalSeconds.y);
        public float MaxJerkIntervalSeconds => Mathf.Max(_jerkIntervalSeconds.x, _jerkIntervalSeconds.y);
        public float JerkSpeed => _jerkSpeed;
        public float JerkFadeSeconds => _jerkFadeSeconds;
        public float JerkMaxAcceleration => _jerkMaxAcceleration;
        public float JerkShakeStrength => _jerkShakeStrength;
        public float Health => _health;
        public float SlapDamage => _slapDamage;
    }
}
