namespace Features.ContractModule.Scripts.Server {
    public interface IContractPoiReplanner {
        // The live players changed: plans the active contract's points again if it is still taken for the next takeoff.
        public void ServerOnAlivePlayersChanged(int alivePlayers);
    }
}
