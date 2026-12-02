using System;
using System.Collections.Generic;
using Features.NetworkModelModule.Scripts;

namespace Features.VoiceModule.Speakers {
    // The voice events playing on this peer by player; a player who is not heard has none.
    public sealed class VoiceSpeakersModel {
        private readonly Dictionary<PlayerKey, VoiceSpeaker> _speakers = new();

        // Raised before the speaker's event starts.
        public event Action<PlayerKey, VoiceSpeaker> OnSpeakerAdded;

        public IReadOnlyDictionary<PlayerKey, VoiceSpeaker> Speakers => _speakers;

        public void Add(PlayerKey player, VoiceSpeaker speaker) {
            _speakers.Add(player, speaker);
            OnSpeakerAdded?.Invoke(player, speaker);
        }

        public void Remove(PlayerKey player) =>
            _speakers.Remove(player);

        public bool TryGet(PlayerKey player, out VoiceSpeaker speaker) =>
            _speakers.TryGetValue(player, out speaker);
    }
}
