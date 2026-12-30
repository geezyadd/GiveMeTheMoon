using Features.OxygenModule.Scripts;
using NUnit.Framework;
using UnityEngine;

namespace Features.OxygenModule.Editor.Tests {
    public sealed class AirBubbleCrossingTests {
        private const float RADIUS = 10f;

        [TestCase(9f, 11f)]
        [TestCase(11f, 9f)]
        public void WhenAStepGoesThroughTheSurface_ThenItIsFoundThere(float from, float to) {
            Assert.IsTrue(AirBubbleCrossing.TryFind(Vector3.zero, RADIUS, Vector3.right * from, Vector3.right * to, out Vector3 direction));
            Assert.Less(Vector3.Distance(Vector3.right, direction), 0.001f);
        }

        [TestCase(2f, 9f)]
        [TestCase(11f, 20f)]
        public void WhenAStepStaysOnOneSide_ThenNothingIsFound(float from, float to) =>
            Assert.IsFalse(AirBubbleCrossing.TryFind(Vector3.zero, RADIUS, Vector3.right * from, Vector3.right * to, out _));
    }
}
