using UnityEngine;

namespace Features.PlaneModule {
    // How the plane turns: its nose goes after the direction the pilot looks in, gathering turn speed and easing out near
    // the end, and it leans into the turn. Its up goes after the view's up, so a loop takes it upside down with the view.
    // A barrel roll spins it on top of that and does not change its course.
    public sealed class PlaneFlight {
        private readonly PlaneFlightSettings _settings;
        private readonly PlaneRoll _roll;
        private readonly PlaneLoopLead _loopLead = new();

        private Vector3 _lastForward;
        private Vector3 _up;
        private float _turnSpeed;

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

            Quaternion level = Level(nextForward, wantedDirection, wantedUp, deltaTime);
            float wantedBank = Mathf.Clamp(-SidewaysDegrees(level, wantedDirection) * _settings.BankPerDegree,
                -_settings.MaxBankDegrees, _settings.MaxBankDegrees);
            Bank = Mathf.Lerp(Bank, wantedBank, 1f - Mathf.Exp(-_settings.BankPerSecond * deltaTime));
            return level * Quaternion.Euler(0f, 0f, Bank + _roll.Angle);
        }

        public Vector3 Drive(Vector3 velocity, Quaternion rotation, float deltaTime) =>
            Vector3.MoveTowards(velocity, rotation * Vector3.forward * _settings.Speed, _settings.Acceleration * deltaTime);

        private Vector3 NextForward(Vector3 forward, Vector3 wantedDirection, Vector3 wantedUp, float deltaTime) {
            _loopLead.Follow(forward, wantedDirection, wantedUp);
            float left = Vector3.Angle(forward, wantedDirection);
            float wantedSpeed = _loopLead.IsAhead
                ? _settings.TurnDegreesPerSecond
                : Mathf.Min(_settings.TurnDegreesPerSecond, left * _settings.TurnEasePerSecond);
            // It gathers speed, but never turns past the direction.
            _turnSpeed = Mathf.Min(wantedSpeed, _turnSpeed + _settings.TurnAcceleration * deltaTime);
            float degrees = _turnSpeed * deltaTime;
            if (_loopLead.IsAhead == false)
                return Vector3.RotateTowards(forward, wantedDirection, degrees * Mathf.Deg2Rad, 0f);

            _loopLead.Turned(degrees);
            return Quaternion.AngleAxis(degrees, _loopLead.Axis) * forward;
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
