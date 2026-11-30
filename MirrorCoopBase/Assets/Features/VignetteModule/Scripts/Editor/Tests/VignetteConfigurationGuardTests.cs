using System;
using System.Linq;
using Features.AddressablesConstantGeneratorModule.EditorLoading;
using Features.AddressablesConstantsGenerator.Generated;
using NUnit.Framework;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Features.VignetteModule.Editor.Tests {
    // Every vignette has exactly one preset; the default one is the scene's own and every other has a profile that
    // changes the vignette only; their volume goes over the scenes' (priority 0).
    public sealed class VignetteConfigurationGuardTests {
        private VignetteConfiguration _configuration;

        [SetUp]
        public void SetUp() =>
            _configuration = AddressableConfigurationLoader.Load<VignetteConfiguration>(Address.Configurations.VignetteConfiguration_Default);

        [Test]
        public void EveryVignetteHasExactlyOnePreset() {
            foreach (VignetteType type in Enum.GetValues(typeof(VignetteType)))
                Assert.AreEqual(1, _configuration.Presets.Count(preset => preset.Type == type), type.ToString());
        }

        [Test]
        public void OnlyTheDefaultIsTheScenesOwn() {
            foreach (VignettePreset preset in _configuration.Presets) {
                if (preset.Type == VignetteType.Default) {
                    Assert.IsNull(preset.Profile);
                    continue;
                }

                Assert.IsNotNull(preset.Profile, preset.Type.ToString());
                Assert.AreEqual(1, preset.Profile.components.Count, preset.Type + " changes more than the vignette.");
                Assert.IsInstanceOf<Vignette>(preset.Profile.components[0], preset.Type.ToString());
            }
        }

        [Test]
        public void TheVolumeIsGlobalAndAboveTheScenes() {
            Volume volume = _configuration.VolumePrefab;

            Assert.IsTrue(volume.isGlobal);
            Assert.Greater(volume.priority, 0f);
        }
    }
}
