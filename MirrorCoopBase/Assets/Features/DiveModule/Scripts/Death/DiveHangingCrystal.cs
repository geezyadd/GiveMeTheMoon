using UnityEngine;

namespace Features.DiveModule.Death {
    // A crystal hanging in space, as data: how it was thrown out and how it turns. Where it is follows from its age.
    public readonly struct DiveHangingCrystal {
        // Which of the crystal prefabs it looks like.
        public readonly int Look;
        public readonly float Length;
        private readonly Vector3 _origin;
        private readonly Vector3 _velocity;
        private readonly Quaternion _turn;
        private readonly Vector3 _spinAxis;
        private readonly float _spinSpeed;

        // Spin: its direction is the axis, its length the degrees a second.
        public DiveHangingCrystal(int look, float length, Vector3 origin, Vector3 velocity, Quaternion turn, Vector3 spin) {
            Look = look;
            Length = length;
            _origin = origin;
            _velocity = velocity;
            _turn = turn;
            _spinSpeed = spin.magnitude;
            _spinAxis = _spinSpeed > 0f ? spin / _spinSpeed : Vector3.up;
        }

        public Vector3 Spin => _spinAxis * _spinSpeed;

        public Vector3 PositionAt(float age, float slowdownSeconds) =>
            DiveCrystalPath.Thrown(_origin, _velocity, slowdownSeconds, age);

        public Quaternion RotationAt(float age) =>
            Quaternion.AngleAxis(_spinSpeed * age, _spinAxis) * _turn;
    }
}
