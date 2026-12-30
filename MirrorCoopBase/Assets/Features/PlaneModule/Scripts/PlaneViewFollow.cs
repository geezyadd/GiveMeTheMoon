using UnityEngine;

namespace Features.PlaneModule {
    // The pilot's camera has a weight: as the plane turns or speeds up, the camera is left behind a little and catches up, so
    // on the screen the plane goes to the side it turns to.
    public sealed class PlaneViewFollow {
        private const float SmoothSeconds = 0.12f;
        private const float BoostSmoothSeconds = 0.15f;

        private readonly PlaneViewFollowSettings _settings;
        private Vector3 _cameraVelocity;
        private Vector3 _speed;
        private float _boostSpeed;

        // Of the camera from its place behind the plane, in the world, metres.
        public Vector3 Offset { get; private set; }

        // The boost's share the camera has moved back for.
        public float BoostShare { get; private set; }

        public PlaneViewFollow(PlaneViewFollowSettings settings, Vector3 velocity) {
            _settings = settings;
            _cameraVelocity = velocity;
        }

        public void Step(Vector3 velocity, float boostShare, float deltaTime) {
            if (deltaTime <= 0f)
                return;

            BoostShare = Mathf.SmoothDamp(BoostShare, boostShare, ref _boostSpeed, BoostSmoothSeconds, Mathf.Infinity, deltaTime);
            _cameraVelocity = Vector3.Lerp(_cameraVelocity, velocity, 1f - Mathf.Exp(-deltaTime / _settings.CatchUpSeconds));
            Vector3 wanted = Vector3.ClampMagnitude((_cameraVelocity - velocity) * _settings.LagSeconds, _settings.MostMetres);
            Offset = Vector3.SmoothDamp(Offset, wanted, ref _speed, SmoothSeconds, Mathf.Infinity, deltaTime);
        }
    }
}
