using Dissonance;
using Features.AudioModule;
using Features.VoiceModule.Streams;
using UnityEngine;
using Zenject;

namespace Features.VoiceModule.Session {
    // Beside DissonanceComms in GlobalScene. Gives this peer its voice id, and gives the playbacks, which Dissonance
    // creates under this object without injection, what they need.
    public sealed class VoiceSession : MonoBehaviour {
        [SerializeField] private DissonanceComms _comms;

        private VoiceConfiguration _voiceConfiguration;

        public IAudioService AudioService { get; private set; }

        public VoiceStreamsModel Streams { get; private set; }

        [Inject]
        private void InjectDependencies(
            IAudioService audioService,
            VoiceStreamsModel voiceStreamsModel,
            VoiceConfiguration voiceConfiguration) {
            AudioService = audioService;
            Streams = voiceStreamsModel;
            _voiceConfiguration = voiceConfiguration;
        }

        // Dissonance takes the name only before its own Start.
        private void Awake() =>
            _comms.LocalPlayerName = Streams.LocalVoiceId;

        public VoiceStream CreateStream(string voiceId, int sampleRate) =>
            new(voiceId, sampleRate, _voiceConfiguration.BufferSeconds);
    }
}
