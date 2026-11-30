using System.Collections.Generic;

namespace Features.PirateModule.Island {
    // Server: the pirate islands whose pirates are there only while someone is near.
    public sealed class PirateIslandRegistry {
        private readonly List<PirateIsland> _islands = new();

        public IReadOnlyList<PirateIsland> Islands => _islands;

        public void Add(PirateIsland island) =>
            _islands.Add(island);

        public void Remove(PirateIsland island) =>
            _islands.Remove(island);
    }
}
