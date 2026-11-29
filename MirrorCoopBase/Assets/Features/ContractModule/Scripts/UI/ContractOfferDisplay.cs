namespace Features.ContractModule.Scripts.UI {
    // One offer row as the board window shows it.
    public readonly struct ContractOfferDisplay {
        public string Name { get; }
        public string Description { get; }
        public string Reward { get; }
        public string PoiCount { get; }
        public bool IsTakeEnabled { get; }
        public string TakeBlockedReason { get; }

        public ContractOfferDisplay(string name, string description, string reward, string poiCount, bool isTakeEnabled, string takeBlockedReason) {
            Name = name;
            Description = description;
            Reward = reward;
            PoiCount = poiCount;
            IsTakeEnabled = isTakeEnabled;
            TakeBlockedReason = takeBlockedReason;
        }
    }
}
