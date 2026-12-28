using Features.CharacterMovableModule.Scripts.Body;
using Features.FloatingControllerModule;
using UnityEngine;
using Zenject;

namespace Features.GrappleModule {
    // Each physics step on the owner's peer, a player whose feet are planted on the hooked rock is held at its standing
    // spot: the planted point plus the stand height along the surface's normal, riding the rock as it drifts and turns
    // (GrapplePlantSpring); a body flying in from afar is braked to nearly a stop
    // before its spot. To a flying top (RopeTop) the body rides the top's carrier all the way, so the whole flight is against
    // it. Copies follow their owner's packets.
    public sealed class GrapplePlantHold : MonoBehaviour {
        // How fast the planted point's measured speed settles, seconds (a client sees the rock move once a frame).
        private const float SPOT_SPEED_SECONDS = 0.1f;
        // This close to its spot the body has landed.
        private const float LANDED_DISTANCE = 0.1f;

        [SerializeField] private PlayerGrapple _grapple;

        private GrappleConfiguration _configuration;
        private GrappleRope _rope;
        private Vector3 _lastSpot;
        private Vector3 _spotVelocity;
        private ICarrier _riddenCarrier;
        private bool _hasSpot;
        private double _pullTime;
        // Still flying in: the hold does not damp the speed toward the rock until the body stops closing in (it hit the
        // rock) or reaches its spot.
        private bool _isLanding;

        [Inject]
        private void InjectDependencies(GrappleConfiguration configuration, GrappleRope rope) {
            _configuration = configuration;
            _rope = rope;
        }

        private void OnDisable() {
            _grapple.Ride(null);
            _hasSpot = false;
            _isLanding = false;
        }

        private void FixedUpdate() {
            if (_configuration == null || _grapple.isOwned == false
                || _grapple.TryGetPlant(out Vector3 point, out Vector3 normal) == false) {
                if (_configuration != null && _grapple.isOwned)
                    _grapple.Ride(null);
                _hasSpot = false;
                _isLanding = false;
                return;
            }

            IMovableBody body = _grapple.Body;
            if (body == null || body.IsKinematic) {
                _hasSpot = false;
                return;
            }

            // A new hook is a new flight: the jump from the old spot to the new one is no speed.
            double pullTime = _grapple.Anchor.PullTime;
            if (pullTime.Equals(_pullTime) == false)
                _hasSpot = false;
            _pullTime = pullTime;

            RopeTop top = _grapple.TryGetRock(out RockGround rock) ? rock.Top : null;
            _grapple.Ride(top != null ? top.Carrier : null);
            // Riding, the body's speed is the one against the carrier, and so is the spot's.
            ICarrier carrier = top != null && ReferenceEquals(body.Rider?.Carrier, top.Carrier) ? top.Carrier : null;
            if (ReferenceEquals(carrier, _riddenCarrier) == false)
                _hasSpot = false;
            _riddenCarrier = carrier;
            Pose frame = carrier != null ? carrier.PoseBefore : Pose.identity;

            Vector3 spot = point + normal * _configuration.PlantStandHeight;
            Vector3 spotInFrame = CarrierMotion.ToLocalPoint(frame, spot);
            float deltaTime = Time.fixedDeltaTime;
            if (_hasSpot) {
                Vector3 measured = CarrierMotion.ToWorldDirection(frame, spotInFrame - _lastSpot) / deltaTime;
                _spotVelocity = Vector3.Lerp(_spotVelocity, measured, 1f - Mathf.Exp(-deltaTime / SPOT_SPEED_SECONDS));
            } else {
                _spotVelocity = Vector3.zero;
                _isLanding = true;
            }

            _lastSpot = spotInFrame;
            _hasSpot = true;
            if (top != null)
                spot = top.AimAt(body.Position, spot);
            Vector3 toSpot = spot - body.Position;
            float closing = toSpot.sqrMagnitude > 0.000001f
                ? Vector3.Dot(body.Velocity - _spotVelocity, toSpot.normalized)
                : 0f;
            if (_isLanding && (closing <= 0f || toSpot.magnitude <= LANDED_DISTANCE))
                _isLanding = false;

            Vector3 hold = _isLanding
                ? GrapplePlantSpring.Landing(body.Position, body.Velocity, spot, _spotVelocity,
                    _configuration.PlantStiffness, _configuration.PlantDamping, _configuration.PlantMaxAcceleration)
                : GrapplePlantSpring.Acceleration(body.Position, body.Velocity, spot, _spotVelocity,
                    _configuration.PlantStiffness, _configuration.PlantDamping, _configuration.PlantMaxAcceleration);
            body.AddAcceleration(GrapplePlantSpring.Brake(body.Position, body.Velocity, spot, _spotVelocity, hold,
                _configuration.PlantApproachBraking * FlightPace(), _configuration.PlantApproachEndSpeed,
                _configuration.PlantMaxBrake, deltaTime));
        }

        // A faster rope flies the body faster too: it brakes later and harder, and lands at the same speed as ever.
        private float FlightPace() =>
            _rope.ReelSpeedOf(_grapple.Reach) / _configuration.ReelSpeed;
    }
}
