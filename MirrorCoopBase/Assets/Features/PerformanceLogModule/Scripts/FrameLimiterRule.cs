using UnityEngine;

namespace Features.PerformanceLogModule {
    public static class FrameLimiterRule {
        // Busy for less than this share of the time the limit gives: the limit holds the pace.
        private const float LIMITED_SHARE = 0.9f;
        private const float MILLISECONDS = 1000f;

        // Milliseconds; limit: the shortest frame VSync or the FPS limit allows, 0 with neither.
        public static FrameLimiter Of(float mainThread, float renderThread, float videoCard, float limit) {
            float busiest = Mathf.Max(mainThread, renderThread, videoCard);
            if (busiest <= 0f)
                return FrameLimiter.Unknown;

            if (busiest < limit * LIMITED_SHARE)
                return FrameLimiter.FpsLimit;

            return videoCard >= busiest ? FrameLimiter.VideoCard
                : mainThread >= busiest ? FrameLimiter.MainThread
                : FrameLimiter.RenderThread;
        }

        public static FrameLimiter Of(FrameNumbers numbers) =>
            Of(numbers[FrameNumber.MainThread], numbers[FrameNumber.RenderThread], numbers[FrameNumber.VideoCard], LimitNow());

        // VSync is stronger than the FPS limit.
        private static float LimitNow() {
            double refreshRate = Screen.currentResolution.refreshRateRatio.value;
            if (QualitySettings.vSyncCount > 0 && refreshRate > 0d)
                return (float)(MILLISECONDS * QualitySettings.vSyncCount / refreshRate);

            return Application.targetFrameRate > 0 ? MILLISECONDS / Application.targetFrameRate : 0f;
        }
    }
}
