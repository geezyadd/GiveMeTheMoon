using Features.FlybyModule.Scripts.Configuration;
using UnityEngine;

namespace Features.FlybyModule.Scripts.Core {
    // Server: draws a random pass from the configuration: any course, above or below, the crossing gap plus the passing
    // ship's own half height.
    public sealed class FlybyPathPlanner {
        private const float FULL_TURN_DEGREES = 360f;

        private readonly FlybyConfiguration _flybyConfiguration;
        private readonly FlybyPathRule _flybyPathRule;

        public FlybyPathPlanner(FlybyConfiguration flybyConfiguration, FlybyPathRule flybyPathRule) {
            _flybyConfiguration = flybyConfiguration;
            _flybyPathRule = flybyPathRule;
        }

        public FlybyPath Plan(float shipHalfHeight) {
            float heightSign = Random.value < _flybyConfiguration.AboveChance ? 1f : -1f;
            float distance = shipHalfHeight + Random.Range(_flybyConfiguration.MinCrossingGapMeters, _flybyConfiguration.MaxCrossingGapMeters);
            return _flybyPathRule.Build(Random.Range(0f, FULL_TURN_DEGREES), _flybyConfiguration.PassHalfLengthMeters,
                _flybyConfiguration.RelativeSpeed, heightSign * distance);
        }
    }
}
