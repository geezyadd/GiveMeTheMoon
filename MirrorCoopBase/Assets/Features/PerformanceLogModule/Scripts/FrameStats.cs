using System;
using System.Collections.Generic;

namespace Features.PerformanceLogModule {
    // The frame times of a stretch of the game, as frames per second.
    public sealed class FrameStats {
        private const float MILLISECONDS = 1000f;

        private readonly List<float> _seconds = new();

        public int Frames => _seconds.Count;
        public float Seconds { get; private set; }
        public float AverageFps => Seconds > 0f ? Frames / Seconds : 0f;
        public float WorstMilliseconds { get; private set; }
        // Over the slowest hundredth of the frames, at least one: the stutter an average hides.
        public float OnePercentLowFps { get; private set; }

        public void Add(float seconds) {
            if (seconds <= 0f)
                return;

            _seconds.Add(seconds);
            Seconds += seconds;
        }

        // Works out the slow end; call before reading it.
        public void Finish() {
            WorstMilliseconds = 0f;
            OnePercentLowFps = 0f;
            if (Frames == 0)
                return;

            _seconds.Sort();
            WorstMilliseconds = _seconds[Frames - 1] * MILLISECONDS;
            int slow = Math.Max(1, Frames / 100);
            float sum = 0f;
            for (int i = Frames - slow; i < Frames; i++)
                sum += _seconds[i];
            OnePercentLowFps = slow / sum;
        }

        public void Clear() {
            _seconds.Clear();
            Seconds = 0f;
        }
    }
}
