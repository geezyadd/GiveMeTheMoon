using Features.ConstellationSearchModule.Scripts.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.ConstellationSearchModule.Editor.Tests {
    // A painted direction turns with the sky around the vertical and keeps its height.
    public sealed class ConstellationAimRuleTests {
        private const float TOLERANCE = 0.05f;

        [Test]
        public void AnUnturnedSkyKeepsItsDirections() {
            Vector3 painted = new Vector3(0.3f, 0.4f, 1f).normalized;

            Assert.AreEqual(0f, Vector3.Angle(painted, ConstellationAimRule.Turn(painted, 0f)), TOLERANCE);
        }

        [Test]
        public void ATurnedSkyTakesItsConstellationsAlongAtTheirHeight() {
            Vector3 painted = new Vector3(0f, 0.5f, 1f).normalized;

            Vector3 turned = ConstellationAimRule.Turn(painted, 90f);

            Assert.AreEqual(0f, Vector3.Angle(new Vector3(1f, 0.5f, 0f), turned), TOLERANCE);
            Assert.AreEqual(painted.y, turned.y, TOLERANCE);
        }
    }
}
