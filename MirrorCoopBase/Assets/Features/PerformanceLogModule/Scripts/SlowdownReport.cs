using System;
using System.Linq;
using UnityEngine;

namespace Features.PerformanceLogModule {
    // A stretch of slow frames: every number before it and during it, and a guess at whose fault it was: the game's, the
    // video card's or the computer's own (it slowed its processor down, other programs took it).
    public sealed class SlowdownReport {
        // A frame this long is a loading: what is usual starts anew after it.
        private const float LOADING_SECONDS = 0.5f;
        private const float USUAL_FOLLOW_SECONDS = 3f;
        private const float LEAST_WRITTEN_SECONDS = 0.25f;

        private static readonly FrameNumber[] NUMBERS = (FrameNumber[])Enum.GetValues(typeof(FrameNumber));

        private readonly PerformanceLog _log;
        private readonly SessionSummary _summary;
        private readonly SlowdownDetector _detector = new();
        private readonly FrameNumbers _usual = new();
        private readonly FrameNumbers _sums = new();
        private readonly FrameNumbers _most = new();
        private bool _hasUsual;
        private int _frames;
        private float _worstSeconds;

        public SlowdownReport(PerformanceLog log, SessionSummary summary) {
            _log = log;
            _summary = summary;
        }

        // The usual frame; 0 until it is known.
        public float UsualSeconds => _detector.UsualSeconds;

        public void Tick(float seconds, FrameNumbers numbers) {
            if (seconds >= LOADING_SECONDS) {
                End();
                _detector.Clear();
                _hasUsual = false;
                return;
            }

            SlowdownChange change = _detector.Add(seconds);
            if (change == SlowdownChange.Started)
                Begin();
            else if (change == SlowdownChange.Ended)
                Write(_detector.Seconds >= SlowdownDetector.NEW_USUAL_SECONDS ? "it_stays" : "over");

            if (_detector.IsSlow)
                Count(seconds, numbers);
            else
                FollowUsual(seconds, numbers);
        }

        // Writes the one that goes on, if any.
        public void End() {
            if (_detector.IsSlow)
                Write("cut_off");
        }

        private void Begin() {
            _sums.Clear();
            _most.Clear();
            _frames = 0;
            _worstSeconds = 0f;
        }

        private void Count(float seconds, FrameNumbers numbers) {
            _frames++;
            _worstSeconds = Mathf.Max(_worstSeconds, seconds);
            _sums.Add(numbers);
            _most.KeepMost(numbers);
        }

        private void FollowUsual(float seconds, FrameNumbers numbers) {
            _usual.Follow(numbers, _hasUsual ? Mathf.Min(seconds / USUAL_FOLLOW_SECONDS, 1f) : 1f);
            _hasUsual = true;
        }

        private void Write(string how) {
            _hasUsual = false;
            if (_frames == 0 || _detector.Seconds < LEAST_WRITTEN_SECONDS)
                return;

            _summary.CountSlowdown();
            var during = new FrameNumbers();
            during.Follow(_sums, 1f / _frames);
            float frame = _detector.Seconds / _frames;
            _log.Write("slowdown", $"end={how} seconds={_detector.Seconds:0.0} frame_ms={_detector.UsualSeconds * 1000f:0}->{frame * 1000f:0} worst_ms={_worstSeconds * 1000f:0} cause={SlowdownCauseRule.Of(_usual, during)} battery={ComputerReport.Battery}");
            _log.Write("slowdown_numbers", $"(before->during,most) {string.Join(" ", NUMBERS.Select(number => Text(number, during)))}");
        }

        private string Text(FrameNumber number, FrameNumbers during) {
            string format = number == FrameNumber.FixedSum ? "0.000" : "0.0";
            return $"{number}={_usual.Text(number, format)}->{during.Text(number, format)},{_most.Text(number, format)}";
        }
    }
}
