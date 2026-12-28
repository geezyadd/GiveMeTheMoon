using Features.CharacterMovableModule.Scripts.Landing;
using UnityEngine;

namespace Features.PlayerAnimationModule {
    // Shows a landing on a floor after a flight: a random somersault as far as the somersault is, then what the landing
    // ends in (FloorLandingEnd): the landing clip once from its first frame, begun just before the touchdown; the slide and
    // getting up out of it; or nothing, the run under it. A hop to a near rock shows
    // the configuration's jumps one after another (our tuck when it has none). Then fades out over the walk. The first somersault is
    // our own tuck, turned by PlayerBodyModule; the configuration's ones turn the body themselves.
    public sealed class LandingPose {
        private readonly Animator _animator;
        private readonly AnimatorLayerFade _fade;
        private readonly SomersaultChoice _somersault = new();
        private readonly int[] _flipStates;
        private readonly int[] _hopStates;

        private FloorLanding _landing;
        private int _shownFlipCount;
        private int _shownHopCount;
        private int _shownSettleCount;
        private bool _isShowingSlide;
        private float _slideUpSecondsLeft;

        public LandingPose(Animator animator, int clipFlipCount, int rockHopCount) {
            _animator = animator;
            _fade = new AnimatorLayerFade(animator, PlayerAnimatorParameters.LandingLayerName);
            _flipStates = new int[clipFlipCount + 1];
            _flipStates[0] = PlayerAnimatorParameters.FlipState;
            for (int i = 0; i < clipFlipCount; i++)
                _flipStates[i + 1] = Animator.StringToHash(PlayerAnimatorParameters.ClipFlipStateName(i));

            _hopStates = new int[Mathf.Max(rockHopCount, 1)];
            _hopStates[0] = PlayerAnimatorParameters.FlipState;
            for (int i = 0; i < rockHopCount; i++)
                _hopStates[i] = Animator.StringToHash(PlayerAnimatorParameters.RockHopStateName(i));
        }

        // bodyTurn: how the body is turned now, seen from the facing it lands with. True when a somersault or a landing
        // begins now.
        public bool Step(FloorLanding landing, int flightSeed, Quaternion bodyTurn, PlayerAnimationConfiguration configuration, float deltaTime) {
            Follow(landing);
            bool isStarting = landing.IsFlipping && landing.FlipCount != _shownFlipCount;
            if (landing.IsFlipping)
                ShowFlip(landing, flightSeed, bodyTurn, configuration);

            if (landing.IsHopping) {
                isStarting |= landing.HopCount != _shownHopCount;
                _shownHopCount = landing.HopCount;
                ShowHop(landing);
            }

            if (landing.SettleCount != _shownSettleCount) {
                _shownSettleCount = landing.SettleCount;
                isStarting |= landing.IsFlip == false;
                ShowLanding(landing.IsFlip, configuration.FlipToLandingSeconds);
            }

            ShowSlide(landing, configuration, deltaTime);
            bool isShown = landing.IsFlipping || landing.IsHopping || landing.IsSettling || _isShowingSlide || _slideUpSecondsLeft > 0f;
            _fade.Step(isShown, configuration.LandingBlendInSeconds,
                configuration.LandingBlendOutSeconds, deltaTime);
            return isStarting;
        }

        // The floor's landing or a rock's: each counts its own somersaults.
        private void Follow(FloorLanding landing) {
            if (landing == _landing)
                return;

            _landing = landing;
            _shownFlipCount = landing.IsFlipping ? landing.FlipCount - 1 : landing.FlipCount;
            _shownHopCount = landing.IsHopping ? landing.HopCount - 1 : landing.HopCount;
            _shownSettleCount = landing.IsSettling ? landing.SettleCount - 1 : landing.SettleCount;
        }

        private void ShowFlip(FloorLanding landing, int flightSeed, Quaternion bodyTurn, PlayerAnimationConfiguration configuration) {
            if (landing.FlipCount != _shownFlipCount) {
                _shownFlipCount = landing.FlipCount;
                _somersault.Choose(flightSeed, configuration.LandingFlips, landing.FlipSeconds, bodyTurn,
                    configuration.FlipJoinDegrees);
            }

            landing.IsTurnedByClip = _somersault.Shown > 0;
            if (landing.IsSettling || landing.IsSlidingIn)
                return;

            float share = landing.IsTurnedByClip
                ? _somersault.ClipShare(landing.FlipShare * landing.FlipSeconds)
                : landing.FlipShare;
            if (TryGetLayer(out int layer))
                _animator.Play(_flipStates[_somersault.Shown], layer, share);
        }

        // The next jump in turn, as far as the hop is; the body only turns its feet to the rock meanwhile (HopTurn).
        private void ShowHop(FloorLanding landing) {
            if (landing.IsSettling == false && TryGetLayer(out int layer))
                _animator.Play(_hopStates[(landing.HopCount - 1) % _hopStates.Length], layer, landing.FlipShare);
        }

        private void ShowSlide(FloorLanding landing, PlayerAnimationConfiguration configuration, float deltaTime) {
            _slideUpSecondsLeft = landing.IsFlipping ? 0f : Mathf.Max(_slideUpSecondsLeft - deltaTime, 0f);
            bool isSliding = landing.IsSliding || landing.IsSlidingIn;
            if (isSliding == _isShowingSlide)
                return;

            _isShowingSlide = isSliding;
            // Slid off the floor's edge or jumped: there is nothing to get up from.
            if (_isShowingSlide == false && landing.IsRunningOut == false)
                return;

            _slideUpSecondsLeft = _isShowingSlide ? 0f : configuration.SlideUpSeconds;
            if (TryGetLayer(out int layer))
                _animator.CrossFadeInFixedTime(
                    _isShowingSlide ? PlayerAnimatorParameters.SlideState : PlayerAnimatorParameters.SlideUpState,
                    configuration.SlideBlendSeconds, layer, 0f);
        }

        // Out of a somersault's clip it blends, so the rest of the turn is not skipped.
        private void ShowLanding(bool isAfterFlip, float blendSeconds) {
            if (TryGetLayer(out int layer) == false)
                return;

            if (isAfterFlip && _somersault.Shown > 0)
                _animator.CrossFadeInFixedTime(PlayerAnimatorParameters.LandState, blendSeconds, layer, 0f);
            else
                _animator.Play(PlayerAnimatorParameters.LandState, layer, 0f);
        }

        private bool TryGetLayer(out int layer) {
            layer = _animator.GetLayerIndex(PlayerAnimatorParameters.LandingLayerName);
            return layer >= 0;
        }
    }
}
