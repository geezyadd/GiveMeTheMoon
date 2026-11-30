using Features.AddressablesConstantGeneratorModule.EditorLoading;
using Features.AddressablesConstantsGenerator.Generated;
using Features.ConstellationModule.Data;
using Features.ConstellationModule.Scripts.Configurations;
using Features.ConstellationModule.Scripts.Core;
using Features.ConstellationModule.Scripts.Definitions;
using Features.ConstellationModule.Scripts.Systems;
using NUnit.Framework;

namespace Features.ConstellationModule.Editor.Tests {
    // One sound for every star of a reveal, again on a replay; none before the reveal starts, for a late joiner's lit
    // stars or for the whole catalog at once.
    public sealed class ConstellationStarSoundSystemTests {
        private const int CONSTELLATION = 0;
        private const double START_TIME = 100.0;
        private const double LONG_SECONDS = 60.0;
        private const double FRAME_SECONDS = 0.02;

        private ConstellationRevealModel _reveal;
        private FakeAudioService _audio;
        private ConstellationStarSoundSystem _system;
        private int _stars;

        [SetUp]
        public void SetUp() {
            ConstellationCatalog catalog = AddressableConfigurationLoader.Load<ConstellationCatalog>(Address.Configurations.ConstellationCatalog_Default);
            ConstellationHighlightConfiguration configuration = AddressableConfigurationLoader.Load<ConstellationHighlightConfiguration>(Address.Configurations.ConstellationHighlightConfiguration_Default);
            _stars = catalog.Constellations[CONSTELLATION].Stars.Count;
            _reveal = new ConstellationRevealModel();
            _audio = new FakeAudioService();
            _system = new ConstellationStarSoundSystem(_reveal, catalog, new ConstellationRevealTimelineFactory(configuration), configuration, _audio);
        }

        [Test]
        public void EveryStarSoundsOnceAndNothingBeforeTheRevealStarts() {
            _reveal.Show(CONSTELLATION, START_TIME, START_TIME);
            Play(START_TIME - 2.0, START_TIME - FRAME_SECONDS);
            Assert.AreEqual(0, _audio.Plays);

            Play(START_TIME, START_TIME + LONG_SECONDS);
            Assert.AreEqual(_stars, _audio.Plays);
        }

        [Test]
        public void ARevealSeenWithTheNetworksDelaySoundsFromItsFirstStar() {
            _reveal.Show(CONSTELLATION, START_TIME, START_TIME);

            Play(START_TIME + 0.1, START_TIME + LONG_SECONDS);

            Assert.AreEqual(_stars, _audio.Plays);
        }

        [Test]
        public void AReplaySoundsAgain() {
            _reveal.Show(CONSTELLATION, START_TIME, START_TIME);
            Play(START_TIME, START_TIME + LONG_SECONDS);

            double replay = START_TIME + LONG_SECONDS + 1.0;
            _reveal.Show(CONSTELLATION, replay, replay);
            Play(replay, replay + LONG_SECONDS);

            Assert.AreEqual(2 * _stars, _audio.Plays);
        }

        [Test]
        public void ALateJoinerDoesNotHearTheLitStars() {
            _reveal.Show(CONSTELLATION, START_TIME, START_TIME);

            Play(START_TIME + LONG_SECONDS, START_TIME + LONG_SECONDS + 1.0);

            Assert.AreEqual(0, _audio.Plays);
        }

        [Test]
        public void TheWholeCatalogIsSilent() {
            _reveal.Show(ConstellationRevealModel.ALL_CONSTELLATIONS, START_TIME, START_TIME);

            Play(START_TIME, START_TIME + LONG_SECONDS);

            Assert.AreEqual(0, _audio.Plays);
        }

        private void Play(double from, double to) {
            for (double time = from; time <= to; time += FRAME_SECONDS) {
                _reveal.SetTime(time);
                _system.Tick();
            }
        }
    }
}
