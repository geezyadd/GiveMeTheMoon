using Features.AddressablesConstantGeneratorModule.EditorLoading;
using Features.AddressablesConstantsGenerator.Generated;
using NUnit.Framework;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Features.RockFocusModule.Editor.Tests {
    // The rock focus stays off until it is turned on, its volume changes nothing but the depth of field.
    public sealed class RockFocusConfigurationGuardTests {
        private RockFocusConfiguration _configuration;

        [SetUp]
        public void SetUp() =>
            _configuration = AddressableConfigurationLoader.Load<RockFocusConfiguration>(Address.Configurations.RockFocusConfiguration_Default);

        [Test]
        public void WhenTheGameStarts_ThenItIsOff() =>
            Assert.IsFalse(new RockFocusModel().IsOn);

        [Test]
        public void TheVolumeOnlyBlursWhatIsFar() {
            Volume volume = _configuration.VolumePrefab;
            Assert.IsNotNull(volume);
            Assert.IsTrue(volume.isGlobal);
            Assert.AreEqual(1, volume.sharedProfile.components.Count);
            Assert.IsTrue(volume.sharedProfile.TryGet(out DepthOfField depthOfField));
            Assert.AreEqual(DepthOfFieldMode.Gaussian, depthOfField.mode.value);
            Assert.IsTrue(depthOfField.mode.overrideState && depthOfField.gaussianStart.overrideState
                && depthOfField.gaussianEnd.overrideState && depthOfField.gaussianMaxRadius.overrideState);
        }

        [Test]
        public void TheDistancesAndTheTimeArePositive() {
            Assert.GreaterOrEqual(_configuration.SharpBehind, 0f);
            Assert.Greater(_configuration.BlurRange, 0f);
            Assert.Greater(_configuration.FocusSeconds, 0f);
            Assert.Greater(_configuration.KeepSeconds, 0f);
            Assert.Greater(_configuration.ReleaseSeconds, 0f);
        }
    }
}
