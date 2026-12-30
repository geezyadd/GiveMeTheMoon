using System;
using Unity.Profiling;
using UnityEngine;

namespace Features.PerformanceLogModule {
    // A line every few seconds: the frames per second, what held them back, how much there was to draw and to work out.
    public sealed class FrameReport {
        private const float REPORT_SECONDS = 5f;
        private const float BYTES_IN_MEGABYTE = 1024f * 1024f;

        private readonly PerformanceLog _log;
        private readonly FrameStats _stats = new();
        private readonly FrameNumbers _sums = new();
        private readonly FrameLimiterTally _limiters = new();

        public FrameReport(PerformanceLog log) =>
            _log = log;

        public void Tick(float seconds, FrameNumbers numbers) {
            _stats.Add(seconds);
            _sums.Add(numbers);
            _limiters.Add(FrameLimiterRule.Of(numbers), seconds);
            if (_stats.Seconds < REPORT_SECONDS)
                return;

            Write();
            _stats.Clear();
            _sums.Clear();
            _limiters.Clear();
        }

        private void Write() {
            _stats.Finish();
            _log.Write("frames", $"fps={_stats.AverageFps:0} low_1%={_stats.OnePercentLowFps:0} worst_ms={_stats.WorstMilliseconds:0} held_by={_limiters.Format()} video_card_ms={Average(FrameNumber.VideoCard, "0.0")} main_thread_ms={Average(FrameNumber.MainThread, "0.0")} render_thread_ms={Average(FrameNumber.RenderThread, "0.0")} resolution={Average(FrameNumber.RenderScale)}%");
            _log.Write("work", $"batches={Average(FrameNumber.Batches)} shader_passes={Average(FrameNumber.ShaderPasses)} triangles_k={Average(FrameNumber.ThousandTriangles)} near_rocks={Average(FrameNumber.NearRocks)} far_rocks={Average(FrameNumber.FarRocks)} crystals={Average(FrameNumber.Crystals)} broken={Total(FrameNumber.BrokenRocks)} physics_steps={Average(FrameNumber.FixedSteps, "0.0")} physics_ms={Average(FrameNumber.Physics, "0.0")} collections={Total(FrameNumber.Collections)} memory_mb={UsedMegabytes():0} scripts_memory_mb={GC.GetTotalMemory(false) / BYTES_IN_MEGABYTE:0} processor_game={Average(FrameNumber.GameLoad)}% processor_others={Average(FrameNumber.OthersLoad)}% fixed_sum_ms={Average(FrameNumber.FixedSum, "0.000")} battery={ComputerReport.Battery}");
        }

        private string Average(FrameNumber number, string format = "0") =>
            _sums.Text(number, format, _stats.Frames);

        private string Total(FrameNumber number) =>
            _sums.Text(number, "0");

        // What the system gives the game, the video driver's part too.
        private static float UsedMegabytes() {
            using ProfilerRecorder memory = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "System Used Memory");
            return memory.Valid ? memory.CurrentValue / BYTES_IN_MEGABYTE : 0f;
        }
    }
}
