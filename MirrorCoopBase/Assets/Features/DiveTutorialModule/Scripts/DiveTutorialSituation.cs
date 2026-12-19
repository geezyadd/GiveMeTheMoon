namespace Features.DiveTutorialModule {
    // What the local player does with the rocks now.
    public readonly struct DiveTutorialSituation {
        public bool IsStanding { get; }
        // The feet are bound for a spot on the rock: the fast flight of a held button.
        public bool IsFlyingToStand { get; }
        public bool IsNearRock { get; }
        // The rope would hook a rock now: the crosshair is on it.
        public bool IsAimedAtRock { get; }
        // How long the rope has been on a rock, seconds; below 0 = it is not.
        public float HookedSeconds { get; }

        public DiveTutorialSituation(bool isStanding, bool isFlyingToStand, bool isNearRock, bool isAimedAtRock,
                                     float hookedSeconds) {
            IsStanding = isStanding;
            IsFlyingToStand = isFlyingToStand;
            IsNearRock = isNearRock;
            IsAimedAtRock = isAimedAtRock;
            HookedSeconds = hookedSeconds;
        }
    }
}
