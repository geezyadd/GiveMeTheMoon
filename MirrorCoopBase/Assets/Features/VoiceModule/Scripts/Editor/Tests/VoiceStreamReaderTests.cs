using System;
using System.Linq;
using Features.VoiceModule.Streams;
using NUnit.Framework;

namespace Features.VoiceModule.Editor.Tests {
    public sealed class VoiceStreamReaderTests {
        private const int CAPACITY = 100;
        private const int DELAY = 10;
        private const int SAMPLE_RATE = 48000;

        private VoiceRingBuffer _buffer;
        private float _nextSample;

        [SetUp]
        public void SetUp() {
            _buffer = new VoiceRingBuffer(CAPACITY);
            _nextSample = 1f;
        }

        [Test]
        public void PlaysSilenceUntilTheDelayHasBuiltUp() {
            VoiceStreamReader reader = CreateReader();
            WriteNext(DELAY - 1);

            Assert.That(Read(reader, 5), Is.All.Zero);
        }

        [Test]
        public void StartsTheDelayBehindTheWriter() {
            WriteNext(50);

            Assert.That(Read(CreateReader(), 4), Is.EqualTo(new[] { 41f, 42f, 43f, 44f }));
        }

        [Test]
        public void PlaysEverySampleOnceInOrderAcrossTheEndOfTheBuffer() {
            WriteNext(DELAY);
            VoiceStreamReader reader = CreateReader();
            for (int block = 0; block < 60; block++) {
                float first = block * 5 + 1;
                Assert.That(Read(reader, 5), Is.EqualTo(Enumerable.Range(0, 5).Select(i => first + i)));
                WriteNext(5);
            }
        }

        [Test]
        public void ReadersDoNotAffectEachOther() {
            WriteNext(50);
            VoiceStreamReader speaker = CreateReader();
            VoiceStreamReader radio = new(_buffer, SAMPLE_RATE, 30);

            Assert.That(Read(speaker, 2), Is.EqualTo(new[] { 41f, 42f }));
            Assert.That(Read(radio, 2), Is.EqualTo(new[] { 21f, 22f }));
            Assert.That(Read(speaker, 2), Is.EqualTo(new[] { 43f, 44f }));
        }

        [Test]
        public void AfterRunningOutWaitsForTheDelayAndRepeatsNothing() {
            WriteNext(DELAY);
            VoiceStreamReader reader = CreateReader();
            Read(reader, DELAY);

            Assert.That(Read(reader, 5), Is.All.Zero);
            WriteNext(DELAY - 1);
            Assert.That(Read(reader, 5), Is.All.Zero);
            WriteNext(1);
            Assert.That(Read(reader, 2), Is.EqualTo(new[] { 11f, 12f }));
        }

        [Test]
        public void SkipsAheadToTheDelayWhenTooFarBehind() {
            WriteNext(DELAY);
            VoiceStreamReader reader = CreateReader();
            Read(reader, 5);
            WriteNext(80);

            Assert.That(Read(reader, 2), Is.EqualTo(new[] { 81f, 82f }));
        }

        [Test]
        public void SilenceOverwritesTheOldVoice() {
            WriteNext(50);
            _buffer.WriteSilence(DELAY);

            Assert.That(Read(CreateReader(), 5), Is.All.Zero);
        }

        [Test]
        public void RejectsADelayOverHalfOfTheBuffer() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => new VoiceStreamReader(_buffer, SAMPLE_RATE, CAPACITY / 2 + 1));

        private VoiceStreamReader CreateReader() =>
            new(_buffer, SAMPLE_RATE, DELAY);

        // The samples are 1, 2, 3..., so a value is also its place in the voice.
        private void WriteNext(int count) {
            float[] samples = new float[count];
            for (int i = 0; i < count; i++)
                samples[i] = _nextSample++;

            _buffer.Write(samples, 0, count);
        }

        private static float[] Read(VoiceStreamReader reader, int count) {
            float[] samples = new float[count];
            Array.Fill(samples, -1f);
            reader.Read(samples, count);
            return samples;
        }
    }
}
