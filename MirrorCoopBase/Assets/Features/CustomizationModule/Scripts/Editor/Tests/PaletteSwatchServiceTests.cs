using Features.CustomizationModule.Scripts.Configurations;
using Features.CustomizationModule.Scripts.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.CustomizationModule.Editor.Tests {
    // The window marks the swatch the current colour is; a colour off the palette marks none.
    public sealed class PaletteSwatchServiceTests {
        private static readonly Color[] _palette = { Color.red, Color.green, Color.blue };

        private CustomizationPaletteConfiguration _configuration;
        private PaletteSwatchService _service;

        [SetUp]
        public void SetUp() {
            _configuration = TestPaletteConfigurations.Create(_palette, _palette, Color.red, Color.red);
            _service = new PaletteSwatchService(_configuration);
        }

        [TearDown]
        public void TearDown() =>
            Object.DestroyImmediate(_configuration);

        [Test]
        public void WhenTheColorIsAPaletteColor_ThenItsSwatchIsFound() {
            bool isFound = _service.TryFindSwatchIndex(_palette, Color.blue, out int index);

            Assert.That(isFound, Is.True);
            Assert.That(index, Is.EqualTo(2));
        }

        [Test]
        public void WhenTheColorIsWithinTheTolerance_ThenItsSwatchIsFound() {
            bool isFound = _service.TryFindSwatchIndex(_palette, new Color(0.001f, 0.999f, 0f, 1f), out int index);

            Assert.That(isFound, Is.True);
            Assert.That(index, Is.EqualTo(1));
        }

        [Test]
        public void WhenTheColorIsCustom_ThenNoSwatchIsFound() {
            bool isFound = _service.TryFindSwatchIndex(_palette, new Color(0.5f, 0.2f, 0.7f, 1f), out int index);

            Assert.That(isFound, Is.False);
            Assert.That(index, Is.EqualTo(-1));
        }
    }
}
