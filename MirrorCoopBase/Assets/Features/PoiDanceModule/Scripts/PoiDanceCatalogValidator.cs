using Zenject;

namespace Features.PoiDanceModule {
    // At startup: the dance list must fit the emote catalog, so a broken list fails at once and not at the first round.
    public sealed class PoiDanceCatalogValidator : IInitializable {
        private readonly IPoiDanceCatalog _poiDanceCatalog;

        public PoiDanceCatalogValidator(IPoiDanceCatalog poiDanceCatalog) =>
            _poiDanceCatalog = poiDanceCatalog;

        public void Initialize() =>
            _poiDanceCatalog.ResolveDances();
    }
}
