using Features.AddressablesConstantGeneratorModule.EditorLoading;
using Features.AddressablesConstantsGenerator.Generated;
using NUnit.Framework;
using UnityEditor;

namespace Features.AutoExposureModule.Editor.Tests {
    // The auto exposure stays off until it is turned on, its shader has every step, and it stays gentle.
    public sealed class AutoExposureConfigurationGuardTests {
        private const int SHADER_STEPS = 3;
        private const float MOST_STOPS = 1.5f;

        private AutoExposureConfiguration _configuration;

        [SetUp]
        public void SetUp() =>
            _configuration = AddressableConfigurationLoader.Load<AutoExposureConfiguration>(Address.Configurations.AutoExposureConfiguration_Default);

        [Test]
        public void WhenTheGameStarts_ThenItIsOff() =>
            Assert.IsFalse(new AutoExposureModel().IsOn);

        [Test]
        public void TheShaderCompilesAndHasEveryStep() {
            Assert.IsNotNull(_configuration.Shader);
            Assert.IsFalse(ShaderUtil.ShaderHasError(_configuration.Shader));
            Assert.AreEqual(SHADER_STEPS, _configuration.Shader.passCount);
        }

        [Test]
        public void ItChangesThePictureOnlyALittle() {
            Assert.That(_configuration.MostDarkened, Is.InRange(0f, MOST_STOPS));
            Assert.That(_configuration.MostLightened, Is.InRange(0f, MOST_STOPS));
            Assert.Greater(_configuration.DarkenSpeed, 0f);
            Assert.Greater(_configuration.LightenSpeed, 0f);
        }
    }
}
