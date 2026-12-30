namespace Features.AbilityModule {
    // How far round the place it goes off an ability takes things.
    public readonly struct AbilityReach {
        // Breakable rocks, by their centre or, with TakesEdges, by their edge.
        public float RockMeters { get; }
        public bool TakesEdges { get; }
        // Its pulling wave drags everything loose it touches, unbreakable rocks and props too.
        public float WaveMeters { get; }

        public AbilityReach(float rockMeters, bool takesEdges, float waveMeters) {
            RockMeters = rockMeters;
            TakesEdges = takesEdges;
            WaveMeters = waveMeters;
        }
    }
}
