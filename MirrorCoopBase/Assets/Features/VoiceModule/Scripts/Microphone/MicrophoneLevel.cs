using System;
using UnityEngine;

namespace Features.VoiceModule.Microphone {
    // How loud a piece of recorded sound is, in decibels: 0 is the loudest there is, SILENCE and quieter is nothing.
    public static class MicrophoneLevel {
        public const float SILENCE = -80f;

        private const float DECIBELS_PER_TENFOLD = 20f;

        public static float Measure(ArraySegment<float> samples) {
            if (samples.Count == 0)
                return SILENCE;

            float sum = 0f;
            for (int i = 0; i < samples.Count; i++) {
                float sample = samples.Array[samples.Offset + i];
                sum += sample * sample;
            }

            float loudness = Mathf.Sqrt(sum / samples.Count);
            return loudness <= 0f ? SILENCE : Mathf.Max(SILENCE, DECIBELS_PER_TENFOLD * Mathf.Log10(loudness));
        }
    }
}
