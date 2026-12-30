using System;
using UnityEngine;

namespace Features.VoiceModule.Distance {
    // The light fade over the first metres between two players: it tells a friend who stands next to you from one who
    // has stepped away. It goes by the real distance, so the radio does not take it off, and past its last key it
    // stays as it is: the fade to silence is VoiceDistanceSettings' attenuation.
    [Serializable]
    public sealed class VoiceNearFade {
        private const float DECIBELS_PER_TENFOLD = 20f;

        [Tooltip("The change of the voice's volume, decibels (Y: 0 is unchanged, -6 is half), by the real distance to the mouth, metres (X). Farther than the last key it stays at that key.")]
        [SerializeField] private AnimationCurve _decibelsByMetres = CreateDefaultCurve();

        // The multiplier of the voice's volume, 0 to 1.
        public float Evaluate(float metres) =>
            Mathf.Pow(10f, Mathf.Min(0f, _decibelsByMetres.Evaluate(metres)) / DECIBELS_PER_TENFOLD);

        // Unchanged up to 1 m, -3 dB at 5 m, -6 dB from 15 m on, straight between them.
        private static AnimationCurve CreateDefaultCurve() =>
            new(
                new Keyframe(1f, 0f, 0f, -0.75f),
                new Keyframe(5f, -3f, -0.75f, -0.3f),
                new Keyframe(15f, -6f, -0.3f, 0f));
    }
}
