using Features.ConstellationSearchModule.Data;
using Features.ContractModule.Data;
using Features.ContractModule.Scripts.Server;
using Features.GrabModule.Scripts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.ContractModule.Scripts.Network {
    // The player's side of finding the way by the sky: on the local player, which constellation the hint in its hand
    // names (for the chart on the screen), and its sighting of the sought constellation sent to the server, which decides
    // whether its lines show for everyone.
    public sealed class ContractSkyWatcher : NetworkBehaviour {
        [SerializeField] private GrabController _grab;

        private ContractSightingRequests _contractSightingRequests;
        private IContractSightingService _contractSightingService;
        private ConstellationChartModel _constellationChartModel;
        private string _heldConstellation;

        [Inject]
        private void InjectDependencies(ContractSightingRequests contractSightingRequests, IContractSightingService contractSightingService,
                                        ConstellationChartModel constellationChartModel) {
            _contractSightingRequests = contractSightingRequests;
            _contractSightingService = contractSightingService;
            _constellationChartModel = constellationChartModel;
        }

        public override void OnStartLocalPlayer() {
            if (_contractSightingRequests != null)
                _contractSightingRequests.OnSighted += OnSighted;
        }

        public override void OnStopLocalPlayer() {
            if (_contractSightingRequests != null)
                _contractSightingRequests.OnSighted -= OnSighted;

            if (_heldConstellation != null)
                _constellationChartModel.Set(null);
        }

        private void Update() {
            if (isLocalPlayer == false || _constellationChartModel == null || _grab == null)
                return;

            Grabbable held = _grab.Held;
            string constellation = null;
            if (held != null && held.TryGetComponent(out PoiHintItem hint) && string.IsNullOrEmpty(hint.ConstellationId) == false)
                constellation = hint.ConstellationId;

            // Written only when the hand changes, so a chart asked for elsewhere (a search, the debug window) stays.
            if (constellation == _heldConstellation)
                return;

            _heldConstellation = constellation;
            _constellationChartModel.Set(constellation);
        }

        private void OnSighted(string constellationId) =>
            CmdReportSighted(constellationId);

        [Command]
        private void CmdReportSighted(string constellationId) =>
            _contractSightingService?.ServerOnSighted(constellationId);
    }
}
