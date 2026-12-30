using System.Collections.Generic;
using UnityEngine;

namespace Features.PlayerAnimationModule {
    // How the player's animator parameters follow the movement and the body.
    [CreateAssetMenu(
        fileName = nameof(PlayerAnimationConfiguration) + "_Default",
        menuName = "Configurations/PlayerAnimationModule/" + nameof(PlayerAnimationConfiguration))]
    public sealed class PlayerAnimationConfiguration : ScriptableObject {
        [Tooltip("How long MoveX / MoveZ take to follow the walk input, seconds (the animator's damping).")]
        [SerializeField, Min(0f)] private float _forwardDampingSeconds = 0.125f;
        [Tooltip("A walk input weaker than this shows as standing still (0..1), so the idle stays still.")]
        [SerializeField, Range(0f, 1f)] private float _forwardIdleCutoff = 0.125f;
        [Tooltip("The body must be off the ground this long before Fly turns on, seconds; a step or a bump does not count.")]
        [SerializeField, Min(0f)] private float _flyDelaySeconds = 0.2f;

        [Tooltip("How fast the clips' feet go over the ground on the hero, meters per second, as measured. After a change run Tools > Animation > Build Player Animator.")]
        [SerializeField] private StrideSpeeds _strideSpeeds = new() { Walk = 2.8f, Run = 4.7f, RunBackward = 5.65f, Sprint = 7.45f };
        [Tooltip("How long the clips' speed takes to follow a sprint start or stop, seconds (the animator's damping).")]
        [SerializeField, Min(0f)] private float _playbackSpeedDampingSeconds = 0.15f;

        [Tooltip("The steps of a body that stands and turns with the camera.")]
        [SerializeField] private TurnStepSettings _turnSteps = new() {
            StepDegrees = 22f, MaxBehindDegrees = 55f, MaxAheadDegrees = 30f, LiftMeters = 0.2f,
            SlowStepSeconds = 0.3f, FastStepSeconds = 0.18f, FastTurnDegreesPerSecond = 220f,
            RestSeconds = 0.2f, RestDegrees = 15f, AlikeDegrees = 8f
        };

        [Tooltip("How a standing body comes round after the camera (seen from outside; in first person it turns with it).")]
        [SerializeField] private BodyTurnSettings _bodyTurn = new() {
            Seconds = 0.2f, MaxDegreesPerSecond = 220f, MaxBehindDegrees = 70f, LetGoSeconds = 0.1f
        };

        [Tooltip("How the head turns to where the player looks: first on a turn, and up and down.")]
        [SerializeField] private HeadLookSettings _headLook = new() {
            MaxYaw = 45f, MaxUp = 35f, MaxDown = 40f, NeckShare = 0.4f, Seconds = 0.06f, FadeSeconds = 0.2f
        };

        public HeadLookSettings HeadLook => _headLook;
        public BodyTurnSettings BodyTurn => _bodyTurn;
        public TurnStepSettings TurnSteps => _turnSteps;
        public float ForwardDampingSeconds => _forwardDampingSeconds;
        public StrideSpeeds StrideSpeeds => _strideSpeeds;
        public float PlaybackSpeedDampingSeconds => _playbackSpeedDampingSeconds;
        public float ForwardIdleCutoff => _forwardIdleCutoff;
        [Tooltip("How long the fall layer takes to fade in once Fly turns on, seconds.")]
        [SerializeField, Min(0f)] private float _flyBlendInSeconds = 0.15f;
        [Tooltip("How long the fall layer takes to fade out once Fly turns off (back on the feet), seconds.")]
        [SerializeField, Min(0f)] private float _flyBlendOutSeconds = 0.2f;

        [Header("Long flight")]
        [Tooltip("The poses a long flight shows, a random one each flight, each turned so that its head is up: in flight the body turns its head toward where it flies. After changing the list or a turn run Tools > Animation > Build Player Animator.")]
        [SerializeField] private FlightPose[] _flightPoses = System.Array.Empty<FlightPose>();
        [Tooltip("The share of flights that show a flight pose, 0 to 1; the others keep the usual one. Every player sees the same.")]
        [SerializeField, Range(0f, 1f)] private float _flightPoseChance = 0.8f;
        [Tooltip("The flight pose starts at once when the flight still has at least this long to go, seconds; a shorter one shows the usual flight pose. A better rope flies faster, so the same time is a longer way: 0.45 s is 11 m on the first rope and 32 m on the last.")]
        [SerializeField, Min(0f)] private float _longFlyMinSeconds = 0.45f;
        [Tooltip("How long the body may take to get up to the speed below, seconds; still slower after it, it is stuck and the dance stops.")]
        [SerializeField, Min(0f)] private float _longFlyLaunchSeconds = 0.4f;
        [Tooltip("Slower than this, meters per second, is a drift, not a flight: no flight dance after the launch.")]
        [SerializeField, Min(0f)] private float _longFlyMinSpeed = 6f;
        [Tooltip("The flight dance stops this long before the body reaches the end of its flight, seconds; longer than the fade out.")]
        [SerializeField, Min(0f)] private float _longFlyLandingSeconds = 0.2f;
        [Tooltip("How long the flight dance takes to fade in, seconds.")]
        [SerializeField, Min(0f)] private float _longFlyBlendInSeconds = 0.12f;
        [Tooltip("How long the flight dance takes to fade out, seconds.")]
        [SerializeField, Min(0f)] private float _longFlyBlendOutSeconds = 0.15f;

