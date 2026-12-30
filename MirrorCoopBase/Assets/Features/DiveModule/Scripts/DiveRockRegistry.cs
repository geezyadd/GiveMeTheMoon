using System.Collections.Generic;

namespace Features.DiveModule {
    // The server's list of the field's live rocks, for whatever looks for rocks around a point (the laser's ricochet,
    // the binding bomb's grip). A rock adds itself when it starts on the server and leaves when it stops.
    public sealed class DiveRockRegistry {
        private readonly List<DiveAsteroidHealth> _rocks = new();

        public IReadOnlyList<DiveAsteroidHealth> Rocks => _rocks;

        public void Register(DiveAsteroidHealth rock) =>
            _rocks.Add(rock);

        public void Unregister(DiveAsteroidHealth rock) =>
            _rocks.Remove(rock);
    }
}
