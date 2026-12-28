using UnityEngine;

namespace Features.AudioModule.Mix {
    // How the sound effects share the mix with the voices, and how loud all of them together may get.
    [CreateAssetMenu(fileName = "AudioMixConfiguration", menuName = "Audio/Mix configuration")]
    public sealed class AudioMixConfiguration : ScriptableObject {
        [Header("All effects together")]
        [Tooltip("They never get louder than this, dB (0 is the loudest there is; past it the sound breaks up).")]
        [SerializeField, Range(-12f, 0f)] private float _ceiling = -6f;
        [Tooltip("How soon they are back after a loud moment, ms.")]
        [SerializeField, Range(1f, 1000f)] private float _limiterRelease = 150f;

        [Header("Under a voice")]
        [Tooltip("The voices count as heard from this loudness on, dB.")]
        [SerializeField, Range(-80f, 0f)] private float _voiceThreshold = -40f;
        [Tooltip("The effects go this much down while somebody is heard, dB.")]
        [SerializeField, Range(-40f, 0f)] private float _duck = -9f;
        [Tooltip("They go all the way down in this time, seconds.")]
        [SerializeField, Min(0.01f)] private float _duckSeconds = 0.08f;
        [Tooltip("They come all the way back in this time, seconds: longer than the gaps between words.")]
        [SerializeField, Min(0.01f)] private float _backSeconds = 1f;

        public float Ceiling => _ceiling;
        public float LimiterRelease => _limiterRelease;
        public float VoiceThreshold => _voiceThreshold;
        public float Duck => _duck;
        public float DuckSeconds => _duckSeconds;
        public float BackSeconds => _backSeconds;
    }
}
