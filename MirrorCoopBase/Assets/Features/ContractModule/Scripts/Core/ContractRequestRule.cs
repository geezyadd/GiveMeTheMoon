namespace Features.ContractModule.Scripts.Core {
    // A contract is taken or declined only at a station (the Build phase: from takeoff on the active contract is
    // locked), by a player who may use the board; one contract at a time, so a take needs none active and a decline
    // needs one.
    public sealed class ContractRequestRule : IContractRequestRule {
        public ContractRequestStatus EvaluateTake(ContractRequestContext context, bool isOfferKnown) {
            ContractRequestStatus common = EvaluateCommon(context);
            if (common != ContractRequestStatus.Allowed)
                return common;

            if (context.HasActiveContract)
                return ContractRequestStatus.AlreadyActive;

            return isOfferKnown ? ContractRequestStatus.Allowed : ContractRequestStatus.UnknownOffer;
        }

        public ContractRequestStatus EvaluateDecline(ContractRequestContext context) {
            ContractRequestStatus common = EvaluateCommon(context);
            if (common != ContractRequestStatus.Allowed)
                return common;

            return context.HasActiveContract ? ContractRequestStatus.Allowed : ContractRequestStatus.NoActiveContract;
        }

        private static ContractRequestStatus EvaluateCommon(ContractRequestContext context) {
            if (context.IsBuildPhase == false)
                return ContractRequestStatus.NotBuildPhase;

            return context.HasBoardAccess ? ContractRequestStatus.Allowed : ContractRequestStatus.NoBoardAccess;
        }
    }
}
