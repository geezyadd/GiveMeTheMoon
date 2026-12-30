using Features.CharacterMovableModule.Scripts.Body;
using UnityEngine;
using Zenject;

namespace Features.CharacterMovableModule.Scripts.Landing {
    // Each physics step on every peer that simulates the body: after a flight (a drift, a rope's pull, not a jump) looks
    // for the floor ahead (FloorLandingTrace) and tells the movement's FloorLanding that the body comes down on it, then
    // that it has landed. A fast body goes over in a somersault first (FloorFlip): weightless, down at the floor right at
    // its end. On the peer that simulates the body for real it also moves and brakes it on the way, and brakes the
    // landed body softly (the movement's catch slide) while it slides or runs its speed out (LandedMotion). Each peer judges its own body, so nothing goes over the network.
    // Runs before the movement, whose brake would stop a body that has just touched down in one step, and after the
    // ragdoll's ground sensor.
    [DefaultExecutionOrder(-20)]
    public sealed class FloorLandingWatch : MonoBehaviour {
        // The floor lost for a moment on the way down (a gap, a seam) does not end the approach.
        private const float LostFloorSeconds = 0.15f;
        // Slower than this along the floor, metres per second, the body keeps facing where it looks.
        private const float MinFacingSpeed = 2f;
        // A walk input weaker than this is none.
        private const float MinWish = 0.1f;
        // A thrown body touches down falling no faster than this, metres per second.
        private const float ThrownTouchFallSpeed = 2f;

        [SerializeField] private CharacterMovableBase _movable;

        private readonly FloorLandingTrace _trace = new();
        private readonly FloorFlip _flip = new();

        private FloorEdgeClearance _edge;
        private FloorLandingConfiguration _configuration;
        private LandedMotion _landed;
        private bool _hasFlown;
        private float _airSeconds;
        private float _lostSeconds;
        private float _flipFallLimit;
        private bool _isWaitingToFlip;

        [Inject]
        private void InjectDependencies(FloorLandingConfiguration configuration) {
            _configuration = configuration;
            _landed = new LandedMotion(configuration);
            _edge = new FloorEdgeClearance(_trace);
        }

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
            _isWaitingToFlip = false;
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
            _isWaitingToFlip = false;
        }

        private void TouchDown(FloorLanding landing) {
            // Lying down already, it slides, unless it has hit something on the way and has no speed left for that.
            Vector3 velocity = _movable.DrivenBody.Velocity;
            bool isSlide = landing.IsSlidingIn && SpeedAlongFloor(velocity) >= _configuration.SlideLostSpeed;
            FloorLandingEnd end = isSlide ? FloorLandingEnd.Slide : EndAt(velocity);
            landing.SlideTurnPerSecond = _configuration.SlideTurnPerSecond;
            landing.Land(end);
            _landed.Begin(end, landing.IsFlip);
            landing.SlideBraking = _landed.SlideBraking;
            if (_movable.SimulatesSelf)
                _movable.BeginLandedBrake(_configuration.LandedBrakeMaxSeconds, _configuration.TakeOverBraking);
        }

        private void TickLanded() {
            if (_movable.SimulatesSelf)
                _movable.DrivenBody.AddVelocityChange(BrakeToSlide(_movable.DrivenBody.Velocity));

            if (_movable.FloorLanding.IsSliding && FacingAlong(_movable.DrivenBody.Velocity) is { } slideYaw)
                _movable.FloorLanding.Face(slideYaw);

            bool isWalking = _movable.ActiveControls.ReadWish().sqrMagnitude > MinWish * MinWish;
            _landed.Step(SpeedAlongFloor(_movable.DrivenBody.Velocity), isWalking, _movable.IsCatchSliding,
                _movable.IsSupported, Time.fixedDeltaTime);
            _movable.FloorLanding.GoOn(_landed.Phase);
            _movable.FloorLanding.SlideBraking = _landed.SlideBraking;
            if (_landed.IsOver)
                End();
        }

        private FloorLandingEnd EndAt(Vector3 velocity) =>
            FloorLandingRule.EndAt(SpeedAlongFloor(velocity), _configuration.RunOutMinSpeed, _configuration.SlideMinSpeed);

        // With speed left the body goes straight over into the slide or the run: the knees do not give in for it.
        private void SettleToStand(Vector3 velocity) {
            if (EndAt(velocity) == FloorLandingEnd.Stand)
                _movable.FloorLanding.Settle();
        }

