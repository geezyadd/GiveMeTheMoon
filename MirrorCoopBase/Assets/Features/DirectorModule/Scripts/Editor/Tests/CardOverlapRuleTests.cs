using Features.DirectorModule.Scripts.Core;
using NUnit.Framework;

namespace Features.DirectorModule.Editor.Tests {
    public sealed class CardOverlapRuleTests {
        [Test]
        public void WhenNothingRuns_ThenAThreatAndAPositiveCardMayStart() {
            Assert.IsTrue(CardOverlapRule.CanStartThreat(0, 0));
            Assert.IsTrue(CardOverlapRule.CanStartPositive(0, 0));
        }

        [Test]
        public void WhenAThreatRuns_ThenNoNewThreatAndNoPositiveCard() {
            Assert.IsFalse(CardOverlapRule.CanStartThreat(1, 0));
            Assert.IsFalse(CardOverlapRule.CanStartPositive(1, 0));
        }

        [Test]
        public void WhenAPositiveCardRuns_ThenNoThreatAndNoSecondPositiveCard() {
            Assert.IsFalse(CardOverlapRule.CanStartThreat(0, 1));
            Assert.IsFalse(CardOverlapRule.CanStartPositive(0, 1));
        }
    }
}
