namespace Features.TelescopeModule.Local {
    // Where the local player's time at a telescope stands: not at one, the screen goes dark to open its view, they look
    // through it, or the screen goes dark again to leave it.
    public enum TelescopeVisitPhase {
        None,
        Entering,
        Observing,
        Leaving,
    }
}
