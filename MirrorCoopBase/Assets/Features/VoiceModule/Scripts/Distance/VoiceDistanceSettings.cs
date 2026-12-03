using System;
using UnityEngine;

namespace Features.VoiceModule.Distance {
    // How the distance from the listener to a living player's mouth turns into the 3D voice event's three parameters.
    // Every curve is 0 to 1 on both axes: X is the distance as a share of the max distance, Y the parameter's value.
    // The sound of each (volume, reverb, delay) is drawn in FMOD Studio; FMOD's own distance attenuation is off there.
    [Serializable]
    public sealed class VoiceDistanceSettings {
        public const string ATTENUATION_PARAMETER = "DistanceAttenuation";
        public const string REVERB_PARAMETER = "DistanceReverb";
        public const string DELAY_PARAMETER = "DistanceDelay";

        [Tooltip("How far a player is heard, metres. The curves' X = 1 is here; farther the voice is silent.")]
        [SerializeField, Min(1f)] private float _maxDistance = 40f;
        [Tooltip("How fast the values follow the distance, seconds (about two thirds of a change). 0: at once.")]
        [SerializeField, Min(0f)] private float _smoothingSeconds = 0.1f;
        [Tooltip("The voice's volume: 1 is full, 0 is silence. At the max distance and farther it is 0 whatever the curve.")]
        [SerializeField] private VoiceDistanceParameter _attenuation = new(ATTENUATION_PARAMETER, CreateAttenuationCurve());
        [Tooltip("How much reverb: grows with the distance.")]
        [SerializeField] private VoiceDistanceParameter _reverb = new(REVERB_PARAMETER, CreateReverbCurve());
        [Tooltip("How much delay: grows a little with the distance.")]
        [SerializeField] private VoiceDistanceParameter _delay = new(DELAY_PARAMETER, CreateDelayCurve());

        public float MaxDistance => _maxDistance;
        public float SmoothingSeconds => _smoothingSeconds;
        public VoiceDistanceParameter Attenuation => _attenuation;
        public VoiceDistanceParameter Reverb => _reverb;
        public VoiceDistanceParameter Delay => _delay;

        public VoiceDistanceValues Evaluate(float distance) {
            float share = Mathf.Clamp01(distance / _maxDistance);
            float attenuation = distance >= _maxDistance ? 0f : _attenuation.Evaluate(share);
            return new VoiceDistanceValues(attenuation, _reverb.Evaluate(share), _delay.Evaluate(share));
        }

        // Full up to 0.075 (3 m of 40), 0.3 at the middle, silence at the max distance.
        private static AnimationCurve CreateAttenuationCurve() =>
            new(
                new Keyframe(0f, 1f, 0f, 0f),
                new Keyframe(0.075f, 1f, 0f, 0f),
                new Keyframe(0.5f, 0.3f, -1.12f, -1.12f),
                new Keyframe(1f, 0f, 0f, 0f));

        // None up to 0.075, full at the max distance.
        private static AnimationCurve CreateReverbCurve() =>
            new(
                new Keyframe(0f, 0f, 0f, 0f),
                new Keyframe(0.075f, 0f, 0f, 0f),
                new Keyframe(1f, 1f, 0f, 0f));

        // None up to 0.125, half at the max distance.
        private static AnimationCurve CreateDelayCurve() =>
            new(
                new Keyframe(0f, 0f, 0f, 0f),
                new Keyframe(0.125f, 0f, 0f, 0f),
                new Keyframe(1f, 0.5f, 0f, 0f));
    }
}
