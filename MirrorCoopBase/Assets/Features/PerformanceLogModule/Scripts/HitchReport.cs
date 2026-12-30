using System.Globalization;
using UnityEngine;

namespace Features.PerformanceLogModule {
    // A line for a single long frame: what the game was doing in it. The times of a frame come a few frames later, so the
    // line waits for them.
    public sealed class HitchReport {
        private const float LEAST_SECONDS = 0.06f;
        private const float TIMES_USUAL = 2.5f;
        // Hitches in a row (a loading) are a line a second.
        private const float QUIET_SECONDS = 1f;
        private const int WAIT_FRAMES = 5;
        private const int LOOKED_FRAMES = 10;

        private readonly PerformanceLog _log;
        private readonly SessionSummary _summary;
        private readonly FrameTiming[] _timings = new FrameTiming[LOOKED_FRAMES];
        private string _during;
        private float _seconds;
        private float _quietFor;
        private int _wait;

        public HitchReport(PerformanceLog log, SessionSummary summary) {
            _log = log;
            _summary = summary;
        }

        public void Tick(float seconds, FrameNumbers numbers, float usualSeconds) {
            _quietFor -= seconds;
            if (_wait > 0 && --_wait == 0)
                Write();

            if (seconds < LEAST_SECONDS || seconds < usualSeconds * TIMES_USUAL)
                return;

            _summary.CountHitch();
            if (_quietFor > 0f || _wait > 0)
                return;

            _quietFor = QUIET_SECONDS;
            _seconds = seconds;
            _wait = WAIT_FRAMES;
            _during = string.Format(CultureInfo.InvariantCulture,
                "usual_ms={0:0} broken={1:0} physics_steps={2:0} physics_ms={3:0.0} collections={4:0} shader_building_ms={5:0} crystals={6:0}",
                usualSeconds * 1000f, numbers[FrameNumber.BrokenRocks], numbers[FrameNumber.FixedSteps],
                numbers[FrameNumber.Physics], numbers[FrameNumber.Collections], numbers[FrameNumber.ShaderBuilding],
                numbers[FrameNumber.Crystals]);
        }

        // The hitch is the longest of the last frames.
        private void Write() {
            FrameTiming longest = default;
            uint count = FrameTimingManager.GetLatestTimings(LOOKED_FRAMES, _timings);
            for (int i = 0; i < count; i++)
                if (_timings[i].cpuFrameTime > longest.cpuFrameTime)
                    longest = _timings[i];

            _log.Write("hitch", $"ms={_seconds * 1000f:0} {_during} main_thread_ms={longest.cpuMainThreadFrameTime:0} render_thread_ms={longest.cpuRenderThreadFrameTime:0} video_card_ms={longest.gpuFrameTime:0}");
        }
    }
}
