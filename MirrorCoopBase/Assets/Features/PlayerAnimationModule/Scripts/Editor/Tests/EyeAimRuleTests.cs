using Features.PlayerAnimationModule.Eyes;
using NUnit.Framework;
using UnityEngine;

namespace Features.PlayerAnimationModule.Editor.Tests {
    public sealed class EyeAimRuleTests {
        private const float Tolerance = 0.01f;

        [Test]
        public void StraightAheadIsRest() {
            Vector2 aim = EyeAimRule.Aim(Vector3.forward, Vector3.forward, Vector3.up, 30f, 20f, 20f);
            Assert.That(aim.magnitude, Is.LessThan(Tolerance));
        }

        [Test]
        public void ZeroDirectionIsRest() {
            Assert.That(EyeAimRule.Aim(Vector3.zero, Vector3.forward, Vector3.up, 30f, 20f, 20f), Is.EqualTo(Vector2.zero));
        }

        [Test]
        public void RightAndUpArePositive() {
            Vector2 aim = EyeAimRule.Aim(new Vector3(1f, 1f, 10f), Vector3.forward, Vector3.up, 30f, 20f, 20f);
            Assert.That(aim.x, Is.GreaterThan(0f));
            Assert.That(aim.y, Is.GreaterThan(0f));
        }

        [Test]
        public void HeldWithinLimits() {
            Vector2 aim = EyeAimRule.Aim(new Vector3(-10f, -10f, 1f), Vector3.forward, Vector3.up, 30f, 20f, 20f);
            Assert.That(aim.x, Is.EqualTo(-30f).Within(Tolerance));
            Assert.That(aim.y, Is.EqualTo(-20f).Within(Tolerance));
        }

        [Test]
        public void UpAndDownHaveTheirOwnLimits() {
            Assert.That(EyeAimRule.Aim(new Vector3(0f, 10f, 1f), Vector3.forward, Vector3.up, 30f, 5f, 25f).y,
                Is.EqualTo(5f).Within(Tolerance));
            Assert.That(EyeAimRule.Aim(new Vector3(0f, -10f, 1f), Vector3.forward, Vector3.up, 30f, 5f, 25f).y,
                Is.EqualTo(-25f).Within(Tolerance));
        }

        [Test]
        public void TurnPointsTheRestLookAtTheAim() {
            Vector3 direction = new Vector3(1f, 0.5f, 4f).normalized;
            Vector2 aim = EyeAimRule.Aim(direction, Vector3.forward, Vector3.up, 90f, 90f, 90f);
            Vector3 turned = EyeAimRule.Turn(aim, Vector3.forward, Vector3.up) * Vector3.forward;
            Assert.That(Vector3.Angle(turned, direction), Is.LessThan(0.1f));
        }

        [Test]
        public void TurnWorksInAnyBasis() {
            Vector3 forward = Vector3.right;
            Vector3 up = Vector3.back;
            Vector3 direction = new Vector3(3f, 1f, -1f).normalized;
            Vector2 aim = EyeAimRule.Aim(direction, forward, up, 90f, 90f, 90f);
            Vector3 turned = EyeAimRule.Turn(aim, forward, up) * forward;
            Assert.That(Vector3.Angle(turned, direction), Is.LessThan(0.1f));
        }

        [Test]
        public void StepWithoutSmoothingJumps() {
            Assert.That(EyeAimRule.Step(Vector2.zero, new Vector2(10f, 5f), 0f, 0.016f), Is.EqualTo(new Vector2(10f, 5f)));
        }

        [Test]
        public void StepMovesPartWay() {
            Vector2 shown = EyeAimRule.Step(Vector2.zero, new Vector2(10f, 0f), 0.1f, 0.016f);
            Assert.That(shown.x, Is.GreaterThan(0f).And.LessThan(10f));
        }
    }
}
