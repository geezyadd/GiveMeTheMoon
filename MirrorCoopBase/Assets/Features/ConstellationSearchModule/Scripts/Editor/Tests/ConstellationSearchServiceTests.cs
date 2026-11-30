using System;
using Features.ConstellationSearchModule.Data;
using NUnit.Framework;

namespace Features.ConstellationSearchModule.Editor.Tests {
    // A search is found only by its own constellation and once; the found constellation lights up after the chart's
    // hold and fade; the next search and the end fade it out; with the bridges gone nothing is written.
    public sealed class ConstellationSearchServiceTests {
        private const double TIME_TOLERANCE = 0.001;

        private ConstellationSearchFixture _fixture;
        private string _first;
        private string _second;

        [SetUp]
        public void SetUp() {
            _fixture = new ConstellationSearchFixture();
            _first = _fixture.Catalog.Constellations[0].Id;
            _second = _fixture.Catalog.Constellations[1].Id;
        }

        [Test]
        public void WhenASearchBegins_ThenItsConstellationIsSoughtAndTheSkyIsClear() {
            _fixture.Service.ServerBegin(_first);

            Assert.AreEqual(_first, _fixture.SearchWriter.State.ConstellationId);
            Assert.AreEqual(ConstellationSearchPhase.Searching, _fixture.SearchWriter.State.Phase);
            Assert.That(_fixture.SkyWriter.State.ConstellationId, Is.Null.Or.Empty);
        }

        [Test]
        public void WhenTheSoughtIsFound_ThenItLightsUpAfterTheChartsHoldAndFadeAndIsReportedOnce() {
            int reports = 0;
            _fixture.Service.OnServerFound += _ => reports++;
            _fixture.Service.ServerBegin(_first);

            _fixture.Service.ServerReportFound(_first);
            _fixture.Service.ServerReportFound(_first);

            Assert.AreEqual(ConstellationSearchPhase.Found, _fixture.SearchWriter.State.Phase);
            Assert.AreEqual(_first, _fixture.SkyWriter.State.ConstellationId);
            Assert.AreEqual(_fixture.Configuration.FoundHoldSeconds + _fixture.Configuration.ChartFadeSeconds, _fixture.SkyWriter.State.RevealStartTime - _fixture.SkyWriter.State.ChangeTime, TIME_TOLERANCE);
            Assert.AreEqual(1, reports);
        }

        [Test]
        public void WhenAnotherConstellationIsReported_ThenTheSearchGoesOn() {
            _fixture.Service.ServerBegin(_first);

            _fixture.Service.ServerReportFound(_second);

            Assert.AreEqual(ConstellationSearchPhase.Searching, _fixture.SearchWriter.State.Phase);
        }

        [Test]
        public void WhenTheNextSearchBeginsOrTheSearchEnds_ThenTheFoundConstellationFadesOut() {
            _fixture.Service.ServerBegin(_first);
            _fixture.Service.ServerReportFound(_first);
            _fixture.Service.ServerBegin(_second);
            Assert.IsEmpty(_fixture.SkyWriter.State.ConstellationId);

            _fixture.Service.ServerReportFound(_second);
            _fixture.Service.ServerEnd();

            Assert.IsEmpty(_fixture.SkyWriter.State.ConstellationId);
            Assert.AreEqual(ConstellationSearchPhase.None, _fixture.SearchWriter.State.Phase);
        }

        [Test]
        public void WhenTheIdIsUnknown_ThenTheSearchDoesNotBegin() {
            Assert.Throws<ArgumentException>(() => _fixture.Service.ServerBegin("no_such_constellation"));
            Assert.AreEqual(ConstellationSearchPhase.None, _fixture.SearchWriter.State.Phase);
        }

        [Test]
        public void WhenTheBridgesAreGone_ThenReportsAndTheEndDoNothingAndASearchCannotBegin() {
            _fixture.Service.ServerBegin(_first);
            _fixture.UnbindBridges();

            Assert.DoesNotThrow(() => _fixture.Service.ServerReportFound(_first));
            Assert.DoesNotThrow(() => _fixture.Service.ServerEnd());
            Assert.Throws<InvalidOperationException>(() => _fixture.Service.ServerBegin(_first));
            Assert.AreEqual(ConstellationSearchPhase.Searching, _fixture.SearchWriter.State.Phase);
        }
    }
}
