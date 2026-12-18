using NUnit.Framework;
using UnityEngine;

namespace Features.DiveModule.Editor.Tests {
    public sealed class DiveCrystalPathTests {
        private static readonly Vector3 ORIGIN = new(1f, 2f, 3f);
        private static readonly Vector3 VELOCITY = new(0f, 8f, 0f);
        private static readonly Vector3 PLAYER = new(20f, -4f, 6f);

        [Test]
        public void ThrowStartsAtTheOriginWithItsSpeed() {
            const float step = 0.001f;
            Assert.AreEqual(ORIGIN, DiveCrystalPath.Thrown(ORIGIN, VELOCITY, 0.35f, 0f));
            Vector3 moved = DiveCrystalPath.Thrown(ORIGIN, VELOCITY, 0.35f, step) - ORIGIN;
            Assert.AreEqual(VELOCITY.y, moved.y / step, 0.05f);
        }

        [Test]
        public void ThrowSlowsDownAndStops() =>
            Assert.AreEqual(VELOCITY.y * 0.35f, (DiveCrystalPath.Thrown(ORIGIN, VELOCITY, 0.35f, 10f) - ORIGIN).y, 0.001f);

        [Test]
        public void CrystalIsNotDrawnInWhileItHolds() {
            Assert.AreEqual(0f, DiveCrystalPath.Progress(0.3f, 0.4f, 0.6f));
            Assert.AreEqual(ORIGIN, DiveCrystalPath.Position(ORIGIN, PLAYER, 0f));
        }

        [Test]
        public void CrystalEndsInThePlayer() {
            Assert.AreEqual(1f, DiveCrystalPath.Progress(1.1f, 0.4f, 0.6f));
            Assert.AreEqual(0f, Vector3.Distance(PLAYER, DiveCrystalPath.Position(ORIGIN, PLAYER, 1f)), 0.001f);
        }

        [Test]
        public void CrystalBacksOffBeforeItFliesIn() {
            Vector3 position = DiveCrystalPath.Position(ORIGIN, PLAYER, 0.3f);
            Assert.Less(Vector3.Dot(position - ORIGIN, PLAYER - ORIGIN), 0f);
        }

        [Test]
        public void PlayerDrawsTheCrystalInEverFaster() {
            float early = Vector3.Distance(ORIGIN, DiveCrystalPath.Position(ORIGIN, PLAYER, 0.5f));
            float late = Vector3.Distance(DiveCrystalPath.Position(ORIGIN, PLAYER, 0.5f), PLAYER);
            Assert.Greater(late, early * 3f);
        }
    }
}
