using System;
using UnityEngine.SceneManagement;

namespace Features.PerformanceLogModule {
    // The whole launch in one line for the menu and the lobby, and one for the dive, which is what matters.
    public sealed class SessionSummary {
        private const string DIVE_SCENE = "DiveScene";
        private const float PART_SECONDS = 5f;

        private sealed class Part {
            public readonly FrameLimiterTally Limiters = new();
            public readonly FrameNumbers Sums = new();
            public double Seconds;
            public long Frames;
            public float SlowestFps = float.MaxValue;
            public int Hitches;
            public int Slowdowns;
            public float StretchSeconds;
            public int StretchFrames;
        }

        private readonly PerformanceLog _log;
        private readonly Part _dive = new();
        private readonly Part _elsewhere = new();
        private Part _now;

        public SessionSummary(PerformanceLog log) {
            _log = log;
            _now = _elsewhere;
        }

        public void Add(float seconds, FrameNumbers numbers) {
            _now = SceneManager.GetSceneByName(DIVE_SCENE).isLoaded ? _dive : _elsewhere;
            _now.Seconds += seconds;
            _now.Frames++;
            _now.Sums.Add(numbers);
            _now.Limiters.Add(FrameLimiterRule.Of(numbers), seconds);
            _now.StretchSeconds += seconds;
            _now.StretchFrames++;
            if (_now.StretchSeconds < PART_SECONDS)
                return;

            _now.SlowestFps = Math.Min(_now.SlowestFps, _now.StretchFrames / _now.StretchSeconds);
            _now.StretchSeconds = 0f;
            _now.StretchFrames = 0;
        }

        public void CountHitch() =>
            _now.Hitches++;

        public void CountSlowdown() =>
            _now.Slowdowns++;

        public void Write() {
            Write("menu_and_lobby", _elsewhere);
            Write("dive", _dive);
        }

        private void Write(string where, Part part) {
            if (part.Frames == 0)
                return;

            string slowest = part.SlowestFps < float.MaxValue ? Math.Round(part.SlowestFps).ToString("0") : "?";
            _log.Write("summary", $"where={where} minutes={part.Seconds / 60d:0.0} fps={part.Frames / Math.Max(part.Seconds, 0.001d):0} slowest_5s_fps={slowest} held_by={part.Limiters.Format()} video_card_ms={part.Sums.Text(FrameNumber.VideoCard, "0.0", part.Frames)} main_thread_ms={part.Sums.Text(FrameNumber.MainThread, "0.0", part.Frames)} render_thread_ms={part.Sums.Text(FrameNumber.RenderThread, "0.0", part.Frames)} resolution={part.Sums.Text(FrameNumber.RenderScale, "0", part.Frames)}% hitches={part.Hitches} slowdowns={part.Slowdowns}");
        }
    }
}
