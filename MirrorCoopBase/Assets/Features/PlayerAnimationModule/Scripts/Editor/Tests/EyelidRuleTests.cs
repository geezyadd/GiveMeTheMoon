using Features.PlayerAnimationModule.Eyes;
using NUnit.Framework;

namespace Features.PlayerAnimationModule.Editor.Tests {
    public sealed class EyelidRuleTests {
        [Test]
        public void OnePoseIsAlwaysPicked() {
            Assert.That(EyelidRule.PickNext(0, 1, 0.7f), Is.EqualTo(0));
        }

        [Test]
        public void NoCurrentPicksByRoll() {
            Assert.That(EyelidRule.PickNext(-1, 5, 0f), Is.EqualTo(0));
            Assert.That(EyelidRule.PickNext(-1, 5, 0.999f), Is.EqualTo(4));
        }

        [Test]
        public void NextIsNeverTheCurrent() {
            for (int current = 0; current < 5; current++)
                for (float roll = 0f; roll < 1f; roll += 0.05f) {
                    int next = EyelidRule.PickNext(current, 5, roll);
                    Assert.That(next, Is.Not.EqualTo(current));
                    Assert.That(next, Is.InRange(0, 4));
                }
        }

        [Test]
        public void BlinkShutsHoldsAndOpens() {
            Assert.That(EyelidRule.BlinkWeight(0f, 0.1f, 0.1f, 0.2f), Is.EqualTo(0f));
            Assert.That(EyelidRule.BlinkWeight(0.05f, 0.1f, 0.1f, 0.2f), Is.EqualTo(0.5f).Within(0.001f));
            Assert.That(EyelidRule.BlinkWeight(0.15f, 0.1f, 0.1f, 0.2f), Is.EqualTo(1f));
            Assert.That(EyelidRule.BlinkWeight(0.3f, 0.1f, 0.1f, 0.2f), Is.EqualTo(0.5f).Within(0.001f));
            Assert.That(EyelidRule.BlinkWeight(0.5f, 0.1f, 0.1f, 0.2f), Is.EqualTo(0f));
        }

        [Test]
        public void BlinkIsOverAfterAllThree() {
            Assert.That(EyelidRule.BlinkOver(0.39f, 0.1f, 0.1f, 0.2f), Is.False);
            Assert.That(EyelidRule.BlinkOver(0.4f, 0.1f, 0.1f, 0.2f), Is.True);
        }
    }
}
