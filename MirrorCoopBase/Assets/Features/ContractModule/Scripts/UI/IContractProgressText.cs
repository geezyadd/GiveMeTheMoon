namespace Features.ContractModule.Scripts.UI {
    public interface IContractProgressText {
        // The active contract's current step for the HUD; empty while it has none to show.
        public string Describe();
    }
}
