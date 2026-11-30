namespace Features.ContractModule.Scripts.Core {
    // Server: the constellation the contract's chain lights on everyone's sky.
    public interface IContractSky {
        public void ServerShow(string constellationId);
        public void ServerHide();
    }
}
