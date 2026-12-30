using UnityEngine;

namespace Features.DiveModule {
    // One rock's way from the blast to its place: thrown out fast, slower and slower, tumbling less and less. The
    // server moves its body; at its place the body is loose again.
    public sealed class DiveRockFlight {
        private readonly Rigidbody _body;
        private readonly Vector3 _start;
        private readonly Pose _rest;
        private readonly Vector3 _turnAxis;
        private readonly float _turnDegrees;
        private readonly float _seconds;
        private float _flown;

        public DiveRockFlight(Rigidbody body, Pose rest, Vector3 turnAxis, float turnDegrees, float seconds) {
            _body = body;
            _start = body.position;
            _rest = rest;
            _turnAxis = turnAxis;
            _turnDegrees = turnDegrees;
            _seconds = seconds;
            _body.isKinematic = true;
        }

        // Flies one step on; false once it is over: the rock is at its place, or broken on the way.
        public bool Advance(float seconds) {
            // A broken rock waits switched off in the pool.
            if (_body == null || _body.gameObject.activeInHierarchy == false)
                return false;

            _flown += seconds;
            Pose pose = At(_start, _rest, _turnAxis, _turnDegrees, _flown / _seconds);
            _body.MovePosition(pose.position);
            _body.MoveRotation(pose.rotation);
            if (_flown < _seconds)
                return true;

            _body.isKinematic = false;
            return false;
        }

        public static Pose At(Vector3 start, Pose rest, Vector3 turnAxis, float turnDegrees, float progress) {
            float left = 1f - Mathf.Clamp01(progress);
            left = left * left * left;
            return new Pose(Vector3.Lerp(rest.position, start, left),
                Quaternion.AngleAxis(turnDegrees * left, turnAxis) * rest.rotation);
        }
    }
}
