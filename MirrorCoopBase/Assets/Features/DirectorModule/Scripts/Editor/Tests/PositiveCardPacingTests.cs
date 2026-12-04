using Features.DirectorModule.Data;
using Features.DirectorModule.Scripts.Configuration;
using Features.DirectorModule.Scripts.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.DirectorModule.Editor.Tests {
    public sealed class PositiveCardPacingTests {
        private const float CHANCE = 0.5f;
        private const float LUCKY_ROLL = 0.2f;
        private const float UNLUCKY_ROLL = 0.8f;

        private DirectorConfiguration _configuration;
        private PositiveCardPacing _pacing;

        [SetUp]
        public void SetUp() {
            _configuration = DirectorTestData.CreateConfiguration();
            DirectorTestData.Set(_configuration, "_positiveCardChancePerRelief", CHANCE);
            _pacing = new PositiveCardPacing(_configuration);
        }

        [TearDown]
        public void TearDown() =>
            Object.DestroyImmediate(_configuration);

        [TestCase(TensionPhase.Calm)]
        [TestCase(TensionPhase.BuildUp)]
        [TestCase(TensionPhase.Peak)]
        public void WhenAPhaseOtherThanReliefBegins_ThenNoPositiveCardIsDue(TensionPhase phase) {
            _pacing.BeginPhase(phase, 0f);

            Assert.That(_pacing.IsDue, Is.False);
        }

        [Test]
        public void WhenAReliefBeginsWithARollBelowTheChance_ThenAPositiveCardIsDue() {
            _pacing.BeginPhase(TensionPhase.Relief, LUCKY_ROLL);

            Assert.That(_pacing.IsDue, Is.True);
        }

        [Test]
        public void WhenAReliefBeginsWithARollAboveTheChance_ThenNoPositiveCardIsDue() {
            _pacing.BeginPhase(TensionPhase.Relief, UNLUCKY_ROLL);

            Assert.That(_pacing.IsDue, Is.False);
        }

        [Test]
        public void WhenTheChanceIsZero_ThenNoReliefBringsAPositiveCard() {
            DirectorTestData.Set(_configuration, "_positiveCardChancePerRelief", 0f);

            _pacing.BeginPhase(TensionPhase.Relief, 0f);

            Assert.That(_pacing.IsDue, Is.False);
        }

        [Test]
        public void WhenAPositiveCardStarted_ThenTheReliefBringsNoSecondOne() {
            _pacing.BeginPhase(TensionPhase.Relief, LUCKY_ROLL);

            _pacing.MarkStarted();

            Assert.That(_pacing.IsDue, Is.False);
        }

        [Test]
        public void WhenTheReliefEnds_ThenTheDueCardIsDropped() {
            _pacing.BeginPhase(TensionPhase.Relief, LUCKY_ROLL);

            _pacing.BeginPhase(TensionPhase.Calm, LUCKY_ROLL);

            Assert.That(_pacing.IsDue, Is.False);
        }

        [Test]
        public void WhenTheNextReliefBegins_ThenItRollsAgain() {
            _pacing.BeginPhase(TensionPhase.Relief, LUCKY_ROLL);
            _pacing.MarkStarted();
            _pacing.BeginPhase(TensionPhase.Calm, 0f);

            _pacing.BeginPhase(TensionPhase.Relief, LUCKY_ROLL);

            Assert.That(_pacing.IsDue, Is.True);
        }
    }
}
