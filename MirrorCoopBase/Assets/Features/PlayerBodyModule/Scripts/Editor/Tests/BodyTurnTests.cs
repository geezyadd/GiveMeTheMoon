using Features.PlayerAnimationModule;
using NUnit.Framework;
using UnityEngine;

namespace Features.PlayerBodyModule.Editor.Tests {
    public sealed class BodyTurnTests {
        private const float STEP_SECONDS = 0.01f;

        private static readonly BodyTurnSettings SETTINGS = new() {
            Seconds = 0.2f,
            MaxDegreesPerSecond = 220f,
            MaxBehindDegrees = 70f,
            LetGoSeconds = 0.1f
        };

        [Test]
        public void WhenTheLookTurns_ThenTheBodyComesRoundToItWithoutGoingPast() {
            BodyTurn turn = LookedAway(60f);
            float last = turn.Behind;
            Assert.Less(last, -50f);
            for (int i = 0; i < 150; i++) {
                turn.Step(60f, true, SETTINGS, STEP_SECONDS);
                Assert.GreaterOrEqual(turn.Behind, last - 0.001f);
                Assert.LessOrEqual(turn.Behind, 0.01f);
                Assert.LessOrEqual(turn.Behind - last, SETTINGS.MaxDegreesPerSecond * STEP_SECONDS + 0.01f);
                last = turn.Behind;
            }

            Assert.AreEqual(0f, last, 0.5f);
        }

        [Test]
        public void WhenTheLookSpinsFast_ThenTheBodyIsNeverLeftFurtherThanTheLimit() {
            var turn = new BodyTurn();
            for (int i = 0; i < 200; i++) {
                turn.Step(i * 9f % 360f, true, SETTINGS, STEP_SECONDS);
                Assert.LessOrEqual(Mathf.Abs(turn.Behind), SETTINGS.MaxBehindDegrees);
            }
        }

        [Test]
        public void WhenTheBodyDoesNotStand_ThenItTurnsWithTheLook() {
            var turn = new BodyTurn();
            for (int i = 0; i < 50; i++)
                turn.Step(i * 5f, false, SETTINGS, STEP_SECONDS);

            Assert.AreEqual(0f, turn.Behind);
        }

        private static BodyTurn LookedAway(float degrees) {
            var turn = new BodyTurn();
            turn.Step(0f, true, SETTINGS, STEP_SECONDS);
            turn.Step(degrees, true, SETTINGS, STEP_SECONDS);
            return turn;
        }
    }
}
