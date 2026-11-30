using Features.ConstellationSearchModule.Data;
using Features.ConstellationSearchModule.Scripts.Configurations;
using Features.ConstellationSearchModule.Scripts.Systems;
using NUnit.Framework;
using UnityEngine;

namespace Features.ConstellationSearchModule.Editor.Tests {
    // A view held on the sought constellation without a break finds it, once per search, only while the player observes.
    public sealed class ConstellationAimSystemTests {
        private const string FIRST = "first";
        private const string SECOND = "second";

        private FakeSearchModel _search;
        private FakeAimService _aim;
        private ConstellationObservationModel _observation;
        private ConstellationSearchConfiguration _configuration;
        private ConstellationAimSystem _system;
        private int _finds;

        [SetUp]
        public void SetUp() {
            _search = new FakeSearchModel();
            _aim = new FakeAimService();
            _observation = new ConstellationObservationModel();
            _observation.SetObserving(true);
            _configuration = ScriptableObject.CreateInstance<ConstellationSearchConfiguration>();
            ConstellationSearchRequests requests = new();
            _finds = 0;
            requests.OnFound += _ => _finds++;
            _system = new ConstellationAimSystem(_search, _aim, requests, _configuration, _observation);
            _search.Set(FIRST, ConstellationSearchPhase.Searching);
        }

        [TearDown]
        public void TearDown() =>
            Object.DestroyImmediate(_configuration);

        [Test]
        public void AViewHeldOnTheConstellationFindsItOncePerSearch() {
            Hold();
            Hold();
            Assert.AreEqual(1, _finds);

            _search.Set(SECOND, ConstellationSearchPhase.Searching);
            Hold();
            Assert.AreEqual(2, _finds);
        }

        [Test]
        public void AViewIsNotHeldLongEnoughUntilTheWholeTimePasses() {
            _system.Advance(0f);
            _system.Advance(_configuration.AlignHoldSeconds * 0.9f);
            Assert.AreEqual(0, _finds);

            _system.Advance(_configuration.AlignHoldSeconds * 0.2f);
            Assert.AreEqual(1, _finds);
        }

        [Test]
        public void ASweepOverTheConstellationFindsNothingHoweverOftenItIsMade() {
            for (int i = 0; i < 5; i++) {
                _aim.Angle = 0f;
                _system.Advance(_configuration.AlignHoldSeconds);
                _system.Advance(_configuration.AlignHoldSeconds * 0.9f);
                _aim.Angle = _configuration.AlignAngleDegrees * 2f;
                _system.Advance(_configuration.AlignHoldSeconds);
            }

            Assert.AreEqual(0, _finds);
        }

        [Test]
        public void ANewSearchStartsTheHoldOver() {
            _system.Advance(0f);
            _system.Advance(_configuration.AlignHoldSeconds * 0.9f);

            _search.Set(SECOND, ConstellationSearchPhase.Searching);
            _system.Advance(0f);
            _system.Advance(_configuration.AlignHoldSeconds * 0.9f);

            Assert.AreEqual(0, _finds);
        }

        [Test]
        public void AViewAsideFindsNothing() {
            _aim.Angle = _configuration.AlignAngleDegrees * 2f;

            Hold();

            Assert.AreEqual(0, _finds);
        }

        [Test]
        public void AViewWithoutATelescopeFindsNothing() {
            _observation.SetObserving(false);
            Hold();
            Assert.AreEqual(0, _finds);

            _observation.SetObserving(true);
            Hold();
            Assert.AreEqual(1, _finds);
        }

        private void Hold() {
            _system.Advance(0f);
            _system.Advance(_configuration.AlignHoldSeconds);
        }
    }
}
