namespace Features.PerformanceLogModule {
    // What is known of a frame. Times are milliseconds, loads percent of the whole processor.
    public enum FrameNumber {
        MainThread,
        RenderThread,
        VideoCard,
        // Development builds and the editor only, 0 elsewhere.
        Physics,
        ShaderBuilding,
        FixedSteps,
        Collections,
        Batches,
        ShaderPasses,
        ThousandTriangles,
        RenderScale,
        NearRocks,
        FarRocks,
        Crystals,
        BrokenRocks,
        // The time of a sum that never changes: longer means the processor itself runs slower.
        FixedSum,
        GameLoad,
        OthersLoad
    }
}
