using Features.CustomizationModule.Scripts.Configurations;
using Features.CustomizationModule.Scripts.Core;
using Features.CustomizationModule.Scripts.Systems;
using NUnit.Framework;
using UnityEngine;

namespace Features.CustomizationModule.Editor.Tests {
    // A fresh profile starts with the palette defaults, a saved pick comes back; the pick is saved when the window
    // closes with a change, not without one.
    public sealed class AppearanceSaveSystemTests {
        private static readonly Color _defaultSkin = new(0.9f, 0.9f, 0.9f, 1f);
        private static readonly Color _defaultSuit = new(0.8f, 0.8f, 0.8f, 1f);

        private CustomizationPaletteConfiguration _configuration;
        private LocalAppearanceModel _localAppearanceModel;
        private CustomizationWindowModel _customizationWindowModel;

        [SetUp]
        public void SetUp() {
            _configuration = TestPaletteConfigurations.Create(new[] { _defaultSkin }, new[] { _defaultSuit }, _defaultSkin, _defaultSuit);
            _localAppearanceModel = new LocalAppearanceModel();
            _customizationWindowModel = new CustomizationWindowModel();
        }

        [TearDown]
        public void TearDown() =>
            Object.DestroyImmediate(_configuration);

        [Test]
        public void WhenThereIsNoSave_ThenThePickIsThePaletteDefaults() {
            CreateSystem(new RecordingAppearanceSaveService(false, default)).Initialize();

            Assert.That(_localAppearanceModel.Colors.Skin, Is.EqualTo(_defaultSkin));
            Assert.That(_localAppearanceModel.Colors.Suit, Is.EqualTo(_defaultSuit));
        }

        [Test]
        public void WhenAPickWasSaved_ThenItIsThePick() {
            AppearanceColors saved = new(Color.red, Color.green);

            CreateSystem(new RecordingAppearanceSaveService(true, saved)).Initialize();

            Assert.That(_localAppearanceModel.Colors, Is.EqualTo(saved));
        }

        [Test]
        public void WhenTheWindowClosesAfterAChange_ThenThePickIsSaved() {
            RecordingAppearanceSaveService saveService = new(false, default);
            CreateSystem(saveService).Initialize();
            _customizationWindowModel.Open();

            _localAppearanceModel.SetSuitColor(Color.blue);
            _customizationWindowModel.Close();

            Assert.That(saveService.SaveCount, Is.EqualTo(1));
            Assert.That(saveService.LastSaved.Suit, Is.EqualTo(Color.blue));
        }

        [Test]
        public void WhenTheWindowClosesWithoutAChange_ThenNothingIsSaved() {
            RecordingAppearanceSaveService saveService = new(false, default);
            AppearanceSaveSystem system = CreateSystem(saveService);
            system.Initialize();
            _customizationWindowModel.Open();

            _customizationWindowModel.Close();
            system.Dispose();

            Assert.That(saveService.SaveCount, Is.EqualTo(0));
        }

        private AppearanceSaveSystem CreateSystem(RecordingAppearanceSaveService saveService) =>
            new(saveService, new AppearanceColorRule(), _configuration, _localAppearanceModel, _customizationWindowModel);
    }
}
