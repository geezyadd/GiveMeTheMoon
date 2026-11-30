using Features.ContractModule.Data;
using Features.ContractModule.Data.Generated;
using Zenject;

namespace Features.ContractModule.Scripts.Network {
    // Stands in GameScene (ContractSync prefab): carries the station's board (ContractBoard model) to every client
    // and late joiner and is the board's writer while the server runs.
    public sealed class ContractBoardSync : ContractBoardBridge, IContractBoardWriter {
        private ContractWritersBindingModel _contractWritersBindingModel;

        [Inject]
        private void InjectDependencies(ContractWritersBindingModel contractWritersBindingModel) =>
            _contractWritersBindingModel = contractWritersBindingModel;

        public override void OnStartServer() {
            base.OnStartServer();
            _contractWritersBindingModel.BindBoard(this);
        }

        public override void OnStopServer() =>
            _contractWritersBindingModel.ClearBoard(this);
    }
}
