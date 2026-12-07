using UnityEngine;

namespace Features.ShipModule.Scripts {
    public sealed class ShipFlight {
        private enum Phase {
            Idle,
            Takeoff,
            Cruise,
            Landing
        }

        private const float ARRIVE_DISTANCE = 0.4f;
        private const float ARRIVE_SPEED_SQR = 0.25f;

        private readonly ShipKnockback _knockback = new ShipKnockback();
        private readonly ShipCruiseSpeed _cruiseSpeed = new ShipCruiseSpeed();
        private readonly ShipHoverRock _hoverRock = new ShipHoverRock();

        private ShipFlightSettings _settings;
        private ShipFlightMode _mode = ShipFlightMode.TravelInSpace;
        private Vector3 _from;
        private Vector3 _hover;
        private Vector3 _landTo;
        private Vector3 _position;
        private Vector3 _velocity;
        private Vector3 _routeAnchor;
        private Vector3 _landVelocity;
        private Quaternion _restHeading = Quaternion.identity;
        private Quaternion _landFromHeading = Quaternion.identity;
        private Quaternion _landHeading = Quaternion.identity;
        private float _yaw;
        private float _yawVel;
        private float _bank;
        private float _bankVel;
        private float _steer;
        private float _turn;
        private float _turnVel;
        private float _turnRateMultiplier = 1f;
        private float _dodge;
        private float _dodgeVel;
        private float _dodgeRangeScale = 1f;
        private float _travelSpeed;
        private bool _isHeld;
        private float _holdBrake;
        private IShipTurnLimit _holdTurnLimit;
        private float _takeoffAge;
        private float _takeoffSeconds = 9f;
        private float _landAge;
        private float _landingSeconds = 9f;
        private bool _manualHeading;
        private bool _landed;
        private Phase _phase = Phase.Idle;

        public bool IsActive => _phase != Phase.Idle;
        public bool HasLanded => _landed;
        public bool IsTakeoffComplete => _phase == Phase.Takeoff && _takeoffAge >= _takeoffSeconds;
        public bool AllowsSteer => _phase == Phase.Cruise;
        public ShipFlightMode Mode => _mode;

        public Vector3 Position => _position;
        public Vector3 Velocity => _velocity;
        // The ship's own travel in cruise: its cruise speed along the heading, without knockbacks, dodge or wobble
        // (zero when it stands or flies in place).
        public Vector3 CruiseVelocity {
            get {
                if (_phase != Phase.Cruise || _mode != ShipFlightMode.TravelInSpace)
                    return Vector3.zero;

                Vector3 forward = _restHeading * Vector3.forward;
                forward.y = 0f;
                return forward.sqrMagnitude < 0.0001f ? Vector3.zero : forward.normalized * _cruiseSpeed.Current;
            }
        }
        public Quaternion Rotation { get; private set; } = Quaternion.identity;

        public void BeginTakeoff(
            Vector3 from,
            Vector3 hover,
            Quaternion heading,
            ShipFlightSettings settings,
            float takeoffSeconds,
            float dodgeRangeScale,
            ShipFlightMode mode) {
            _settings = settings;
            _mode = mode == ShipFlightMode.None ? ShipFlightMode.TravelInSpace : mode;
            _from = from;
            _hover = hover;
            _landTo = hover;
            _position = from;
            _routeAnchor = hover;
            _velocity = Vector3.zero;
            _landVelocity = Vector3.zero;
            _steer = 0f;
            _turn = 0f;
            _turnVel = 0f;
            _dodge = 0f;
            _dodgeVel = 0f;
            _dodgeRangeScale = Mathf.Max(0.1f, dodgeRangeScale);
            _yaw = 0f;
            _yawVel = 0f;
            _bank = 0f;
            _bankVel = 0f;
            _travelSpeed = 0f;
            _isHeld = false;
            _cruiseSpeed.Reset();
            _hoverRock.Reset();
            _takeoffAge = 0f;
            _takeoffSeconds = Mathf.Max(0.2f, takeoffSeconds);
            _landAge = 0f;
            _landed = false;
            _knockback.Reset();
            // The autopilot keeps the takeoff heading; the crew finds the destination by radar and steers there.
            _restHeading = FlattenHeading(heading);
            Rotation = _restHeading;
            _phase = Phase.Takeoff;
        }

        public void BeginCruise() {
            _cruiseSpeed.Reset();
            _routeAnchor = _hover;
            _phase = Phase.Cruise;
        }

        public void BeginLanding(Vector3 padPoint, float landingSeconds) {
            BeginLanding(padPoint, landingSeconds, _restHeading);
        }

        public void BeginLanding(Vector3 padPoint, float landingSeconds, Quaternion restHeading) {
            _landFromHeading = FlattenHeading(_restHeading);
            _landHeading = FlattenHeading(restHeading);
            _restHeading = _landFromHeading;
            _manualHeading = false;
            _steer = 0f;
            _from = _position;
            _landTo = padPoint;
            _landVelocity = _velocity;
            _landAge = 0f;
            _landingSeconds = Mathf.Max(0.2f, landingSeconds);
            _landed = false;
            _phase = Phase.Landing;
        }

