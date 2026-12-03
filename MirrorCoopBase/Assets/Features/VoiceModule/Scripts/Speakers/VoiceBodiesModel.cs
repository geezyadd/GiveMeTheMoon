using System;
using System.Collections.Generic;
using Features.VoiceModule.Network;

namespace Features.VoiceModule.Speakers {
    // The other players' bodies spawned on this peer, where their voices come from.
    public sealed class VoiceBodiesModel {
        private readonly List<PlayerVoice> _bodies = new();

        public event Action<PlayerVoice> OnBodyAdded;
        public event Action<PlayerVoice> OnBodyRemoved;

        public IReadOnlyList<PlayerVoice> Bodies => _bodies;

        public void Add(PlayerVoice body) {
            _bodies.Add(body);
            OnBodyAdded?.Invoke(body);
        }

        public void Remove(PlayerVoice body) {
            if (_bodies.Remove(body))
                OnBodyRemoved?.Invoke(body);
        }
    }
}
