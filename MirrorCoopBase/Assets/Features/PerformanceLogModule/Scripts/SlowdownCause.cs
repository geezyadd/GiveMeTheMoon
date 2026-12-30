namespace Features.PerformanceLogModule {
    public enum SlowdownCause {
        Unknown,
        // The processor itself ran slower: heat, a battery saving mode.
        SlowerProcessor,
        OtherPrograms,
        VideoCard,
        MainThread,
        RenderThread
    }
}
