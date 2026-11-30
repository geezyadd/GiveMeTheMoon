using Features.AddressablesConstantGeneratorModule.EditorLoading;
using Features.AddressablesConstantsGenerator.Generated;
using Features.ConstellationModule.Data;
using Features.ConstellationModule.Scripts.Configurations;
using Features.ConstellationModule.Scripts.Core;
using Features.ConstellationModule.Scripts.Definitions;
using Features.ConstellationSearchModule.Data;
using Features.ConstellationSearchModule.Scripts.Configurations;
using Features.ConstellationSearchModule.Scripts.Core;
using UnityEngine;

namespace Features.ConstellationSearchModule.Editor.Tests {
    // The real search and sky services over fake bridges, with the shipped catalog.
    public sealed class ConstellationSearchFixture {
        private readonly ConstellationSearchBindingModel _searchBindingModel = new();
        private readonly ConstellationSkyBindingModel _skyBindingModel = new();

        public FakeSearchWriter SearchWriter { get; } = new();
        public FakeSkyWriter SkyWriter { get; } = new();
        public ConstellationCatalog Catalog { get; }
        public ConstellationSearchConfiguration Configuration { get; }
        public ConstellationSearchService Service { get; }
        public ConstellationRevealTimelineFactory TimelineFactory { get; }

        public ConstellationSearchFixture() {
            Catalog = AddressableConfigurationLoader.Load<ConstellationCatalog>(Address.Configurations.ConstellationCatalog_Default);
            ConstellationHighlightConfiguration highlight = AddressableConfigurationLoader.Load<ConstellationHighlightConfiguration>(Address.Configurations.ConstellationHighlightConfiguration_Default);
            Configuration = ScriptableObject.CreateInstance<ConstellationSearchConfiguration>();
            TimelineFactory = new ConstellationRevealTimelineFactory(highlight);
            ConstellationService sky = new(_skyBindingModel, Catalog, new ConstellationSkyStateRule(new ConstellationFadeRule(highlight)));
            Service = new ConstellationSearchService(_searchBindingModel, _skyBindingModel, sky, Catalog, Configuration);
            BindBridges();
        }

        public void BindBridges() {
            _searchBindingModel.Bind(SearchWriter);
            _skyBindingModel.Bind(SkyWriter);
        }

        public void UnbindBridges() {
            _searchBindingModel.Clear(SearchWriter);
            _skyBindingModel.Clear(SkyWriter);
        }
    }
}
