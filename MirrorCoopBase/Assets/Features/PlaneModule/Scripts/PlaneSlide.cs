using UnityEngine;

namespace Features.PlaneModule {
    // The way of an armoured plane along a surface it did not break: to the side it was already going to, a little off it.
    public sealed class PlaneSlide {
        // Less of the way than this along the surface is a hit straight on.
        private const float LEAST_ALONG = 0.05f;
        // The view closer to straight at the surface than this leads nowhere along it.
        private const float LEAST_STEER = 0.3f;

        private readonly PlaneSlideSettings _settings;

        private Vector3 _normal;
        private float _secondsLeft;

        public bool IsOn => _secondsLeft > 0f;
        public float NoseDegreesPerSecond => _settings.NoseDegreesPerSecond;
        public Vector3 Direction { get; private set; }

        public PlaneSlide(PlaneSlideSettings settings) =>
            _settings = settings;

        // It touches a surface; the normal looks out of it. Returns the velocity it goes on with.
        public Vector3 Touch(Vector3 velocity, Vector3 up, Vector3 normal) {
            // Touching again, it goes on to the same side.
            Vector3 way = IsOn ? Direction : velocity.normalized;
            Vector3 along = Vector3.ProjectOnPlane(way, normal);
            if (along.magnitude < LEAST_ALONG)
                along = Vector3.ProjectOnPlane(up, normal);

            _normal = normal;
            _secondsLeft = _settings.Seconds;
            Direction = OffSurface(along);

            float into = -Vector3.Dot(velocity, normal);
            if (into <= 0f)
                return velocity;

            float speed = velocity.magnitude;
            return Direction * Mathf.Max(_settings.LeastSpeed, speed * Mathf.Lerp(1f, _settings.HeadOnSpeedShare, into / speed));
        }

        // A physics step: the view leads it along the surface.
        public void Step(Vector3 viewDirection, float deltaTime) {
            _secondsLeft -= deltaTime;
            Vector3 along = Vector3.ProjectOnPlane(viewDirection, _normal);
            if (along.magnitude > LEAST_STEER)
                Direction = Vector3.RotateTowards(Direction, OffSurface(along),
                    _settings.SteerDegreesPerSecond * Mathf.Deg2Rad * deltaTime, 0f);
        }

        private Vector3 OffSurface(Vector3 along) =>
            (along.normalized + _normal * _settings.AwayShare).normalized;
    }
}
