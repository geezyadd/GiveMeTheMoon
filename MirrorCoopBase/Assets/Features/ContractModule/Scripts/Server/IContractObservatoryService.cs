namespace Features.ContractModule.Scripts.Server {
    // Server: what the crew does at the contract's observatories.
    public interface IContractObservatoryService {
        // Loads the card of the point at this index (any observatory, the cards count together); false: it is not a
        // found card of the active contract. The last card starts the search for the cards' constellations.
        public bool ServerTryLoadCard(int pointIndex);
    }
}
