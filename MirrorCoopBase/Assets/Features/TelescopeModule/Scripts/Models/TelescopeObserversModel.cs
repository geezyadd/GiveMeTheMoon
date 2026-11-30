using System.Collections.Generic;

namespace Features.TelescopeModule.Models {
    // Server: the players (net ids) at a telescope now, so one player never holds two. It lives as short as a use does
    // (a player who leaves or disconnects loses the telescope), so it is not player data kept for a rejoin.
    public sealed class TelescopeObserversModel {
        private readonly HashSet<uint> _observers = new();

        public bool TryAdd(uint playerNetId) =>
            _observers.Add(playerNetId);

        public void Remove(uint playerNetId) =>
            _observers.Remove(playerNetId);
    }
}
