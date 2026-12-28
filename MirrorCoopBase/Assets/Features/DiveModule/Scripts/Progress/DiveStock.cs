namespace Features.DiveModule.Progress {
    // What decides which goods the crew can buy: its tier and how many blueprints it has found.
    public readonly struct DiveStock {
        public readonly int Tier;
        public readonly int Blueprints;

        public DiveStock(int tier, int blueprints) {
            Tier = tier;
            Blueprints = blueprints;
        }
    }
}
