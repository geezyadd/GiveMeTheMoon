using Features.ShopModule.Scripts.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.ShopModule.Editor.Tests {
    public sealed class ShopThrowPathTests {
        private static readonly Vector3 _window = new(0f, 2.4f, 0f);

        [Test]
        public void WhenTheBuyerStandsInFront_ThenTheItemComesDownShortOfThem() {
            Vector3 target = ShopThrowPath.Target(_window, Vector3.back, new Vector3(0f, 0f, -5f), 1f, 1.8f, 50f);
            Assert.AreEqual(0f, Vector3.Distance(new Vector3(0f, 0f, -4f), target), 0.001f);
        }

        [TestCase(0f, 5f)]
        [TestCase(6f, 0f)]
        [TestCase(0f, -0.5f)]
        public void WhenTheBuyerStandsAnywhere_ThenTheItemComesDownInFrontOfTheWindow(float x, float z) {
            Vector3 target = ShopThrowPath.Target(_window, Vector3.back, new Vector3(x, 0f, z), 1f, 1.8f, 50f);
            Assert.Less(target.z, -1f);
        }

        [Test]
        public void WhenTheItemFliesWithTheVelocity_ThenItReachesTheTargetInTime() {
            Vector3 to = new(2f, 0f, -4f);
            Vector3 velocity = ShopThrowPath.Velocity(_window, to, 0.8f, Physics.gravity);
            Vector3 end = _window + velocity * 0.8f + Physics.gravity * (0.5f * 0.8f * 0.8f);
            Assert.AreEqual(0f, Vector3.Distance(to, end), 0.001f);
        }
    }
}
