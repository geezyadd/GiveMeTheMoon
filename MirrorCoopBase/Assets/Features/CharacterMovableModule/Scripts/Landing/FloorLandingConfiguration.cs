using UnityEngine;

namespace Features.CharacterMovableModule.Scripts.Landing {
    // How a body comes down on a floor after a flight.
    [CreateAssetMenu(
        fileName = nameof(FloorLandingConfiguration) + "_Default",
        menuName = "Configurations/CharacterMovableModule/" + nameof(FloorLandingConfiguration))]
    public sealed class FloorLandingConfiguration : ScriptableObject {
        [Header("The floor ahead")]
        [Tooltip("The body turns feet down, or starts its somersault, this long before it would touch the floor, seconds.")]
        [SerializeField, Min(0.05f)] private float _approachSeconds = 0.5f;
        [Tooltip("What can be a floor; not the players' own bodies.")]
        [SerializeField] private LayerMask _floorMask = ~0;
        [Tooltip("The steepest floor to land on, degrees.")]
        [SerializeField, Range(0f, 89f)] private float _maxSlopeDegrees = 45f;
        [Tooltip("How high the hips are over the floor on foot, metres.")]
        [SerializeField, Min(0f)] private float _standHeight = 1.25f;
        [Tooltip("How much higher than that still counts as touching down, metres.")]
        [SerializeField, Min(0f)] private float _standHeightMargin = 0.35f;
        [Tooltip("A body off the ground for less than this, seconds, only hopped: no landing.")]
        [SerializeField, Min(0f)] private float _minFlightSeconds = 0.3f;

        [Header("The brake before it")]
        [Tooltip("How fast a body landing without a somersault touches the floor at most, metres per second.")]
        [SerializeField, Min(0f)] private float _touchSpeed = 8f;
        [Tooltip("How hard it brakes to that speed on the way, metres per second squared.")]
        [SerializeField, Min(0f)] private float _braking = 70f;
        [Tooltip("The hardest brake when the floor comes too late for that, metres per second squared.")]
        [SerializeField, Min(0f)] private float _maxBraking = 200f;

        [Header("The pose")]
        [Tooltip("How fast the body turns feet down: the time constant, seconds.")]
        [SerializeField, Min(0.01f)] private float _turnSeconds = 0.07f;
        [Tooltip("How long a landing on the feet lasts, seconds.")]
        [SerializeField, Min(0f)] private float _landSeconds = 0.35f;

        [Tooltip("The landing animation starts this long before the touchdown, seconds, so the knees give in right on it.")]
        [SerializeField, Min(0f)] private float _settleLeadSeconds = 0.2f;

        [Header("The somersault")]
        [Tooltip("Flying at least this fast, metres per second, the body goes over in a somersault before it lands; slower, it only turns feet down.")]
        [SerializeField, Min(0f)] private float _flipMinSpeed = 7f;
        [Tooltip("The shortest somersault, seconds.")]
        [SerializeField, Min(0.1f)] private float _flipMinSeconds = 0.5f;
        [Tooltip("The longest somersault, seconds.")]
        [SerializeField, Min(0.1f)] private float _flipMaxSeconds = 0.85f;
        [Tooltip("How fast it may come down, metres per second.")]
        [SerializeField, Min(0f)] private float _flipMaxFallSpeed = 25f;
        [Tooltip("How hard it brakes along the floor, over it and after the landing, down to the slide speed, metres per second squared.")]
        [SerializeField, Min(0f)] private float _flipBraking = 30f;

        [Header("The slide after the landing")]
        [Tooltip("The fastest the landed body slides on, metres per second; from there the catch slide stops it.")]
        [SerializeField, Min(0f)] private float _slideSpeed = 11f;
        [Tooltip("How long the landing after a somersault lasts, seconds.")]
        [SerializeField, Min(0f)] private float _flipLandSeconds = 0.5f;

        public float ApproachSeconds => _approachSeconds;
        public LayerMask FloorMask => _floorMask;
        public float MaxSlopeDegrees => _maxSlopeDegrees;
        public float StandHeight => _standHeight;
        public float StandHeightMargin => _standHeightMargin;
        public float MinFlightSeconds => _minFlightSeconds;
        public float TouchSpeed => _touchSpeed;
        public float Braking => _braking;
        public float MaxBraking => _maxBraking;
        public float TurnSeconds => _turnSeconds;
        public float LandSeconds => _landSeconds;
        public float SettleLeadSeconds => _settleLeadSeconds;
        public float FlipMinSpeed => _flipMinSpeed;
        public float FlipMinSeconds => _flipMinSeconds;
        public float FlipMaxSeconds => _flipMaxSeconds;
        public float FlipMaxFallSpeed => _flipMaxFallSpeed;
        public float FlipBraking => _flipBraking;
        public float SlideSpeed => _slideSpeed;
        public float FlipLandSeconds => _flipLandSeconds;
    }
}
