using UnityEngine;

namespace Features.VoiceModule.Distance {
    // The players' radios: within the reach of the better of the two a voice sounds as if right by the ear, and past it
    // fades as if the distance started there.
    public static class VoiceRadioRule {
        public static float HeardDistance(float distance, float speakerReach, float listenerReach) =>
            Mathf.Max(0f, distance - Mathf.Max(speakerReach, listenerReach));
    }
}
