using Features.DiveTutorialModule.Death;
using NUnit.Framework;
using UnityEngine;

namespace Features.DiveTutorialModule.Editor.Tests {
    public sealed class DiveDeathMarkRuleTests {
        private const float ARRIVED = 12f;

        private static readonly Vector3 DEATH = new(0f, 50f, 0f);
        private static readonly Vector3 PLATFORM = Vector3.zero;

        [Test]
        public void WhenThePlayerDies_ThenThePlaceIsKept() =>
            Assert.AreEqual(DEATH, DiveDeathMarkRule.Next(null, true, false, DEATH, ARRIVED));

        [Test]
        public void WhenTheDeadBodyIsPutOnThePlatform_ThenThePlaceStays() =>
            Assert.AreEqual(DEATH, DiveDeathMarkRule.Next(DEATH, true, true, PLATFORM, ARRIVED));

        [Test]
        public void WhenThePlayerIsBackAlive_ThenThePlaceStaysUntilTheyGetThere() {
            Assert.AreEqual(DEATH, DiveDeathMarkRule.Next(DEATH, false, true, PLATFORM, ARRIVED));
            Assert.IsNull(DiveDeathMarkRule.Next(DEATH, false, false, DEATH + Vector3.right * 5f, ARRIVED));
        }

        [Test]
        public void WhenThePlayerDiesAgain_ThenTheNewPlaceTakesOver() =>
            Assert.AreEqual(PLATFORM, DiveDeathMarkRule.Next(DEATH, true, false, PLATFORM, ARRIVED));
    }
}
