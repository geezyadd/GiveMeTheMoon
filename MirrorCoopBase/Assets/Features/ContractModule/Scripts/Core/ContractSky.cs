using Features.ConstellationModule.Data;
using Features.ConstellationModule.Scripts.Core;

namespace Features.ContractModule.Scripts.Core {
    // Lights and clears the chain's constellation only while the sky's network bridge is up: the run ends after it on a
    // server stop (the bridge is destroyed first), and then there is no sky left to clear.
    public sealed class ContractSky : IContractSky {
        private readonly IConstellationService _constellationService;
        private readonly ConstellationSkyBindingModel _constellationSkyBindingModel;

        public ContractSky(IConstellationService constellationService, ConstellationSkyBindingModel constellationSkyBindingModel) {
            _constellationService = constellationService;
            _constellationSkyBindingModel = constellationSkyBindingModel;
        }

        public void ServerShow(string constellationId) {
            if (_constellationSkyBindingModel.IsBound)
                _constellationService.ServerShow(constellationId);
        }

        public void ServerHide() {
            if (_constellationSkyBindingModel.IsBound)
                _constellationService.ServerHide();
        }
    }
}
