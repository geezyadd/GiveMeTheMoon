using Features.ContractModule.Data;
using Features.ContractModule.Data.Generated;
using Mirror;
using Zenject;

namespace Features.ContractModule.Scripts.Network {
    // Stands in GameScene (ContractSync prefab): carries the crew's active contract (ActiveContract model) to every
    // client and late joiner and is its writer on the server; its messages (a hint found) go to every peer now.
    public sealed class ActiveContractSync : ActiveContractBridge, IActiveContractWriter {
        private ContractWritersBindingModel _contractWritersBindingModel;
        private ContractAnnouncementModel _contractAnnouncementModel;

        [Inject]
        private void InjectDependencies(ContractWritersBindingModel contractWritersBindingModel, ContractAnnouncementModel contractAnnouncementModel) {
            _contractWritersBindingModel = contractWritersBindingModel;
            _contractAnnouncementModel = contractAnnouncementModel;
        }

        public override void OnStartServer() {
            base.OnStartServer();
            _contractWritersBindingModel.BindActiveContract(this);
        }

        public override void OnStopServer() =>
            _contractWritersBindingModel.ClearActiveContract(this);

        [Server]
        public void ServerAnnounce(string message) =>
            RpcAnnounce(message);

        [ClientRpc]
        private void RpcAnnounce(string message) =>
            _contractAnnouncementModel?.Announce(message);
    }
}
