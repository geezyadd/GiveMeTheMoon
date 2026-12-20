using Features.AudioModule;
using NUnit.Framework;

namespace Features.AmbienceModule.Editor.Tests {
    // The other music is muted while the star finding music fades in, and both go back together; a change on the way
    // goes on from where it is (with empty sounds).
    public sealed class StarFindingMusicTests {
        private const float STEP = 0.5f;

        private IntensityTrack _mute;
        private IntensityTrack _music;
        private StarFindingMusic _starFinding;

        [SetUp]
        public void SetUp() {
            FmodAudioService audio = new();
            _mute = new IntensityTrack(audio.CreateInstance(default));
            _music = new IntensityTrack(audio.CreateInstance(default));
            _starFinding = new StarFindingMusic(_mute, _music);
        }

        [TearDown]
        public void TearDown() =>
            _starFinding.Dispose();

        [Test]
        public void WithNoSearchNothingRuns() {
            Advance(false, 3);

            Assert.IsFalse(_mute.IsStarted);
            Assert.IsFalse(_music.IsStarted);
        }

        [Test]
        public void TheSearchMutesTheOtherMusicAndFadesItsOwnInTogether() {
            Advance(true, 1);
            AssertRunningAt(0.5f);

            Advance(true, 1);
            AssertRunningAt(1f);
        }

        [Test]
        public void AfterTheSearchBothGoBackTogetherAndStop() {
            Advance(true, 2);

            Advance(false, 1);
            AssertRunningAt(0.5f);

            Advance(false, 1);
            AssertStopped();
        }

        [Test]
        public void AChangeOnTheWayGoesOnFromWhereItIs() {
            Advance(true, 2);
            Advance(false, 1);

            Advance(true, 1);
            AssertRunningAt(1f);

            Advance(false, 1);
            AssertRunningAt(0.5f);
        }

        [Test]
        public void AfterTheEndTheNextSearchStartsFromZero() {
            Advance(true, 2);

            _starFinding.End();
            AssertStopped();

            Advance(true, 1);
            AssertRunningAt(0.5f);
        }

        [Test]
        public void QuietMusicIsMutedOnlyPartlyAndComesBack() {
            for (int i = 0; i < 3; i++)
                _starFinding.Advance(false, 0.75f, STEP);
            Assert.AreEqual(0.75f, _mute.Intensity);
            Assert.IsFalse(_music.IsStarted);

            Advance(false, 2);
            AssertStopped();
        }

        private void Advance(bool isSearchOn, int steps) {
            for (int i = 0; i < steps; i++)
                _starFinding.Advance(isSearchOn, STEP);
        }

        private void AssertRunningAt(float intensity) {
            Assert.IsTrue(_starFinding.IsMuting);
            Assert.IsTrue(_music.IsStarted);
            Assert.AreEqual(intensity, _mute.Intensity);
            Assert.AreEqual(intensity, _music.Intensity);
        }

        private void AssertStopped() {
            Assert.IsFalse(_starFinding.IsMuting);
            Assert.IsFalse(_music.IsStarted);
        }
    }
}
