namespace Features.ContractModule.Scripts.Core {
    public interface IContractRequestRule {
        public ContractRequestStatus EvaluateTake(ContractRequestContext context, bool isOfferKnown);
        public ContractRequestStatus EvaluateDecline(ContractRequestContext context);
    }
}
