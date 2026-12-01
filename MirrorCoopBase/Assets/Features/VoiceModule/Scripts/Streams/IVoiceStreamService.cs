using Features.NetworkModelModule.Scripts;

namespace Features.VoiceModule.Streams {
    // The voice of a player for anything that plays or records it besides the player's own speaker.
    public interface IVoiceStreamService {
        // False while the player is not in the voice session. The stream changes when they come back to it: ask again
        // instead of keeping it.
        public bool TryGetStream(PlayerKey player, out VoiceStream stream);
    }
}
