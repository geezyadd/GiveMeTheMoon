using Features.DiveModule.BlackHole;
using NUnit.Framework;
using UnityEngine;

namespace Features.DiveModule.Editor.Tests {
    public sealed class DiveBlackHoleRuleTests {
        [TestCase(20f, 4f, true)]
        [TestCase(20.1f, 4f, false)]
        [TestCase(19f, 1f, false)]
        [TestCase(18f, 0f, true)]
        public void ARockIsTouchedByItsEdge(float distance, float size, bool isTouched) =>
            Assert.AreEqual(isTouched, DiveBlackHoleRule.IsTouched(Vector3.right * distance, size, Vector3.zero, 18f));
    }
}
