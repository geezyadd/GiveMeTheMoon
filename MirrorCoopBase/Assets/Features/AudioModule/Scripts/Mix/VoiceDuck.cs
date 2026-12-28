using UnityEngine;

namespace Features.AudioModule.Mix {
    // How far the effects are turned down for the voices, by how loud the voices are now.
    public sealed class VoiceDuck {
        private const float SILENCE = -80f;

        private readonly AudioMixConfiguration _configuration;

        public VoiceDuck(AudioMixConfiguration configuration) =>
            _configuration = configuration;

        // Decibels, 0 or below.
        public float Gain { get; private set; }

        // voiceLevel: 0 silent to 1 the loudest there is.
        public void Step(float voiceLevel, float deltaTime) {
            bool isHeard = ToDecibels(voiceLevel) >= _configuration.VoiceThreshold;
            float seconds = isHeard ? _configuration.DuckSeconds : _configuration.BackSeconds;
            Gain = Mathf.MoveTowards(Gain, isHeard ? _configuration.Duck : 0f, -_configuration.Duck / seconds * deltaTime);
        }

        private static float ToDecibels(float level) =>
            level > 0f ? Mathf.Max(SILENCE, 20f * Mathf.Log10(level)) : SILENCE;
    }
}
