namespace Features.ContractModule.Scripts.UI {
    // The active contract section of the board window.
    public readonly struct ContractActiveDisplay {
        public string Title { get; }
        public string Details { get; }
        public bool HasContract { get; }
        public bool IsDeclineEnabled { get; }
        public string DeclineBlockedReason { get; }

        public ContractActiveDisplay(string title, string details, bool hasContract, bool isDeclineEnabled, string declineBlockedReason) {
            Title = title;
            Details = details;
            HasContract = hasContract;
            IsDeclineEnabled = isDeclineEnabled;
            DeclineBlockedReason = declineBlockedReason;
        }
    }
}
