namespace Features.ContractModule.Scripts.Server {
    // Server: a player looked at a constellation long enough.
    public interface IContractSightingService {
        public void ServerOnSighted(string constellationId);
    }
}
