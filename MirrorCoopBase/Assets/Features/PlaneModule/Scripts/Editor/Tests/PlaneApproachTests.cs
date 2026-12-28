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

        [Test]
        public void WhenItClimbsOutAtTheNearestPlace_ThenItsHullStaysOffThePlayer() {
            Vector3 meeting = new(0f, _settings.ClimbHeight, _settings.ClimbNearest);
            PlaneApproach approach = new(new PlaneRide { Rotation = Quaternion.identity, PassOffset = meeting, IsClimbing = true, IsStanding = true },
                _settings, FLIGHT_SPEED);
            // The plane's middle line from the end of the tail to the nose, metres.
            Vector3 tail = new(0f, 0.5f, -10.2f);
            Vector3 nose = new(0f, 0f, 5.8f);
            for (float time = 0f; time <= _settings.ApproachSeconds; time += STEP) {
                Pose plane = approach.PoseAt(time);
                for (float share = 0f; share <= 1f; share += 0.02f) {
                    Vector3 hull = plane.position + plane.rotation * Vector3.Lerp(tail, nose, share);
                    Vector3 player = Vector3.up * Mathf.Clamp(hull.y, -0.9f, 0.9f);
                    Assert.Greater(Vector3.Distance(hull, player), 2.5f, $"at {time:F2} s");
                }
            }
        }

        private PlaneApproach Approach(Vector3 velocity) =>
            new(new PlaneRide { Rotation = Quaternion.identity, PassOffset = Vector3.down * _settings.PassDistance, Velocity = velocity }, _settings, FLIGHT_SPEED);

        private static void AssertNear(Vector3 expected, Vector3 actual, float tolerance) =>
            Assert.Less(Vector3.Distance(expected, actual), tolerance, $"expected {expected}, was {actual}");
    }
}
