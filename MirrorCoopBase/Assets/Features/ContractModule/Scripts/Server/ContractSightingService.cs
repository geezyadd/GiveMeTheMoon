using System.Collections.Generic;
using Features.ConstellationModule.Data.Generated;
using Features.ContractModule.Data;
using Features.ContractModule.Data.Generated;
using Features.ContractModule.Scripts.Core;

namespace Features.ContractModule.Scripts.Server {
    // Server: a sighting counts only for the constellation of a point waiting to be found by it (Hinted) whose lines
    // the sky does not show yet; then its lines show on everyone's sky and everyone is told to fly toward it. Any other
    // sighting (an old or a wrong one, a second player's late report) is ignored.
    public sealed class ContractSightingService : IContractSightingService {
        private const string FOUND_FORMAT = "{0} is in the sky: fly toward it.";

        private readonly IReadOnlyActiveContractModel _activeContractModel;
        private readonly IReadOnlyConstellationSkyModel _constellationSkyModel;
        private readonly IContractSky _contractSky;
        private readonly IContractStateService _contractStateService;
        private readonly IContractConstellations _contractConstellations;

        public ContractSightingService(IReadOnlyActiveContractModel activeContractModel, IReadOnlyConstellationSkyModel constellationSkyModel,
                                       IContractSky contractSky, IContractStateService contractStateService, IContractConstellations contractConstellations) {
            _activeContractModel = activeContractModel;
            _constellationSkyModel = constellationSkyModel;
            _contractSky = contractSky;
            _contractStateService = contractStateService;
            _contractConstellations = contractConstellations;
        }

        public void ServerOnSighted(string constellationId) {
            if (string.IsNullOrEmpty(constellationId) || IsSought(constellationId) == false || _constellationSkyModel.ConstellationId == constellationId)
                return;

            _contractSky.ServerShow(constellationId);
            _contractStateService.ServerAnnounce(string.Format(FOUND_FORMAT, _contractConstellations.GetDisplayName(constellationId)));
        }

        private bool IsSought(string constellationId) {
            IReadOnlyList<ContractPoiState> states = _activeContractModel.PoiStates;
            for (int i = 0; i < states.Count; i++) {
                if (states[i].Status == ContractPoiStatus.Hinted && states[i].ConstellationId == constellationId)
                    return true;
            }

            return false;
        }
    }
}
