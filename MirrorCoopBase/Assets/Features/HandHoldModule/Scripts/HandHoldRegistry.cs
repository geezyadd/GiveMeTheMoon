using System.Collections.Generic;

namespace Features.HandHoldModule {
    // The players the server pairs: every PlayerHandHold spawned on the server.
    public sealed class HandHoldRegistry {
        private readonly List<PlayerHandHold> _players = new();

        public IReadOnlyList<PlayerHandHold> Players => _players;

        public void Add(PlayerHandHold player) {
            if (_players.Contains(player) == false)
                _players.Add(player);
        }

        public void Remove(PlayerHandHold player) =>
            _players.Remove(player);
    }
}
