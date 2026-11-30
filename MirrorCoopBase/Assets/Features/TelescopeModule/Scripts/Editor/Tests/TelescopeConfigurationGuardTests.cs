using Features.AddressablesConstantGeneratorModule.EditorLoading;
using Features.AddressablesConstantsGenerator.Generated;
using Features.ConstellationModule.Scripts.Configurations;
using Features.ConstellationModule.Scripts.Definitions;
using Features.TelescopeModule.Core;
using Features.VignetteModule;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Features.TelescopeModule.Editor.Tests {
    // The shipped telescope can look at the middle of every catalog constellation, shows the sky's layer only, and every
    // constellation fits into its round view.
    public sealed class TelescopeConfigurationGuardTests {
        private const string SKY_LAYER = "Sky";
        // The first person camera's vertical view angle by default (CameraFieldOfViewModel).
        private const float VIEW_DEGREES = 60f;
        // URP's vignette is fully dark where the distance from the centre, in screen heights, times its intensity times
        // this is 1.
        private const float VIGNETTE_SCALE = 3f;

        private TelescopeConfiguration _configuration;

        [SetUp]
        public void SetUp() =>
            _configuration = AddressableConfigurationLoader.Load<TelescopeConfiguration>(Address.Configurations.TelescopeConfiguration_Default);

        [Test]
        public void EveryConstellationIsWithinThePitchLimits() {
            ConstellationCatalog catalog = AddressableConfigurationLoader.Load<ConstellationCatalog>(Address.Configurations.ConstellationCatalog_Default);
            CelestialSkyFrameConfiguration frame = AddressableConfigurationLoader.Load<CelestialSkyFrameConfiguration>(Address.Configurations.CelestialSkyFrameConfiguration_LobbySky);
            foreach (ConstellationDefinition constellation in catalog.Constellations) {
                float pitch = TelescopeAim.FromDirection(frame.CelestialToWorld * constellation.CelestialMiddle).y;

                Assert.That(pitch, Is.InRange(_configuration.MinPitchDegrees, _configuration.MaxPitchDegrees), constellation.Id);
            }
        }

        [Test]
        public void EveryConstellationFitsIntoTheRoundView() {
            VignetteConfiguration vignettes = AddressableConfigurationLoader.Load<VignetteConfiguration>(Address.Configurations.VignetteConfiguration_Default);
            Assert.IsTrue(vignettes.Get(VignetteType.Telescope).Profile.TryGet(out Vignette vignette));
            Assert.IsTrue(vignette.rounded.value);
            float radius = 1f / (vignette.intensity.value * VIGNETTE_SCALE);
            float heightTangent = 2f * Mathf.Tan(VIEW_DEGREES * 0.5f * Mathf.Deg2Rad);
            ConstellationCatalog catalog = AddressableConfigurationLoader.Load<ConstellationCatalog>(Address.Configurations.ConstellationCatalog_Default);
            foreach (ConstellationDefinition constellation in catalog.Constellations) {
                foreach (ConstellationStar star in constellation.Stars) {
                    float angle = Vector3.Angle(star.CelestialDirection, constellation.CelestialMiddle);

                    Assert.Less(Mathf.Tan(angle * Mathf.Deg2Rad) / heightTangent, radius, constellation.Id);
                }
            }
        }

        [Test]
        public void OnlyTheSkyIsSeen() {
            int sky = LayerMask.NameToLayer(SKY_LAYER);

            Assert.GreaterOrEqual(sky, 0, "The project has no layer " + SKY_LAYER + ".");
            Assert.AreEqual(1 << sky, _configuration.VisibleLayers.value);
        }
    }
}
