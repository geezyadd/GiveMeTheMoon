using Features.ContractModule.Data;
using Features.ContractModule.Data.Generated;
using Features.ContractModule.Scripts.Core;
using Features.ShipModule.Scripts;
using Features.ShipModule.Scripts.Generated;
using UnityEngine;

namespace Features.ContractModule.Scripts.Server {
    // A take or a decline is checked against the board the player opened (the visit), the run phase and the active
    // contract, then written through the state service.
    public sealed class ContractBoardSystem : IContractBoardSystem {
        private readonly IReadOnlyShipRunModel _shipRunModel;
        private readonly IReadOnlyContractBoardModel _contractBoardModel;
        private readonly IReadOnlyActiveContractModel _activeContractModel;
        private readonly ContractBoardVisitModel _contractBoardVisitModel;
        private readonly IContractBoardAccessService _contractBoardAccessService;
        private readonly IContractRequestRule _contractRequestRule;
        private readonly IContractStateService _contractStateService;

        public ContractBoardSystem(
            IReadOnlyShipRunModel shipRunModel,
            IReadOnlyContractBoardModel contractBoardModel,
            IReadOnlyActiveContractModel activeContractModel,
            ContractBoardVisitModel contractBoardVisitModel,
            IContractBoardAccessService contractBoardAccessService,
            IContractRequestRule contractRequestRule,
            IContractStateService contractStateService) {
            _shipRunModel = shipRunModel;
            _contractBoardModel = contractBoardModel;
            _activeContractModel = activeContractModel;
            _contractBoardVisitModel = contractBoardVisitModel;
            _contractBoardAccessService = contractBoardAccessService;
            _contractRequestRule = contractRequestRule;
            _contractStateService = contractStateService;
        }

        public bool ServerOpen(ContractBoardRequester requester, Transform board) {
            ContractBoardAccessStatus access = _contractBoardAccessService.Evaluate(
                requester.Position,
                requester.IsAlive,
                board.position,
                ContractBoardAccessRange.Open);
            if (access != ContractBoardAccessStatus.Allowed)
                return false;

            _contractBoardVisitModel.SetVisit(requester.Identity, board);
            return true;
        }

        public ContractRequestStatus ServerTake(ContractBoardRequester requester, int offerIndex) {
            bool isOfferKnown = offerIndex >= 0 && offerIndex < _contractBoardModel.Offers.Count;
            ContractRequestStatus status = _contractRequestRule.EvaluateTake(CreateContext(requester), isOfferKnown);
            if (status == ContractRequestStatus.Allowed)
                _contractStateService.ServerActivate(_contractBoardModel.Offers[offerIndex], _contractBoardModel.LoopIndex);

            return status;
        }

        public ContractRequestStatus ServerDecline(ContractBoardRequester requester) {
            ContractRequestStatus status = _contractRequestRule.EvaluateDecline(CreateContext(requester));
            if (status == ContractRequestStatus.Allowed)
                _contractStateService.ServerClearActive();

            return status;
        }

        private ContractRequestContext CreateContext(ContractBoardRequester requester) =>
            new(
                _shipRunModel.Phase == ShipRunPhase.Build,
                string.IsNullOrEmpty(_activeContractModel.ContractId) == false,
                HasBoardAccess(requester));

        // The visited board is gone once its pad is destroyed.
        private bool HasBoardAccess(ContractBoardRequester requester) {
            if (_contractBoardVisitModel.TryGetVisit(requester.Identity, out Transform board) == false || board == null)
                return false;

            ContractBoardAccessStatus access = _contractBoardAccessService.Evaluate(
                requester.Position,
                requester.IsAlive,
                board.position,
                ContractBoardAccessRange.Request);
            return access == ContractBoardAccessStatus.Allowed;
        }
    }
}
