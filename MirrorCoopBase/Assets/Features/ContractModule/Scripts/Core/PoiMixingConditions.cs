namespace Features.ContractModule.Scripts.Core {
    // What a contract's points are mixed for: the live players and the flight of the run (its LoopIndex).
    public readonly struct PoiMixingConditions {
        public int AlivePlayers { get; }
        public int LoopIndex { get; }

        public PoiMixingConditions(int alivePlayers, int loopIndex) {
            AlivePlayers = alivePlayers;
            LoopIndex = loopIndex;
        }
    }
}
