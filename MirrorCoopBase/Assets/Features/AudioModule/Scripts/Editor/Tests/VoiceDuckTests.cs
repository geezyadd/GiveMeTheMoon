using Features.AudioModule.Mix;
using NUnit.Framework;
using UnityEngine;

namespace Features.AudioModule.Editor.Tests {
    // The effects go down while a voice is heard, stay down in the gaps between words and come back after it.
    public sealed class VoiceDuckTests {
        private const float Voice = 0.1f;
        private const float WordGap = 0.2f;

        private AudioMixConfiguration _configuration;
        private VoiceDuck _duck;

        [SetUp]
        public void SetUp() {
            _configuration = ScriptableObject.CreateInstance<AudioMixConfiguration>();
            _duck = new VoiceDuck(_configuration);
        }

        [TearDown]
        public void TearDown() =>
            Object.DestroyImmediate(_configuration);

        [Test]
        public void WhenAVoiceIsHeard_ThenTheEffectsGoDownAndComeBackAfterIt() {
            _duck.Step(Voice, _configuration.DuckSeconds);
            Assert.AreEqual(_configuration.Duck, _duck.Gain, 0.001f);

            _duck.Step(0f, _configuration.BackSeconds);
            Assert.AreEqual(0f, _duck.Gain, 0.001f);
        }

        [Test]
        public void WhenThereIsAGapBetweenWords_ThenTheEffectsStayMostlyDown() {
            _duck.Step(Voice, _configuration.DuckSeconds);
            _duck.Step(0f, WordGap);

            Assert.Less(_duck.Gain, _configuration.Duck * 0.7f);
        }

        [Test]
        public void WhenNobodySpeaks_ThenTheEffectsStayAsTheyAre() {
            _duck.Step(0f, 1f);
            _duck.Step(0.001f, 1f);

            Assert.AreEqual(0f, _duck.Gain);
        }
    }
}
