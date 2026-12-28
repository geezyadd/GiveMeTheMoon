using UnityEngine;

namespace Features.PlaneModule {
    // How the plane turns: its nose goes after the direction the pilot looks in, gathering turn speed and easing out near
    // the end, and it leans into the turn. Its up goes after the view's up, so a loop takes it upside down with the view.
    // A barrel roll spins it on top of that and does not change its course.
    public sealed class PlaneFlight {
        private readonly PlaneFlightSettings _settings;
        private readonly PlaneRoll _roll;
        private PlaneLoopLead _loopLead = new();

        private Vector3 _lastForward;
        private Vector3 _up;
        private float _turnSpeed;
        // Of the nose, degrees a second around this axis.
        private Vector3 _turn;
        private float _bankSpeed;
        private float _boost;

        // How far it leans into the turn, degrees, plus to the left. The barrel roll is not in it.
        public float Bank { get; private set; }

        public PlaneFlight(PlaneFlightSettings settings) {
            _settings = settings;
            _roll = new PlaneRoll(settings);
        }

        // The rotation after this step, going after the view. The roll side is -1 (left) to 1 (right), 0 for none.
        public Quaternion Turn(Quaternion rotation, Quaternion view, float rollSide, float deltaTime) {
            _roll.Step(rollSide, deltaTime);
            Vector3 wantedDirection = view * Vector3.forward;
            Vector3 wantedUp = view * Vector3.up;
            Vector3 nextForward = NextForward(rotation * Vector3.forward, wantedDirection, wantedUp, deltaTime);

            return Lean(Level(nextForward, wantedDirection, wantedUp, deltaTime), wantedDirection, deltaTime);
        }

        // The rotation after this step while something else than the view turns the nose, this fast. The turn after the
        // view starts anew from there.
        public Quaternion Swing(Quaternion rotation, Vector3 direction, Vector3 wantedUp, float degreesPerSecond, float deltaTime) {
            _roll.Step(0f, deltaTime);
            _loopLead = new PlaneLoopLead();
            _turn = Vector3.zero;
            _turnSpeed = 0f;
            Vector3 nextForward = Vector3.RotateTowards(rotation * Vector3.forward, direction,
                degreesPerSecond * Mathf.Deg2Rad * deltaTime, 0f);
            return Lean(Level(nextForward, direction, wantedUp, deltaTime), direction, deltaTime);
        }

        private Quaternion Lean(Quaternion level, Vector3 wantedDirection, float deltaTime) {
            float wantedBank = Mathf.Clamp(-SidewaysDegrees(level, wantedDirection) * _settings.BankPerDegree,
                -_settings.MaxBankDegrees, _settings.MaxBankDegrees);
            Bank = Mathf.SmoothDamp(Bank, wantedBank, ref _bankSpeed, 1f / _settings.BankPerSecond, Mathf.Infinity, deltaTime);
            return level * Quaternion.Euler(0f, 0f, Bank + _roll.Angle);
        }

        private float BoostShare => Mathf.SmoothStep(0f, 1f, _boost);
        private float MostTurnSpeed => _settings.TurnDegreesPerSecond * Mathf.Lerp(1f, _settings.BoostTurnShare, BoostShare);

        // A step of the boost, held or let go: Turn and Drive go by it.
        public void Boost(bool isHeld, float deltaTime) =>
            _boost = Mathf.MoveTowards(_boost, isHeld ? 1f : 0f, deltaTime / (isHeld ? _settings.BoostUpSeconds : _settings.BoostDownSeconds));

        public Vector3 Drive(Vector3 velocity, Vector3 direction, float deltaTime) =>
            Vector3.MoveTowards(velocity, direction * Mathf.Lerp(_settings.Speed, _settings.BoostSpeed, BoostShare),
                _settings.Acceleration * deltaTime);

        private Vector3 NextForward(Vector3 forward, Vector3 wantedDirection, Vector3 wantedUp, float deltaTime) {
            _loopLead.Follow(forward, wantedDirection, wantedUp);
            float left = Vector3.Angle(forward, wantedDirection);
            float wantedSpeed = _loopLead.IsAhead
                ? MostTurnSpeed
                : Mathf.Min(MostTurnSpeed, left * _settings.TurnEasePerSecond);
            // It gathers speed, but never turns past the direction.
            _turnSpeed = Mathf.Min(wantedSpeed, _turnSpeed + _settings.TurnAcceleration * deltaTime);
            Vector3 axis = _loopLead.IsAhead ? _loopLead.Axis : TurnAxis(forward, wantedDirection, wantedUp);
            // The view thrown over to another side does not swing the nose there at once: the turn goes over to it.
            _turn = Vector3.MoveTowards(Vector3.ProjectOnPlane(_turn, forward), axis * _turnSpeed,
                _settings.TurnChangePerSecond * deltaTime);
            Vector3 step = _turn * deltaTime;
            if (_loopLead.IsAhead)
                _loopLead.Turned(Vector3.Dot(step, axis));
            return Quaternion.AngleAxis(step.magnitude, step) * forward;
        }

        private static Vector3 TurnAxis(Vector3 forward, Vector3 wantedDirection, Vector3 wantedUp) {
            Vector3 axis = Vector3.Cross(forward, wantedDirection);
            if (axis.sqrMagnitude > 1e-10f)
                return axis.normalized;

            // Straight ahead there is nothing to turn; right behind any side is as good.
            return Vector3.Dot(forward, wantedDirection) > 0f ? Vector3.zero : Vector3.ProjectOnPlane(wantedUp, forward).normalized;
        }

        // The rotation without the bank and the roll. The up is carried along with the nose, so it has no flip at the
        // vertical, and eases to the view's up while the nose is near the view.
        private Quaternion Level(Vector3 nextForward, Vector3 wantedDirection, Vector3 wantedUp, float deltaTime) {
            _up = _lastForward == Vector3.zero ? wantedUp : Quaternion.FromToRotation(_lastForward, nextForward) * _up;
            _lastForward = nextForward;

            float nearness = _loopLead.IsAhead ? 0f : Mathf.Clamp01(Vector3.Dot(nextForward, wantedDirection));
            float off = Vector3.SignedAngle(Vector3.ProjectOnPlane(_up, nextForward), Vector3.ProjectOnPlane(wantedUp, nextForward), nextForward);
            float share = 1f - Mathf.Exp(-_settings.LevelPerSecond * nearness * deltaTime);
            _up = Quaternion.AngleAxis(off * share, nextForward) * _up;
            return Quaternion.LookRotation(nextForward, _up);
        }

        // How far to the right of the nose the direction is. The share of the turn that goes up or down does not count.
        private static float SidewaysDegrees(Quaternion level, Vector3 direction) {
            Vector3 local = Quaternion.Inverse(level) * direction.normalized;
            float degrees = Vector3.Angle(Vector3.forward, local);
            float across = new Vector2(local.x, local.y).magnitude;
            return across < 0.0001f ? 0f : degrees * local.x / across;
        }
    }
}
