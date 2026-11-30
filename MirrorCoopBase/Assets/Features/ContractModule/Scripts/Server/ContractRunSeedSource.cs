using UnityEngine;

namespace Features.ContractModule.Scripts.Server {
    // Picked on the main thread like the field seed; 0 stays the "no seed yet" value of the board.
    public sealed class ContractRunSeedSource : IContractRunSeedSource {
        private const int MIN_SEED = 1;

        public int CreateRunSeed() =>
            Random.Range(MIN_SEED, int.MaxValue);
    }
}
