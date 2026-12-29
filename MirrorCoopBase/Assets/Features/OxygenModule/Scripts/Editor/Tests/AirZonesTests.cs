using Features.OxygenModule.Scripts;
using NUnit.Framework;
using UnityEngine;

namespace Features.OxygenModule.Editor.Tests {
    public sealed class AirZonesTests {
        private GameObject _bubble;
        private AirZones _zones;

        [SetUp]
        public void SetUp() {
            _bubble = new GameObject("Bubble");
            _bubble.transform.localScale = Vector3.one * 20f;
            _zones = new AirZones();
            _zones.Add(_bubble.AddComponent<AirZone>());
        }

        [TearDown]
        public void TearDown() =>
            Object.DestroyImmediate(_bubble);

        [Test]
        public void WhenInsideTheBubble_ThenThereIsAirEvenAdrift() =>
            Assert.IsTrue(_zones.HasAir(Vector3.up * 9.9f, false));

        [Test]
        public void WhenJustOutsideTheBubble_ThenThePlatformGivesNoAir() =>
            Assert.IsFalse(_zones.HasAir(Vector3.right * 10.1f, true));

        [TestCase(9.9f, true)]
        [TestCase(10.1f, false)]
        public void WhenInTheShopsBubble_ThenItIsNearTheShop(float distance, bool isNear) =>
            Assert.AreEqual(isNear, _zones.IsNearShop(Vector3.right * distance));

        [TestCase(true)]
        [TestCase(false)]
        public void WhenFarFromTheBubble_ThenOnlyAPlatformGivesAir(bool isOnPlatform) =>
            Assert.AreEqual(isOnPlatform, _zones.HasAir(Vector3.right * 500f, isOnPlatform));
    }
}
