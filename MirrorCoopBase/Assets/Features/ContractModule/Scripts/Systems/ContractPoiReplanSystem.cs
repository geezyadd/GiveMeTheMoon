using Features.ContractModule.Data;
using Features.ContractModule.Scripts.Server;
using Zenject;

namespace Features.ContractModule.Scripts.Systems {
    // Server, every tick: tells the replanner when the number of live players changes (join, leave, death, revival).
    public sealed class ContractPoiReplanSystem : ITickable {
        private const int UNKNOWN = -1;

        private readonly ContractWritersBindingModel _contractWritersBindingModel;
        private readonly IContractCrewCount _contractCrewCount;
        private readonly IContractPoiReplanner _contractPoiReplanner;

        private int _lastAlivePlayers = UNKNOWN;

        public ContractPoiReplanSystem(ContractWritersBindingModel contractWritersBindingModel, IContractCrewCount contractCrewCount,
                                       IContractPoiReplanner contractPoiReplanner) {
            _contractWritersBindingModel = contractWritersBindingModel;
            _contractCrewCount = contractCrewCount;
            _contractPoiReplanner = contractPoiReplanner;
        }

        public void Tick() {
            if (_contractWritersBindingModel.IsBound == false) {
                _lastAlivePlayers = UNKNOWN;
                return;
            }

            int alivePlayers = _contractCrewCount.ServerAlivePlayers;
            if (alivePlayers == _lastAlivePlayers)
                return;

            _lastAlivePlayers = alivePlayers;
            _contractPoiReplanner.ServerOnAlivePlayersChanged(alivePlayers);
        }
    }
}
