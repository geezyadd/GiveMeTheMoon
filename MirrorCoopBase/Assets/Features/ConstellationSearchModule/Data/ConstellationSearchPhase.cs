namespace Features.ConstellationSearchModule.Data {
    // Where a constellation search stands: none runs, the players look for the constellation, or one of them found it
    // and its lines are on everyone's sky.
    public enum ConstellationSearchPhase {
        None,
        Searching,
        Found,
    }
}
