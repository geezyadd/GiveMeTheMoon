using Features.NetworkModelModule.Scripts;
using Features.VoiceModule.Generated;

namespace Features.VoiceModule.Streams {
    // Finds a player's stream by the voice id in their synced model.
    public sealed class VoiceStreamService : IVoiceStreamService {
        private readonly IReadOnlyPlayerVoiceRegistry _playerVoiceRegistry;
        private readonly VoiceStreamsModel _voiceStreamsModel;

        public VoiceStreamService(IReadOnlyPlayerVoiceRegistry playerVoiceRegistry, VoiceStreamsModel voiceStreamsModel) {
            _playerVoiceRegistry = playerVoiceRegistry;
            _voiceStreamsModel = voiceStreamsModel;
        }

        public bool TryGetStream(PlayerKey player, out VoiceStream stream) {
            if (_playerVoiceRegistry.TryGet(player, out IReadOnlyPlayerVoiceModel voice))
                return _voiceStreamsModel.TryGet(voice.VoiceId, out stream);

            stream = null;
            return false;
        }
    }
}
