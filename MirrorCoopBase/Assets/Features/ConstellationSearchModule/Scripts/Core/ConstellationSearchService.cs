using System;
using Features.ConstellationModule.Data;
using Features.ConstellationModule.Scripts.Core;
using Features.ConstellationModule.Scripts.Definitions;
using Features.ConstellationSearchModule.Data;
using Features.ConstellationSearchModule.Data.Generated;
using Features.ConstellationSearchModule.Scripts.Configurations;

namespace Features.ConstellationSearchModule.Scripts.Core {
    // The one place that writes the search's synced state and asks for its constellation on the sky. A found
    // constellation's reveal waits for the chart's hold and fade on the screens; the wait is in the synced sky, so every
    // peer sees the reveal at the same moment.
    public sealed class ConstellationSearchService : IConstellationSearchService {
        private const string UNKNOWN_CONSTELLATION_FORMAT = "No constellation with id '{0}' in the catalog.";
        private const string NOT_READY_MESSAGE = "A constellation search runs on the server only, while the map's search and sky bridges are spawned.";

        private readonly ConstellationSearchBindingModel _constellationSearchBindingModel;
        private readonly ConstellationSkyBindingModel _constellationSkyBindingModel;
        private readonly IConstellationService _constellationService;
        private readonly ConstellationCatalog _constellationCatalog;
        private readonly ConstellationSearchConfiguration _constellationSearchConfiguration;

        public bool IsReady => _constellationSearchBindingModel.IsBound && _constellationSkyBindingModel.IsBound;

        public event Action<string> OnServerFound;

        public ConstellationSearchService(ConstellationSearchBindingModel constellationSearchBindingModel, ConstellationSkyBindingModel constellationSkyBindingModel,
                                          IConstellationService constellationService, ConstellationCatalog constellationCatalog,
                                          ConstellationSearchConfiguration constellationSearchConfiguration) {
            _constellationSearchBindingModel = constellationSearchBindingModel;
            _constellationSkyBindingModel = constellationSkyBindingModel;
            _constellationService = constellationService;
            _constellationCatalog = constellationCatalog;
            _constellationSearchConfiguration = constellationSearchConfiguration;
        }

        public void ServerBegin(string constellationId) {
            if (IsReady == false)
                throw new InvalidOperationException(NOT_READY_MESSAGE);
            if (_constellationCatalog.TryFindIndex(constellationId, out _) == false)
                throw new ArgumentException(string.Format(UNKNOWN_CONSTELLATION_FORMAT, constellationId), nameof(constellationId));

            _constellationService.ServerHide();
            Write(constellationId, ConstellationSearchPhase.Searching);
        }

        public void ServerReportFound(string constellationId) {
            if (IsReady == false || IsSought(constellationId) == false)
                return;

            Write(constellationId, ConstellationSearchPhase.Found);
            _constellationService.ServerShow(constellationId, _constellationSearchConfiguration.FoundRevealDelaySeconds);
            OnServerFound?.Invoke(constellationId);
        }

        public void ServerEnd() {
            if (_constellationSearchBindingModel.IsBound)
                Write(string.Empty, ConstellationSearchPhase.None);
            if (_constellationSkyBindingModel.IsBound)
                _constellationService.ServerHide();
        }

        private bool IsSought(string constellationId) {
            ConstellationSearchState state = _constellationSearchBindingModel.Writer.State;
            return state.Phase == ConstellationSearchPhase.Searching && state.ConstellationId == constellationId;
        }

        private void Write(string constellationId, ConstellationSearchPhase phase) =>
            _constellationSearchBindingModel.Writer.ServerSetState(new ConstellationSearchState {
                ConstellationId = constellationId,
                Phase = phase,
            });
    }
}
