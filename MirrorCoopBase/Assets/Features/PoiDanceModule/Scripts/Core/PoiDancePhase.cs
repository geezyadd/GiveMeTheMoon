namespace Features.PoiDanceModule.Core {
    public enum PoiDancePhase {
        None = 0,
        // Nobody dances: the button starts a round once every live player is on the dance floor.
        Waiting = 1,
        // The dummy dances; the round is judged at its end (with the grace time for the clients' late signal).
        Round = 2,
        // The round was passed: a short pause, then the next one.
        Passed = 3,
        // Someone failed: the floor was blown away; the round starts again by itself once everyone is back.
        Failed = 4,
        // Every round passed: the crew may dance to the chorus a while, no more checks.
        Chorus = 5,
        Completed = 6
    }
}
