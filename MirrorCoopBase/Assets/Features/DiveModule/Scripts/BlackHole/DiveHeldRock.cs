using Features.DiveModule.Binding;
using Features.DiveModule.Leading;
using Features.DiveModule.Pooling;
using UnityEngine;

namespace Features.DiveModule.BlackHole {
    // Server: one rock on its orbit round a black hole. Its velocity and spin are set every physics step, from its own
    // ones to the orbit's, so nothing jerks it.
    internal sealed class DiveHeldRock {
        private readonly DiveBlackHoleSwirl _swirl;
        private readonly DiveAsteroid _asteroid;
        private readonly DiveRockTicket _ticket;
        private readonly Vector3 _firstVelocity;
        private readonly Vector3 _firstSpin;
        private readonly Vector3 _spinAxis;
        private readonly float _size;
        private Vector3 _axis;
        private Vector3 _lastSpin;
        private float _seconds;
        private DiveRockBounce _bounce;

        public DiveHeldRock(DiveAsteroidHealth rock, Rigidbody body, DiveBlackHoleSwirl swirl, Vector3 center, Vector3 up) {
            Rock = rock;
            _ticket = new DiveRockTicket(rock);
            Body = body;
            _swirl = swirl;
            _size = rock.transform.localScale.x;
            _firstVelocity = body.linearVelocity;
            _firstSpin = body.angularVelocity;
            _axis = swirl.OrbitAxis(body.position - center, up, Random.onUnitSphere);
            _spinAxis = (_axis * 0.5f + Random.onUnitSphere).normalized;
            // Its idle spin would fight the tumbling.
            if (body.TryGetComponent(out _asteroid))
                _asteroid.ServerHoldSpin();
        }

        public DiveAsteroidHealth Rock { get; }
        public Rigidbody Body { get; }
        public bool IsThere => _ticket.IsThere && Rock.IsAlive;

        public void Lead(Vector3 center, float reach, float maxInnerRadius, float deltaTime) {
            if (Body.isKinematic)
                return;

            _seconds += deltaTime;
            Vector3 offset = Body.position - center;
            Vector3 axis = DiveBlackHoleSwirl.KeptAcross(_axis, offset);
            if (axis != Vector3.zero)
                _axis = axis;

            float hold = _swirl.HoldAt(_seconds);
            Vector3 orbit = _swirl.VelocityAt(offset, _axis, _size, reach, maxInnerRadius, _swirl.PullTimesOf(reach));
            Body.linearVelocity = Vector3.Lerp(_firstVelocity, orbit, hold);
            _lastSpin = Vector3.Lerp(_firstSpin, _spinAxis * _swirl.SpinAt(offset.magnitude, _size, reach), hold);
            Body.angularVelocity = _lastSpin;
        }

        // The closing hole throws it out.
        public void ThrowOut(Vector3 center, DiveBindingSlamShape burst) {
            if (Body.isKinematic)
                return;

            Vector3 offset = Body.position - center;
            _bounce = new DiveRockBounce(Body, _size, offset == Vector3.zero ? Random.onUnitSphere : offset.normalized, burst);
        }

        // The hole is closed: the rock drifts on by itself, only its tumbling dies down slowly; one thrown out is braked.
        public void Calm(float secondsSinceClosed, float deltaTime) {
            if (Body.isKinematic)
                return;

            if (_bounce != null)
                _bounce.Step(secondsSinceClosed, deltaTime);
            else
                Body.angularVelocity = _lastSpin * _swirl.SpinLeftAt(secondsSinceClosed);
        }

        public void LetGo() {
            if (_ticket.IsThere && _asteroid != null)
                _asteroid.ServerReleaseSpin();
        }
    }
}
