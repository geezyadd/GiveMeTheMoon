namespace Features.PoiDanceModule.Core {
    public enum PoiDanceTickResult {
        None = 0,
        RoundStarted = 1,
        RoundPassed = 2,
        // Everyone on the floor is thrown off.
        RoundFailed = 3,
        // Nobody of the round is alive any more: back to waiting, the passed rounds stay.
        Stopped = 4,
        Completed = 5
    }
}
