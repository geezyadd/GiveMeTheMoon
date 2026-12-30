using Features.CharacterMovableModule.Scripts.Landing;
using NUnit.Framework;
using UnityEngine;

namespace Features.PlayerBodyModule.Editor.Tests {
    // A body hopping to a near rock leaps chest first along the way and has its feet on the rock at the end.
    public sealed class HopTurnTests {
        private static readonly Quaternion SURFACE = Quaternion.Euler(0f, 0f, 90f);

        [TestCase(0f, 90f)]
        [TestCase(0.85f, 0f)]
        [TestCase(1f, 0f)]
        public void WhenHopping_ThenTheFeetAreOnTheRockAtTheEnd(float share, float expectedDegreesLeft) {
            var turn = new HopTurn();
            var landing = new FloorLanding();
            landing.Hop(null);
            turn.Tilt(Quaternion.identity, SURFACE, Quaternion.identity, landing);
            landing.FlipShare = share;

            Quaternion shown = turn.Tilt(Quaternion.identity, SURFACE, Quaternion.identity, landing);

            Assert.AreEqual(expectedDegreesLeft, Quaternion.Angle(shown, SURFACE), 0.5f);
        }

        [Test]
        public void WhenInTheMiddleOfTheWay_ThenTheChestGoesAlongIt() {
            var turn = new HopTurn();
            var landing = new FloorLanding();
            Quaternion facing = Quaternion.Euler(0f, 40f, 0f);
            landing.HopDirection = new Vector3(1f, 1f, 0f).normalized;
            landing.Hop(null);
            turn.Tilt(Quaternion.identity, SURFACE, facing, landing);
            landing.FlipShare = 0.4f;

            Quaternion shown = turn.Tilt(Quaternion.identity, SURFACE, facing, landing) * facing;

            Assert.AreEqual(0f, Vector3.Angle(shown * Vector3.forward, landing.HopDirection), 0.5f);
        }
    }
}
