using NUnit.Framework;

namespace Features.BackpackModule.Editor.Tests {
    public sealed class BackpackUpgradeRuleTests {
        [Test]
        public void WhenNextLevel_ThenUpgradeAllowed() =>
            Assert.IsTrue(BackpackUpgradeRule.CanUpgrade(0, 1, 4));

        [Test]
        public void WhenLevelSkipped_ThenUpgradeRefused() =>
            Assert.IsFalse(BackpackUpgradeRule.CanUpgrade(0, 2, 4));

        [Test]
        public void WhenSameOrLowerLevel_ThenUpgradeRefused() {
            Assert.IsFalse(BackpackUpgradeRule.CanUpgrade(2, 2, 4));
            Assert.IsFalse(BackpackUpgradeRule.CanUpgrade(2, 1, 4));
        }

        [Test]
        public void WhenPastTheLastLevel_ThenUpgradeRefused() =>
            Assert.IsFalse(BackpackUpgradeRule.CanUpgrade(3, 4, 4));
    }
}
