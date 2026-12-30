namespace Features.PerformanceLogModule {
    // What the frame waited for the longest: that is what makes the game faster or slower.
    public enum FrameLimiter {
        // The build does not measure the times.
        Unknown,
        VideoCard,
        // The game's scripts, physics and animation.
        MainThread,
        // Handing the picture over to the video card: many batches.
        RenderThread,
        // Nothing: VSync or the player's FPS limit holds the pace.
        FpsLimit
    }
}
