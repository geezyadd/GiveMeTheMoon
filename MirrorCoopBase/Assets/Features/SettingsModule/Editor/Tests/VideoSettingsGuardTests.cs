using Features.AddressablesConstantGeneratorModule.EditorLoading;
using Features.AddressablesConstantsGenerator.Generated;
using Features.SettingsModule.Data;
using Features.SettingsModule.Video;
using NUnit.Framework;
using UnityEngine;

namespace Features.SettingsModule.Editor.Tests {
    // Every option of the video choice settings means something in the video configuration.
    public sealed class VideoSettingsGuardTests {
        private SettingsModel _model;
        private VideoSettingsConfiguration _configuration;

        [OneTimeSetUp]
        public void OneTimeSetUp() {
            _model = new SettingsModel(AddressableConfigurationLoader.Load<SettingsCatalog>(Address.Configurations.SettingsCatalog_Default));
            _configuration = AddressableConfigurationLoader.Load<VideoSettingsConfiguration>(
                Address.Configurations.VideoSettingsConfiguration_Default);
        }

        [Test]
        public void EveryWindowModeOption_HasAMode() {
            foreach (SettingChoiceOption option in GetOptions(SettingKeys.WINDOW_MODE))
                Assert.That(_configuration.TryGetWindowMode(option.Id, out _), Is.True, option.Id);
        }

        [Test]
        public void EveryAntiAliasingOption_HasSamples() {
            foreach (SettingChoiceOption option in GetOptions(SettingKeys.ANTI_ALIASING)) {
                Assert.That(_configuration.TryGetAntiAliasingSamples(option.Id, out int samples), Is.True, option.Id);
                Assert.That(new[] { 1, 2, 4, 8 }, Does.Contain(samples), option.Id);
            }
        }

        [Test]
        public void EveryShadowOption_HasALevel() {
            foreach (SettingChoiceOption option in GetOptions(SettingKeys.SHADOW_QUALITY)) {
                Assert.That(_configuration.TryGetShadowLevel(option.Id, out ShadowQualityLevel level), Is.True, option.Id);
                Assert.That(level.CascadeCount, Is.InRange(1, 4), option.Id);
                Assert.That(Mathf.IsPowerOfTwo(level.ShadowmapResolution), Is.True, option.Id);
                Assert.That(level.ShadowDistance, Is.GreaterThanOrEqualTo(0f), option.Id);
            }
        }

        [Test]
        public void EveryFpsLimitOption_IsUnlimitedOrAFrameRate() {
            foreach (SettingChoiceOption option in GetOptions(SettingKeys.FPS_LIMIT)) {
                bool isFrameRate = int.TryParse(option.Id, out int frameRate) && frameRate > 0;
                Assert.That(isFrameRate || option.Id == _configuration.UnlimitedFrameRateOptionId, Is.True, option.Id);
            }
        }

        [Test]
        public void EveryModelDetailOption_HasALodBias() {
            foreach (SettingChoiceOption option in GetOptions(SettingKeys.MODEL_DETAIL)) {
                Assert.That(_configuration.TryGetLodBias(option.Id, out float lodBias), Is.True, option.Id);
                Assert.That(lodBias, Is.GreaterThan(0f), option.Id);
            }
        }

        [Test]
        public void EveryTextureQualityOption_HasASize() {
            foreach (SettingChoiceOption option in GetOptions(SettingKeys.TEXTURE_QUALITY))
                Assert.That(_configuration.TryGetSkippedTextureSizes(option.Id, out _), Is.True, option.Id);
        }

        [Test]
        public void EveryAmbientOcclusionOption_HasARendererOfTheUrpAsset() {
            var pipeline = (UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset)QualitySettings.renderPipeline;
            foreach (SettingChoiceOption option in GetOptions(SettingKeys.AMBIENT_OCCLUSION)) {
                Assert.That(_configuration.TryGetAmbientOcclusionRenderer(option.Id, out int renderer), Is.True, option.Id);
                Assert.That(renderer, Is.LessThan(pipeline.rendererDataList.Length), option.Id);
                Assert.That(pipeline.rendererDataList[renderer], Is.Not.Null, option.Id);
            }
        }

        [Test]
        public void EveryGraphicsPreset_CanBeWritten_AndMatchesOnlyItself() {
            Assert.That(_configuration.GraphicsPresets, Is.Not.Empty);
            foreach (GraphicsPreset preset in _configuration.GraphicsPresets) {
                SettingsModel model = CreateModel();
                preset.WriteTo(model);
                foreach (GraphicsPreset other in _configuration.GraphicsPresets)
                    Assert.That(other.Matches(model), Is.EqualTo(other == preset), $"{preset.Label} / {other.Label}");
            }
        }

        [Test]
        public void TheDefaults_AreAGraphicsPreset() {
            SettingsModel model = CreateModel();
            Assert.That(_configuration.GraphicsPresets, Has.Some.Matches<GraphicsPreset>(preset => preset.Matches(model)));
        }

        private static SettingsModel CreateModel() =>
            new(AddressableConfigurationLoader.Load<SettingsCatalog>(Address.Configurations.SettingsCatalog_Default));

        private System.Collections.Generic.IReadOnlyList<SettingChoiceOption> GetOptions(string key) =>
            ((ChoiceSettingDefinition)_model.GetDefinition(key)).Options;
    }
}
