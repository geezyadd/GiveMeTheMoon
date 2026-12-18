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

        [Tooltip("How fast the walk clips play while sprinting (1 = the walk's own speed); about the sprint speed over the walk speed.")]
        [SerializeField, Min(0.1f)] private float _sprintPlaybackSpeed = 1.6f;
        [Tooltip("How long the clips' speed takes to follow a sprint start or stop, seconds (the animator's damping).")]
        [SerializeField, Min(0f)] private float _playbackSpeedDampingSeconds = 0.15f;

        public float ForwardDampingSeconds => _forwardDampingSeconds;
        public float SprintPlaybackSpeed => _sprintPlaybackSpeed;
        public float PlaybackSpeedDampingSeconds => _playbackSpeedDampingSeconds;
        public float ForwardIdleCutoff => _forwardIdleCutoff;
        [Tooltip("How long the fall layer takes to fade in once Fly turns on, seconds.")]
        [SerializeField, Min(0f)] private float _flyBlendInSeconds = 0.15f;
        [Tooltip("How long the fall layer takes to fade out once Fly turns off (back on the feet), seconds.")]
        [SerializeField, Min(0f)] private float _flyBlendOutSeconds = 0.2f;

        [Header("Long flight")]
        [Tooltip("How long the body must fly fast, with nothing to land on soon, before the flight dance starts, seconds (after Fly turned on).")]
        [SerializeField, Min(0f)] private float _longFlyDelaySeconds = 0.4f;
        [Tooltip("Slower than this, meters per second, is a drift, not a flight: no flight dance.")]
        [SerializeField, Min(0f)] private float _longFlyMinSpeed = 6f;
        [Tooltip("The flight dance stops this long before the body reaches something on its way, seconds; longer than the fade out.")]
        [SerializeField, Min(0f)] private float _longFlyLandingSeconds = 0.45f;
        [Tooltip("How wide the body's way is checked for something to land on, meters (a radius).")]
        [SerializeField, Min(0.01f)] private float _longFlyLandingRadius = 0.5f;
        [Tooltip("What the body can land on: rocks and platforms, not items or players.")]
        [SerializeField] private LayerMask _longFlyLandingMask = 321;
        [Tooltip("How long the flight dance takes to fade in, seconds.")]
        [SerializeField, Min(0f)] private float _longFlyBlendInSeconds = 0.25f;
        [Tooltip("How long the flight dance takes to fade out, seconds.")]
        [SerializeField, Min(0f)] private float _longFlyBlendOutSeconds = 0.2f;

        public float LongFlyDelaySeconds => _longFlyDelaySeconds;
        public float LongFlyMinSpeed => _longFlyMinSpeed;
        public float LongFlyLandingSeconds => _longFlyLandingSeconds;
        public float LongFlyLandingRadius => _longFlyLandingRadius;
        public LayerMask LongFlyLandingMask => _longFlyLandingMask;
        public float LongFlyBlendInSeconds => _longFlyBlendInSeconds;
        public float LongFlyBlendOutSeconds => _longFlyBlendOutSeconds;

        [Tooltip("How long the right hand takes to clench into a fist or open again, seconds.")]
        [SerializeField, Min(0f)] private float _fistBlendSeconds = 0.12f;

        public float FistBlendSeconds => _fistBlendSeconds;
        public float FlyDelaySeconds => _flyDelaySeconds;
        public float FlyBlendInSeconds => _flyBlendInSeconds;
        public float FlyBlendOutSeconds => _flyBlendOutSeconds;
    }
}
