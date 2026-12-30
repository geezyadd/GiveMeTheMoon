using System.Collections.Generic;
using Features.NetworkModelModule.Scripts;
using UnityEngine;

namespace Features.DiveModule.Progress {
    // Every player's own experience in a run. The shop's stock follows the player who has the most.
    public sealed class DiveCrewExperience {
        private readonly Dictionary<string, int> _byPlayer = new();

        public IReadOnlyDictionary<string, int> ByPlayer => _byPlayer;

        // What the player has after it.
        public int Add(PlayerKey player, int amount) {
            _byPlayer.TryGetValue(player.Id ?? string.Empty, out int before);
            int after = before + Mathf.Max(amount, 0);
            _byPlayer[player.Id ?? string.Empty] = after;
            return after;
        }

        public void Set(IEnumerable<KeyValuePair<string, int>> byPlayer) {
            _byPlayer.Clear();
            foreach (KeyValuePair<string, int> player in byPlayer)
                _byPlayer[player.Key] = player.Value;
        }

        // Nobody loses what they have.
        public void RaiseTo(PlayerKey player, int amount) {
            _byPlayer.TryGetValue(player.Id ?? string.Empty, out int before);
            _byPlayer[player.Id ?? string.Empty] = Mathf.Max(before, amount);
        }

        public void Clear() =>
            _byPlayer.Clear();
    }
}
