using Features.AddressablesConstantGeneratorModule.EditorLoading;
using Features.AddressablesConstantsGenerator.Generated;
using Features.ConstellationModule.Scripts.Configurations;
using Features.ConstellationModule.Scripts.Core;
using Features.ConstellationModule.Scripts.Definitions;
using NUnit.Framework;
using UnityEngine;

namespace Features.ConstellationModule.Editor.Tests {
    // Every catalog constellation gets a square chart with something drawn on it, one texel per screen pixel,
    // and a side that a camera can see whole; an unknown id gets none.
    public sealed class ConstellationChartBuilderTests {
        private const float PIXELS_PER_TANGENT = 300f;
        private const string UNKNOWN = "no_such_constellation";
        // tan(80 deg): a chart wider than that could not be laid over any camera's view.
        private const float MAX_HALF_SIDE_TANGENT = 5.7f;

        private ConstellationCatalog _catalog;
        private ConstellationChartBuilder _builder;

        [SetUp]
        public void SetUp() {
            _catalog = AddressableConfigurationLoader.Load<ConstellationCatalog>(Address.Configurations.ConstellationCatalog_Default);
            CelestialSkyFrameConfiguration frame = AddressableConfigurationLoader.Load<CelestialSkyFrameConfiguration>(Address.Configurations.CelestialSkyFrameConfiguration_LobbySky);
            _builder = new ConstellationChartBuilder(_catalog, frame);
        }

        [Test]
        public void EveryCatalogConstellationGetsADrawnChart() {
            foreach (ConstellationDefinition constellation in _catalog.Constellations) {
                Assert.IsTrue(_builder.TryBuild(constellation.Id, PIXELS_PER_TANGENT, out ConstellationChart built), constellation.Id);
                Texture2D chart = built.Stars;
                try {
                    Assert.IsNotNull(built.Lines, constellation.Id);
                    Assert.AreEqual(chart.width, built.Lines.width, constellation.Id);
                    Assert.AreEqual(constellation.Lines.Count > 0, HasDrawnPixels(built.Lines), constellation.Id + ": lines drawn only for a figure with lines.");
                    Assert.IsNotNull(chart, constellation.Id);
                    Assert.Greater(built.HalfSideTangent, 0f, constellation.Id);
                    Assert.Less(built.HalfSideTangent, MAX_HALF_SIDE_TANGENT, constellation.Id);
                    Assert.AreEqual(chart.width, chart.height, constellation.Id);
                    Assert.AreEqual(2f * built.HalfSideTangent * PIXELS_PER_TANGENT, chart.width, 1f, constellation.Id + ": not one texel per screen pixel.");
                    Assert.IsTrue(HasDrawnPixels(chart), constellation.Id + " has an empty chart.");
                } finally {
                    Object.DestroyImmediate(chart);
                    Object.DestroyImmediate(built.Lines);
                }
            }
        }

        [Test]
        public void AnUnknownIdGetsNoChart() {
            Assert.IsFalse(_builder.TryBuild(UNKNOWN, PIXELS_PER_TANGENT, out ConstellationChart chart));
            Assert.IsNull(chart.Stars);
            Assert.IsNull(chart.Lines);
        }

        private static bool HasDrawnPixels(Texture2D chart) {
            foreach (Color pixel in chart.GetPixels())
                if (pixel.a > 0f)
                    return true;

            return false;
        }
    }
}
