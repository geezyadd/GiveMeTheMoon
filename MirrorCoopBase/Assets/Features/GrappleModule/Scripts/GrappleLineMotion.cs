using UnityEngine;

namespace Features.GrappleModule {
    // The drawn rope's own motion on one peer, frame by frame: it flies out loose to a new hook, shakes once the hook
    // bites, pulls taut over a moment, sags while slack and shakes again as it snaps taut (it says so, for the owner's
    // view kick); with the feet planted it is taut. Looks only: every
    // peer draws its own and nothing goes over the network.
    public sealed class GrappleLineMotion {
        private const float TAUT_SAG = 0.05f;

        private readonly GrappleConfiguration _configuration;
        private float _hookTime = float.NegativeInfinity;
        private bool _isHookWaveDue;
        private float _waveStart = float.NegativeInfinity;
        private float _waveAmplitude;
        private float _peakSag;

        public GrappleLineMotion(GrappleConfiguration configuration) =>
            _configuration = configuration;

        // How far out the rope has flown, 0 to 1 (eased).
        public float Reach { get; private set; }
        public float Sag { get; private set; }
        public float Wave { get; private set; }
        public float WavePhase { get; private set; }
        public float SwayDegrees { get; private set; }

        public void Hook(float now) {
            _hookTime = now;
            _isHookWaveDue = true;
            _waveAmplitude = 0f;
            _peakSag = 0f;
        }

        // Steps the motion for this frame; true when the rope has just snapped taut.
        public bool Advance(float now, float hangingSag, float gap, bool isPlanted) {
            float flown = Mathf.Clamp01((now - _hookTime) / _configuration.LineFlySeconds);
            Reach = 1f - (1f - flown) * (1f - flown);
            if (_isHookWaveDue && flown >= 1f) {
                _isHookWaveDue = false;
                StartWave(now, _configuration.LineHookWave);
            }

            float settle = Mathf.Clamp01((now - _hookTime) / _configuration.LineThrowSettleSeconds);
            float throwSag = Mathf.Min(gap * _configuration.LineThrowSagShare, _configuration.LineThrowMaxSag)
                             * (1f - settle) * (1f - settle);
            float slackSag = Mathf.Min(hangingSag * _configuration.LineSagShare, _configuration.LineMaxSag);
            Sag = isPlanted ? 0f : Mathf.Max(slackSag, throwSag) * Reach;
            bool isSnap = false;
            if (Sag <= TAUT_SAG) {
                if (_peakSag >= _configuration.LineSnapMinSag) {
                    isSnap = true;
                    StartWave(now, Mathf.Min(_peakSag * _configuration.LineSnapWavePerSag, _configuration.LineMaxSnapWave));
                }

                _peakSag = 0f;
            } else {
                _peakSag = Mathf.Max(_peakSag, Sag);
            }

            float age = now - _waveStart;
            float left = Mathf.Clamp01(1f - age / _configuration.LineWaveSeconds);
            Wave = _waveAmplitude * left * left;
            // Before the first shake its age is endless, and the sine of an endless phase is NaN.
            WavePhase = left <= 0f ? 0f : age * _configuration.LineWaveFrequency * 2f * Mathf.PI;
            SwayDegrees = Mathf.Sin(now * _configuration.LineSwaySpeed * 2f * Mathf.PI) * _configuration.LineSwayDegrees;
            return isSnap;
        }

        private void StartWave(float now, float amplitude) {
            _waveStart = now;
            _waveAmplitude = amplitude;
        }
    }
}
