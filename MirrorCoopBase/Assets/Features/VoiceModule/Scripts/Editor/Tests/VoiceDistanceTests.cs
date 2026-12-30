using Features.VoiceModule.Distance;
using NUnit.Framework;

namespace Features.VoiceModule.Editor.Tests {
    public sealed class VoiceDistanceTests {
        [TestCase(50f, 12f, 12f, 38f)]
        [TestCase(50f, 12f, 60f, 0f)]
        [TestCase(150f, 120f, 12f, 30f)]
        public void TheBetterRadioOfTheTwoShortensTheDistance(float distance, float speaker, float listener, float heard) =>
            Assert.AreEqual(heard, VoiceRadioRule.HeardDistance(distance, speaker, listener));

        private const float TOLERANCE = 0.001f;
        private const float STEP = 0.25f;

        [Test]
        public void TheDefaultsNameTheThreeParameters() {
            VoiceDistanceSettings settings = new();

            Assert.That(settings.Attenuation.ParameterName, Is.EqualTo("DistanceAttenuation"));
            Assert.That(settings.Reverb.ParameterName, Is.EqualTo("DistanceReverb"));
            Assert.That(settings.Delay.ParameterName, Is.EqualTo("DistanceDelay"));
        }

        [TestCase(0f, 1f, 0f, 0f)]
        [TestCase(3f, 1f, 0f, 0f)]
        [TestCase(5f, -1f, -1f, 0f)]
        [TestCase(20f, 0.3f, -1f, -1f)]
        [TestCase(40f, 0f, 1f, 0.5f)]
        // The defaults (max distance 40 m) at metres.
        public void TheDefaultCurvesPassTheirPoints(float distance, float attenuation, float reverb, float delay) {
            VoiceDistanceValues values = new VoiceDistanceSettings().Evaluate(distance);

            // -1: no point of that curve at this distance.
            if (attenuation >= 0f)
                Assert.That(values.Attenuation, Is.EqualTo(attenuation).Within(TOLERANCE));
            if (reverb >= 0f)
                Assert.That(values.Reverb, Is.EqualTo(reverb).Within(TOLERANCE));
            if (delay >= 0f)
                Assert.That(values.Delay, Is.EqualTo(delay).Within(TOLERANCE));
        }

        [Test]
        public void ANearVoiceIsFullAndDry() {
            VoiceDistanceValues values = new VoiceDistanceSettings().Evaluate(1f);

            Assert.That(values.Attenuation, Is.EqualTo(1f).Within(TOLERANCE));
            Assert.That(values.Reverb, Is.EqualTo(0f).Within(TOLERANCE));
            Assert.That(values.Delay, Is.EqualTo(0f).Within(TOLERANCE));
        }

        [Test]
        public void FartherIsQuieterWithMoreReverbAndDelay() {
            VoiceDistanceSettings settings = new();
            VoiceDistanceValues previous = settings.Evaluate(0f);
            for (float distance = STEP; distance <= settings.MaxDistance; distance += STEP) {
                VoiceDistanceValues values = settings.Evaluate(distance);

                Assert.That(values.Attenuation, Is.LessThanOrEqualTo(previous.Attenuation + TOLERANCE), $"at {distance} m");
                Assert.That(values.Reverb, Is.GreaterThanOrEqualTo(previous.Reverb - TOLERANCE), $"at {distance} m");
                Assert.That(values.Delay, Is.GreaterThanOrEqualTo(previous.Delay - TOLERANCE), $"at {distance} m");
                previous = values;
            }
        }

        [Test]
        public void EveryValueStaysFromZeroToOne() {
            VoiceDistanceSettings settings = new();
            for (float distance = -5f; distance <= settings.MaxDistance + 20f; distance += STEP) {
                VoiceDistanceValues values = settings.Evaluate(distance);

                Assert.That(values.Attenuation, Is.InRange(0f, 1f), $"at {distance} m");
                Assert.That(values.Reverb, Is.InRange(0f, 1f), $"at {distance} m");
                Assert.That(values.Delay, Is.InRange(0f, 1f), $"at {distance} m");
            }
        }

