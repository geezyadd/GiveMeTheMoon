using NUnit.Framework;
using UnityEngine;

namespace Features.PlaneModule.Editor.Tests {
    public sealed class PlaneDamageTests {
        private const float FAST = 40f;
        private const float STEP = 0.02f;

        private readonly PlaneDamageSettings _settings = new();

        [TestCase(3f, false, true)]
        [TestCase(5.3f, false, true)]
        [TestCase(8f, false, false)]
        [TestCase(2.5f, true, true)]
        [TestCase(5f, true, false)]
        public void WhenARockIsHit_ThenOnlyAnUnbreakableOneHasToBeSmaller(float size, bool isUnbreakable, bool isSmall) =>
            Assert.AreEqual(isSmall, PlaneHitRule.IsSmall(size, isUnbreakable, _settings));

        [TestCase(true, false, FAST, PlaneHitKind.Smash)]
        [TestCase(true, true, 1f, PlaneHitKind.Smash)]
        [TestCase(false, false, FAST, PlaneHitKind.Crash)]
        [TestCase(false, true, FAST, PlaneHitKind.BreakWing)]
        [TestCase(false, false, 3f, PlaneHitKind.Scrape)]
        [TestCase(false, true, 3f, PlaneHitKind.Scrape)]
        public void WhenSomethingIsHit_ThenItsSizeAndTheSpeedDecide(bool isSmall, bool isWing, float speed, PlaneHitKind expected) =>
            Assert.AreEqual(expected, PlaneHitRule.KindOf(isSmall, isWing, speed, _settings));

        [Test]
        public void WhenOneWingKeepsHittingRocks_ThenOnlyItGivesOut() {
            PlaneWingHealth health = new(_settings, 100f);
            int hits = 1;
            while (health.Damage(PlaneWingSides.Left, 3f, hits) == false)
                hits++;

            Assert.AreEqual(4, hits);
            Assert.IsFalse(health.Damage(PlaneWingSides.Right, 3f, hits));
        }

        [Test]
        public void WhenThePiecesOfARockFollow_ThenTheyDoNoMoreDamage() {
            PlaneWingHealth health = new(_settings, 100f);
            for (int i = 0; i < 20; i++)
                Assert.IsFalse(health.Damage(PlaneWingSides.Left, 3f, i * 0.01));
        }

        [Test]
        public void WhenAWingIsLost_ThenThePlaneRollsToItsSide() {
            Assert.Greater(RollAfter(PlaneWingSides.Left), 10f);
            Assert.Less(RollAfter(PlaneWingSides.Right), -10f);
        }

        [Test]
        public void WhenItSpirals_ThenItsWayWindsButKeepsGoingForward() {
            PlaneSpiral spiral = new(_settings, PlaneWingSides.Left, Vector3.zero);
            Quaternion rotation = Quaternion.identity;
            Vector3 position = Vector3.zero;
            float mostOff = 0f;
            for (float time = 0f; time < 12f; time += STEP) {
                rotation = spiral.Step(rotation, STEP);
                position += rotation * Vector3.forward * (FAST * STEP);
                mostOff = Mathf.Max(mostOff, Vector3.Angle(Vector3.forward, rotation * Vector3.forward));
            }

            Assert.Greater(mostOff, 15f);
            Assert.Greater(position.magnitude, FAST * 12f * 0.7f);
        }

        [Test]
        public void WhenItAlreadySpins_ThenItSpinsOnAtFullSpeed() {
            Vector3 rates = PlaneSpiral.RatesOf(_settings, PlaneWingSides.Left);
            PlaneSpiral spiral = new(_settings, PlaneWingSides.Left, rates);

            Assert.AreEqual(rates.magnitude * STEP, Quaternion.Angle(Quaternion.identity, spiral.Step(Quaternion.identity, STEP)), 0.1f);
        }

        [Test]
        public void WhenTheViewGoesOverToThePlane_ThenItDoesNotJump() {
            PlaneViewHold view = new();
            view.HoldLevel(30f);
            Quaternion plane = Quaternion.Euler(10f, 50f, 40f);
            Quaternion before = view.Step(plane, STEP);
            view.TurnWith(plane, Quaternion.identity, 0.7f);

            Assert.Less(Quaternion.Angle(before, view.Step(plane, STEP)), 2f);
            Assert.Less(Quaternion.Angle(plane, view.Step(plane, 1f)), 0.1f);
        }

        [Test]
        public void WhenThePilotClimbsOut_ThenTheCameraGlidesFromTheFarViewToTheCabin() {
            Pose far = new(new Vector3(0f, 4f, -22f), Quaternion.identity);
            Vector3 seat = new(0f, 0.35f, -1.1f);
            PlaneExitShotPlace place = new();
            PlaneExitShot shot = new(place, _settings.ExitShotSeconds, far, seat);

            Assert.Less(Vector3.Distance(far.position, shot.Step(0f).position), 0.01f);
            Pose near = shot.Step(_settings.ExitShotSeconds);
            Assert.Less(Vector3.Distance(seat + place.Eye, near.position), 0.01f);
            Assert.Less(Vector3.Angle(seat + place.Target - near.position, near.rotation * Vector3.forward), 0.1f);
            Assert.Less(Vector3.Distance(near.position, shot.Step(1f).position), 0.01f);
        }

        [TestCase(20f)]
        [TestCase(100f)]
        [TestCase(180f)]
        [TestCase(-150f)]
        public void WhenThePlayerIsOffThePlane_ThenTheCameraGoesWithThemAndComesLevelSmoothly(float roll) {
            const float spin = 150f;
            Pose eye = new(new Vector3(-5f, 3f, -4f), Quaternion.Euler(10f, 50f, roll));
            PlaneJumpShot shot = new(eye, Vector3.zero, Vector3.forward, spin, 1.2f);
            Vector3 player = Vector3.zero;
            Quaternion before = eye.rotation;
            float speedBefore = spin;
            while (shot.IsLevel == false) {
                player += Vector3.forward * (FAST * STEP);
                Pose now = shot.Step(player, STEP);
                float speed = Quaternion.Angle(before, now.rotation) / STEP;
                Assert.AreEqual(eye.position.magnitude, Vector3.Distance(player, now.position), 0.01f);
                Assert.Less(speed, 450f);
                Assert.Less(Mathf.Abs(speed - speedBefore), 45f);
                before = now.rotation;
                speedBefore = speed;
            }

            Assert.AreEqual(0f, Mathf.DeltaAngle(0f, before.eulerAngles.z), 0.5f);
        }

        private float RollAfter(PlaneWingSides lost) {
            PlaneSpiral spiral = new(_settings, lost, Vector3.zero);
            Quaternion rotation = Quaternion.identity;
            for (float time = 0f; time < 0.8f; time += STEP)
                rotation = spiral.Step(rotation, STEP);

            return Mathf.DeltaAngle(0f, rotation.eulerAngles.z);
        }
    }
}
