using Features.CharacterMovableModule.Scripts.Body;
using UnityEngine;
using Zenject;

namespace Features.CharacterMovableModule.Scripts.Landing {
    // Each physics step on every peer that simulates the body: after a flight (a drift, a rope's pull, not a jump) looks
    // for the floor ahead (FloorLandingTrace) and tells the movement's FloorLanding that the body comes down on it, then
    // that it has landed. A fast body goes over in a somersault first (FloorFlip): weightless, down at the floor right at
    // its end. On the peer that simulates the body for real it also moves and brakes it on the way, and lets the landed
    // body slide on (the movement's catch slide). Each peer judges its own body, so nothing goes over the network.
    // Runs before the movement, whose brake would stop a body that has just touched down in one step, and after the
    // ragdoll's ground sensor.
    [DefaultExecutionOrder(-20)]
    public sealed class FloorLandingWatch : MonoBehaviour {
        // The floor lost for a moment on the way down (a gap, a seam) does not end the approach.
        private const float LostFloorSeconds = 0.15f;
        // Slower than this along the floor, metres per second, the body keeps facing where it looks.
        private const float MinFacingSpeed = 2f;
        // A thrown body touches down falling no faster than this, metres per second.
        private const float ThrownTouchFallSpeed = 2f;

        [SerializeField] private CharacterMovableBase _movable;

        private readonly FloorLandingTrace _trace = new();
        private readonly FloorFlip _flip = new();

        private FloorLandingConfiguration _configuration;
        private bool _hasFlown;
        private float _airSeconds;
        private float _lostSeconds;
        private float _landedSecondsLeft;

        [Inject]
        private void InjectDependencies(FloorLandingConfiguration configuration) =>
            _configuration = configuration;

        private void OnDisable() =>
            StartOver();

        private void FixedUpdate() {
            if (_configuration == null || CanLand() == false) {
                StartOver();
                return;
            }

            if (_movable.IsFlipping)
                Flip();
            else if (_movable.IsSupported)
                Stand();
            else
                Fly();
        }

        private bool CanLand() =>
            _movable.ActiveControls != null && _movable.DrivenBody.IsKinematic == false && _movable.IsHeld == false
            && _movable.IsKnockedDown == false && _movable.SurfaceStance.IsActive == false
            && _movable.FloorLanding.IsBoundElsewhere == false;

        private void StartOver() {
            _hasFlown = false;
            _airSeconds = 0f;
            End();
        }

        private void End() {
            _movable.FloorLanding.Clear();
            _movable.SetFlipping(false);
        }

        private void Stand() {
            FloorLanding landing = _movable.FloorLanding;
            if (landing.IsApproaching)
                TouchDown(landing);
            else if (landing.IsLanded)
                TickLanded();

            _hasFlown = false;
            _airSeconds = 0f;
            _lostSeconds = 0f;
        }

        private void TouchDown(FloorLanding landing) {
            landing.Land();
            _landedSecondsLeft = landing.IsFlip ? _configuration.FlipLandSeconds : _configuration.LandSeconds;
            if (_movable.SimulatesSelf)
                _movable.BeginCatchSlide();
        }

        private void TickLanded() {
            if (_movable.SimulatesSelf)
                _movable.DrivenBody.AddVelocityChange(BrakeToSlide(_movable.DrivenBody.Velocity));

            _landedSecondsLeft -= Time.fixedDeltaTime;
            if (_landedSecondsLeft <= 0f)
                End();
        }

        private void Fly() {
            _airSeconds += Time.fixedDeltaTime;
            _hasFlown |= _movable.IsDrifting || _movable.IsLaunched || _movable.IsPulled;
            FloorLanding landing = _movable.FloorLanding;
            // A bump under a landed body does not end the landing, only its time does.
            if (landing.IsLanded) {
                TickLanded();
                return;
            }

            IMovableBody body = _movable.DrivenBody;
            if (landing.Thrown.HasValue && landing.IsApproaching == false) {
                BeginFlip(landing, landing.Thrown.Value.Touch - body.Position, landing.Thrown.Value.Seconds,
                    landing.Thrown.Value.Touch.y);
                return;
            }

            if (_hasFlown && landing.IsClimbing == false && _airSeconds >= _configuration.MinFlightSeconds
                && _trace.TryFindTouchdown(body.Position, body.Velocity, _configuration, out float distance,
                    out float floorHeight)) {
                _lostSeconds = 0f;
                Approach(landing, body, distance, floorHeight);
                return;
            }

            if (landing.IsApproaching == false)
                return;

            _lostSeconds += Time.fixedDeltaTime;
            if (_lostSeconds >= LostFloorSeconds)
                End();
        }