        [Test]
        public void AtAndBeyondTheMaxDistanceAVoiceIsSilent() {
            VoiceDistanceSettings settings = new();

            Assert.That(settings.Evaluate(settings.MaxDistance).Attenuation, Is.EqualTo(0f));
            Assert.That(settings.Evaluate(settings.MaxDistance * 3f).Attenuation, Is.EqualTo(0f));
        }

        [Test]
        public void BeyondTheMaxDistanceReverbAndDelayStayAsAtIt() {
            VoiceDistanceSettings settings = new();
            VoiceDistanceValues atMax = settings.Evaluate(settings.MaxDistance);
            VoiceDistanceValues beyond = settings.Evaluate(settings.MaxDistance * 3f);

            Assert.That(beyond.Reverb, Is.EqualTo(atMax.Reverb).Within(TOLERANCE));
            Assert.That(beyond.Delay, Is.EqualTo(atMax.Delay).Within(TOLERANCE));
        }

        [Test]
        public void TheCurvesAreReadByTheShareOfTheMaxDistance() {
            VoiceDistanceParameter parameter = new("P", UnityEngine.AnimationCurve.Linear(0f, 0f, 1f, 1f));

            Assert.That(parameter.Evaluate(0.25f), Is.EqualTo(0.25f).Within(TOLERANCE));
            Assert.That(parameter.Evaluate(2f), Is.EqualTo(1f).Within(TOLERANCE));
            Assert.That(parameter.Evaluate(-1f), Is.EqualTo(0f).Within(TOLERANCE));
        }

        [Test]
        public void ANegativeDistanceIsTreatedAsZero() {
            VoiceDistanceSettings settings = new();

            Assert.That(settings.Evaluate(-3f).Attenuation, Is.EqualTo(settings.Evaluate(0f).Attenuation).Within(TOLERANCE));
        }

        [Test]
        public void WithoutSmoothingTheTargetIsTakenAtOnce() {
            VoiceDistanceValues target = new(0.2f, 0.7f, 0.4f);

            VoiceDistanceValues values = VoiceDistanceValues.Smooth(new VoiceDistanceValues(1f, 0f, 0f), target, 0.016f, 0f);

            Assert.That(values.Attenuation, Is.EqualTo(target.Attenuation));
            Assert.That(values.Reverb, Is.EqualTo(target.Reverb));
            Assert.That(values.Delay, Is.EqualTo(target.Delay));
        }

        [Test]
        public void SmoothingMovesPartOfTheWayInOneFrame() {
            VoiceDistanceValues values = VoiceDistanceValues.Smooth(
                new VoiceDistanceValues(1f, 0f, 0f),
                new VoiceDistanceValues(0f, 1f, 0.5f),
                0.016f,
                0.1f);

            Assert.That(values.Attenuation, Is.InRange(0.5f, 0.99f));
            Assert.That(values.Reverb, Is.InRange(0.01f, 0.5f));
            Assert.That(values.Delay, Is.InRange(0.005f, 0.25f));
        }

        [Test]
        public void SmoothingReachesTheTarget() {
            VoiceDistanceValues target = new(0f, 1f, 0.5f);
            VoiceDistanceValues values = new(1f, 0f, 0f);
            for (int frame = 0; frame < 120; frame++)
                values = VoiceDistanceValues.Smooth(values, target, 1f / 60f, 0.1f);

            Assert.That(values.Attenuation, Is.EqualTo(target.Attenuation).Within(TOLERANCE));
            Assert.That(values.Reverb, Is.EqualTo(target.Reverb).Within(TOLERANCE));
            Assert.That(values.Delay, Is.EqualTo(target.Delay).Within(TOLERANCE));
        }

        [Test]
        public void AParameterWithoutANameIsNotSet() {
            Assert.That(new VoiceDistanceParameter().IsSet, Is.False);
            Assert.That(new VoiceDistanceSettings().Attenuation.IsSet, Is.True);
        }
    }
}
