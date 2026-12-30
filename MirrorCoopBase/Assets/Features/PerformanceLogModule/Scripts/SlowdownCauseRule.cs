namespace Features.PerformanceLogModule {
    // A hint for the reader of the log, the numbers are next to it.
    public static class SlowdownCauseRule {
        private const float SLOWER_PROCESSOR = 1.4f;
        private const float BUSY_OTHERS_PERCENT = 30f;
        private const float BUSIER_OTHERS = 1.5f;

        public static SlowdownCause Of(FrameNumbers before, FrameNumbers during) {
            if (before[FrameNumber.FixedSum] > 0f
                && during[FrameNumber.FixedSum] >= before[FrameNumber.FixedSum] * SLOWER_PROCESSOR)
                return SlowdownCause.SlowerProcessor;

            if (during[FrameNumber.OthersLoad] >= BUSY_OTHERS_PERCENT
                && during[FrameNumber.OthersLoad] > before[FrameNumber.OthersLoad] * BUSIER_OTHERS)
                return SlowdownCause.OtherPrograms;

            return FrameLimiterRule.Of(during[FrameNumber.MainThread], during[FrameNumber.RenderThread],
                during[FrameNumber.VideoCard], limit: 0f) switch {
                FrameLimiter.VideoCard => SlowdownCause.VideoCard,
                FrameLimiter.MainThread => SlowdownCause.MainThread,
                FrameLimiter.RenderThread => SlowdownCause.RenderThread,
                _ => SlowdownCause.Unknown
            };
        }
    }
}
