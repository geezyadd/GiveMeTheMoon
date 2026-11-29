using Features.ContractModule.Data;
using Features.ContractModule.Scripts.Core;
using Features.PlayerLifeModule.Scripts;
using UnityEngine;
using Zenject;

namespace Features.ContractModule.Scripts.Systems {
    // Closes the open board window once the local player may no longer use the board: too far from it, whatever
    // moved them, or the board gone with its pad.
    public sealed class ContractBoardRangeSystem : ITickable {
        private readonly ContractBoardWindowModel _contractBoardWindowModel;
        private readonly IPlayerBodyRegistry _playerBodyRegistry;
        private readonly IPlayerLifeQuery _playerLifeQuery;
        private readonly IContractBoardAccessService _contractBoardAccessService;

        public ContractBoardRangeSystem(
            ContractBoardWindowModel contractBoardWindowModel,
            IPlayerBodyRegistry playerBodyRegistry,
            IPlayerLifeQuery playerLifeQuery,
            IContractBoardAccessService contractBoardAccessService) {
            _contractBoardWindowModel = contractBoardWindowModel;
            _playerBodyRegistry = playerBodyRegistry;
            _playerLifeQuery = playerLifeQuery;
            _contractBoardAccessService = contractBoardAccessService;
        }

        public void Tick() {
            if (_contractBoardWindowModel.IsOpen == false)
                return;

            Transform board = _contractBoardWindowModel.Board;
            PlayerLifeBody player = _playerBodyRegistry.LocalBody;
            if (board == null || player == null) {
                _contractBoardWindowModel.Close();
                return;
            }

            ContractBoardAccessStatus status = _contractBoardAccessService.Evaluate(
                player.transform.position,
                _playerLifeQuery.LocalState == PlayerLifeState.Alive,
                board.position,
                ContractBoardAccessRange.KeepOpen);
            if (status != ContractBoardAccessStatus.Allowed)
                _contractBoardWindowModel.Close();
        }
    }
}
