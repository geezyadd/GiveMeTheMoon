using Features.DiveModule.Binding;
using UnityEngine;

namespace Features.DiveModule.Leading {
    // Server: one rock flying off a blow: a jerk away from it, big rocks slower, tumbling, both braked soon.
    internal sealed class DiveRockBounce {
        private readonly Rigidbody _body;
        private readonly DiveBindingSlamShape _shape;
        private readonly Vector3 _spin;

        public DiveRockBounce(Rigidbody body, float size, Vector3 away, DiveBindingSlamShape shape) {
            _body = body;
            _shape = shape;
            _spin = Vector3.Cross(away, Random.onUnitSphere).normalized * shape.BounceSpinOf(size);
            body.linearVelocity = away * shape.BounceSpeedOf(size);
        }

        public void Step(float secondsSinceBlow, float deltaTime) {
            _body.linearVelocity *= _shape.BrakeOver(deltaTime);
            _body.angularVelocity = _spin * _shape.SpinLeftAt(secondsSinceBlow);
        }
    }
}
