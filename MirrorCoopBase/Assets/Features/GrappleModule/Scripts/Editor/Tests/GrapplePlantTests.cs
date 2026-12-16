using NUnit.Framework;
using UnityEngine;

namespace Features.GrappleModule.Editor.Tests {
    public sealed class GrapplePlantTests {
        [Test]
        public void BodyOnItsSpotRidingTheRockIsNotPulled() {
            Vector3 velocity = new(1f, 0f, 0f);
            Vector3 pull = GrapplePlantSpring.Acceleration(Vector3.one, velocity, Vector3.one, velocity, 80f, 14f, 150f);
            Assert.AreEqual(0f, pull.magnitude, 0.0001f);
        }

        [Test]
        public void BodyOffItsSpotIsPulledBack() {
            Vector3 pull = GrapplePlantSpring.Acceleration(Vector3.zero, Vector3.zero, Vector3.up, Vector3.zero, 80f,
                14f, 150f);
            Assert.AreEqual(80f, pull.y, 0.0001f);
        }

        [Test]
        public void HoldIsCapped() {
            Vector3 pull = GrapplePlantSpring.Acceleration(Vector3.zero, Vector3.zero, Vector3.up * 100f, Vector3.zero,
                80f, 14f, 150f);
            Assert.AreEqual(150f, pull.magnitude, 0.001f);
        }

        [Test]
        public void PlantedBodyTurnsItsUpToTheNormal() {
            Quaternion tilt = Quaternion.identity;
            for (int i = 0; i < 200; i++)
                tilt = GrapplePlantTurn.Step(tilt, true, Vector3.right, 0.25f, 0.02f);

            Assert.Less(Vector3.Angle(tilt * Vector3.up, Vector3.right), 0.5f);
        }

        [Test]
        public void StandingUnderARockTurnsAllTheWayRound() {
            Quaternion tilt = Quaternion.identity;
            for (int i = 0; i < 400; i++)
                tilt = GrapplePlantTurn.Step(tilt, true, Vector3.down, 0.25f, 0.02f);

            Assert.Less(Vector3.Angle(tilt * Vector3.up, Vector3.down), 0.5f);
        }

        [Test]
        public void EasedViewTurnStartsSlowAndArrives() {
            Quaternion view = Quaternion.identity;
            float speed = 0f;
            view = GrapplePlantTurn.EasedStep(view, true, Vector3.right, ref speed, 0.6f, 0.02f);
            float firstStep = Quaternion.Angle(view, Quaternion.identity);
            for (int i = 0; i < 400; i++)
                view = GrapplePlantTurn.EasedStep(view, true, Vector3.right, ref speed, 0.6f, 0.02f);

            Assert.Less(firstStep, 1f);
            Assert.Less(Vector3.Angle(view * Vector3.up, Vector3.right), 0.5f);
        }

        [Test]
        public void ReleasedBodyStandsUprightAgain() {
            Quaternion tilt = Quaternion.FromToRotation(Vector3.up, Vector3.right);
            for (int i = 0; i < 200; i++)
                tilt = GrapplePlantTurn.Step(tilt, false, Vector3.right, 0.25f, 0.02f);

            Assert.Less(Quaternion.Angle(tilt, Quaternion.identity), 0.5f);
        }
    }
}
