using UnityEngine;

namespace Features.DiveModule {
    // One chain of rocks: a spiral round the chain's axis. Seen from the platform it opens all the way, wide right
    // from its start (the opening), so every turn lies outside the one before it, while it also leads away from the platform.
    public sealed class DiveAsteroidSpiral {
        private readonly DiveAsteroidFieldConfiguration _configuration;
        private readonly Quaternion _facing;
        private readonly float _startAngle;

        public DiveAsteroidSpiral(DiveAsteroidFieldConfiguration configuration, int chain, float turn) {
            _configuration = configuration;
            _facing = Quaternion.LookRotation(DiveAsteroidChains.Direction(chain, configuration.ChainCount,
                configuration.ChainMaxHeight, turn));
            _startAngle = DiveAsteroidChains.GOLDEN_ANGLE * chain;
        }

        // From the platform's middle. Share: 0 at the platform's end of the chain, 1 at its far end.
        public Vector3 Point(float share) {
            float around = _startAngle + Mathf.PI * 2f * _configuration.ChainSpiralTurns * share;
            float open = _configuration.ChainSpiralAngle * Mathf.Deg2Rad * Mathf.Pow(share, _configuration.ChainSpiralOpening);
            Vector3 direction = new(Mathf.Cos(around) * Mathf.Sin(open), Mathf.Sin(around) * Mathf.Sin(open),
                Mathf.Cos(open));
            return _facing * direction * Mathf.Lerp(_configuration.InnerRadius, _configuration.OuterRadius, share);
        }
    }
}
