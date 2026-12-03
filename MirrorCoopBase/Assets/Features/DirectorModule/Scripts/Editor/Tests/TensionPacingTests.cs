using Features.DirectorModule.Data;
using Features.DirectorModule.Scripts.Configuration;
using Features.DirectorModule.Scripts.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.DirectorModule.Editor.Tests {
    public sealed class TensionPacingTests {
        private DirectorConfiguration _configuration;
        private TensionModel _model;
        private TensionPacing _pacing;

        [SetUp]
        public void SetUp() {
            _configuration = DirectorTestData.CreateConfiguration();
            DirectorTestData.Set(_configuration, "_peakTension", 0.7f);
            DirectorTestData.Set(_configuration, "_reliefEndTension", 0.25f);
            DirectorTestData.SetPhase(_configuration, "_calm", 2f, 2f);
            DirectorTestData.SetPhase(_configuration, "_buildUp", 1f, 10f, 0.5f);
            DirectorTestData.SetPhase(_configuration, "_peak", 4f, 4f, 1f);
            DirectorTestData.SetPhase(_configuration, "_relief", 3f, 20f);
            _model = new TensionModel();
            _pacing = new TensionPacing(_configuration, _model);
            _pacing.Reset();
        }

        [TearDown]
        public void TearDown() =>
            Object.DestroyImmediate(_configuration);

        [Test]
        public void Reset_StartsCalmWithNoTension() {
            _model.SetTension(0.5f);

            _pacing.Reset();

            Assert.That(_model.Phase, Is.EqualTo(TensionPhase.Calm));
            Assert.That(_model.Tension, Is.EqualTo(0f));
        }

        [Test]
        public void Calm_TurnsIntoBuildUpAfterItsLength() {
            Assert.That(_pacing.Tick(1.9f), Is.False);
            Assert.That(_pacing.Tick(0.2f), Is.True);
            Assert.That(_model.Phase, Is.EqualTo(TensionPhase.BuildUp));
        }

        [Test]
        public void BuildUp_TurnsIntoPeakWhenTheTensionReachesThePeak() {
            _pacing.Force(TensionPhase.BuildUp);
            _pacing.Tick(1f);
            Assert.That(_model.Phase, Is.EqualTo(TensionPhase.BuildUp));

            _model.SetTension(0.7f);
            _pacing.Tick(0.1f);

            Assert.That(_model.Phase, Is.EqualTo(TensionPhase.Peak));
        }

        [Test]
        public void BuildUp_TurnsIntoPeakAfterItsMaxSecondsWithoutTension() {
            _pacing.Force(TensionPhase.BuildUp);
            _pacing.Tick(9.9f);
            Assert.That(_model.Phase, Is.EqualTo(TensionPhase.BuildUp));

            _pacing.Tick(0.2f);

            Assert.That(_model.Phase, Is.EqualTo(TensionPhase.Peak));
        }

        [Test]
        public void Peak_TurnsIntoReliefAfterItsLength() {
            _pacing.Force(TensionPhase.Peak);
            _pacing.Tick(3.9f);
            Assert.That(_model.Phase, Is.EqualTo(TensionPhase.Peak));

            _pacing.Tick(0.2f);

            Assert.That(_model.Phase, Is.EqualTo(TensionPhase.Relief));
        }

        [Test]
        public void Relief_WaitsForTheTensionToFall() {
            _pacing.Force(TensionPhase.Relief);
            _model.SetTension(0.5f);
            _pacing.Tick(5f);
            Assert.That(_model.Phase, Is.EqualTo(TensionPhase.Relief));

            _model.SetTension(0.2f);
            _pacing.Tick(0.1f);

            Assert.That(_model.Phase, Is.EqualTo(TensionPhase.Calm));
        }

        [Test]
        public void Relief_LastsAtLeastItsMinSeconds() {
            _pacing.Force(TensionPhase.Relief);
            _pacing.Tick(2.9f);
            Assert.That(_model.Phase, Is.EqualTo(TensionPhase.Relief));

            _pacing.Tick(0.2f);

            Assert.That(_model.Phase, Is.EqualTo(TensionPhase.Calm));
        }

        [Test]
        public void Relief_EndsAtItsMaxSecondsEvenWhenTheTensionStaysHigh() {
            _pacing.Force(TensionPhase.Relief);
            _model.SetTension(0.9f);
            _pacing.Tick(19.9f);
            Assert.That(_model.Phase, Is.EqualTo(TensionPhase.Relief));

            _pacing.Tick(0.2f);

            Assert.That(_model.Phase, Is.EqualTo(TensionPhase.Calm));
        }

        [Test]
        public void RestScale_StretchesTheRelief() {
            _pacing.RestScale = 2f;
            _pacing.Force(TensionPhase.Relief);
            _pacing.Tick(5.9f);
            Assert.That(_model.Phase, Is.EqualTo(TensionPhase.Relief));

            _pacing.Tick(0.2f);

            Assert.That(_model.Phase, Is.EqualTo(TensionPhase.Calm));
        }
    }
}
