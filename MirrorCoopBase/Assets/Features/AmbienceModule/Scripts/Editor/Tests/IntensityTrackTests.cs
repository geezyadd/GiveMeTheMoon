using Features.AudioModule;
using NUnit.Framework;

namespace Features.AmbienceModule.Editor.Tests {
    // A track starts at intensity 0, which moves by steps and only while the track is started (with an empty sound).
    public sealed class IntensityTrackTests {
        private const float TOLERANCE = 0.0001f;

        private IntensityTrack _track;

        [SetUp]
        public void SetUp() =>
            _track = new IntensityTrack(new FmodAudioService().CreateInstance(default));

        [TearDown]
        public void TearDown() =>
            _track.Dispose();

        [Test]
        public void TheIntensityMovesByStepsUpToTheTarget() {
            _track.Start();
            Assert.AreEqual(0f, _track.Intensity);

            _track.MoveIntensity(1f, 0.4f);
            Assert.AreEqual(0.4f, _track.Intensity, TOLERANCE);

            _track.MoveIntensity(1f, 5f);
            Assert.AreEqual(1f, _track.Intensity, TOLERANCE);
        }

        [Test]
        public void AStoppedTrackDoesNotMoveAndStartsFromZeroAgain() {
            _track.Start();
            _track.MoveIntensity(1f, 1f);
            _track.Stop();
            _track.MoveIntensity(0.5f, 1f);
            Assert.AreEqual(1f, _track.Intensity, TOLERANCE);

            _track.Start();
            Assert.AreEqual(0f, _track.Intensity);
        }

        [Test]
        public void StartingAStartedTrackKeepsItsIntensity() {
            _track.Start();
            _track.MoveIntensity(1f, 0.5f);

            _track.Start();

            Assert.AreEqual(0.5f, _track.Intensity, TOLERANCE);
        }
    }
}
