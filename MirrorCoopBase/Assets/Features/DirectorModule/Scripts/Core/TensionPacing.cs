using Features.DirectorModule.Data;
using Features.DirectorModule.Scripts.Configuration;
using UnityEngine;

namespace Features.DirectorModule.Scripts.Core {
    // Steps the phase in the tension model: calm for its length -> build-up until the tension reaches the peak (or its
    // max seconds: a peak comes every round) -> peak for its length -> relief for at least its min seconds and until the
    // tension falls (at most its max) -> calm... The rests (calm, relief) are stretched by RestScale (set by the
    // director from the crew size).
    public sealed class TensionPacing {
        private readonly DirectorConfiguration _directorConfiguration;
        private readonly TensionModel _tensionModel;
        private float _elapsed;
        private float _length;

        public float ElapsedSeconds => _elapsed;
        public float RestScale { get; set; } = 1f;

        public TensionPacing(DirectorConfiguration directorConfiguration, TensionModel tensionModel) {
            _directorConfiguration = directorConfiguration;
            _tensionModel = tensionModel;
        }

        public void Reset() {
            _tensionModel.Reset();
            Enter(TensionPhase.Calm);
        }

        // True when a new phase began this tick.
        public bool Tick(float deltaTime) {
            _elapsed += deltaTime;
            if (IsOver() == false)
                return false;

            Enter(Next(_tensionModel.Phase));
            return true;
        }

        public void Force(TensionPhase phase) =>
            Enter(phase);

        private bool IsOver() {
            DirectorPhaseSettings settings = _directorConfiguration.GetPhase(_tensionModel.Phase);
            return _tensionModel.Phase switch {
                TensionPhase.BuildUp => _tensionModel.Tension >= _directorConfiguration.PeakTension || _elapsed >= settings.MaxSeconds,
                TensionPhase.Relief => (_elapsed >= settings.MinSeconds * Rest() && _tensionModel.Tension <= _directorConfiguration.ReliefEndTension)
                                       || _elapsed >= settings.MaxSeconds * Rest(),
                _ => _elapsed >= _length
            };
        }

        private void Enter(TensionPhase phase) {
            _tensionModel.SetPhase(phase);
            _elapsed = 0f;
            DirectorPhaseSettings settings = _directorConfiguration.GetPhase(phase);
            _length = Random.Range(settings.MinSeconds, settings.MaxSeconds);
            if (phase == TensionPhase.Calm)
                _length *= Rest();
        }

        private float Rest() =>
            Mathf.Max(RestScale, 0f);

        private static TensionPhase Next(TensionPhase phase) =>
            phase switch {
                TensionPhase.Calm => TensionPhase.BuildUp,
                TensionPhase.BuildUp => TensionPhase.Peak,
                TensionPhase.Peak => TensionPhase.Relief,
                _ => TensionPhase.Calm
            };
    }
}
