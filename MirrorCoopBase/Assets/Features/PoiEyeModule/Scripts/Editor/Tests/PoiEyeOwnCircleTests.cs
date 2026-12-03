using Features.PoiEyeModule.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.PoiEyeModule.Editor.Tests {
    public sealed class PoiEyeOwnCircleTests {
        private const float RADIUS = 0.1f;

        [Test]
        public void TheCircleStartsWhereThePlayerStandsWhenItShows() {
            PoiEyeOwnCircle circle = new();

            Assert.IsFalse(circle.Step(false, new Vector2(0f, 10f), RADIUS));
            Assert.IsFalse(circle.Step(true, new Vector2(0f, 20f), RADIUS));
            Assert.IsFalse(circle.Step(true, new Vector2(0.05f, 20.05f), RADIUS));
        }

        [Test]
        public void LeavingTheCircleIsReportedOnce() {
            PoiEyeOwnCircle circle = new();
            circle.Step(true, new Vector2(0f, 20f), RADIUS);

            Assert.IsTrue(circle.Step(true, new Vector2(0f, 20.2f), RADIUS));
            Assert.IsFalse(circle.Step(true, new Vector2(0f, 21f), RADIUS));
        }

        [Test]
        public void ANewCircleStartsAgain() {
            PoiEyeOwnCircle circle = new();
            circle.Step(true, new Vector2(0f, 20f), RADIUS);
            circle.Step(true, new Vector2(0f, 21f), RADIUS);
            circle.Step(false, new Vector2(0f, 25f), RADIUS);

            Assert.IsFalse(circle.Step(true, new Vector2(0f, 30f), RADIUS));
            Assert.IsTrue(circle.Step(true, new Vector2(0.5f, 30f), RADIUS));
        }
    }
}
