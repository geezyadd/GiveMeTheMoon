namespace Features.DiveTutorialModule.Gathering {
    public enum DiveGatheringPhase {
        // The crew is still on its way.
        Waiting = 0,
        // Someone is near the platform: everyone is called onto it.
        Gathering = 1,
        // The whole crew stood on it together; it is over for the run.
        Gathered = 2
    }
}
