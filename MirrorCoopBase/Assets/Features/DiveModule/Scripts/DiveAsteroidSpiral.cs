using UnityEngine;

namespace Features.DiveModule {
    // One chain of rocks: a spiral round the chain's axis. Seen from the platform it opens evenly, so every turn lies
    // outside the one before it, while it also leads away from the platform.
    public sealed class DiveAsteroidSpiral {
        private const int SAMPLES = 128;

        private readonly DiveAsteroidFieldConfiguration _configuration;
        private readonly Quaternion _facing;
        private readonly float _startAngle;
        private readonly float[] _lengths = new float[SAMPLES + 1];

        public DiveAsteroidSpiral(DiveAsteroidFieldConfiguration configuration, int chain, float turn) {
            _configuration = configuration;
            _facing = Quaternion.LookRotation(DiveAsteroidChains.Direction(chain, configuration.ChainCount,
                configuration.ChainMaxHeight, turn));
            _startAngle = DiveAsteroidChains.GOLDEN_ANGLE * chain;
            Vector3 last = Point(0f);
            for (int i = 1; i <= SAMPLES; i++) {
                Vector3 point = Point(i / (float)SAMPLES);
                _lengths[i] = _lengths[i - 1] + Vector3.Distance(last, point);
                last = point;
            }
        }

        // From the platform's middle. Share: 0 at the platform's end of the chain, 1 at its far end.
        public Vector3 Point(float share) {
            float around = _startAngle + Mathf.PI * 2f * _configuration.ChainSpiralTurns * share;
            float open = _configuration.ChainSpiralAngle * Mathf.Deg2Rad * share;
            Vector3 direction = new(Mathf.Cos(around) * Mathf.Sin(open), Mathf.Sin(around) * Mathf.Sin(open),
                Mathf.Cos(open));
            return _facing * direction * Mathf.Lerp(_configuration.InnerRadius, _configuration.OuterRadius, share);
        }

        // The share of this rock in the row of the chain's rocks: steps along the curve that grow evenly toward its
        // far end.
        public float ShareOf(int index, int count) {
            float part = (index + 0.5f) / count;
            float growth = _configuration.ChainStepGrowth - 1f;
            float length = (part + growth * part * part * 0.5f) / (1f + growth * 0.5f) * _lengths[SAMPLES];
            int next = 1;
            while (next < SAMPLES && _lengths[next] < length)
                next++;
            return (next - 1 + Mathf.InverseLerp(_lengths[next - 1], _lengths[next], length)) / SAMPLES;
        }
    }
}
