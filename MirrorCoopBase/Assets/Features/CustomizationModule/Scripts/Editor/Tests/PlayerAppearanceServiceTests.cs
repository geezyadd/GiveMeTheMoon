using Features.CustomizationModule.Scripts.Configurations;
using Features.CustomizationModule.Scripts.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.CustomizationModule.Editor.Tests {
    // A client's colour change reaches the model only made valid, and marks the pick as chosen.
    public sealed class PlayerAppearanceServiceTests {
        private static readonly Color _defaultSkin = new(0.9f, 0.8f, 0.7f, 1f);
        private static readonly Color _defaultSuit = new(0.2f, 0.3f, 0.4f, 1f);

        private CustomizationPaletteConfiguration _configuration;
        private PlayerAppearanceService _service;
        private RecordingAppearanceWriter _writer;

        [SetUp]
        public void SetUp() {
            _configuration = TestPaletteConfigurations.Create(new[] { _defaultSkin }, new[] { _defaultSuit }, _defaultSkin, _defaultSuit);
            _service = new PlayerAppearanceService(new AppearanceColorRule(), _configuration);
            _writer = new RecordingAppearanceWriter();
        }

        [TearDown]
        public void TearDown() =>
            Object.DestroyImmediate(_configuration);

        [Test]
        public void WhenValidColorsArrive_ThenTheyAreWrittenAsTheChosenPick() {
            _service.ServerChangeColors(_writer, Color.red, Color.blue);

            Assert.That(_writer.WriteCount, Is.EqualTo(1));
            Assert.That(_writer.LastState.SkinColor, Is.EqualTo(Color.red));
            Assert.That(_writer.LastState.SuitColor, Is.EqualTo(Color.blue));
            Assert.That(_writer.LastState.IsChosen, Is.True);
        }

        [Test]
        public void WhenColorsAreOutOfRange_ThenTheWrittenColorsAreClampedAndOpaque() {
            _service.ServerChangeColors(_writer, new Color(2f, 0.5f, -1f, 0f), new Color(0.1f, 0.2f, 0.3f, 0.5f));

            Assert.That(_writer.LastState.SkinColor, Is.EqualTo(new Color(1f, 0.5f, 0f, 1f)));
            Assert.That(_writer.LastState.SuitColor, Is.EqualTo(new Color(0.1f, 0.2f, 0.3f, 1f)));
        }

        [Test]
        public void WhenAColorIsBroken_ThenThePaletteDefaultIsWritten() {
            _service.ServerChangeColors(_writer, new Color(float.NaN, 0f, 0f, 1f), new Color(0f, float.NegativeInfinity, 0f, 1f));

            Assert.That(_writer.LastState.SkinColor, Is.EqualTo(_defaultSkin));
            Assert.That(_writer.LastState.SuitColor, Is.EqualTo(_defaultSuit));
        }
    }
}
