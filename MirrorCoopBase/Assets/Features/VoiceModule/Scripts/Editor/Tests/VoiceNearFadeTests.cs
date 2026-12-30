using Features.VoiceModule.Distance;
using NUnit.Framework;
using UnityEngine;

namespace Features.VoiceModule.Editor.Tests {
    public sealed class VoiceNearFadeTests {
        private const float TOLERANCE = 0.05f;

        [TestCase(0f, 0f)]
        [TestCase(1f, 0f)]
        [TestCase(5f, -3f)]
        [TestCase(10f, -4.5f)]
        [TestCase(15f, -6f)]
        [TestCase(300f, -6f)]
        public void TheDefaultFadePassesItsPoints(float metres, float decibels) =>
            Assert.That(20f * Mathf.Log10(new VoiceNearFade().Evaluate(metres)), Is.EqualTo(decibels).Within(TOLERANCE));

        [Test]
        public void FartherIsNeverLouder() {
            VoiceNearFade fade = new();
            for (float metres = 0.25f; metres < 30f; metres += 0.25f)
                Assert.That(fade.Evaluate(metres), Is.LessThanOrEqualTo(fade.Evaluate(metres - 0.25f) + 0.0001f), $"at {metres} m");
        }

        [Test]
        public void SmoothingKeepsAndMovesTheNearVolume() {
            VoiceDistanceValues target = new VoiceDistanceValues(1f, 0f, 0f).WithNearVolume(0.5f);

            Assert.That(VoiceDistanceValues.Smooth(target, target, 0.016f, 0.1f).NearVolume, Is.EqualTo(0.5f).Within(0.001f));
            Assert.That(VoiceDistanceValues.Smooth(new VoiceDistanceValues(1f, 0f, 0f), target, 0.016f, 0.1f).NearVolume,
                Is.InRange(0.51f, 0.99f));
        }
    }
}
