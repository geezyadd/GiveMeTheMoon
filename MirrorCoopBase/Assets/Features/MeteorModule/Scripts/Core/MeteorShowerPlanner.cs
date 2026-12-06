using Features.MeteorModule.Scripts.Configuration;
using UnityEngine;

namespace Features.MeteorModule.Scripts.Core {
    // Plans a shower from the ship's heading now: one side in front of the heading and a little above, the meteors
    // spread over the shower's seconds from now on, no warning. Each meteor is aimed only at its own launch (Aim):
    // straight at where the ship will be when it arrives if the ship keeps its velocity then, plus a little spread;
    // some miss on purpose. A crew that turns or changes speed after seeing a meteor makes it miss. At most one is
    // large.
    public sealed class MeteorShowerPlanner {
        private const float SPREAD_JITTER_SHARE = 0.35f;

        private readonly MeteorShowerConfiguration _configuration;
        private readonly IMeteorRandom _random;

        public MeteorShowerPlanner(MeteorShowerConfiguration configuration, IMeteorRandom random) {
            _configuration = configuration;
            _random = random;
        }

        public MeteorShowerPlan Plan(Quaternion shipRotation, double now, int count) {
            count = Mathf.Max(1, count);
            Vector3 direction = PickDirection(ReadHeading(shipRotation));
            int largeIndex = _random.Value() < _configuration.LargeChance ? Mathf.Min(count - 1, (int)(_random.Value() * count)) : -1;
            MeteorShot[] shots = new MeteorShot[count];
            for (int i = 0; i < count; i++) {
                MeteorSize size = i == largeIndex ? MeteorSize.Large : MeteorSize.Small;
                shots[i] = new MeteorShot(now + LaunchOffset(i, count), size, Jitter(direction, _configuration.MeteorJitterDegrees), PickAimOffset());
            }

            return new MeteorShowerPlan(direction, shots);
        }

        // The meteor's line from the ship's pose and velocity at its launch: it reaches the predicted point after the
        // flight seconds, longer for a slow helm (it starts farther away at the same speed).
        public MeteorLaunch Aim(MeteorShot shot, Vector3 shipPosition, Vector3 shipVelocity, float turnRateMultiplier = 1f) {
            float flightSeconds = _configuration.GetFlightSeconds(turnRateMultiplier);
            Vector3 aim = shipPosition + shipVelocity * flightSeconds + shot.AimOffset;
            Vector3 velocity = -shot.From * _configuration.Speed;
            return new MeteorLaunch(aim - velocity * flightSeconds, velocity, shot.LaunchTime, shot.Size, flightSeconds);
        }

        private Vector3 PickAimOffset() {
            bool isMiss = _random.Value() < _configuration.MissChance;
            float offset = isMiss
                ? _random.Range(_configuration.MinMissOffsetMeters, _configuration.MaxMissOffsetMeters)
                : _random.Range(0f, _configuration.AimSpreadMeters);
            return RandomUnit() * offset;
        }

        // Evenly over the shower's seconds with some jitter; the first comes at once.
        private double LaunchOffset(int index, int count) {
            if (count == 1 || index == 0)
                return 0d;

            float step = _configuration.ShowerSeconds / (count - 1);
            float jitter = _random.Range(-SPREAD_JITTER_SHARE, SPREAD_JITTER_SHARE) * step;
            return Mathf.Clamp(step * index + jitter, 0f, _configuration.ShowerSeconds);
        }

        private Vector3 PickDirection(Vector3 heading) {
            float yaw = _random.Range(-_configuration.MaxYawDegrees, _configuration.MaxYawDegrees);
            float pitch = _random.Range(_configuration.MinPitchDegrees, _configuration.MaxPitchDegrees) * Mathf.Deg2Rad;
            Vector3 flat = Quaternion.AngleAxis(yaw, Vector3.up) * heading;
            return (flat * Mathf.Cos(pitch) + Vector3.up * Mathf.Sin(pitch)).normalized;
        }

        private Vector3 Jitter(Vector3 direction, float maxDegrees) {
            if (maxDegrees <= 0f)
                return direction;

            Vector3 axis = Vector3.Cross(direction, RandomUnit());
            if (axis.sqrMagnitude < 0.0001f)
                return direction;

            return Quaternion.AngleAxis(_random.Range(0f, maxDegrees), axis.normalized) * direction;
        }

        private Vector3 RandomUnit() {
            Vector3 unit = new(_random.Range(-1f, 1f), _random.Range(-1f, 1f), _random.Range(-1f, 1f));
            return unit.sqrMagnitude < 0.0001f ? Vector3.up : unit.normalized;
        }

        private static Vector3 ReadHeading(Quaternion rotation) {
            Vector3 forward = rotation * Vector3.forward;
            forward.y = 0f;
            return forward.sqrMagnitude < 0.0001f ? Vector3.forward : forward.normalized;
        }
    }
}
