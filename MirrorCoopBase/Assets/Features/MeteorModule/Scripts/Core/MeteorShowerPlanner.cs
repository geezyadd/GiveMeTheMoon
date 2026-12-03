using Features.MeteorModule.Scripts.Configuration;
using UnityEngine;

namespace Features.MeteorModule.Scripts.Core {
    // Plans a shower from the ship's pose and velocity now: one direction in front of the heading and a little above,
    // a warning, then the meteors spread over the shower's seconds. Each meteor flies straight at where the ship will
    // be when it arrives (if the ship keeps its velocity) plus a little spread; some miss on purpose. At most one is
    // large.
    public sealed class MeteorShowerPlanner {
        private const float SPREAD_JITTER_SHARE = 0.35f;

        private readonly MeteorShowerConfiguration _configuration;
        private readonly IMeteorRandom _random;

        public MeteorShowerPlanner(MeteorShowerConfiguration configuration, IMeteorRandom random) {
            _configuration = configuration;
            _random = random;
        }

        public MeteorShowerPlan Plan(Pose ship, Vector3 shipVelocity, double now, int count) {
            count = Mathf.Max(1, count);
            Vector3 direction = PickDirection(ReadHeading(ship.rotation));
            double firstLaunch = now + _random.Range(_configuration.MinWarningSeconds, _configuration.MaxWarningSeconds);
            int largeIndex = _random.Value() < _configuration.LargeChance ? Mathf.Min(count - 1, (int)(_random.Value() * count)) : -1;
            MeteorLaunch[] meteors = new MeteorLaunch[count];
            for (int i = 0; i < count; i++) {
                double launch = firstLaunch + LaunchOffset(i, count);
                meteors[i] = PlanMeteor(ship.position, shipVelocity, now, launch, direction, i == largeIndex ? MeteorSize.Large : MeteorSize.Small);
            }

            return new MeteorShowerPlan(direction, now, meteors);
        }

        private MeteorLaunch PlanMeteor(Vector3 shipPosition, Vector3 shipVelocity, double now, double launch, Vector3 direction, MeteorSize size) {
            double arrival = launch + _configuration.FlightSeconds;
            Vector3 predicted = shipPosition + shipVelocity * (float)(arrival - now);
            bool isMiss = _random.Value() < _configuration.MissChance;
            float offset = isMiss
                ? _random.Range(_configuration.MinMissOffsetMeters, _configuration.MaxMissOffsetMeters)
                : _random.Range(0f, _configuration.AimSpreadMeters);
            Vector3 aim = predicted + RandomUnit() * offset;
            Vector3 from = Jitter(direction, _configuration.MeteorJitterDegrees);
            Vector3 velocity = -from * _configuration.Speed;
            return new MeteorLaunch(aim - velocity * _configuration.FlightSeconds, velocity, launch, size);
        }

        // Evenly over the shower's seconds with some jitter; the first comes right after the warning.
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
