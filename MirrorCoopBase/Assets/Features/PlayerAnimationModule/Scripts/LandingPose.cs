using Features.CharacterMovableModule.Scripts.Landing;
using UnityEngine;

namespace Features.PlayerAnimationModule {
    // Shows a landing on a floor after a flight: the somersault's tuck as far as the somersault is (the body itself is
    // turned by PlayerBodyModule), then the landing clip once from its first frame, begun just before the touchdown; then fades out over the walk.
    public sealed class LandingPose {
        private readonly Animator _animator;
        private readonly AnimatorLayerFade _fade;

        private int _shownSettleCount;

        public LandingPose(Animator animator) {
            _animator = animator;
            _fade = new AnimatorLayerFade(animator, PlayerAnimatorParameters.LandingLayerName);
        }

        public void Step(FloorLanding landing, PlayerAnimationConfiguration configuration, float deltaTime) {
            if (landing.IsFlipping && landing.IsSettling == false)
                Play(PlayerAnimatorParameters.FlipState, landing.FlipShare);

            if (landing.SettleCount != _shownSettleCount) {
                _shownSettleCount = landing.SettleCount;
                Play(PlayerAnimatorParameters.LandState, 0f);
            }

            _fade.Step(landing.IsFlipping || landing.IsSettling, configuration.LandingBlendInSeconds,
                configuration.LandingBlendOutSeconds, deltaTime);
        }

        private void Play(int state, float share) {
            int layer = _animator.GetLayerIndex(PlayerAnimatorParameters.LandingLayerName);
            if (layer >= 0)
                _animator.Play(state, layer, share);
        }
    }
}
