namespace Features.ContractModule.Scripts.Server {
    public interface IContractRunSeedSource {
        // A fresh, non-zero seed for a new run's boards.
        public int CreateRunSeed();
    }
}