        private void Approach(FloorLanding landing, IMovableBody body, float distance, float floorHeight) {
            Vector3 velocity = body.Velocity;
            if (landing.IsApproaching == false)
                BeginApproach(landing, velocity, distance, floorHeight);

            if (landing.IsFlip)
                return;

            if (distance <= velocity.magnitude * _configuration.SettleLeadSeconds)
                landing.Settle();

            if (_movable.SimulatesSelf == false)
                return;

            float allowed = FloorLandingRule.AllowedSpeed(distance, _configuration.TouchSpeed, _configuration.Braking);
            body.AddVelocityChange(FloorLandingRule.Brake(velocity, allowed, _configuration.MaxBraking, Time.fixedDeltaTime));
        }

        private void BeginApproach(FloorLanding landing, Vector3 velocity, float distance, float floorHeight) {
            bool isFlip = velocity.magnitude >= _configuration.FlipMinSpeed;
            if (isFlip == false) {
                landing.Approach(false, FacingAlong(velocity));
                return;
            }

            float seconds = FloorFlip.SecondsTo(distance, velocity.magnitude, _configuration.FlipMinSeconds,
                _configuration.FlipMaxSeconds);
            BeginFlip(landing, velocity, seconds, floorHeight + _configuration.StandHeight);
        }

        private void BeginFlip(FloorLanding landing, Vector3 way, float seconds, float touchHeight) {
            landing.Approach(true, FacingAlong(way));
            _flip.Begin(seconds, touchHeight);
            _movable.SetFlipping(true);
        }

        private static float? FacingAlong(Vector3 way) =>
            new Vector2(way.x, way.z).magnitude >= MinFacingSpeed ? Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg : null;

        private void Flip() {
            _flip.Tick(Time.fixedDeltaTime);
            _movable.FloorLanding.FlipShare = _flip.Share;
            if (_flip.SecondsLeft <= _configuration.SettleLeadSeconds)
                _movable.FloorLanding.Settle();

            if (_flip.IsOver) {
                EndFlip();
                return;
            }

            if (_movable.SimulatesSelf == false)
                return;

            IMovableBody body = _movable.DrivenBody;
            Vector3 velocity = body.Velocity;
            if (_movable.FloorLanding.Thrown is { } arc) {
                body.AddVelocityChange(arc.Acceleration(body.Position, velocity, _flip.SecondsLeft) * Time.fixedDeltaTime);
                return;
            }

            float fall = _flip.VerticalSpeed(body.Position.y, _configuration.FlipMaxFallSpeed) - velocity.y;
            // Short of the floor it must not slow down, or it would come down before the edge.
            bool isOverFloor = _trace.IsOverFloor(body.Position, _configuration, out _);
            body.AddVelocityChange(Vector3.up * fall + (isOverFloor ? BrakeToSlide(velocity) : Vector3.zero));
        }

        // Landed at once, not on the next supported step: the walk's brake would stop the body in between.
        private void EndFlip() {
            _movable.SetFlipping(false);
            if (_movable.FloorLanding.Thrown.HasValue && _movable.SimulatesSelf)
                SoftenFall(_movable.DrivenBody);
            if (_trace.IsOverFloor(_movable.DrivenBody.Position, _configuration, out _))
                TouchDown(_movable.FloorLanding);
        }

        // The feet touch at the end of the arc: the knees take the fall, the body does not bounce off the floor.
        private void SoftenFall(IMovableBody body) =>
            body.AddVelocityChange(Vector3.up * Mathf.Max(-ThrownTouchFallSpeed - body.Velocity.y, 0f));

        private Vector3 BrakeToSlide(Vector3 velocity) =>
            FloorLandingRule.Brake(new Vector3(velocity.x, 0f, velocity.z), _configuration.SlideSpeed,
                _configuration.FlipBraking, Time.fixedDeltaTime);
    }
}
