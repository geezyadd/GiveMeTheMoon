using System;
using Features.ContractModule.Data;
using Features.PlayerLifeModule.Scripts;
using Zenject;

namespace Features.ContractModule.Scripts.Server {
    // Server: forgets the board a player opened once their body leaves.
    public sealed class ContractBoardVisitSystem : IInitializable, IDisposable {
        private readonly IPlayerBodyRegistry _playerBodyRegistry;
        private readonly ContractBoardVisitModel _contractBoardVisitModel;

        public ContractBoardVisitSystem(IPlayerBodyRegistry playerBodyRegistry, ContractBoardVisitModel contractBoardVisitModel) {
            _playerBodyRegistry = playerBodyRegistry;
            _contractBoardVisitModel = contractBoardVisitModel;
        }

        public void Initialize() =>
            _playerBodyRegistry.OnServerBodyRemoved += OnServerBodyRemoved;

        public void Dispose() =>
            _playerBodyRegistry.OnServerBodyRemoved -= OnServerBodyRemoved;

        private void OnServerBodyRemoved(PlayerLifeBody body) =>
            _contractBoardVisitModel.RemoveVisit(body.netIdentity);
    }
}
