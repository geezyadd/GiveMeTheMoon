using UnityEngine;

namespace Features.VoiceModule.Distance {
    // The three distance parameters of one voice, each 0 to 1.
    public readonly struct VoiceDistanceValues {
        public VoiceDistanceValues(float attenuation, float reverb, float delay) {
            Attenuation = attenuation;
            Reverb = reverb;
            Delay = delay;
        }

        // 1 is the full voice, 0 is silence.
        public float Attenuation { get; }

        public float Reverb { get; }

        public float Delay { get; }

        // Moves from the current values toward the target ones, about two thirds of the way in smoothingSeconds.
        // Zero or less: the target at once.
        public static VoiceDistanceValues Smooth(
            VoiceDistanceValues current,
            VoiceDistanceValues target,
            float deltaTime,
            float smoothingSeconds) {
            if (smoothingSeconds <= 0f)
                return target;

            float t = 1f - Mathf.Exp(-Mathf.Max(0f, deltaTime) / smoothingSeconds);
            return new VoiceDistanceValues(
                Mathf.Lerp(current.Attenuation, target.Attenuation, t),
                Mathf.Lerp(current.Reverb, target.Reverb, t),
                Mathf.Lerp(current.Delay, target.Delay, t));
        }
    }
}
