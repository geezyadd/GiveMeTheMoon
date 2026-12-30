using System;
using System.Linq;

namespace Features.PerformanceLogModule {
    // How much of the time each thing held the frames back.
    public sealed class FrameLimiterTally {
        private static readonly FrameLimiter[] LIMITERS = (FrameLimiter[])Enum.GetValues(typeof(FrameLimiter));

        private const float LEAST_SHARE = 0.005f;

        private readonly float[] _seconds = new float[LIMITERS.Length];

        public void Add(FrameLimiter limiter, float seconds) =>
            _seconds[(int)limiter] += seconds;

        public void Clear() =>
            Array.Clear(_seconds, 0, _seconds.Length);

        // "VideoCard:84%,MainThread:16%", the longest first.
        public string Format() {
            float all = _seconds.Sum();
            if (all <= 0f)
                return FrameLimiter.Unknown.ToString();

            return string.Join(",", LIMITERS.Where(limiter => _seconds[(int)limiter] / all >= LEAST_SHARE)
                .OrderByDescending(limiter => _seconds[(int)limiter])
                .Select(limiter => $"{limiter}:{Math.Round(100f * _seconds[(int)limiter] / all)}%"));
        }
    }
}
