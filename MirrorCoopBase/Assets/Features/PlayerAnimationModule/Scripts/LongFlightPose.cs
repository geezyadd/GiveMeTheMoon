using UnityEngine;

namespace Features.PlayerAnimationModule {
    // Shows a long flight on its layer: fades the layer in and out and puts a random flight pose on it each time a flight
    // begins; a new flight begun in the middle of one (the rope hooked elsewhere) blends over to another pose.
    public sealed class LongFlightPose {
        private readonly Animator _animator;
        private readonly AnimatorLayerFade _fade;
        private readonly int[] _states;

        private bool _wasShown;
        private int _shownSeed;
        private int _shownPose = FlightPosePick.NONE;

        public LongFlightPose(Animator animator, int poseCount) {
            _animator = animator;
            _fade = new AnimatorLayerFade(animator, PlayerAnimatorParameters.LongFlyLayerName);
            _states = new int[poseCount];
            for (int i = 0; i < poseCount; i++)
                _states[i] = Animator.StringToHash(PlayerAnimatorParameters.FlightPoseStateName(i));
        }

        public void Step(bool isShown, int flightSeed, PlayerAnimationConfiguration configuration, float deltaTime) {
            if (isShown && (_wasShown == false || flightSeed != _shownSeed))
                StartPose(flightSeed, configuration.LongFlyBlendInSeconds);

            _wasShown = isShown;
            _fade.Step(isShown, configuration.LongFlyBlendInSeconds, configuration.LongFlyBlendOutSeconds, deltaTime);
        }

        private void StartPose(int flightSeed, float blendSeconds) {
            _shownSeed = flightSeed;
            _shownPose = FlightPosePick.Next(flightSeed, _states.Length, _shownPose);
            int layer = _animator.GetLayerIndex(PlayerAnimatorParameters.LongFlyLayerName);
            if (layer < 0 || _shownPose == FlightPosePick.NONE)
                return;

            // A layer that is not seen has nothing to blend from.
            if (_animator.GetLayerWeight(layer) > 0f)
                _animator.CrossFadeInFixedTime(_states[_shownPose], blendSeconds, layer, 0f);
            else
                _animator.Play(_states[_shownPose], layer, 0f);
        }
    }
}
