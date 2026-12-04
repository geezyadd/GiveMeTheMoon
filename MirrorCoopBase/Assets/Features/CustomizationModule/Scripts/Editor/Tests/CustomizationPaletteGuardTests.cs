using Features.AddressablesConstantGeneratorModule.EditorLoading;
using Features.AddressablesConstantsGenerator.Generated;
using Features.CustomizationModule.Scripts.Configurations;
using Features.CustomizationModule.Scripts.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.CustomizationModule.Editor.Tests {
    // The palette at its address passes the startup check, and its defaults are swatches, so a fresh profile sees
    // its colour marked in the window.
    public sealed class CustomizationPaletteGuardTests {
        private CustomizationPaletteConfiguration _configuration;
        private PaletteSwatchService _paletteSwatchService;

        [OneTimeSetUp]
        public void OneTimeSetUp() {
            _configuration = AddressableConfigurationLoader.Load<CustomizationPaletteConfiguration>(
                Address.Configurations.CustomizationPaletteConfiguration_Default);
            _paletteSwatchService = new PaletteSwatchService(_configuration);
        }

        [Test]
        public void WhenThePaletteIsValidated_ThenItPasses() =>
            Assert.DoesNotThrow(() => new CustomizationPaletteConfigurationValidator(_configuration).Initialize());

        [Test]
        public void WhenTheDefaultsAreLookedUp_ThenEachIsASwatchOfItsPalette() {
            Assert.That(_paletteSwatchService.TryFindSwatchIndex(_configuration.SkinColors, _configuration.DefaultSkinColor, out int _), Is.True);
            Assert.That(_paletteSwatchService.TryFindSwatchIndex(_configuration.SuitColors, _configuration.DefaultSuitColor, out int _), Is.True);
        }

        [Test]
        public void WhenAPaletteIsEmpty_ThenTheValidatorFails() {
            CustomizationPaletteConfiguration empty = TestPaletteConfigurations.Create(new Color[0], new[] { Color.white }, Color.white, Color.white);

            Assert.Throws<System.InvalidOperationException>(() => new CustomizationPaletteConfigurationValidator(empty).Initialize());
            Object.DestroyImmediate(empty);
        }
    }
}
