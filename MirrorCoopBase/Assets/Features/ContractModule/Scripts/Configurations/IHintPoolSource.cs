namespace Features.ContractModule.Scripts.Configurations {
    // An objective that lays hints out on its POI from a pool.
    public interface IHintPoolSource {
        public HintPoolDefinition HintPool { get; }
    }
}
