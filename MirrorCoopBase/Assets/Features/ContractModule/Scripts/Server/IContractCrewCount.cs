namespace Features.ContractModule.Scripts.Server {
    public interface IContractCrewCount {
        // The live players the server has bodies for now.
        public int ServerAlivePlayers { get; }
    }
}
