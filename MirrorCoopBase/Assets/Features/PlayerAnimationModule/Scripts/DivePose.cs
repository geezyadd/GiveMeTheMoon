using Features.CharacterMovableModule.Scripts.Landing;
using UnityEngine;

namespace Features.PlayerAnimationModule {
    // Shows a dive on its own layer over the flight and tells the body (PlatformDive) that the clip turns it. It comes and
    // goes at once: the whole pose is smoothed over the change (AnimatedPoseSampler.SmoothOver). Every peer picks the dive
    // by its own count: never the same twice in a row. A throw has the somersaults of its own besides.
    public sealed class DivePose {
        private readonly Animator _animator;
        private readonly AnimatorLayerFade _fade;
        private readonly LandingFlipPick _pick = new();

        private int _count;
        private int _shown;
        private float _seconds;
        private bool _isPlaying;
        private bool _isStarting;

        public DivePose(Animator animator) {
            _animator = animator;
            _fade = new AnimatorLayerFade(animator, PlayerAnimatorParameters.DiveLayerName);
        }

        public void Begin(DiveSettings settings, bool isThrown) {
            int choices = settings.Clips.Length + (isThrown ? settings.ThrowClips.Length : 0);
            if (choices == 0)
                return;

            _shown = _pick.Next(++_count, choices);
            _seconds = 0f;
            _isPlaying = true;
            _isStarting = true;
        }

        // canGoOn: false as soon as something else takes the body (a floor, a rock, the rope). True when the dive begins
        // or ends now.
        public bool Step(bool canGoOn, PlatformDive dive, DiveSettings settings, float deltaTime) {
            bool wasPlaying = _isPlaying;
            bool isStarting = _isStarting;
            _isStarting = false;
            _seconds += deltaTime;
            _isPlaying &= canGoOn && _seconds < settings.Seconds;
            _fade.Step(_isPlaying, 0f, 0f, deltaTime);
            if (_isPlaying == false) {
                dive.Clear();
                return wasPlaying;
            }

            dive.Show();
            int layer = _animator.GetLayerIndex(PlayerAnimatorParameters.DiveLayerName);
            if (layer >= 0)
                _animator.Play(PlayerAnimatorParameters.DiveStateName(_shown), layer, _seconds / settings.Seconds);

            return isStarting;
        }

        // The animator does not run.
        public void Stop(PlatformDive dive) {
            _isPlaying = false;
            _isStarting = false;
            dive.Clear();
        }
    }
}
