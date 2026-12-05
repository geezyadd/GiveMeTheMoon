namespace Features.HandHoldModule {
    public readonly struct HandHoldPair {
        public readonly uint FirstId;
        public readonly uint SecondId;

        public HandHoldPair(uint firstId, uint secondId) {
            FirstId = firstId;
            SecondId = secondId;
        }
    }
}
