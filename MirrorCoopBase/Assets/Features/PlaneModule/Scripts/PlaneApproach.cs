using UnityEngine;

namespace Features.PlaneModule {
    // The plane's way to the player who called it, by time alone, so it is the same on every peer: it comes up from below,
    // levels out where the rope catches it, and gathers its flying speed on a straight course while the player gets in.
    public sealed class PlaneApproach {
        private readonly PlaneBoardingSettings _settings;
        private readonly Quaternion _course;
        private readonly Vector3 _forward;
        private readonly Vector3 _down;
        private readonly Vector3 _passOffset;
        private readonly Vector3 _drift;
        private readonly float _driftSeconds;
        private readonly float _startSpeed;
        private readonly float _depth;
        private readonly float _flightSpeed;

        private Vector3 _start;

        private float AfterSeconds => _settings.Seconds - _settings.ApproachSeconds;

        public PlaneApproach(PlaneRide ride, PlaneBoardingSettings settings, float flightSpeed) {
            _settings = settings;
            _course = ride.Rotation;
            _forward = ride.Rotation * Vector3.forward;
            _down = ride.Rotation * Vector3.down;
            _passOffset = ride.PassOffset;
            _startSpeed = ride.IsClimbing ? settings.ClimbSpeed : settings.ApproachSpeed;
            _depth = ride.IsClimbing ? settings.ClimbDepth : settings.SwoopDepth;
            _flightSpeed = flightSpeed;
            _start = ride.Position;
            _driftSeconds = ride.IsStanding ? settings.WalkStopSeconds : settings.DriftSeconds;
            _drift = ride.Velocity * _driftSeconds;
        }

        // How far the called player drifts on from where they were by this time.
        public Vector3 Drift(float seconds) =>
            _drift * (1f - Mathf.Exp(-seconds / _driftSeconds));

        public Vector3 Velocity(float seconds) {
            float left = Mathf.Max(0f, 1f - seconds / _settings.ApproachSeconds);
            return _forward * Speed(seconds) - _down * (2f * _depth * left / _settings.ApproachSeconds);
        }

        public Pose PoseAt(float seconds) {
            float left = Mathf.Max(0f, 1f - seconds / _settings.ApproachSeconds);
            Vector3 position = _start + _drift + _passOffset + _forward * Along(seconds) + _down * (_depth * left * left);
            return new Pose(position, left > 0f ? Quaternion.LookRotation(Velocity(seconds), _course * Vector3.up) : _course);
        }

        public void Shift(Vector3 delta) =>
            _start += delta;

        // Metres along the course from the point where the rope catches it, minus before it.
        private float Along(float seconds) {
            float past = seconds - _settings.ApproachSeconds;
            if (past < 0f)
                return past * (_settings.PassSpeed + Speed(seconds)) * 0.5f;

            float share = Mathf.Min(past / AfterSeconds, 1f);
            float inTime = share * AfterSeconds * (_settings.PassSpeed + (_flightSpeed - _settings.PassSpeed) * share * share / 3f);
            return inTime + Mathf.Max(0f, past - AfterSeconds) * _flightSpeed;
        }

        // It stays slow while the player is on the rope and speeds up toward the end.
        private float Speed(float seconds) {
            if (seconds < _settings.ApproachSeconds)
                return Mathf.Lerp(_startSpeed, _settings.PassSpeed, seconds / _settings.ApproachSeconds);

            float share = Mathf.Clamp01((seconds - _settings.ApproachSeconds) / AfterSeconds);
            return Mathf.Lerp(_settings.PassSpeed, _flightSpeed, share * share);
        }
    }
}
