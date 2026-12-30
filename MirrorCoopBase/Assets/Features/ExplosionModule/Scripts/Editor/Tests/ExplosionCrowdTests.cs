using NUnit.Framework;

namespace Features.ExplosionModule.Editor.Tests {
    // Explosions together: each next one is quieter, past the limit none sounds, a nearer one is heard in full.
    public sealed class ExplosionCrowdTests {
        private readonly ExplosionCrowdSettings _settings = new();
        private ExplosionCrowd _crowd;

        [SetUp]
        public void SetUp() =>
            _crowd = new ExplosionCrowd(_settings);

        [Test]
        public void WhenManyGoOffTogether_ThenEachIsQuieterAndTheRestAreNotHeard() {
            float last = float.MaxValue;
            for (int i = 0; i < _settings.Most; i++) {
                Assert.IsTrue(_crowd.TryJoin(0f, 20f, out float volume));
                Assert.Less(volume, last);
                last = volume;
            }

            Assert.IsFalse(_crowd.TryJoin(0f, 20f, out _));
        }

        [Test]
        public void WhenOneIsMuchNearerThanTheCrowd_ThenItIsHeardInFull() {
            for (int i = 0; i < _settings.Most; i++)
                _crowd.TryJoin(0f, 80f, out _);

            Assert.IsTrue(_crowd.TryJoin(0.1f, 10f, out float volume));
            Assert.AreEqual(_settings.Volume, volume, 0.001f);
        }

        [Test]
        public void WhenTheyAreAboutAsFar_ThenALittleNearerOneIsStillOfTheCrowd() {
            for (int i = 0; i < _settings.Most; i++)
                _crowd.TryJoin(0f, 25f - i, out _);

            Assert.IsFalse(_crowd.TryJoin(0f, 20f, out _));
        }

        [Test]
        public void WhenTheCrowdIsOver_ThenTheNextIsHeardInFull() {
            for (int i = 0; i < _settings.Most; i++)
                _crowd.TryJoin(0f, 20f, out _);

            Assert.IsTrue(_crowd.TryJoin(_settings.Seconds, 20f, out float volume));
            Assert.AreEqual(_settings.Volume, volume, 0.001f);
        }
    }
}