        public LongFlightLimits LongFlyLimits =>
            new(_longFlyMinSeconds, _longFlyLandingSeconds, _longFlyMinSpeed, _longFlyLaunchSeconds);
        public IReadOnlyList<FlightPose> FlightPoses => _flightPoses;
        public float FlightPoseChance => _flightPoseChance;
        public float LongFlyMinSeconds => _longFlyMinSeconds;
        public float LongFlyBlendInSeconds => _longFlyBlendInSeconds;
        public float LongFlyBlendOutSeconds => _longFlyBlendOutSeconds;

        [Header("Going over from one pose into another")]
        [Tooltip("Into a jump start, a flight dance or a dive and out of a dive, seconds: the body goes on turning as it did and eases into the new pose.")]
        [SerializeField, Min(0f)] private float _flightSmoothSeconds = 0.4f;
        [Tooltip("The same into a landing or a somersault.")]
        [SerializeField, Min(0f)] private float _landingSmoothSeconds = 0.3f;
        [Tooltip("The same into the push off and the landing of a hop from rock to rock, seconds: it is over in half a second.")]
        [SerializeField, Min(0f)] private float _hopSmoothSeconds = 0.06f;

        public float FlightSmoothSeconds => _flightSmoothSeconds;
        public float HopSmoothSeconds => _hopSmoothSeconds;
        public float LandingSmoothSeconds => _landingSmoothSeconds;

        [Tooltip("The jumps a hop from rock to near rock shows, one after another; none: our own tuck. Each is stretched to the hop's time. After changing the list run Tools > Animation > Build Player Animator.")]
        [SerializeField] private ClipPart[] _rockHopClips = System.Array.Empty<ClipPart>();

        public IReadOnlyList<ClipPart> RockHopClips => _rockHopClips;

        [Header("Jump start (off a floor on the rope)")]
        [Tooltip("How long the jump start shows before it fades into the flight, seconds (the clip is 0.67 long).")]
        [SerializeField, Min(0f)] private float _jumpStartSeconds = 0.45f;
        [Tooltip("How long the jump start takes to fade in, seconds.")]
        [SerializeField, Min(0f)] private float _jumpStartBlendInSeconds = 0.05f;
        [Tooltip("How long the jump start takes to fade out, seconds.")]
        [SerializeField, Min(0f)] private float _jumpStartBlendOutSeconds = 0.2f;

        public float JumpStartSeconds => _jumpStartSeconds;
        public float JumpStartBlendInSeconds => _jumpStartBlendInSeconds;
        public float JumpStartBlendOutSeconds => _jumpStartBlendOutSeconds;

        [Header("Dive off a platform's edge")]
        [SerializeField] private DiveSettings _dive = new();

        public DiveSettings Dive => _dive;

        [Header("Landing on a floor after a flight")]
        [Tooltip("How long the landing or the somersault takes to fade in, seconds.")]
        [SerializeField, Min(0f)] private float _landingBlendInSeconds = 0.1f;
        [Tooltip("How long it takes to fade out into the walk, seconds.")]
        [SerializeField, Min(0f)] private float _landingBlendOutSeconds = 0.2f;

        [Tooltip("The somersaults a landing shows besides our own tuck (PlayerLandingFlip), a random one each time. After changing the list run Tools > Animation > Build Player Animator.")]
        [SerializeField] private ClipPart[] _landingFlips = System.Array.Empty<ClipPart>();
        [Tooltip("A clip from the list is shown only when the body is turned no further than this from how the clip has it in its first part, degrees.")]
        [SerializeField, Range(0f, 180f)] private float _flipJoinDegrees = 75f;
        [Tooltip("How long a somersault from the list takes to go over into the landing on the feet, seconds.")]
        [SerializeField, Min(0f)] private float _flipToLandingSeconds = 0.15f;

        [Tooltip("The slide after a very fast landing: going down onto the floor and lying in it; its last frame is held as long as the body slides. After changing it run Tools > Animation > Build Player Animator.")]
        [SerializeField] private ClipPart _slide;
        [Tooltip("Getting up out of the slide into a run.")]
        [SerializeField] private ClipPart _slideUp;
        [Tooltip("How long going over into the slide and out of it into getting up takes, seconds.")]
        [SerializeField, Min(0f)] private float _slideBlendSeconds = 0.1f;
        [Tooltip("How long getting up is shown before it fades out into the run, seconds.")]
        [SerializeField, Min(0f)] private float _slideUpSeconds = 0.4f;

        public ClipPart Slide => _slide;
        public ClipPart SlideUp => _slideUp;
        public float SlideBlendSeconds => _slideBlendSeconds;
        public float SlideUpSeconds => _slideUpSeconds;
        public IReadOnlyList<ClipPart> LandingFlips => _landingFlips;
        public float FlipJoinDegrees => _flipJoinDegrees;
        public float FlipToLandingSeconds => _flipToLandingSeconds;
        public float LandingBlendInSeconds => _landingBlendInSeconds;
        public float LandingBlendOutSeconds => _landingBlendOutSeconds;

        [Tooltip("How long the right hand takes to clench into a fist or open again, seconds.")]
        [SerializeField, Min(0f)] private float _fistBlendSeconds = 0.12f;

        public float FistBlendSeconds => _fistBlendSeconds;
        public float FlyDelaySeconds => _flyDelaySeconds;
        public float FlyBlendInSeconds => _flyBlendInSeconds;
        public float FlyBlendOutSeconds => _flyBlendOutSeconds;
    }
}
