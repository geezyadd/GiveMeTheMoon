using System;
using UnityEngine;
using Zenject;

namespace Features.PerformanceLogModule {
    // Writes how fast the game runs on this computer and what holds it back, from the launch to the end, in every build.
    public sealed class PerformanceLogSystem : IInitializable, ITickable, IDisposable {
        private readonly PerformanceLog _log;
        private readonly ComputerReport _computer;
        private readonly SettingsReport _settings;
        private readonly WindowReport _window;
        private readonly FrameNumbersReader _numbers;
        private readonly FrameReport _frames;
        private readonly HitchReport _hitches;
        private readonly SlowdownReport _slowdowns;
        private readonly SessionSummary _summary;
        private bool _isOpen;

        public PerformanceLogSystem(PerformanceLog log, ComputerReport computer, SettingsReport settings, WindowReport window,
            FrameNumbersReader numbers, FrameReport frames, HitchReport hitches, SlowdownReport slowdowns,
            SessionSummary summary) {
            _log = log;
            _computer = computer;
            _settings = settings;
            _window = window;
            _numbers = numbers;
            _frames = frames;
            _hitches = hitches;
            _slowdowns = slowdowns;
            _summary = summary;
        }

        public void Initialize() {
            _isOpen = true;
            _log.Open();
            _computer.Write();
            _window.Begin();
            _settings.Begin();
            _numbers.Begin();
            Application.quitting += End;
        }

        public void Dispose() =>
            End();

        public void Tick() {
            if (_isOpen == false)
                return;

            float seconds = Time.unscaledDeltaTime;
            FrameNumbers numbers = _numbers.Read(seconds);
            _window.Tick();
            _summary.Add(seconds, numbers);
            _frames.Tick(seconds, numbers);
            _slowdowns.Tick(seconds, numbers);
            _hitches.Tick(seconds, numbers, _slowdowns.UsualSeconds);
        }

        private void End() {
            if (_isOpen == false)
                return;

            _isOpen = false;
            Application.quitting -= End;
            _slowdowns.End();
            _summary.Write();
            _settings.End();
            _window.End();
            _numbers.End();
            _log.Close();
        }
    }
}
