using NUnit.Framework;
using UnityEngine;

namespace Features.PlaneModule.Editor.Tests {
    public sealed class PlaneRollTests {
        private const float STEP = 0.02f;
        private const float FULL_TURNS_IN_THREE_SECONDS = 720f;

        [Test]
        public void WhenASideIsHeld_ThenThePlaneKeepsSpinningThatWay() {
            PlaneRoll roll = new(new PlaneFlightSettings());

            Assert.Less(Spin(roll, 1f, 3f), -FULL_TURNS_IN_THREE_SECONDS);
            Assert.Greater(Spin(new PlaneRoll(new PlaneFlightSettings()), -1f, 3f), FULL_TURNS_IN_THREE_SECONDS);
        }

        [Test]
        public void WhenLetGoAtAnyMoment_ThenItComesBackUprightNoFasterThanItSpins([NUnit.Framework.Range(0.1f, 1.9f, 0.2f)] float heldSeconds) {
            PlaneFlightSettings settings = new();
            PlaneRoll roll = new(settings);
            Spin(roll, 1f, heldSeconds);

            float mostPerStep = 0f;
            for (float time = 0f; time < 3f; time += STEP) {
                float before = roll.Angle;
                roll.Step(0f, STEP);
                mostPerStep = Mathf.Max(mostPerStep, Mathf.Abs(Mathf.DeltaAngle(before, roll.Angle)));
            }

            Assert.AreEqual(0f, Mathf.DeltaAngle(0f, roll.Angle), 1f);
            Assert.LessOrEqual(mostPerStep, settings.RollDegreesPerSecond * STEP * 1.01f);
        }

        [Test]
        public void WhenASideIsPressed_ThenTheSpinBuildsUpSlowlyAtFirst() {
            PlaneFlightSettings settings = new();
            PlaneRoll roll = new(settings);
            float beginning = Mathf.Abs(Spin(roll, 1f, settings.RollSpeedUpSeconds * 0.25f));
            Assert.Less(beginning, settings.RollDegreesPerSecond * settings.RollSpeedUpSeconds * 0.25f * 0.15f);
        }

        [Test]
        public void WhenLetGoInAFastSpin_ThenItNeverTurnsBack([NUnit.Framework.Range(1f, 1.9f, 0.1f)] float heldSeconds) {
            PlaneRoll roll = new(new PlaneFlightSettings());
            Spin(roll, 1f, heldSeconds);
            for (float time = 0f; time < 3f; time += STEP) {
                float before = roll.Angle;
                roll.Step(0f, STEP);
                Assert.LessOrEqual(roll.Angle, before + 0.2f);
            }
        }

        private static float Spin(PlaneRoll roll, float side, float seconds) {
            float turned = 0f;
            for (float time = 0f; time < seconds; time += STEP) {
                float before = roll.Angle;
                roll.Step(side, STEP);
                turned += Mathf.DeltaAngle(before, roll.Angle);
            }

            return turned;
        }
    }
}
