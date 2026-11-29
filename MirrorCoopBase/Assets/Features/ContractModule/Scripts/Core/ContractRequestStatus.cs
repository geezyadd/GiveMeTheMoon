namespace Features.ContractModule.Scripts.Core {
    public enum ContractRequestStatus {
        None = 0,
        Allowed = 1,
        NotBuildPhase = 2,
        NoBoardAccess = 3,
        AlreadyActive = 4,
        NoActiveContract = 5,
        UnknownOffer = 6
    }
}
