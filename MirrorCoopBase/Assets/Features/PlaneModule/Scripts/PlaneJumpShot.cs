using UnityEngine;

namespace Features.PlaneModule {
    // The shot goes on after the push-off: the camera leaves the plane together with the player and keeps them in the same place
    // of the frame, while its spin goes over into coming level and the plane flies on past it.
    public sealed class PlaneJumpShot {
        private const float MaxPitch = 50f;
        // Further than this from level it goes on the way it spins and not back.
        private const float TurnBackDegrees = 120f;

        private readonly Quaternion _startRotation;
        private readonly Vector3 _eyeFromPlayer;
        private readonly Vector3 _spinAxis;
        private readonly float _spinDegrees;
        private readonly Vector3 _levelAxis;
        private readonly float _levelDegrees;
        private readonly float _settleSeconds;
        private float _seconds;

        public bool IsLevel => _seconds >= _settleSeconds;

        // The spin is the plane's at the push-off, degrees a second around this axis in the world.
        public PlaneJumpShot(Pose eye, Vector3 player, Vector3 spinAxis, float spinDegrees, float settleSeconds) {
            _startRotation = eye.rotation;
            _eyeFromPlayer = eye.position - player;
            _spinAxis = spinAxis;
            _spinDegrees = spinDegrees;
            _settleSeconds = settleSeconds;

            Vector3 look = eye.rotation.eulerAngles;
            Quaternion level = Quaternion.Euler(Mathf.Clamp(Mathf.DeltaAngle(0f, look.x), -MaxPitch, MaxPitch), look.y, 0f);
            (level * Quaternion.Inverse(eye.rotation)).ToAngleAxis(out float degrees, out _levelAxis);
            _levelDegrees = Mathf.DeltaAngle(0f, degrees);
            bool isAgainstSpin = Vector3.Dot(_levelAxis * _levelDegrees, spinAxis * spinDegrees) < 0f;
            if (isAgainstSpin && Mathf.Abs(_levelDegrees) > TurnBackDegrees)
                _levelDegrees -= 360f * Mathf.Sign(_levelDegrees);
        }

        public Pose Step(Vector3 player, float deltaTime) {
            _seconds = Mathf.Min(_settleSeconds, _seconds + deltaTime);
            float share = _seconds / _settleSeconds;
            // Begins at the spin's own speed and is back at nothing by the end.
            float spun = _spinDegrees * _seconds * (1f - share) * (1f - share);
            Quaternion turn = Quaternion.AngleAxis(_levelDegrees * Mathf.SmoothStep(0f, 1f, share), _levelAxis)
                              * Quaternion.AngleAxis(spun, _spinAxis);
            return new Pose(player + turn * _eyeFromPlayer, turn * _startRotation);
        }
    }
}
