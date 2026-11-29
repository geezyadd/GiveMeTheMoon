using Features.ContractModule.Scripts.Configurations;

namespace Features.ContractModule.Scripts.Server {
    // Server: what the crew does at the contract's points.
    public interface IContractPoiProgress {
        // A hint lying on the point at this index was picked up (a point whose objective is a hint pickup is then done).
        public void ServerOnHintPicked(int pointIndex, HintDefinition hint);
    }
}
