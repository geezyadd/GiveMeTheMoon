namespace Features.GameCoreModule.Contracts {
    public enum RunJoinWindow {
        None = 0,
        NoRun = 1,
        AtStation = 2,
        InFlight = 3,
        // The map takes players at any moment (the dive).
        AlwaysOpen = 4
    }
}
