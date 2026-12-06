using System.Reflection;
using Features.MeteorModule.Scripts.Configuration;
using Features.MeteorModule.Scripts.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.MeteorModule.Editor.Tests {
    public sealed class MeteorShowerPlannerTests {
        private const int SEEDS = 40;
        private const int COUNT = 8;
        private const double NOW = 100d;
        private const float TOLERANCE = 0.01f;

        private static readonly Pose _ship = new(new Vector3(10f, 5f, -20f), Quaternion.Euler(0f, 30f, 0f));
        private static readonly Vector3 _shipVelocity = new(3f, 0f, 12f);

        private MeteorShowerConfiguration _configuration;

        [SetUp]
        public void SetUp() =>
            _configuration = ScriptableObject.CreateInstance<MeteorShowerConfiguration>();

        [TearDown]
        public void TearDown() =>
            Object.DestroyImmediate(_configuration);

        [Test]
        public void EveryMeteor_ComesFromInFrontAndAbove() {
            Vector3 heading = _ship.rotation * Vector3.forward;
            float maxAngle = _configuration.MaxYawDegrees + _configuration.MaxPitchDegrees + _configuration.MeteorJitterDegrees;
            for (int seed = 0; seed < SEEDS; seed++) {
                MeteorShowerPlan plan = Plan(seed);
                Assert.That(Vector3.Dot(plan.Direction, heading), Is.GreaterThan(0f), "the shower comes from behind");
                Assert.That(plan.Direction.y, Is.GreaterThan(0f), "the shower comes from below the horizon");
                foreach (MeteorShot shot in plan.Shots)
                    Assert.That(Vector3.Angle(shot.From, heading), Is.LessThanOrEqualTo(maxAngle + TOLERANCE));
            }
        }

        [Test]
        public void TheFirstMeteor_ComesAtOnce_AndTheRestWithinTheShower() {
            for (int seed = 0; seed < SEEDS; seed++) {
                double first = double.MaxValue;
                double last = double.MinValue;
                foreach (MeteorShot shot in Plan(seed).Shots) {
                    first = System.Math.Min(first, shot.LaunchTime);
                    last = System.Math.Max(last, shot.LaunchTime);
                }

                Assert.That(first, Is.EqualTo(NOW));
                Assert.That(last - NOW, Is.LessThanOrEqualTo(_configuration.ShowerSeconds + TOLERANCE));
            }
        }

        [Test]
        public void ASlowHelm_GetsALongerFlight_StillAimedAtTheShip() {
            Set("_missChance", 0f);
            Set("_aimSpreadMeters", 0f);
            MeteorShowerPlanner planner = Planner(5);
            MeteorShot shot = planner.Plan(_ship.rotation, NOW, 1).Shots[0];

            MeteorLaunch full = planner.Aim(shot, _ship.position, _shipVelocity, 1f);
            MeteorLaunch slow = planner.Aim(shot, _ship.position, _shipVelocity, 0.45f);
            Vector3 predicted = _ship.position + _shipVelocity * slow.FlightSeconds;

            Assert.That(full.FlightSeconds, Is.EqualTo(_configuration.FlightSeconds).Within(TOLERANCE));
            Assert.That(slow.FlightSeconds, Is.GreaterThan(full.FlightSeconds * 1.4f));
            Assert.That(Vector3.Distance(slow.PositionAt(slow.LaunchTime + slow.FlightSeconds), predicted), Is.LessThan(TOLERANCE));
        }

        [Test]
        public void AnAimedMeteor_ReachesWhereTheShipWillBe_ByItsVelocityAtLaunch() {
            Set("_missChance", 0f);
            Set("_aimSpreadMeters", 0f);
            MeteorShowerPlanner planner = Planner(3);

            foreach (MeteorShot shot in planner.Plan(_ship.rotation, NOW, COUNT).Shots) {
                MeteorLaunch meteor = planner.Aim(shot, _ship.position, _shipVelocity);
                double arrival = meteor.LaunchTime + _configuration.FlightSeconds;
                Vector3 predicted = _ship.position + _shipVelocity * _configuration.FlightSeconds;
                Assert.That(meteor.LaunchTime, Is.EqualTo(shot.LaunchTime));
                Assert.That(Vector3.Distance(meteor.PositionAt(arrival), predicted), Is.LessThan(TOLERANCE));
                Assert.That(meteor.Velocity.magnitude, Is.EqualTo(_configuration.Speed).Within(TOLERANCE));
            }
        }

        [Test]
        public void AShipThatTurnsAfterTheLaunch_IsMissed() {
            Set("_missChance", 0f);
            Set("_aimSpreadMeters", 0f);
            MeteorShowerPlanner planner = Planner(4);
            MeteorShot shot = planner.Plan(_ship.rotation, NOW, 1).Shots[0];
            MeteorLaunch meteor = planner.Aim(shot, _ship.position, _shipVelocity);

            Vector3 turnedVelocity = Quaternion.Euler(0f, 90f, 0f) * _shipVelocity;
            Vector3 shipAtArrival = _ship.position + turnedVelocity * _configuration.FlightSeconds;
            Vector3 meteorAtArrival = meteor.PositionAt(meteor.LaunchTime + _configuration.FlightSeconds);
            Assert.That(Vector3.Distance(meteorAtArrival, shipAtArrival), Is.GreaterThan(10f));
        }

        [Test]
        public void AMissingMeteor_PassesWellAway() {
            Set("_missChance", 1f);
            MeteorShowerPlanner planner = Planner(5);

            foreach (MeteorShot shot in planner.Plan(_ship.rotation, NOW, COUNT).Shots) {
                MeteorLaunch meteor = planner.Aim(shot, _ship.position, _shipVelocity);
                Vector3 predicted = _ship.position + _shipVelocity * _configuration.FlightSeconds;
                Vector3 atArrival = meteor.PositionAt(meteor.LaunchTime + _configuration.FlightSeconds);
                Assert.That(Vector3.Distance(atArrival, predicted), Is.GreaterThanOrEqualTo(_configuration.MinMissOffsetMeters - TOLERANCE));
            }
        }

        [Test]
        public void AShower_HasAtMostOneLargeMeteor() {
            Set("_largeChance", 1f);
            for (int seed = 0; seed < SEEDS; seed++) {
                int large = 0;
                foreach (MeteorShot shot in Plan(seed).Shots)
                    large += shot.Size == MeteorSize.Large ? 1 : 0;

                Assert.That(large, Is.EqualTo(1));
            }
        }

        [Test]
        public void NoLargeChance_MeansOnlySmallMeteors() {
            Set("_largeChance", 0f);
            foreach (MeteorShot shot in Plan(1).Shots)
                Assert.That(shot.Size, Is.EqualTo(MeteorSize.Small));
        }

        private MeteorShowerPlan Plan(int seed) =>
            Planner(seed).Plan(_ship.rotation, NOW, COUNT);

        private MeteorShowerPlanner Planner(int seed) =>
            new(_configuration, new SeededMeteorRandom(seed));

        private void Set(string field, object value) =>
            typeof(MeteorShowerConfiguration).GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(_configuration, value);
    }
}
