using NUnit.Framework;
using UnityEngine;

namespace Features.DiveModule.Editor.Tests {
    public sealed class DiveCrystalBeatTests {
        private const float MOST = 0.6f;
        private const float BOUNCES = 3f;
        private const float SETTLE = 0.4f;

        [Test]
        public void BounceStartsStretchedAndSwingsToSquashed() {
            Assert.AreEqual(MOST, DiveCrystalBeat.Stretch(0f, MOST, BOUNCES, SETTLE), 0.001f);
            Assert.Less(DiveCrystalBeat.Stretch(0.5f / BOUNCES, MOST, BOUNCES, SETTLE), -0.2f);
        }

        [Test]
        public void BounceDiesDown() =>
            Assert.AreEqual(0f, DiveCrystalBeat.Stretch(SETTLE * 8f, MOST, BOUNCES, SETTLE), 0.001f);

        [TestCase(0.6f)]
        [TestCase(0f)]
        [TestCase(-0.5f)]
        public void StretchKeepsTheVolume(float stretch) {
            Vector3 scale = DiveCrystalBeat.Scale(stretch);
            Assert.AreEqual(1f, scale.x * scale.y * scale.z, 0.001f);
        }

        [Test]
        public void GlowIsFullOnTheBreakAndAtThePlayer() {
            Assert.AreEqual(1f, DiveCrystalBeat.Glow(0f, 0f, BOUNCES, SETTLE), 0.001f);
            Assert.AreEqual(1f, DiveCrystalBeat.Glow(1.7f, 1f, BOUNCES, SETTLE), 0.001f);
            Assert.AreEqual(0f, DiveCrystalBeat.Glow(0.5f / BOUNCES, 0f, BOUNCES, SETTLE), 0.001f);
        }
    }
}
