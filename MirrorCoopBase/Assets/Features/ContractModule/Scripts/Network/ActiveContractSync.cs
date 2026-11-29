using Features.ContractModule.Data;
using Features.ContractModule.Data.Generated;
using Zenject;

namespace Features.ContractModule.Scripts.Network {
    // Stands in GameScene (ContractSync prefab): carries the crew's active contract (ActiveContract model) to every
    // client and late joiner and is its writer on the server.
    public sealed class ActiveContractSync : ActiveContractBridge, IActiveContractWriter {
        private ContractWritersBindingModel _contractWritersBindingModel;

        [Inject]
        private void InjectDependencies(ContractWritersBindingModel contractWritersBindingModel) =>
            _contractWritersBindingModel = contractWritersBindingModel;

        public override void OnStartServer() {
            base.OnStartServer();
            _contractWritersBindingModel.BindActiveContract(this);
        }

        public override void OnStopServer() =>
            _contractWritersBindingModel.ClearActiveContract(this);
    }
}
