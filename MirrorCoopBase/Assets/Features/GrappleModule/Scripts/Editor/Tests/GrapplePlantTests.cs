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
        public void BodyFlyingInFastIsBrakedToItsStopSpeed() {
            Vector3 braked = GrapplePlantSpring.Brake(Vector3.zero, Vector3.up * 25f, Vector3.up * 5f, Vector3.zero,
                Vector3.zero, 20f, 1f, 10000f, 0.02f);
            float closing = 25f + braked.y * 0.02f;
            Assert.AreEqual(GrapplePlantSpring.StopSpeed(5f, 20f, 1f), closing, 0.001f);
        }

        [Test]
        public void SlowBodyIsNotBraked() {
            Vector3 hold = Vector3.up * 3f;
            Vector3 braked = GrapplePlantSpring.Brake(Vector3.zero, Vector3.up * 2f, Vector3.up * 5f, Vector3.zero, hold,
                20f, 1f, 400f, 0.02f);
            Assert.AreEqual(hold, braked);
        }

        [Test]
        public void BodyFlyingInStopsNearItsSpot() {
            Vector3 position = Vector3.zero;
            Vector3 velocity = Vector3.up * 25f;
            Vector3 spot = Vector3.up * 30f;
            for (int i = 0; i < 500; i++) {
                Vector3 hold = GrapplePlantSpring.Acceleration(position, velocity, spot, Vector3.zero, 80f, 14f, 150f);
                velocity += GrapplePlantSpring.Brake(position, velocity, spot, Vector3.zero, hold, 20f, 1f, 400f, 0.02f) * 0.02f;
                position += velocity * 0.02f;
                Assert.Less(position.y, spot.y + 0.3f);
            }

            Assert.AreEqual(spot.y, position.y, 0.05f);
            Assert.Less(velocity.magnitude, 0.1f);
        }

        [Test]
        public void LandingHoldDoesNotDampTheSpeedTowardTheSpot() {
            Vector3 landing = GrapplePlantSpring.Landing(Vector3.zero, Vector3.up * 10f, Vector3.up * 0.5f, Vector3.zero,
                80f, 14f, 150f);
            Assert.AreEqual(40f, landing.y, 0.001f);
        }

        [Test]
        public void LandingHoldDampsTheSidewaysSpeed() {
            Vector3 landing = GrapplePlantSpring.Landing(Vector3.zero, Vector3.right * 2f, Vector3.up * 0.5f, Vector3.zero,
                80f, 14f, 150f);
            Assert.AreEqual(-28f, landing.x, 0.001f);
        }

        [Test]
        public void TautRopeDoesNotSag() =>
            Assert.AreEqual(0f, GrappleLineShape.Sag(10f, 0f), 0.0001f);

        [Test]
        public void SagIsDeepestInTheMiddle() {
            Vector3 middle = GrappleLineShape.Point(Vector3.zero, Vector3.right * 10f, 0.5f, Vector3.down, 2f,
                Vector3.forward, 0f, 3, 0f);
            Vector3 end = GrappleLineShape.Point(Vector3.zero, Vector3.right * 10f, 1f, Vector3.down, 2f,
                Vector3.forward, 0f, 3, 0f);
            Assert.AreEqual(-2f, middle.y, 0.0001f);
            Assert.AreEqual(0f, end.y, 0.0001f);
        }

        [Test]
        public void SagHangsDownOffTheRope() {
            Vector3 direction = GrappleLineShape.SagDirection(Vector3.right, 0f);
            Assert.AreEqual(-1f, direction.y, 0.0001f);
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
