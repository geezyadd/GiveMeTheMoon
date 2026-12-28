using NUnit.Framework;
using UnityEngine;

namespace Features.PlaneModule.Editor.Tests {
    public sealed class PlaneFlightTests {
        private const float STEP = 0.02f;

        [Test]
        public void TurnsToTheDirectionAndLevelsOut() {
            Quaternion rotation = Fly(new PlaneFlight(new PlaneFlightSettings()), Quaternion.identity, Vector3.right, 6f);
            Assert.Less(Vector3.Angle(rotation * Vector3.forward, Vector3.right), 1f);
            Assert.Less(Vector3.Angle(rotation * Vector3.up, Vector3.up), 3f);
        }

        [Test]
        public void TurnsNoFasterThanItsTurnSpeed() {
            PlaneFlightSettings settings = new();
            Quaternion rotation = Fly(new PlaneFlight(settings), Quaternion.identity, Vector3.back + Vector3.right * 0.01f, 1f);
            Assert.LessOrEqual(Vector3.Angle(rotation * Vector3.forward, Vector3.forward), settings.TurnDegreesPerSecond + 0.1f);
        }

        [Test]
        public void LeansIntoARightTurn() {
            Quaternion rotation = Fly(new PlaneFlight(new PlaneFlightSettings()), Quaternion.identity, Vector3.right, 0.5f);
            Assert.Less((rotation * Vector3.right).y, -0.1f);
        }

        // The view goes round at this speed, slower or faster than the plane turns, and then waits for it.
        [TestCase(60f)]
        [TestCase(200f)]
        [TestCase(500f)]
        public void WhenTheViewIsPulledRoundOverTheTop_ThenThePlaneFliesAWholeLoop(float viewDegreesPerSecond) {
            PlaneFlight flight = new(new PlaneFlightSettings());
            Quaternion rotation = Quaternion.identity;
            float pitched = 0f;
            float lowestUp = 1f;
            for (float time = 0f; time < 12f; time += STEP) {
                Quaternion view = Quaternion.Euler(-Mathf.Min(360f, viewDegreesPerSecond * time), 0f, 0f);
                Quaternion next = flight.Turn(rotation, view, 0f, STEP);
                Assert.Less(Quaternion.Angle(rotation, next), 3f, "a jerk at " + time);
                pitched += Vector3.SignedAngle(rotation * Vector3.forward, next * Vector3.forward, Vector3.left);
                rotation = next;
                lowestUp = Mathf.Min(lowestUp, (rotation * Vector3.up).y);
            }

            Assert.AreEqual(360f, pitched, 3f);
            Assert.Less(lowestUp, -0.95f);
            Assert.Greater((rotation * Vector3.up).y, 0.99f);
        }

        [Test]
        public void ABarrelRollDoesNotChangeTheCourse() {
            PlaneFlight flight = new(new PlaneFlightSettings());
            Quaternion rotation = Quaternion.identity;
            for (int i = 0; i < 100; i++) {
                rotation = flight.Turn(rotation, Quaternion.identity, 1f, STEP);
                Assert.Less(Vector3.Angle(rotation * Vector3.forward, Vector3.forward), 0.1f);
            }
        }

        [Test]
        public void GetsItsSpeedBack() {
            PlaneFlightSettings settings = new();
            PlaneFlight flight = new(settings);
            Vector3 velocity = Vector3.left * 10f;
            for (int i = 0; i < 100; i++)
                velocity = flight.Drive(velocity, Quaternion.identity, STEP);
            Assert.Less((velocity - Vector3.forward * settings.Speed).magnitude, 0.01f);
        }

        [Test]
        public void CopyClosesInOnTheSentFlightAndDropsOldPoses() {
            PlaneCopyMotion copy = new(8f, 30f);
            Vector3 velocity = Vector3.forward * 40f;
            copy.Receive(new PlanePose { Time = 1d, Position = Vector3.right * 5f, Rotation = Quaternion.identity, Velocity = velocity });
            copy.Receive(new PlanePose { Time = 0.5d, Position = Vector3.right * 500f, Rotation = Quaternion.identity });
            Pose shown = new(Vector3.zero, Quaternion.identity);
            for (int i = 1; i <= 25; i++)
                shown = copy.Step(shown, 1d + i * STEP, STEP);
            Assert.Less((shown.position - new Vector3(5f, 0f, 20f)).magnitude, 0.2f);
        }

        private static Quaternion Fly(PlaneFlight flight, Quaternion rotation, Vector3 direction, float seconds) {
            for (float time = 0f; time < seconds; time += STEP)
                rotation = flight.Turn(rotation, Quaternion.LookRotation(direction), 0f, STEP);
            return rotation;
        }
    }
}
