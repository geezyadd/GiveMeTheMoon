using UnityEngine;

namespace Features.PlaneModule {
    // The slow first moment of an explosion, for what is only seen of it.
    public sealed class PlaneBurstPace {
        private readonly float _slowShare;
        private readonly float _slowSeconds;
        private float _passed;

        // 1: the usual pace.
        public float Share => _passed >= _slowSeconds
            ? 1f
            : Mathf.Lerp(_slowShare, 1f, Mathf.Pow(_passed / _slowSeconds, 3f));

        public PlaneBurstPace(PlaneBurstSettings settings) {
            _slowShare = settings.SlowShare;
            _slowSeconds = settings.SlowSeconds;
        }

        public void Step(float deltaTime) =>
            _passed += deltaTime;
    }
}
