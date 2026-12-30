using NUnit.Framework;
using UnityEngine;

namespace Features.RockFocusModule.Editor.Tests {
    public sealed class RockFocusDistanceTests {
        private const float RADIUS = 4f;
        private const float SHARP_BEHIND = 2f;
        private const float NEAREST_START = 12f;
        private const float BLUR_RANGE = 17f;

        private static readonly Ray View = new(Vector3.zero, Vector3.forward);

        [Test]
        public void WhenTheRockReachesFar_ThenTheWholeRockIsSharp() =>
            Assert.AreEqual(16f, StartFor(Vector3.forward * 10f), 0.001f);

        [Test]
        public void WhenLookingAwayFromTheRock_ThenTheBlurStartsAtTheNearestStart() =>
            Assert.AreEqual(NEAREST_START, StartFor(Vector3.back * 10f), 0.001f);

        [Test]
        public void WhenFullyFocused_ThenTheBlurIsFullAfterTheRange() =>
            Assert.AreEqual(27f, RockFocusDistance.End(10f, BLUR_RANGE, 1f), 0.001f);

        [Test]
        public void WhenTheFocusHasJustBegun_ThenNothingIsBlurredYet() =>
            Assert.Greater(RockFocusDistance.End(10f, BLUR_RANGE, 0.02f), 10000f);

        private static float StartFor(Vector3 rock) =>
            RockFocusDistance.Start(View, rock, RADIUS, SHARP_BEHIND, NEAREST_START);
    }
}
