using UnityEngine;

namespace Features.DiveModule {
    // One chain of rocks: a spiral round the chain's axis, a line the crew can follow from rock to rock. Seen from the platform it
    // opens all the way, wide right from its start (the opening), so every turn lies outside the one before it, while it also leads away from the platform.
    // It winds as far as the rocks need: each next one stands a given step from the last, whatever their distance from the platform.
    public sealed class DiveAsteroidSpiral {
        private readonly DiveAsteroidFieldConfiguration _configuration;
        private readonly Quaternion _facing;

        // Where round the axis the chain starts, radians.
        public float StartTurn { get; }

        public DiveAsteroidSpiral(DiveAsteroidFieldConfiguration configuration, int chain, float turn) {
            _configuration = configuration;
            _facing = Quaternion.LookRotation(DiveAsteroidChains.Direction(chain, configuration.ChainCount,
                configuration.ChainMaxHeight, turn));
            StartTurn = DiveAsteroidChains.GOLDEN_ANGLE * chain;
        }

        // From the platform's middle. Share: 0 at the platform's end of the chain, 1 at its far end; turn: round the axis, radians.
        public Vector3 Point(float share, float turn) {
            float open = Opening(share);
            Vector3 direction = new(Mathf.Cos(turn) * Mathf.Sin(open), Mathf.Sin(turn) * Mathf.Sin(open),
                Mathf.Cos(open));
            return _facing * direction * Distance(share);
        }

        // How far round the axis the next rock stands so that it is a step from the last one, metres. When the way out alone
        // is longer than the step the spiral does not wind, when it is too long for the turn there the rock stands opposite.
        public float NextTurn(float fromShare, float fromTurn, float toShare, float step) {
            float from = Distance(fromShare);
            float to = Distance(toShare);
            float fromOpen = Opening(fromShare);
            float toOpen = Opening(toShare);
            float round = 2f * from * to * Mathf.Sin(fromOpen) * Mathf.Sin(toOpen);
            if (round < 0.0001f)
                return fromTurn;

            float straight = from * from + to * to - 2f * from * to * Mathf.Cos(fromOpen) * Mathf.Cos(toOpen);
            return fromTurn + Mathf.Acos(Mathf.Clamp((straight - step * step) / round, -1f, 1f));
        }

        private float Opening(float share) =>
            _configuration.ChainSpiralAngle * Mathf.Deg2Rad * Mathf.Pow(share, _configuration.ChainSpiralOpening);

        private float Distance(float share) =>
            Mathf.Lerp(_configuration.InnerRadius, _configuration.OuterRadius, share);
    }
}
