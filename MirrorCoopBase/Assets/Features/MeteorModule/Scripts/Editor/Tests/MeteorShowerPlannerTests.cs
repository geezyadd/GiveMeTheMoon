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
            Vector3 heading = Quaternion.Euler(0f, 30f, 0f) * Vector3.forward;
            float maxAngle = _configuration.MaxYawDegrees + _configuration.MaxPitchDegrees + _configuration.MeteorJitterDegrees;
            for (int seed = 0; seed < SEEDS; seed++) {
                MeteorShowerPlan plan = Plan(seed);
                Assert.That(Vector3.Dot(plan.Direction, heading), Is.GreaterThan(0f), "the shower comes from behind");
                Assert.That(plan.Direction.y, Is.GreaterThan(0f), "the shower comes from below the horizon");
                foreach (MeteorLaunch meteor in plan.Meteors)
                    Assert.That(Vector3.Angle(-meteor.Velocity, heading), Is.LessThanOrEqualTo(maxAngle + TOLERANCE));
            }
        }

        [Test]
        public void TheWarning_ComesBeforeTheFirstMeteor() {
            for (int seed = 0; seed < SEEDS; seed++) {
                MeteorShowerPlan plan = Plan(seed);
                double first = double.MaxValue;
                double last = double.MinValue;
                foreach (MeteorLaunch meteor in plan.Meteors) {
                    first = System.Math.Min(first, meteor.LaunchTime);
                    last = System.Math.Max(last, meteor.LaunchTime);
                }

                Assert.That(plan.WarningTime, Is.EqualTo(NOW));
                Assert.That(first - NOW, Is.InRange(_configuration.MinWarningSeconds - TOLERANCE, _configuration.MaxWarningSeconds + TOLERANCE));
                Assert.That(last - first, Is.LessThanOrEqualTo(_configuration.ShowerSeconds + TOLERANCE));
            }
        }

        [Test]
        public void AnAimedMeteor_ReachesWhereTheShipWillBe() {
            Set("_missChance", 0f);
            Set("_aimSpreadMeters", 0f);
            MeteorShowerPlan plan = Plan(3);

            foreach (MeteorLaunch meteor in plan.Meteors) {
                double arrival = meteor.LaunchTime + _configuration.FlightSeconds;
                Vector3 predicted = _ship.position + _shipVelocity * (float)(arrival - NOW);
                Assert.That(Vector3.Distance(meteor.PositionAt(arrival), predicted), Is.LessThan(TOLERANCE));
                Assert.That(meteor.Velocity.magnitude, Is.EqualTo(_configuration.Speed).Within(TOLERANCE));
            }
        }

        [Test]
        public void AMissingMeteor_PassesWellAway() {
            Set("_missChance", 1f);
            MeteorShowerPlan plan = Plan(5);

            foreach (MeteorLaunch meteor in plan.Meteors) {
                double arrival = meteor.LaunchTime + _configuration.FlightSeconds;
                Vector3 predicted = _ship.position + _shipVelocity * (float)(arrival - NOW);
                Assert.That(Vector3.Distance(meteor.PositionAt(arrival), predicted), Is.GreaterThanOrEqualTo(_configuration.MinMissOffsetMeters - TOLERANCE));
            }
        }

        [Test]
        public void AShower_HasAtMostOneLargeMeteor() {
            Set("_largeChance", 1f);
            for (int seed = 0; seed < SEEDS; seed++) {
                int large = 0;
                foreach (MeteorLaunch meteor in Plan(seed).Meteors)
                    large += meteor.Size == MeteorSize.Large ? 1 : 0;

                Assert.That(large, Is.EqualTo(1));
            }
        }

        [Test]
        public void NoLargeChance_MeansOnlySmallMeteors() {
            Set("_largeChance", 0f);
            foreach (MeteorLaunch meteor in Plan(1).Meteors)
                Assert.That(meteor.Size, Is.EqualTo(MeteorSize.Small));
        }

        private MeteorShowerPlan Plan(int seed) =>
            new MeteorShowerPlanner(_configuration, new SeededMeteorRandom(seed)).Plan(_ship, _shipVelocity, NOW, COUNT);

        private void Set(string field, object value) =>
            typeof(MeteorShowerConfiguration).GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(_configuration, value);
    }
}
