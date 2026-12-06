using Features.WatcherModule.Configuration;
using Features.WatcherModule.Core;
using UnityEngine;
using Zenject;

namespace Features.WatcherModule.Body {
    // The server's flight of one watcher, every frame, in ship space (its local space under the ship): the brain says
    // where to go (Steer / Hold), or throws it (a slap) or lets it sink (death); this moves it there smoothly with
    // WatcherFlightRule. Clients never command it: their copy follows the synced transform.
    public sealed class WatcherMotor : MonoBehaviour {
        // Slower than this it keeps its facing instead of turning to its course.
        private const float FACE_COURSE_SPEED = 0.5f;
        private const float TWO_PI = Mathf.PI * 2f;

        private IWatcherFlightRule _watcherFlightRule;
        private WatcherConfiguration _watcherConfiguration;

        private WatcherMotorMode _mode;
        private Vector3 _velocity;
        private Vector3 _target;
        private bool _isGoal;
        private float _maxSpeed;
        private Vector3 _facing;
        private float _drag;
        private float _weavePhase;

        public Vector3 LocalPosition => transform.localPosition;
        public Vector3 LocalVelocity => _velocity;

        [Inject]
        private void InjectDependencies(IWatcherFlightRule watcherFlightRule, WatcherConfiguration watcherConfiguration) {
            _watcherFlightRule = watcherFlightRule;
            _watcherConfiguration = watcherConfiguration;
        }

        private void Awake() =>
            _weavePhase = Random.value * TWO_PI;

        private void Update() {
            float deltaTime = Time.deltaTime;
            if (_mode == WatcherMotorMode.None || deltaTime <= 0f)
                return;

            if (_mode == WatcherMotorMode.Steer)
                StepSteer(deltaTime);
            else
                _velocity *= Mathf.Exp(-_drag * deltaTime);

            transform.localPosition += _velocity * deltaTime;
            Face(deltaTime);
        }

        // Fly toward a point; a goal is slowed down onto, a point on the way is flown through. Faces its course.
        public void Steer(Vector3 target, bool isGoal, float maxSpeed) {
            _mode = WatcherMotorMode.Steer;
            _target = target;
            _isGoal = isGoal;
            _maxSpeed = maxSpeed;
            _facing = Vector3.zero;
        }

        // Stay at a point (it is a goal) facing the given way.
        public void Hold(Vector3 point, Vector3 facing) {
            Steer(point, true, _watcherConfiguration.FlySpeed);
            _facing = facing;
        }

        // Thrown at a velocity that slows down by the drag; no steering until the next Steer.
        public void Throw(Vector3 velocity, float drag) {
            _mode = WatcherMotorMode.Drift;
            _velocity = velocity;
            _drag = drag;
            _facing = Vector3.zero;
        }

        public void Sink(float speed) {
            _mode = WatcherMotorMode.Drift;
            _velocity = Vector3.down * speed;
            _drag = 0f;
        }

        private void StepSteer(float deltaTime) {
            _weavePhase += TWO_PI * _watcherConfiguration.WeaveFrequency * deltaTime;
            WatcherSteeringLimits limits = new(_maxSpeed, _watcherConfiguration.Acceleration, _watcherConfiguration.TurnRateDegrees * Mathf.Deg2Rad,
                _watcherConfiguration.SlowDownDistance, _watcherConfiguration.WeaveShare, _watcherConfiguration.WeaveFadeDistance);
            _velocity = _watcherFlightRule.Steer(_velocity, _target - transform.localPosition, _isGoal, _weavePhase, limits, deltaTime);
        }

        // Thrown or sinking it keeps the facing it had: a tumble would only spin it round.
        private void Face(float deltaTime) {
            if (_mode == WatcherMotorMode.Drift)
                return;

            Vector3 forward = _facing.sqrMagnitude > 0f ? _facing : _velocity;
            if (_facing.sqrMagnitude <= 0f && _velocity.magnitude < FACE_COURSE_SPEED)
                return;

            WatcherFacingLimits limits = new(_watcherConfiguration.FaceSharpness, _watcherConfiguration.BankPerDegree,
                _watcherConfiguration.MaxBankDegrees, _watcherConfiguration.MaxPitchDegrees);
            transform.localRotation = _watcherFlightRule.Face(transform.localRotation, forward, limits, deltaTime);
        }
    }
}
