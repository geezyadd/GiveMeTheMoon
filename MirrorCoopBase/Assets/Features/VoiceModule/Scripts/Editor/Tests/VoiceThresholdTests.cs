using System;
using Features.VoiceModule.Microphone;
using NUnit.Framework;

namespace Features.VoiceModule.Editor.Tests {
    public sealed class VoiceThresholdTests {
        private const float THRESHOLD = -45f;
        private const float LOUD = -30f;
        private const float QUIET = -55f;
        private const float FRAME = 0.01f;

        [Test]
        public void AQuietMicrophoneIsNotHeard() =>
            Assert.That(new VoiceThreshold(0.35f).Advance(QUIET, THRESHOLD, FRAME), Is.False);

        [TestCase(LOUD)]
        [TestCase(THRESHOLD)]
        public void AVoiceAtOrOverTheThresholdIsHeardAtOnce(float decibels) =>
            Assert.That(new VoiceThreshold(0.35f).Advance(decibels, THRESHOLD, FRAME), Is.True);

        [Test]
        public void ItStaysOpenForTheHoldThenCloses() {
            VoiceThreshold threshold = new(0.35f);
            threshold.Advance(LOUD, THRESHOLD, FRAME);

            Assert.That(threshold.Advance(QUIET, THRESHOLD, 0.3f), Is.True);
            Assert.That(threshold.Advance(QUIET, THRESHOLD, 0.1f), Is.False);
        }

        [Test]
        public void ClosedByHandItDoesNotHold() {
            VoiceThreshold threshold = new(0.35f);
            threshold.Advance(LOUD, THRESHOLD, FRAME);
            threshold.Close();

            Assert.That(threshold.Advance(QUIET, THRESHOLD, FRAME), Is.False);
        }

        [TestCase(1f, 0f)]
        [TestCase(0.1f, -20f)]
        [TestCase(0.01f, -40f)]
        [TestCase(0f, MicrophoneLevel.SILENCE)]
        public void TheLevelIsMeasuredInDecibels(float amplitude, float decibels) {
            float[] samples = { 5f, amplitude, -amplitude, amplitude, -amplitude, 5f };

            Assert.That(MicrophoneLevel.Measure(new ArraySegment<float>(samples, 1, 4)), Is.EqualTo(decibels).Within(0.01f));
        }

        [Test]
        public void NothingRecordedIsSilence() =>
            Assert.That(MicrophoneLevel.Measure(new ArraySegment<float>(new float[4], 0, 0)), Is.EqualTo(MicrophoneLevel.SILENCE));
    }
}
