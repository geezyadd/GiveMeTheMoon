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
        [Tooltip("Falling too fast to get down within the somersault at that limit, the body starts it only this high over its standing height, metres, and the limit is its own fall.")]
        [SerializeField, Min(1f)] private float _fastFlipStartHeight = 15f;
        [Tooltip("How hard it brakes along the floor, over it and after the landing, down to the slide speed, metres per second squared.")]
        [SerializeField, Min(0f)] private float _flipBraking = 30f;

        [Tooltip("A somersault onto a rock with less than this to go, degrees, goes over once more, if the speed below allows.")]
        [SerializeField, Range(1f, 360f)] private float _rockFlipMinDegrees = 200f;
        [Tooltip("A somersault onto a rock never takes a turn more that would make it faster than this, degrees per second.")]
        [SerializeField, Min(1f)] private float _rockFlipMaxDegreesPerSecond = 660f;

        [Header("A platform's edge")]
        [Tooltip("In a somersault the body looks this far ahead, seconds of its flight, for a floor higher than it comes in, and is lifted onto it.")]
        [SerializeField, Min(0f)] private float _edgeLookSeconds = 0.25f;
        [Tooltip("The fastest it is lifted, metres per second.")]
        [SerializeField, Min(0f)] private float _edgeMaxLiftSpeed = 10f;
        [Tooltip("A somersault that ends short of the edge is held up for this long at most, seconds.")]
        [SerializeField, Min(0f)] private float _edgeHoldSeconds = 0.3f;

        [Header("The slide after the landing")]
        [Tooltip("The fastest the landed body slides on, metres per second; from there the soft brake stops it.")]
        [SerializeField, Min(0f)] private float _slideSpeed = 11f;
        [Tooltip("Landed at least this fast along the floor, metres per second, the body slides; slower, it runs the speed out. A sprint is 8.")]
        [SerializeField, Min(0f)] private float _slideMinSpeed = 10.5f;
        [Tooltip("The body starts to lie down for the slide this long before the touchdown, seconds, once the somersault has turned it upright. 0: on the touchdown.")]
        [SerializeField, Min(0f)] private float _slideLeadSeconds = 0.16f;
        [Tooltip("How much lower than standing it comes in meanwhile, metres.")]
        [SerializeField, Min(0f)] private float _slideInDrop = 0.5f;
        [Tooltip("How fast it falls the rest of the way down onto its side, metres per second.")]
        [SerializeField, Min(0f)] private float _slideTouchFallSpeed = 3.5f;
        [Tooltip("How fast the move keys turn the slide toward where they point, degrees per second.")]
        [SerializeField, Min(0f)] private float _slideTurnPerSecond = 120f;
        [Tooltip("The sliding body gets up into a run once it is this slow, metres per second.")]
        [SerializeField, Min(0f)] private float _slideEndSpeed = 6.5f;
        [Tooltip("How hard the slide is braked at its start, metres per second squared: weak, the body glides.")]
        [SerializeField, Min(0f)] private float _slideStartBraking = 2f;
        [Tooltip("How hard it is braked at the end of the ramp, metres per second squared: strong, the slide ends at once.")]
        [SerializeField, Min(0f)] private float _slideEndBraking = 22f;
        [Tooltip("How long the brake takes to grow from the one to the other, seconds. Longer: a longer slide.")]
        [SerializeField, Min(0.01f)] private float _slideBrakeRampSeconds = 0.9f;
        [Tooltip("The shortest slide, seconds.")]
        [SerializeField, Min(0f)] private float _slideMinSeconds = 0.4f;
        [Tooltip("Slower than this along the floor, metres per second, the body has hit something: no slide on the spot, it gets up at once. Below what the slide's own brake reaches in the shortest slide.")]
        [SerializeField, Min(0f)] private float _slideLostSpeed = 5f;
        [Tooltip("How long the body gets up out of the slide at least, seconds.")]
        [SerializeField, Min(0f)] private float _getUpSeconds = 0.35f;
        [Tooltip("Slower than this along the floor, metres per second, there is nothing to run out: the body just stands.")]
        [SerializeField, Min(0f)] private float _runOutMinSpeed = 2f;
        [Tooltip("The soft brake after a landing works for this long at most, seconds.")]
        [SerializeField, Min(0f)] private float _landedBrakeMaxSeconds = 2.5f;
        [Tooltip("The player walks while the body still runs its landing out: the speed above the walk's goes this hard, metres per second squared. More: more abrupt.")]
        [SerializeField, Min(0.1f)] private float _takeOverBraking = 20f;
        [Tooltip("Off the floor for this long, seconds (a jump, an edge), the slide or the run is over.")]
        [SerializeField, Min(0f)] private float _landedAirSeconds = 0.2f;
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
        public float FastFlipStartHeight => _fastFlipStartHeight;
        public float FlipBraking => _flipBraking;
        public float RockFlipMinDegrees => _rockFlipMinDegrees;
        public float RockFlipMaxDegreesPerSecond => _rockFlipMaxDegreesPerSecond;
        public float EdgeLookSeconds => _edgeLookSeconds;
        public float EdgeMaxLiftSpeed => _edgeMaxLiftSpeed;
        public float EdgeHoldSeconds => _edgeHoldSeconds;
        public float SlideSpeed => _slideSpeed;
        public float SlideMinSpeed => _slideMinSpeed;
        public float SlideLeadSeconds => _slideLeadSeconds;
        public float SlideInDrop => _slideInDrop;
        public float SlideTouchFallSpeed => _slideTouchFallSpeed;
        public float SlideTurnPerSecond => _slideTurnPerSecond;
        public float SlideEndSpeed => _slideEndSpeed;
        public float SlideStartBraking => _slideStartBraking;
        public float SlideEndBraking => _slideEndBraking;
        public float SlideBrakeRampSeconds => _slideBrakeRampSeconds;
        public float SlideMinSeconds => _slideMinSeconds;
        public float SlideLostSpeed => _slideLostSpeed;
        public float GetUpSeconds => _getUpSeconds;
        public float RunOutMinSpeed => _runOutMinSpeed;
        public float LandedBrakeMaxSeconds => _landedBrakeMaxSeconds;
        public float TakeOverBraking => _takeOverBraking;
        public float LandedAirSeconds => _landedAirSeconds;
        public float FlipLandSeconds => _flipLandSeconds;
    }
}
