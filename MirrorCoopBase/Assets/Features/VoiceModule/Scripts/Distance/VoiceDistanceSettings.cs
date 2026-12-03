using System;
using UnityEngine;

namespace Features.VoiceModule.Distance {
    // How the distance from the listener to a living player's mouth turns into the 3D voice event's three parameters.
    // The sound of each (volume, reverb, delay) is drawn in FMOD Studio; FMOD's own distance attenuation is off there.
    [Serializable]
    public sealed class VoiceDistanceSettings {
        public const string ATTENUATION_PARAMETER = "DistanceAttenuation";
        public const string REVERB_PARAMETER = "DistanceReverb";
        public const string DELAY_PARAMETER = "DistanceDelay";

        [Tooltip("Farther than this, metres, a voice sounds as it does at this distance.")]
        [SerializeField, Min(1f)] private float _maxDistance = 40f;
        [Tooltip("How fast the values follow the distance, seconds (about two thirds of a change). 0: at once.")]
        [SerializeField, Min(0f)] private float _smoothingSeconds = 0.1f;
        [Tooltip("The voice's volume: 1 is full, 0 is silence.")]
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
            float clamped = Mathf.Clamp(distance, 0f, _maxDistance);
            return new VoiceDistanceValues(
                _attenuation.Evaluate(clamped),
                _reverb.Evaluate(clamped),
                _delay.Evaluate(clamped));
        }

        // Full up to 3 m, 0.3 at 20 m, silence at 40 m.
        private static AnimationCurve CreateAttenuationCurve() =>
            new(
                new Keyframe(0f, 1f, 0f, 0f),
                new Keyframe(3f, 1f, 0f, 0f),
                new Keyframe(20f, 0.3f, -0.028f, -0.028f),
                new Keyframe(40f, 0f, 0f, 0f));

        // None up to 3 m, full at 40 m.
        private static AnimationCurve CreateReverbCurve() =>
            new(
                new Keyframe(0f, 0f, 0f, 0f),
                new Keyframe(3f, 0f, 0f, 0f),
                new Keyframe(40f, 1f, 0f, 0f));

        // None up to 5 m, half at 40 m.
        private static AnimationCurve CreateDelayCurve() =>
            new(
                new Keyframe(0f, 0f, 0f, 0f),
                new Keyframe(5f, 0f, 0f, 0f),
                new Keyframe(40f, 0.5f, 0f, 0f));
    }
}