        // The installed helm's share of the turn rate: a cheaper helm turns the ship slower.
        public void SetTurnRateMultiplier(float multiplier) =>
            _turnRateMultiplier = Mathf.Max(0.05f, multiplier);

        public void SetSteer(float lateral) {
            float clamped = Mathf.Clamp(lateral, -1f, 1f);
            _steer = Mathf.Abs(clamped) < 0.08f ? 0f : clamped;
        }

        public void SetManualHeading(bool manual) {
            _manualHeading = manual;
        }

        // The cruise speed the throttle asks for; the ship eases to it within the acceleration limit.
        public void SetTravelSpeed(float metersPerSecond) {
            _travelSpeed = Mathf.Max(0f, metersPerSecond);
        }

        public void ApplyKnockback(Vector3 velocity, float fadeSeconds, float maxAcceleration) =>
            _knockback.Apply(velocity, fadeSeconds, maxAcceleration);

        public bool IsHeld => _isHeld;

        // Held: the cruise speed brakes to 0 at this rate whatever the throttle asks for, and the helm turns the ship only
        // where the holder's turn limit lets it (null: anywhere).
        public void SetHold(bool isHeld, float brakeAcceleration, IShipTurnLimit turnLimit) {
            _isHeld = isHeld;
            _holdBrake = Mathf.Max(0f, brakeAcceleration);
            _holdTurnLimit = isHeld ? turnLimit : null;
        }

        // The ship as a whole moves along the direction at least this fast, whatever its own flight does.
        public void SustainKnockback(Vector3 direction, float minimumSpeed) {
            Vector3 ownVelocity = _velocity - _knockback.Velocity;
            _knockback.Sustain(direction, minimumSpeed - Vector3.Dot(ownVelocity, direction));
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        public void DebugFace(Vector3 worldForward) {
            Vector3 flat = worldForward;
            flat.y = 0f;
            if (flat.sqrMagnitude < 0.0001f)
                return;

            _restHeading = Quaternion.LookRotation(flat.normalized, Vector3.up);
        }
#endif

        public void ShiftWorld(Vector3 delta) {
            _from += delta;
            _hover += delta;
            _landTo += delta;
            _position += delta;
            _routeAnchor += delta;
        }

        public void Stop() {
            _isHeld = false;
            _holdTurnLimit = null;
            _phase = Phase.Idle;
            _velocity = Vector3.zero;
            _landVelocity = Vector3.zero;
            _landed = false;
            _knockback.Reset();
        }

        public void Simulate(float dt) {
            if (IsActive == false || dt <= 0f)
                return;

            ApplyKnockbackStep(dt);
            StepHoverRock(dt);

            if (_phase == Phase.Takeoff)
                SimulateTakeoff(dt);
            else if (_phase == Phase.Cruise)
                SimulateCruise(dt);
            else if (_phase == Phase.Landing)
                SimulateLanding(dt);
        }

        private void SimulateTakeoff(float dt) {
            _takeoffAge += dt;
            Vector3 hover = Vector3.Lerp(_from, _hover, TakeoffT);
            ApplyAttitude(dt, true);
            CommitPose(hover + CruiseDodge(), dt);
        }

        private void SimulateCruise(float dt) {
            ApplyAttitude(dt, true);
            if (Mathf.Abs(_turn) > 0.001f) {
                float turnRate = (_settings != null ? _settings.TurnRate : 80f) * _turnRateMultiplier;
                Quaternion next = FlattenHeading(Quaternion.AngleAxis(_turn * turnRate * dt, Vector3.up) * _restHeading);
                if (!_isHeld || _holdTurnLimit == null || _holdTurnLimit.AllowsTurn(CruiseAnchor(), _restHeading, next))
                    _restHeading = next;
            }

            if (_mode == ShipFlightMode.TravelInSpace)
                AdvanceRoute(dt);

            CommitPose(CruiseAnchor() + CruiseDodge(), dt);
        }

        private void AdvanceRoute(float dt) {
            float maxAcceleration = _settings != null ? _settings.CruiseAcceleration : 0f;
            float speed = _isHeld
                ? _cruiseSpeed.Step(0f, _holdBrake, dt)
                : _cruiseSpeed.Step(_travelSpeed, maxAcceleration, dt);
            Vector3 forward = _restHeading * Vector3.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.0001f)
                return;

            _routeAnchor += forward.normalized * speed * dt;
        }

        // The knockback moves the path the ship follows, so it stays where it was pushed to; the pad it lands on stays.
        private void ApplyKnockbackStep(float dt) {
            Vector3 push = _knockback.Step(dt);
            _from += push;
            _hover += push;
            _routeAnchor += push;
            if (_phase == Phase.Landing && _mode == ShipFlightMode.TravelInSpace)
                _position += push;
        }

        private Vector3 CruiseAnchor() {
            return _mode == ShipFlightMode.TravelInSpace ? _routeAnchor : _hover;
        }

