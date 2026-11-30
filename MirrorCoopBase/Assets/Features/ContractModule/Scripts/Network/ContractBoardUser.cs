using Features.ContractModule.Data;
using Features.ContractModule.Scripts.Core;
using Features.ContractModule.Scripts.Server;
using Features.PlayerLifeModule.Scripts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.ContractModule.Scripts.Network {
    // The player's network side of the contract board (the pads are not injected, so the board asks the player, as
    // the shop kiosk asks ShopCustomer): whether this player may open a board, recording the visit on the server,
    // opening the window on this player's own peer and sending the local player's take and decline requests.
    public sealed class ContractBoardUser : NetworkBehaviour {
        [SerializeField] private PlayerLifeBody _life;

        private IContractBoardAccessService _contractBoardAccessService;
        private IContractBoardSystem _contractBoardSystem;
        private ContractBoardWindowModel _contractBoardWindowModel;
        private ContractBoardRequests _contractBoardRequests;

        private bool IsAlive =>
            _life.LifeState == PlayerLifeState.Alive;

        private ContractBoardRequester Requester =>
            new(netIdentity, transform.position, IsAlive);

        [Inject]
        private void InjectDependencies(
            IContractBoardAccessService contractBoardAccessService,
            IContractBoardSystem contractBoardSystem,
            ContractBoardWindowModel contractBoardWindowModel,
            ContractBoardRequests contractBoardRequests) {
            _contractBoardAccessService = contractBoardAccessService;
            _contractBoardSystem = contractBoardSystem;
            _contractBoardWindowModel = contractBoardWindowModel;
            _contractBoardRequests = contractBoardRequests;
        }

        public override void OnStartLocalPlayer() {
            _contractBoardRequests.OnTakeRequested += OnTakeRequested;
            _contractBoardRequests.OnDeclineRequested += OnDeclineRequested;
        }

        public override void OnStopLocalPlayer() {
            _contractBoardRequests.OnTakeRequested -= OnTakeRequested;
            _contractBoardRequests.OnDeclineRequested -= OnDeclineRequested;
            _contractBoardWindowModel.Close();
        }

        public bool CanOpenBoardAt(Transform board) =>
            _contractBoardAccessService.Evaluate(transform.position, IsAlive, board.position, ContractBoardAccessRange.Open) == ContractBoardAccessStatus.Allowed;

        [Server]
        public void ServerOpenBoard(ContractBoardInteractable board) {
            if (_contractBoardSystem.ServerOpen(Requester, board.transform))
                TargetOpenBoard(board);
        }

        [Command]
        private void CmdTake(int offerIndex) =>
            _contractBoardSystem.ServerTake(Requester, offerIndex);

        [Command]
        private void CmdDecline() =>
            _contractBoardSystem.ServerDecline(Requester);

        // The board is null here when its pad was destroyed before the message arrived.
        [TargetRpc]
        private void TargetOpenBoard(ContractBoardInteractable board) {
            if (board != null)
                _contractBoardWindowModel.Open(board.transform);
        }

        private void OnTakeRequested(int offerIndex) =>
            CmdTake(offerIndex);

        private void OnDeclineRequested() =>
            CmdDecline();
    }
}
