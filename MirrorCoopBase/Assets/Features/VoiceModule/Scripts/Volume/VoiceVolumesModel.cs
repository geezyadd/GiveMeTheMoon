using System;
using System.Collections.Generic;
using Features.NetworkModelModule.Scripts;

namespace Features.VoiceModule.Volume {
    // How loud this peer hears each other player, 0 to 1 (the voice events' volume parameter). Local: nothing is sent.
    // A player without an entry is heard at the configuration's default.
    public sealed class VoiceVolumesModel {
        private readonly Dictionary<PlayerKey, float> _volumes = new();

        public event Action<PlayerKey, float> OnVolumeChanged;

        public bool TryGet(PlayerKey player, out float volume) =>
            _volumes.TryGetValue(player, out volume);

        public void Set(PlayerKey player, float volume) {
            _volumes[player] = volume;
            OnVolumeChanged?.Invoke(player, volume);
        }
    }
}
