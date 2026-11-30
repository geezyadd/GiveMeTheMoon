using Features.ConstellationSearchModule.Data;
using Features.ConstellationSearchModule.Data.Generated;
using Features.ConstellationSearchModule.Scripts.Core;
using Mirror;
using Zenject;

namespace Features.ConstellationSearchModule.Scripts.Network {
    // Stands in a map where constellations are searched for, beside the sky's bridge: carries the server's search
    // (ConstellationSearch model) to every client and late joiner, is its writer while the server runs, and sends the
    // local player's find to the server, where the search service decides whether it counts.
    public sealed class ConstellationSearchSync : ConstellationSearchBridge, IConstellationSearchWriter {
        private ConstellationSearchBindingModel _constellationSearchBindingModel;
        private ConstellationSearchRequests _constellationSearchRequests;
        private IConstellationSearchService _constellationSearchService;

        [Inject]
        private void InjectSearchDependencies(ConstellationSearchBindingModel constellationSearchBindingModel, ConstellationSearchRequests constellationSearchRequests,
                                              IConstellationSearchService constellationSearchService) {
            _constellationSearchBindingModel = constellationSearchBindingModel;
            _constellationSearchRequests = constellationSearchRequests;
            _constellationSearchService = constellationSearchService;
        }

        public override void OnStartServer() {
            base.OnStartServer();
            _constellationSearchBindingModel.Bind(this);
        }

        public override void OnStopServer() =>
            _constellationSearchBindingModel.Clear(this);

        public override void OnStartClient() {
            base.OnStartClient();
            _constellationSearchRequests.OnFound += OnFound;
        }

        public override void OnStopClient() {
            _constellationSearchRequests.OnFound -= OnFound;
            base.OnStopClient();
        }

        private void OnFound(string constellationId) =>
            CmdReportFound(constellationId);

        [Command(requiresAuthority = false)]
        private void CmdReportFound(string constellationId) =>
            _constellationSearchService.ServerReportFound(constellationId);
    }
}
