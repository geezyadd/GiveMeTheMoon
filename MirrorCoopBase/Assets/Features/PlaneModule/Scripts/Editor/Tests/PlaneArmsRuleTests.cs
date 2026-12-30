using NUnit.Framework;
using UnityEngine;

namespace Features.PlaneModule.Editor.Tests {
    public sealed class PlaneArmsRuleTests {
        [Test]
        public void WhenThePointIsNearTheNose_ThenTheShotGoesAtIt() {
            Vector3 point = new(10f, 0f, 100f);

            Vector3 direction = PlaneAimRule.Direction(Vector3.forward, Vector3.zero, point, 25f);

            Assert.AreEqual(0f, Vector3.Angle(direction, point), 0.1f);
        }

        [Test]
        public void WhenThePointIsFarOffTheNose_ThenTheShotGoesAsFarAsTheGunsTurn() {
            Vector3 direction = PlaneAimRule.Direction(Vector3.forward, Vector3.zero, Vector3.right * 100f, 25f);

            Assert.AreEqual(25f, Vector3.Angle(Vector3.forward, direction), 0.1f);
        }

        [Test]
        public void WhenARocketGoesOffAtARock_ThenTheRockTakesAllOfTheDamage() =>
            Assert.AreEqual(1f, PlaneRocketBlastRule.DamageShare(Vector3.zero, Vector3.forward * 7f, 14f, 9f), 0.001f);

        [Test]
        public void WhenARockIsFartherThanTheBlast_ThenItTakesNone() {
            Assert.AreEqual(0.5f, PlaneRocketBlastRule.DamageShare(Vector3.zero, Vector3.forward * 11.5f, 14f, 9f), 0.001f);
            Assert.AreEqual(0f, PlaneRocketBlastRule.DamageShare(Vector3.zero, Vector3.forward * 20f, 14f, 9f), 0.001f);
        }
    }
}
