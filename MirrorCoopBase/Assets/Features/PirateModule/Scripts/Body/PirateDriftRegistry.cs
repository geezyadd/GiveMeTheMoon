using System.Collections.Generic;

namespace Features.PirateModule.Body {
    // Server: the pirates there are, for the drift check. A pirate adds itself when it starts on the server.
    public sealed class PirateDriftRegistry {
        private readonly List<PirateDrift> _pirates = new();

        public IReadOnlyList<PirateDrift> Pirates => _pirates;

        public void Add(PirateDrift pirate) =>
            _pirates.Add(pirate);

        public void Remove(PirateDrift pirate) =>
            _pirates.Remove(pirate);
    }
}
