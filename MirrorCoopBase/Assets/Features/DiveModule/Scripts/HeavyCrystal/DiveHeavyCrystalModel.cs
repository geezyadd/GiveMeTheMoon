using System.Collections.Generic;

namespace Features.DiveModule {
    // The heavy crystals there are now, on the server. Local, nothing synced.
    public sealed class DiveHeavyCrystalModel {
        private readonly List<DiveHeavyCrystal> _crystals = new();

        public IReadOnlyList<DiveHeavyCrystal> Crystals => _crystals;

        public void Add(DiveHeavyCrystal crystal) =>
            _crystals.Add(crystal);

        public void Remove(DiveHeavyCrystal crystal) =>
            _crystals.Remove(crystal);
    }
}
