using NUnit.Framework;

namespace Features.HandHoldModule.Editor.Tests {
    public sealed class HandHoldWishRuleTests {
        private readonly HandHoldWishRule _rule = new();

        [Test]
        public void WhenTheButtonIsHeldAndNothingBlocks_ThenTheWishCounts() =>
            Assert.That(_rule.Allows(State(isButtonHeld: true)), Is.True);

        [Test]
        public void WhenTheButtonIsNotHeld_ThenNoWish() =>
            Assert.That(_rule.Allows(State(isButtonHeld: false)), Is.False);

        [Test]
        public void WhenAnItemIsInTheHand_ThenNoWish() =>
            Assert.That(_rule.Allows(State(isButtonHeld: true, isHoldingItem: true)), Is.False);

        [Test]
        public void WhenSeated_ThenNoWish() =>
            Assert.That(_rule.Allows(State(isButtonHeld: true, isSeated: true)), Is.False);

        [Test]
        public void WhenControlIsBlocked_ThenNoWish() =>
            Assert.That(_rule.Allows(State(isButtonHeld: true, isControlBlocked: true)), Is.False);

        [Test]
        public void WhenTheCursorIsFree_ThenNoWish() =>
            Assert.That(_rule.Allows(State(isButtonHeld: true, isCursorFree: true)), Is.False);

        private static HandHoldWishState State(bool isButtonHeld, bool isHoldingItem = false, bool isSeated = false,
            bool isControlBlocked = false, bool isCursorFree = false) =>
            new HandHoldWishState(isButtonHeld, isHoldingItem, isSeated, isControlBlocked, isCursorFree);
    }
}
