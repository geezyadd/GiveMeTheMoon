using NUnit.Framework;
using UnityEngine;

namespace Features.PlaneModule.Editor.Tests {
    public sealed class PlaneApproachTests {
        private const float FLIGHT_SPEED = 40f;
        private const float STEP = 0.01f;

        private readonly PlaneBoardingSettings _settings = new();

        [Test]
        public void WhenItStarts_ThenItIsBehindAndBelowThePlayer() {
            Vector3 start = Approach(Vector3.zero).PoseAt(0f).position;

            Assert.Less(start.z, -20f);
            Assert.Less(start.y, -_settings.PassDistance);
        }

        [Test]
        public void WhenTheApproachIsOver_ThenItIsRightUnderThePlayer() =>
            AssertNear(Vector3.down * _settings.PassDistance, Approach(Vector3.zero).PoseAt(_settings.ApproachSeconds).position, 0.01f);

        [Test]
        public void WhenThePlayerDrifts_ThenItPassesWhereTheyStop() {
            PlaneApproach approach = Approach(Vector3.right * 20f);
            Vector3 player = approach.Drift(_settings.ApproachSeconds);

            AssertNear(player + Vector3.down * _settings.PassDistance, approach.PoseAt(_settings.ApproachSeconds).position, 0.6f);
        }

        [Test]
        public void WhenItFlies_ThenItsPlaceFollowsItsVelocityWithNoJumps() {
            PlaneApproach approach = Approach(Vector3.zero);
            for (float time = 0f; time + STEP < _settings.Seconds; time += STEP) {
                Vector3 moved = approach.PoseAt(time + STEP).position - approach.PoseAt(time).position;
                AssertNear(approach.Velocity(time + STEP * 0.5f), moved / STEP, 0.3f);
            }
        }

        [Test]
        public void WhenThePlayerIsIn_ThenItFliesItsCourseAtFullSpeed() {
            PlaneApproach approach = Approach(Vector3.zero);

            AssertNear(Vector3.forward * FLIGHT_SPEED, approach.Velocity(_settings.Seconds), 0.01f);
            Assert.AreEqual(0f, Quaternion.Angle(Quaternion.identity, approach.PoseAt(_settings.Seconds).rotation), 0.1f);
        }

        [Test]
        public void WhenItClimbsOutAheadOfAFloor_ThenItComesFromDeepBelowItsMeetingPoint() {
            Vector3 meeting = new(0f, 3f, 15f);
            PlaneApproach approach = new(new PlaneRide { Rotation = Quaternion.identity, PassOffset = meeting, IsClimbing = true },
                _settings, FLIGHT_SPEED);

            Assert.Less(approach.PoseAt(0f).position.y, -15f);
            AssertNear(meeting, approach.PoseAt(_settings.ApproachSeconds).position, 0.01f);
        }

        private PlaneApproach Approach(Vector3 velocity) =>
            new(new PlaneRide { Rotation = Quaternion.identity, PassOffset = Vector3.down * _settings.PassDistance, Velocity = velocity }, _settings, FLIGHT_SPEED);

        private static void AssertNear(Vector3 expected, Vector3 actual, float tolerance) =>
            Assert.Less(Vector3.Distance(expected, actual), tolerance, $"expected {expected}, was {actual}");
    }
}
