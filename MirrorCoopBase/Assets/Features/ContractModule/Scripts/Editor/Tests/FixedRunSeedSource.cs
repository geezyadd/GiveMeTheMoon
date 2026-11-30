using Features.ContractModule.Scripts.Server;

namespace Features.ContractModule.Editor.Tests {
    // Hands out 1, 2, 3... so a test sees when a new run seed was drawn.
    public sealed class FixedRunSeedSource : IContractRunSeedSource {
        private int _next = 1;

        public int CreateRunSeed() =>
            _next++;
    }
}
