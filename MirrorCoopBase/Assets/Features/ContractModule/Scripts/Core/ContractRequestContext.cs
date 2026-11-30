namespace Features.ContractModule.Scripts.Core {
    // What a take or a decline is decided on: the run phase, whether a contract is active and whether the player may
    // use the board.
    public readonly struct ContractRequestContext {
        public bool IsBuildPhase { get; }
        public bool HasActiveContract { get; }
        public bool HasBoardAccess { get; }

        public ContractRequestContext(bool isBuildPhase, bool hasActiveContract, bool hasBoardAccess) {
            IsBuildPhase = isBuildPhase;
            HasActiveContract = hasActiveContract;
            HasBoardAccess = hasBoardAccess;
        }
    }
}
