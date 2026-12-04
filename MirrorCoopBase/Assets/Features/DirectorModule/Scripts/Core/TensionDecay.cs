using Features.DirectorModule.Data;
using Features.DirectorModule.Scripts.Configuration;

namespace Features.DirectorModule.Scripts.Core {
    // Lets the tension fall: it starts falling a while after it last rose, whoever raised it.
    public sealed class TensionDecay {
        private const float RISE_EPSILON = 0.0001f;

        private readonly DirectorConfiguration _directorConfiguration;
        private readonly TensionModel _tensionModel;
        private float _lastTension;
        private float _sinceRise;

        public TensionDecay(DirectorConfiguration directorConfiguration, TensionModel tensionModel) {
            _directorConfiguration = directorConfiguration;
            _tensionModel = tensionModel;
        }

        public void Reset() {
            _lastTension = _tensionModel.Tension;
            _sinceRise = 0f;
        }

        public void Tick(float deltaTime) {
            if (_tensionModel.Tension > _lastTension + RISE_EPSILON)
                _sinceRise = 0f;
            else
                _sinceRise += deltaTime;

            if (_sinceRise >= _directorConfiguration.DecayDelaySeconds)
                _tensionModel.SetTension(_tensionModel.Tension - _directorConfiguration.DecayPerSecond * deltaTime);

            _lastTension = _tensionModel.Tension;
        }
    }
}