        private static float SpeedAlongFloor(Vector3 velocity) =>
            new Vector2(velocity.x, velocity.z).magnitude;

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
                    out float floorHeight, _isWaitingToFlip)) {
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

            if (landing.IsFlip || _isWaitingToFlip)
                return;

            if (distance <= velocity.magnitude * _configuration.SettleLeadSeconds)
                SettleToStand(velocity);

            if (_movable.SimulatesSelf == false)
                return;

            float allowed = FloorLandingRule.AllowedSpeed(distance, _configuration.TouchSpeed, _configuration.Braking);
            body.AddVelocityChange(FloorLandingRule.Brake(velocity, allowed, _configuration.MaxBraking, Time.fixedDeltaTime));
        }

        private void BeginApproach(FloorLanding landing, Vector3 velocity, float distance, float floorHeight) {
            _isWaitingToFlip = false;
            bool isFlip = velocity.magnitude >= _configuration.FlipMinSpeed;
            if (isFlip == false) {
                landing.Approach(false, FacingAlong(velocity));
                return;
            }

            float seconds = FloorFlip.SecondsTo(distance, velocity.magnitude, _configuration.FlipMinSeconds,
                _configuration.FlipMaxSeconds);
            float drop = _movable.DrivenBody.Position.y - floorHeight - _configuration.StandHeight;
            bool canReach = FloorFlip.CanReach(drop, seconds, _configuration.FlipMaxFallSpeed);
            // From here it would be slowed down far over the floor and end the somersault in the air: it flies on for now.
            _isWaitingToFlip = canReach == false && drop > _configuration.FastFlipStartHeight;
            if (_isWaitingToFlip)
                return;

            _flipFallLimit = canReach ? _configuration.FlipMaxFallSpeed : Mathf.Max(_configuration.FlipMaxFallSpeed, -velocity.y);
            Vector3 along = new Vector3(velocity.x, 0f, velocity.z).normalized;
            float touchFloor = _trace.HighestFloorAt(_movable.DrivenBody.Position + velocity.normalized * distance, along,
                floorHeight, _configuration);
            BeginFlip(landing, velocity, seconds, touchFloor + _configuration.StandHeight);
        }

        private void BeginFlip(FloorLanding landing, Vector3 way, float seconds, float touchHeight) {
            landing.Approach(true, FacingAlong(way));
            landing.FlipSeconds = seconds;
            _flip.Begin(seconds, touchHeight);
            _edge.Begin(touchHeight - _configuration.StandHeight);
            _movable.SetFlipping(true);
        }

        private static float? FacingAlong(Vector3 way) =>
            SpeedAlongFloor(way) >= MinFacingSpeed ? Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg : null;

        private void Flip() {
            _flip.Tick(Time.fixedDeltaTime);
            _movable.FloorLanding.FlipShare = _flip.Share;
            if (_flip.SecondsLeft <= _configuration.SettleLeadSeconds)
                SettleToStand(_movable.DrivenBody.Velocity);
            IMovableBody body = _movable.DrivenBody;
            // Only over the floor: lying down it is lower and would hit the edge.
            if (_flip.Share >= FloorFlipTurn.UprightShare && _flip.SecondsLeft <= _configuration.SlideLeadSeconds
                && EndAt(body.Velocity) == FloorLandingEnd.Slide && _trace.IsOverFloor(body.Position, _configuration, out _))
                _movable.FloorLanding.SlideIn();

            bool isHeld = _flip.IsOver && _movable.FloorLanding.Thrown.HasValue == false
                          && _edge.Holds(body.Position, body.Velocity, _configuration, Time.fixedDeltaTime);
            if (_flip.IsOver && isHeld == false) {
                EndFlip();
                return;
            }

            if (_movable.SimulatesSelf == false)
                return;

            Vector3 velocity = body.Velocity;
            // Lying down it comes in lower than on its feet.
            Vector3 position = body.Position + (_movable.FloorLanding.IsSlidingIn ? Vector3.up * _configuration.SlideInDrop : Vector3.zero);
            if (_movable.FloorLanding.Thrown is { } arc) {
                body.AddVelocityChange(arc.Acceleration(position, velocity, _flip.SecondsLeft) * Time.fixedDeltaTime);
                return;
            }

            _flip.RaiseTo(_edge.FloorAhead(body.Position, velocity, _configuration) + _configuration.StandHeight);
            float fall = Mathf.Min(_flip.VerticalSpeed(position.y, _flipFallLimit),
                _configuration.EdgeMaxLiftSpeed) - velocity.y;
            // Short of the floor it must not slow down, or it would come down before the edge.
            bool isOverFloor = _trace.IsOverFloor(body.Position, _configuration, out _);
            body.AddVelocityChange(Vector3.up * fall + (isOverFloor ? BrakeToSlide(velocity) : Vector3.zero));
        }

        // Landed at once, not on the next supported step: the walk's brake would stop the body in between.
        private void EndFlip() {
            _movable.SetFlipping(false);
            if (_movable.FloorLanding.IsSlidingIn && _movable.SimulatesSelf)
                DropToSlide(_movable.DrivenBody);
            else if (_movable.FloorLanding.Thrown.HasValue && _movable.SimulatesSelf)
                SoftenFall(_movable.DrivenBody);
            if (_trace.IsOverFloor(_movable.DrivenBody.Position, _configuration, out _))
                TouchDown(_movable.FloorLanding);
        }

        // The feet touch at the end of the arc: the knees take the fall, the body does not bounce off the floor.
        private void SoftenFall(IMovableBody body) =>
            body.AddVelocityChange(Vector3.up * Mathf.Max(-ThrownTouchFallSpeed - body.Velocity.y, 0f));

        // The rest of the way down onto its side is short, but from a standstill it would take long.
        private void DropToSlide(IMovableBody body) =>
            body.AddVelocityChange(Vector3.up * (-_configuration.SlideTouchFallSpeed - body.Velocity.y));

        private Vector3 BrakeToSlide(Vector3 velocity) =>
            FloorLandingRule.Brake(new Vector3(velocity.x, 0f, velocity.z), _configuration.SlideSpeed,
                _configuration.FlipBraking, Time.fixedDeltaTime);
    }
}
