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

        [Tooltip("How long the right hand takes to clench into a fist or open again, seconds.")]
        [SerializeField, Min(0f)] private float _fistBlendSeconds = 0.12f;

        public float FistBlendSeconds => _fistBlendSeconds;
        public float FlyDelaySeconds => _flyDelaySeconds;
        public float FlyBlendInSeconds => _flyBlendInSeconds;
        public float FlyBlendOutSeconds => _flyBlendOutSeconds;
    }
}
