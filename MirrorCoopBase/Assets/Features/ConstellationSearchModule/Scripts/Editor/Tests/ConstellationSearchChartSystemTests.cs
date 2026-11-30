using Features.ConstellationSearchModule.Data;
using Features.ConstellationSearchModule.Scripts.Configurations;
using Features.ConstellationSearchModule.Scripts.Systems;
using NUnit.Framework;
using UnityEngine;

namespace Features.ConstellationSearchModule.Editor.Tests {
    // The chart is on while its constellation is sought and for the hold after the find; a new search, the end of the
    // search and a left map do not wait for the hold; a player who joins after the find
    // gets no chart, and neither does one who does not observe the sky.
    public sealed class ConstellationSearchChartSystemTests {
        private const string FIRST = "first";
        private const string SECOND = "second";
        private const float A_MOMENT = 0.01f;

        private FakeSearchModel _search;
        private ConstellationChartModel _chart;
        private ConstellationSearchConfiguration _configuration;
        private ConstellationObservationModel _observation;
        private ConstellationSearchChartSystem _system;

        [SetUp]
        public void SetUp() {
            _search = new FakeSearchModel();
            _chart = new ConstellationChartModel();
            _configuration = ScriptableObject.CreateInstance<ConstellationSearchConfiguration>();
            _observation = new ConstellationObservationModel();
            _observation.SetObserving(true);
            _system = new ConstellationSearchChartSystem(_search, _chart, _configuration, _observation);
        }

        [TearDown]
        public void TearDown() {
            _system.Dispose();
            Object.DestroyImmediate(_configuration);
        }

        [Test]
        public void WhenFound_ThenTheChartStaysForTheHoldAndThenGoes() {
            Find();

            _system.Advance(_configuration.FoundHoldSeconds - A_MOMENT);
            Assert.AreEqual(FIRST, _chart.ConstellationId);

            _system.Advance(A_MOMENT * 2f);
            Assert.IsNull(_chart.ConstellationId);
        }

        [Test]
        public void WhenTheNextSearchBeginsDuringTheHold_ThenItsChartShowsAndStays() {
            Find();

            _search.Set(SECOND, ConstellationSearchPhase.Searching);
            _system.Advance(_configuration.FoundHoldSeconds * 2f);

            Assert.AreEqual(SECOND, _chart.ConstellationId);
        }

        [Test]
        public void WhenTheSearchEndsDuringTheHold_ThenTheChartGoesAtOnce() {
            Find();

            _search.Set(string.Empty, ConstellationSearchPhase.None);

            Assert.IsNull(_chart.ConstellationId);
        }

        [Test]
        public void WhenTheMapIsLeftDuringTheHold_ThenTheChartGoesAtOnce() {
            Find();

            _search.SetAvailable(false);

            Assert.IsNull(_chart.ConstellationId);
        }

        [Test]
        public void WhenAPlayerJoinsAfterTheFind_ThenThereIsNoChart() {
            _search.Set(FIRST, ConstellationSearchPhase.Found);

            _system.Initialize();

            Assert.IsNull(_chart.ConstellationId);
        }

        [Test]
        public void ThePlayerHasTheChartOnlyWhileTheyObserve() {
            _observation.SetObserving(false);
            _system.Initialize();
            _search.Set(FIRST, ConstellationSearchPhase.Searching);
            Assert.IsNull(_chart.ConstellationId);

            _observation.SetObserving(true);
            Assert.AreEqual(FIRST, _chart.ConstellationId);

            _observation.SetObserving(false);
            Assert.IsNull(_chart.ConstellationId);
        }

        [Test]
        public void WhenThePlayerStopsObservingDuringTheHold_ThenTheChartGoesAndDoesNotComeBack() {
            Find();

            _observation.SetObserving(false);
            Assert.IsNull(_chart.ConstellationId);

            _observation.SetObserving(true);
            Assert.IsNull(_chart.ConstellationId);
        }

        private void Find() {
            _system.Initialize();
            _search.Set(FIRST, ConstellationSearchPhase.Searching);
            _search.Set(FIRST, ConstellationSearchPhase.Found);
        }
    }
}
