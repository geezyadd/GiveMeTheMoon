using UnityEngine;

namespace Features.PlayerAnimationModule {
    // Shows the jump start clip once, from its first frame, each time the body leaves a floor on the rope, then fades out
    // over whatever flight pose plays under it.
    public sealed class JumpStartPose {
        private readonly Animator _animator;
        private readonly AnimatorLayerFade _fade;

        private bool _wasLaunched;
        private float _secondsLeft;

        public JumpStartPose(Animator animator) {
            _animator = animator;
            _fade = new AnimatorLayerFade(animator, PlayerAnimatorParameters.JumpStartLayerName);
        }

        // True when the jump start begins now.
        public bool Step(bool isLaunched, PlayerAnimationConfiguration configuration, float deltaTime) {
            _secondsLeft = Mathf.Max(_secondsLeft - deltaTime, 0f);
            bool isStarting = isLaunched && _wasLaunched == false;
            if (isStarting) {
                _secondsLeft = configuration.JumpStartSeconds;
                int layer = _animator.GetLayerIndex(PlayerAnimatorParameters.JumpStartLayerName);
                if (layer >= 0)
                    _animator.Play(PlayerAnimatorParameters.JumpStartState, layer, 0f);
            }

            _wasLaunched = isLaunched;
            _fade.Step(_secondsLeft > 0f, configuration.JumpStartBlendInSeconds, configuration.JumpStartBlendOutSeconds, deltaTime);
            return isStarting;
        }
    }
}
