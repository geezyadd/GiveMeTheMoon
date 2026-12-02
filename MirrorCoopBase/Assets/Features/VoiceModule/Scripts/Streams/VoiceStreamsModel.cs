using System;
using System.Collections.Generic;

namespace Features.VoiceModule.Streams {
    // Every voice stream on this peer by voice id, the local player's own included. Main thread only.
    public sealed class VoiceStreamsModel {
        private readonly Dictionary<string, VoiceStream> _streams = new();

        // This peer's id in the voice session: a new one each time the game starts.
        public string LocalVoiceId { get; } = Guid.NewGuid().ToString("N");

        public void Add(VoiceStream stream) =>
            _streams[stream.VoiceId] = stream;

        public void Remove(VoiceStream stream) {
            if (_streams.TryGetValue(stream.VoiceId, out VoiceStream current) && current == stream)
                _streams.Remove(stream.VoiceId);
        }

        public bool TryGet(string voiceId, out VoiceStream stream) {
            if (string.IsNullOrEmpty(voiceId) == false)
                return _streams.TryGetValue(voiceId, out stream);

            stream = null;
            return false;
        }
    }
}
