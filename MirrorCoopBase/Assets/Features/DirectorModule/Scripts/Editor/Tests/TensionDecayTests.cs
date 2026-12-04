using Features.DirectorModule.Data;
using Features.DirectorModule.Scripts.Configuration;
using Features.DirectorModule.Scripts.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.DirectorModule.Editor.Tests {
    public sealed class TensionDecayTests {
        private const float TOLERANCE = 0.0001f;

        private DirectorConfiguration _configuration;
        private TensionModel _model;
        private TensionDecay _decay;

        [SetUp]
        public void SetUp() {
            _configuration = DirectorTestData.CreateConfiguration();
            DirectorTestData.Set(_configuration, "_decayDelaySeconds", 3f);
            DirectorTestData.Set(_configuration, "_decayPerSecond", 0.1f);
            _model = new TensionModel();
            _decay = new TensionDecay(_configuration, _model);
            _decay.Reset();
        }

        [TearDown]
        public void TearDown() =>
            Object.DestroyImmediate(_configuration);

        // The tick that sees the rise starts the delay; the delay counts from there.
        [Test]
        public void Tension_DoesNotFallBeforeTheDelay() {
            _model.Add(0.5f);
            _decay.Tick(1f);
            _decay.Tick(1f);
            _decay.Tick(1.9f);

            Assert.That(_model.Tension, Is.EqualTo(0.5f).Within(TOLERANCE));
        }

        [Test]
        public void Tension_FallsAfterTheDelay() {
            _model.Add(0.5f);
            _decay.Tick(1f);
            _decay.Tick(2f);
            _decay.Tick(1.5f);

            Assert.That(_model.Tension, Is.EqualTo(0.35f).Within(TOLERANCE));
        }

        [Test]
        public void ANewRise_RestartsTheDelay() {
            _model.Add(0.5f);
            _decay.Tick(1f);
            _decay.Tick(2.5f);
            _model.Add(0.1f);
            _decay.Tick(1f);
            _decay.Tick(2.5f);

            Assert.That(_model.Tension, Is.EqualTo(0.6f).Within(TOLERANCE));
        }

        [Test]
        public void Tension_NeverFallsBelowZero() {
            _model.Add(0.05f);
            _decay.Tick(0.1f);
            _decay.Tick(10f);

            Assert.That(_model.Tension, Is.EqualTo(0f));
        }
    }
}
