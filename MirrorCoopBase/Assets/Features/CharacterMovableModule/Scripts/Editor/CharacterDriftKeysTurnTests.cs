using Features.CharacterMovableModule.Scripts.Drift;
using NUnit.Framework;
using UnityEngine;

namespace Features.CharacterMovableModule.Editor.Tests {
    public sealed class CharacterDriftKeysTurnTests {
        private const float STEP = 0.02f;

        private readonly CharacterDriftSettings _settings = new(1.2f, 0.6f, 2f, 2f);

        [Test]
        public void WhenTheKeysAreHeld_ThenTheBodySoonTurnsAsInAFullFlight() {
            CharacterDriftKeysTurn turn = new();
            Run(turn, Vector3.right, 0.5f);

            Assert.Greater(turn.Flight.x, _settings.HeadFirstFullSpeedMetersPerSecond);
        }

        [Test]
        public void WhenTheKeysAreLetGo_ThenNothingOfTheTurnStays() {
            CharacterDriftKeysTurn turn = new();
            Run(turn, Vector3.right, 2f);
            Run(turn, Vector3.zero, 10f);

            Assert.Less(turn.Flight.magnitude, 0.05f);
        }

        private void Run(CharacterDriftKeysTurn turn, Vector3 push, float seconds) {
            for (float time = 0f; time < seconds; time += STEP)
                turn.Step(push, _settings, STEP);
        }
    }
}
