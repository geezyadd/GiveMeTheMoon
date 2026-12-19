using System.Collections.Generic;

namespace Features.DiveModule {
    // Server: the players on their way from the start of the run to the shop, by net id. They breathe from a bigger
    // supply (OxygenModule).
    public sealed class DiveFirstFlightModel {
        private readonly HashSet<uint> _players = new();

        public bool IsOn(uint player) =>
            _players.Contains(player);

        public void Begin(uint player) =>
            _players.Add(player);

        public void End(uint player) =>
            _players.Remove(player);

        public void Clear() =>
            _players.Clear();
    }
}
