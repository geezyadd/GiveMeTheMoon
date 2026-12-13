namespace Features.WatcherModule.Core {
    // What a watcher is doing, as every peer's animation needs it (synced by WatcherStateSync).
    public enum WatcherActivity {
        None = 0,
        Fly = 1,
        Gnaw = 2,
        Stunned = 3,
        Dead = 4
    }
}
