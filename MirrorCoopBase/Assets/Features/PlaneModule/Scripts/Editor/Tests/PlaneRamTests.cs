using System.Linq;
using Features.AddressablesConstantGeneratorModule.EditorLoading;
using Features.AddressablesConstantsGenerator.Generated;
using NUnit.Framework;
using UnityEngine;

namespace Features.PlaneModule.Editor.Tests {
    public sealed class PlaneRamTests {
        private const float FAST = 40f;
        private const float SLOW = 3f;

        private readonly PlaneDamageSettings _settings = new();

        [TestCase(450f, false, false, FAST, PlaneRamResult.Break)]
        [TestCase(600f, false, false, FAST, PlaneRamResult.Break)]
        [TestCase(3000f, false, false, FAST, PlaneRamResult.Slide)]
        [TestCase(3000f, false, false, SLOW, PlaneRamResult.Slide)]
        [TestCase(3000f, true, false, SLOW, PlaneRamResult.Break)]
        [TestCase(null, false, false, FAST, PlaneRamResult.Slide)]
        [TestCase(null, false, false, SLOW, PlaneRamResult.Slide)]
        [TestCase(450f, false, false, SLOW, PlaneRamResult.Slide)]
        [TestCase(null, true, true, SLOW, PlaneRamResult.Knock)]
        [TestCase(null, false, true, FAST, PlaneRamResult.Knock)]
        public void WhenAnArmouredPlaneHitsSomething_ThenItsHealthAndTheSpeedDecide(float? health, bool isSmall, bool isLoose, float speed,
            PlaneRamResult expected) =>
            Assert.AreEqual(expected, PlaneRamRule.Of(health, isSmall, isLoose, speed, 600f, _settings));

        [Test]
        public void OnlyTheLastPlaneRams_AndABoostHitsMuchHarder() {
            PlaneConfiguration plane = AddressableConfigurationLoader.Load<PlaneConfiguration>(Address.Configurations.PlaneConfiguration_Default);
            CollectionAssert.AreEqual(new[] { false, false, true }, plane.Models.Select(model => model.Ram.IsArmoured));

            PlaneRamSettings ram = plane.Models[2].Ram;
            Assert.Greater(ram.DamageAt(1f), ram.DamageAt(0f) * 5f);
            Assert.IsNotNull(ram.BreakShake);
            Assert.IsNotNull(ram.HitShake);
            Assert.IsNotNull(ram.Knock.Effect);
        }

        [TestCase(3f, 1f)]
        [TestCase(-3f, -1f)]
        [TestCase(0f, 1f)]
        public void WhatIsKnockedAway_FliesFasterThanThePlane_ToTheSideItStandsOn(float aside, float side) {
            var motion = new PlaneKnockMotion(Vector3.forward * 50f, new Vector3(aside, 0f, 6f), Vector3.right, new PlaneKnockSettings());
            Assert.Greater(motion.Velocity.z, 50f);
            Assert.Greater(motion.Velocity.x * side, 10f);
        }
    }
}