        private void SimulateLanding(float dt) {
            _landAge += dt;
            float align = AlignT;
            _restHeading = Quaternion.Slerp(_landFromHeading, _landHeading, align);
            ApplyAttitude(dt, false);
            if (_mode == ShipFlightMode.TravelInSpace) {
                SimulateTravelLanding(dt);
                return;
            }

            float t = LandT;
            CommitPose(Vector3.Lerp(_from, _landTo, t), dt);
            if (t < 1f)
                return;

            _position = _landTo;
            _velocity = Vector3.zero;
            _restHeading = _landHeading;
            Rotation = _restHeading * Quaternion.Euler(0f, _yaw, _bank);
            _landed = true;
        }

        private void SimulateTravelLanding(float dt) {
            float smoothTime = Mathf.Clamp(_landingSeconds * 0.28f, 0.45f, 2.2f);
            Vector3 next = Vector3.SmoothDamp(_position, _landTo, ref _landVelocity, smoothTime, Mathf.Infinity, dt);
            CommitPose(next, dt);
            float remain = HorizontalDistance(_position, _landTo);
            bool arrived = remain < ARRIVE_DISTANCE && _landVelocity.sqrMagnitude < ARRIVE_SPEED_SQR;
            bool timedOut = _landAge >= _landingSeconds * 1.5f;
            if (arrived == false && timedOut == false)
                return;

            _position = _landTo;
            _velocity = Vector3.zero;
            _landVelocity = Vector3.zero;
            _restHeading = _landHeading;
            Rotation = _restHeading;
            _landed = true;
        }

        private void ApplyAttitude(float dt, bool allowSteer) {
            StepTurn(dt, allowSteer);
            float held = Mathf.Abs(_turn);
            float stiffness = _settings != null ? _settings.SwayStiffness : 10f;
            float restDamping = _settings != null ? _settings.SwayDamping : 0.32f;
            float damping = Mathf.Lerp(restDamping, 0.78f, Mathf.SmoothStep(0f, 1f, held));

            Spring(ref _yaw, ref _yawVel, 0f, stiffness, damping, dt);

            float dodgeRange = (_settings != null ? _settings.DodgeRange : 4f) * _dodgeRangeScale;
            float dodgeTarget = _turn * dodgeRange;
            Spring(ref _dodge, ref _dodgeVel, dodgeTarget, stiffness, damping, dt);

            float bankDegrees = _settings != null ? _settings.BankDegrees : 22f;
            float bankTarget = -_turn * bankDegrees;
            Spring(ref _bank, ref _bankVel, bankTarget, stiffness * 1.15f, damping, dt);
        }

        // The helm input eases toward the stick, so a quick tap turns, banks and slides the ship smoothly instead of in steps.
        private void StepTurn(float dt, bool allowSteer) {
            float target = allowSteer && _manualHeading ? _steer : 0f;
            float smoothSeconds = _settings != null ? _settings.TurnSmoothSeconds : 0.35f;
            if (smoothSeconds <= 0f) {
                _turn = target;
                _turnVel = 0f;
                return;
            }

            _turn = Mathf.SmoothDamp(_turn, target, ref _turnVel, smoothSeconds, Mathf.Infinity, dt);
        }

        private Vector3 CruiseDodge() {
            return _restHeading * Vector3.right * _dodge;
        }

        private void CommitPose(Vector3 next, float dt) {
            _velocity = dt > 0.0001f ? (next - _position) / dt : Vector3.zero;
            _position = next;
            Rotation = _restHeading * Quaternion.Euler(0f, _yaw, _bank) * _hoverRock.Offset(_settings);
        }

        // Stopped in cruise (or flying in place), the ship hangs in the air and rocks; taking off and landing it does not.
        private void StepHoverRock(float dt) {
            float speed = _mode == ShipFlightMode.TravelInSpace ? _cruiseSpeed.Current : 0f;
            _hoverRock.Step(_phase == Phase.Cruise, speed, _turn, _settings, dt);
        }

        private float TakeoffT => Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(_takeoffAge / _takeoffSeconds));

        private float LandT => Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(_landAge / _landingSeconds));

        private float AlignT {
            get {
                float duration = Mathf.Clamp(_landingSeconds * 0.4f, 1.25f, 3f);
                duration = Mathf.Min(duration, _landingSeconds);
                return Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(_landAge / duration));
            }
        }

        private static float HorizontalDistance(Vector3 a, Vector3 b) {
            float x = a.x - b.x;
            float z = a.z - b.z;
            return Mathf.Sqrt(x * x + z * z);
        }

        private static Quaternion FlattenHeading(Quaternion rotation) {
            Vector3 forward = rotation * Vector3.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude <= 0.0001f)
                return Quaternion.identity;

            return Quaternion.LookRotation(forward.normalized, Vector3.up);
        }

        private static void Spring(
            ref float value,
            ref float velocity,
            float target,
            float stiffness,
            float damping,
            float dt) {
            float accel = (target - value) * stiffness - velocity * (2f * Mathf.Sqrt(stiffness) * damping);
            velocity += accel * dt;
            value += velocity * dt;
        }
    }
}
