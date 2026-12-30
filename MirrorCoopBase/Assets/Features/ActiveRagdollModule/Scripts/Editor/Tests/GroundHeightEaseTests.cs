using NUnit.Framework;
using UnityEngine;

namespace Features.ActiveRagdollModule.Editor.Tests {
    public sealed class GroundHeightEaseTests {
        private const float EASE_SECONDS = 0.12f;
        private const float MAX_BEHIND = 0.25f;
        private const float STEP_SECONDS = 0.02f;

        [Test]
        public void WhenTheGroundFlickers_ThenTheHeldHeightMovesMuchLess() {
            var ease = new GroundHeightEase();
            float lowest = float.MaxValue;
            float highest = float.MinValue;
            for (int i = 0; i < 200; i++) {
                float ground = i % 4 < 2 ? 0f : 0.1f;
                float held = ground + ease.Step(ground, EASE_SECONDS, MAX_BEHIND, STEP_SECONDS);
                if (i < 50)
                    continue;

                lowest = Mathf.Min(lowest, held);
                highest = Mathf.Max(highest, held);
            }

            Assert.Less(highest - lowest, 0.03f);
        }

        [Test]
        public void WhenTheGroundStaysHigher_ThenTheBodyComesUpToIt() {
            var ease = new GroundHeightEase();
            ease.Step(0f, EASE_SECONDS, MAX_BEHIND, STEP_SECONDS);
            for (int i = 0; i < 50; i++)
                ease.Step(0.2f, EASE_SECONDS, MAX_BEHIND, STEP_SECONDS);

            Assert.AreEqual(0f, ease.Step(0.2f, EASE_SECONDS, MAX_BEHIND, STEP_SECONDS), 0.001f);
        }

        [Test]
        public void WhenTheStepIsHigh_ThenTheBodyIsNeverFurtherBehindThanTheLimit() {
            var ease = new GroundHeightEase();
            ease.Step(0f, EASE_SECONDS, MAX_BEHIND, STEP_SECONDS);

            Assert.LessOrEqual(Mathf.Abs(ease.Step(3f, EASE_SECONDS, MAX_BEHIND, STEP_SECONDS)), MAX_BEHIND);
        }

        [Test]
        public void WhenThereIsNoEaseTime_ThenTheGroundIsTakenAtOnce() {
            var ease = new GroundHeightEase();
            ease.Step(0f, 0f, MAX_BEHIND, STEP_SECONDS);

            Assert.AreEqual(0f, ease.Step(1f, 0f, MAX_BEHIND, STEP_SECONDS));
        }
    }
}
