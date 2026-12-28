using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Landing;
using Features.PlayerAnimationModule;
using UnityEngine;

namespace Features.PlayerBodyModule.Editor.JitterRecording {
    // What the landing does with the body: the somersault, the slide, and the animation shown for them.
    public sealed class RecordedLanding {
        public const string Header = "flipping,flip_count,flip_share,flip_by_clip,settling,landed,land_end,land_facing,thrown,"
                                     + "land_layer,land_state,land_state_time,land_next,land_next_time,land_blend";

        private readonly CharacterMovableBase _movable;
        private readonly Animator _animator;
        private readonly int _layer;

        public RecordedLanding(CharacterMovableBase movable, Animator animator) {
            _movable = movable;
            _animator = animator;
            _layer = animator.GetLayerIndex(PlayerAnimatorParameters.LandingLayerName);
        }

        public void Write(CsvLog log) {
            FloorLanding landing = _movable.FloorLanding;
            log.Add(landing.IsFlipping).Add(landing.FlipCount).Add(landing.FlipShare).Add(landing.IsTurnedByClip)
                .Add(landing.IsSettling).Add(landing.IsLanded).Add((int)landing.End).Add(landing.FacingYaw ?? -999f)
                .Add(landing.Thrown.HasValue);

            AnimatorStateInfo now = _animator.GetCurrentAnimatorStateInfo(_layer);
            AnimatorStateInfo next = _animator.GetNextAnimatorStateInfo(_layer);
            log.Add(_animator.GetLayerWeight(_layer)).Add(StateName(now)).Add(now.normalizedTime).Add(StateName(next))
                .Add(next.normalizedTime).Add(_animator.GetAnimatorTransitionInfo(_layer).normalizedTime);
        }

        private static string StateName(AnimatorStateInfo state) {
            if (state.shortNameHash == PlayerAnimatorParameters.FlipState)
                return "Tuck";

            for (int i = 0; i < 3; i++)
                if (state.shortNameHash == Animator.StringToHash(PlayerAnimatorParameters.ClipFlipStateName(i)))
                    return i == 2 ? "BackFlip" : i == 1 ? "TwistFlip" : "FrontFlip";

            return state.IsName("LandingSlide") ? "Slide" : state.IsName("LandingSlideUp") ? "SlideUp"
                : state.shortNameHash == 0 ? "none" : "other";
        }
    }
}
