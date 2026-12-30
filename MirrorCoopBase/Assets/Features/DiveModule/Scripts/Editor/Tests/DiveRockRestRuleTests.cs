using Features.DiveModule.Rest;
using NUnit.Framework;
using UnityEngine;

namespace Features.DiveModule.Editor.Tests {
    public sealed class DiveRockRestRuleTests {
        [Test]
        public void WhenTheRockIsBig_ThenItWakesFromFartherOff() {
            Assert.AreEqual(120f, DiveRockRestRule.WakeDistance(2f, 120f, 15f));
            Assert.AreEqual(300f, DiveRockRestRule.WakeDistance(20f, 120f, 15f));
        }

        [Test]
        public void WhenOnePlayerOfTheCrewIsNear_ThenTheRockIsNear() {
            var players = new[] { new Vector3(900f, 0f, 0f), new Vector3(100f, 0f, 0f) };

            Assert.IsTrue(DiveRockRestRule.IsNear(Vector3.zero, players, 120f, isResting: true));
            Assert.IsFalse(DiveRockRestRule.IsNear(Vector3.zero, new[] { players[0] }, 120f, isResting: true));
        }

        [Test]
        public void WhenAPlayerIsJustPastTheWakeDistance_ThenAnAwakeRockStaysAwakeAndARestingOneRests() {
            var players = new[] { new Vector3(125f, 0f, 0f) };

            Assert.IsTrue(DiveRockRestRule.IsNear(Vector3.zero, players, 120f, isResting: false));
            Assert.IsFalse(DiveRockRestRule.IsNear(Vector3.zero, players, 120f, isResting: true));
        }
    }
}
