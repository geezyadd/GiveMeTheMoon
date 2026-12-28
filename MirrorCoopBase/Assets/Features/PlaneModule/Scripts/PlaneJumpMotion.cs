using UnityEngine;

namespace Features.PlaneModule {
    // The way out: the player climbs onto the edge of the cabin and leaps over the plane's side, all of it on the plane; only
    // then the plane flies on without them. The clip's own movement comes on top of this.
    public sealed class PlaneJumpMotion {
        private readonly PlaneBoardingSettings _settings;
        private readonly PlaneVehicle _plane;
        private Quaternion _planeRotation;
        private Quaternion _landRotation;
        private Vector3 _planeVelocity;
        private readonly float _exitShare;
        private Vector3 _hips;

        public PlaneJumpMotion(PlaneBoardingSettings settings, PlaneVehicle plane, Vector3 planeVelocity, float exitShare, float yaw) {
            _settings = settings;
            _plane = plane;
            _planeRotation = plane.transform.rotation;
            _landRotation = Quaternion.Euler(0f, yaw, 0f);
            _planeVelocity = planeVelocity;
            _exitShare = exitShare;
            _hips = plane.Seat.position;
        }

        public void Shift(Vector3 delta) =>
            _hips += delta;

        public Pose Step(float seconds, float deltaTime) {
            float flown = seconds - _settings.LeaveSeconds;
            if (flown < 0f && _plane != null) {
                _planeRotation = _plane.transform.rotation;
                _planeVelocity = _plane.FlyAwayVelocity;
                // A spinning plane has turned them meanwhile: they come upright facing where it flies.
                if (_plane.IsSpirallingAway)
                    _landRotation = Quaternion.Euler(0f, _planeRotation.eulerAngles.y, 0f);

                float climbed = Mathf.SmoothStep(0f, 1f, seconds / _settings.ClimbOutSeconds);
                _hips = _plane.Seat.position + _planeRotation * (_settings.ClimbOutOffset * climbed);
                return new Pose(_hips, _planeRotation);
            }

            float slowed = Mathf.SmoothStep(0f, 1f, flown / _settings.SlowDownSeconds);
            float pushLeft = Mathf.Clamp01(1f - flown / Mathf.Max(0.01f, _settings.JumpSeconds - _settings.LeaveSeconds));
            Vector3 velocity = _planeVelocity * Mathf.Lerp(1f, _exitShare, slowed)
                               + _planeRotation * Vector3.up * (_settings.JumpPush * pushLeft);
            _hips += velocity * deltaTime;
            return new Pose(_hips, Quaternion.Slerp(_planeRotation, _landRotation, slowed));
        }
    }
}
