using System;
using UnityEngine;

namespace Features.DiveModule.BlackHole {
    // One stage of the black hole's look, its opening or its closing, as curves over the stage (0 to 1).
    [Serializable]
    public sealed class DiveBlackHoleStage {
        [Tooltip("How long the stage takes, seconds.")]
        [SerializeField, Min(0.05f)] private float _seconds;
        [Tooltip("The black middle's size, 1 is fully open.")]
        [SerializeField] private AnimationCurve _core;
        [Tooltip("How far the disc of gas reaches out, 1 is fully open.")]
        [SerializeField] private AnimationCurve _disc;
        [Tooltip("How strongly the picture behind is bent, 1 is fully open.")]
        [SerializeField] private AnimationCurve _lens;
        [Tooltip("The flash in the middle.")]
        [SerializeField] private AnimationCurve _flash;
        [Tooltip("The light ring's radius, as a share of the whole effect's.")]
        [SerializeField] private AnimationCurve _ring;
        [Tooltip("The light ring's brightness.")]
        [SerializeField] private AnimationCurve _ringLight;

        public float Seconds => _seconds;

        public DiveBlackHoleStage(float seconds, AnimationCurve core, AnimationCurve disc, AnimationCurve lens,
            AnimationCurve flash, AnimationCurve ring, AnimationCurve ringLight) {
            _seconds = seconds;
            _core = core;
            _disc = disc;
            _lens = lens;
            _flash = flash;
            _ring = ring;
            _ringLight = ringLight;
        }

        public DiveBlackHoleLook LookAt(float seconds) {
            float share = Mathf.Clamp01(seconds / _seconds);
            return new DiveBlackHoleLook(_core.Evaluate(share), _disc.Evaluate(share), _lens.Evaluate(share),
                _flash.Evaluate(share), _ring.Evaluate(share), _ringLight.Evaluate(share));
        }
    }
}
