using NUnit.Framework;

namespace Features.RunLogModule.Editor.Tests {
    public sealed class RunLogConditionTests {
        private const float STEP = 0.5f;
        private const float AFTER = 1f;

        [Test]
        public void WhenItLastsLongEnough_ThenItIsToldOnceAndOnceWhenItIsOver() {
            RunLogCondition condition = new();
            Assert.AreEqual(RunLogConditionChange.None, condition.Step(true, STEP, AFTER));
            Assert.AreEqual(RunLogConditionChange.Began, condition.Step(true, STEP, AFTER));
            Assert.AreEqual(RunLogConditionChange.None, condition.Step(true, STEP, AFTER));

            Assert.AreEqual(RunLogConditionChange.Ended, condition.Step(false, STEP, AFTER));
            Assert.AreEqual(1.5f, condition.Seconds, 0.001f);
            Assert.AreEqual(RunLogConditionChange.None, condition.Step(false, STEP, AFTER));
        }

        [Test]
        public void WhenItIsShort_ThenNothingIsToldAndTheTimeStartsOver() {
            RunLogCondition condition = new();
            condition.Step(true, STEP, AFTER);

            Assert.AreEqual(RunLogConditionChange.None, condition.Step(false, STEP, AFTER));
            Assert.AreEqual(RunLogConditionChange.None, condition.Step(true, STEP, AFTER));
        }

        [Test]
        public void WhenItComesBackRightAfterItsEnd_ThenItHasToLastAgain() {
            RunLogCondition condition = new();
            condition.Step(true, AFTER, AFTER);
            condition.Step(false, STEP, AFTER);

            Assert.AreEqual(RunLogConditionChange.None, condition.Step(true, STEP, AFTER));
            Assert.AreEqual(RunLogConditionChange.Began, condition.Step(true, STEP, AFTER));
        }
    }
}
