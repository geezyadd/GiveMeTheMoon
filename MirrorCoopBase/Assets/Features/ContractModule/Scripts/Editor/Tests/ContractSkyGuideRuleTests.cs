using Features.ContractModule.Scripts.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.ContractModule.Editor.Tests {
    // The sky's turn that keeps a constellation toward the next point: the target yaw turns the constellation's ground
    // direction onto the way from the ship to the point, a step never goes past the allowed rate, and a direction
    // with no ground part keeps the yaw.
    public sealed class ContractSkyGuideRuleTests {
        private const float TOLERANCE = 0.01f;

        [Test]
        public void TheTargetYawTurnsTheConstellationOntoTheWayToThePoint() {
            Vector3 constellation = new Vector3(0f, 0.4f, 1f).normalized;
            Vector3 ship = new(10f, 50f, 10f);
            Vector3 point = new(310f, 0f, 10f);

            float yaw = ContractSkyGuideRule.TargetYaw(constellation, ship, point, 0f);
            Vector3 turned = ContractSkyGuideRule.Turn(constellation, yaw);

            Assert.AreEqual(90f, yaw, TOLERANCE);
            Assert.AreEqual(0f, Vector3.Angle(new Vector3(turned.x, 0f, turned.z), Vector3.right), TOLERANCE);
            Assert.AreEqual(constellation.y, turned.y, TOLERANCE, "The turn kept the constellation's height.");
        }

        [Test]
        public void AStepGoesNoFurtherThanTheRateAndTheShortWayRound() {
            Assert.AreEqual(1.5f, ContractSkyGuideRule.Step(0f, 40f, 1.5f), TOLERANCE);
            Assert.AreEqual(-1.5f, ContractSkyGuideRule.Step(0f, 300f, 1.5f), TOLERANCE);
            Assert.AreEqual(40f, ContractSkyGuideRule.Step(39.5f, 40f, 1.5f), TOLERANCE);
        }

        [Test]
        public void TheBeckonGrowsFromTheBeckonAngleToTheSightAngle() {
            Assert.AreEqual(0f, ContractSkyGuideRule.BeckonStrength(40f, 30f, 15f), TOLERANCE);
            Assert.AreEqual(0.5f, ContractSkyGuideRule.BeckonStrength(22.5f, 30f, 15f), TOLERANCE);
            Assert.AreEqual(1f, ContractSkyGuideRule.BeckonStrength(10f, 30f, 15f), TOLERANCE);
        }

        [Test]
        public void AConstellationStraightUpOrAPointUnderTheShipKeepsTheYaw() {
            Assert.AreEqual(12f, ContractSkyGuideRule.TargetYaw(Vector3.up, Vector3.zero, Vector3.right, 12f), TOLERANCE);
            Assert.AreEqual(12f, ContractSkyGuideRule.TargetYaw(Vector3.forward, Vector3.zero, Vector3.down * 5f, 12f), TOLERANCE);
        }
    }
}
