using UnityEngine;

namespace Features.VoiceModule.Distance {
    // What the distance makes of one voice: the three parameters of its event and its near fade, each 0 to 1.
    public readonly struct VoiceDistanceValues {
        public VoiceDistanceValues(float attenuation, float reverb, float delay, float nearVolume = 1f) {
            Attenuation = attenuation;
            Reverb = reverb;
            Delay = delay;
            NearVolume = nearVolume;
        }

        // 1 is the full voice, 0 is silence.
        public float Attenuation { get; }

        public float Reverb { get; }

        public float Delay { get; }

        // The volume of the whole event by VoiceNearFade, 1 is unchanged.
        public float NearVolume { get; }

        public VoiceDistanceValues WithNearVolume(float nearVolume) =>
            new(Attenuation, Reverb, Delay, nearVolume);

        // At least this much reverb: more of it by the distance stays.
        public VoiceDistanceValues WithReverbFrom(float reverb) =>
            new(Attenuation, Mathf.Max(Reverb, reverb), Delay, NearVolume);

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
                Mathf.Lerp(current.Delay, target.Delay, t),
                Mathf.Lerp(current.NearVolume, target.NearVolume, t));
        }
    }
}
