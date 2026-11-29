using System.Collections.Generic;
using Features.ContractModule.Data;
using Features.ContractModule.Data.Generated;
using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Core;
using Features.MvpModule;
using Features.ShipModule.Scripts;
using Features.ShipModule.Scripts.Generated;

namespace Features.ContractModule.Scripts.UI {
    // Shows the synced board and active contract and greys out what the server would refuse now, with the reason.
    // The window is open only within reach of the board, so the board access counts as given here.
    public sealed class ContractBoardPresenter : PresenterBehaviour<ContractBoardViewBase> {
        private const string REWARD_FORMAT = "Reward: {0:N0}";
        private const string POI_COUNT_FORMAT = "Points of interest: {0}";
        private const string ACTIVE_TITLE_FORMAT = "Active contract: {0}";
        private const string ACTIVE_DETAILS_FORMAT = "Reward {0:N0}   Points of interest: {1}";
        private const string NO_ACTIVE_TITLE = "No active contract";
        private const string NO_ACTIVE_DETAILS = "Take one of the offers, or fly without a contract.";
        private const string LOCKED_REASON = "Locked in flight: take or decline at a station.";
        private const string ALREADY_ACTIVE_REASON = "A contract is already taken. Decline it to take another.";
        private const string UNKNOWN_CONTRACT_NAME = "Unknown contract";
        private const bool HAS_BOARD_ACCESS = true;
        private const bool IS_OFFER_KNOWN = true;

        private readonly IReadOnlyContractBoardModel _contractBoardModel;
        private readonly IReadOnlyActiveContractModel _activeContractModel;
        private readonly IReadOnlyShipRunModel _shipRunModel;
        private readonly IContractDefinitionLookup _contractDefinitionLookup;
        private readonly IContractRequestRule _contractRequestRule;
        private readonly ContractBoardRequests _contractBoardRequests;
        private readonly ContractBoardWindowModel _contractBoardWindowModel;

        public ContractBoardPresenter(
            IReadOnlyContractBoardModel contractBoardModel,
            IReadOnlyActiveContractModel activeContractModel,
            IReadOnlyShipRunModel shipRunModel,
            IContractDefinitionLookup contractDefinitionLookup,
            IContractRequestRule contractRequestRule,
            ContractBoardRequests contractBoardRequests,
            ContractBoardWindowModel contractBoardWindowModel) {
            _contractBoardModel = contractBoardModel;
            _activeContractModel = activeContractModel;
            _shipRunModel = shipRunModel;
            _contractDefinitionLookup = contractDefinitionLookup;
            _contractRequestRule = contractRequestRule;
            _contractBoardRequests = contractBoardRequests;
            _contractBoardWindowModel = contractBoardWindowModel;
        }

        protected override void OnViewSet() {
            View.OnTakeClicked += OnTakeClicked;
            View.OnDeclineClicked += OnDeclineClicked;
            View.OnCloseClicked += OnCloseClicked;
            _contractBoardModel.OnChanged += OnStateChanged;
            _activeContractModel.OnChanged += OnStateChanged;
            _shipRunModel.OnPhaseChanged += OnStateChanged;
            OnStateChanged();
        }

        protected override void OnDisposed() {
            View.OnTakeClicked -= OnTakeClicked;
            View.OnDeclineClicked -= OnDeclineClicked;
            View.OnCloseClicked -= OnCloseClicked;
            _contractBoardModel.OnChanged -= OnStateChanged;
            _activeContractModel.OnChanged -= OnStateChanged;
            _shipRunModel.OnPhaseChanged -= OnStateChanged;
        }

        private IReadOnlyList<ContractOfferDisplay> CreateOfferDisplays(ContractRequestContext context) {
            ContractRequestStatus take = _contractRequestRule.EvaluateTake(context, IS_OFFER_KNOWN);
            List<ContractOfferDisplay> displays = new(_contractBoardModel.Offers.Count);
            foreach (ContractOffer offer in _contractBoardModel.Offers) {
                bool isKnown = _contractDefinitionLookup.TryGetContract(offer.ContractId, out ContractDefinition contract);
                displays.Add(new ContractOfferDisplay(
                    isKnown ? contract.DisplayName : UNKNOWN_CONTRACT_NAME,
                    isKnown ? contract.Description : string.Empty,
                    string.Format(REWARD_FORMAT, offer.Reward),
                    string.Format(POI_COUNT_FORMAT, offer.RegularPoiCount),
                    take == ContractRequestStatus.Allowed,
                    ReadReason(take)));
            }

            return displays;
        }

        private ContractActiveDisplay CreateActiveDisplay(ContractRequestContext context) {
            if (context.HasActiveContract == false)
                return new ContractActiveDisplay(NO_ACTIVE_TITLE, NO_ACTIVE_DETAILS, false, false, string.Empty);

            ContractRequestStatus decline = _contractRequestRule.EvaluateDecline(context);
            string name = _contractDefinitionLookup.TryGetContract(_activeContractModel.ContractId, out ContractDefinition contract)
                ? contract.DisplayName
                : UNKNOWN_CONTRACT_NAME;
            return new ContractActiveDisplay(
                string.Format(ACTIVE_TITLE_FORMAT, name),
                string.Format(ACTIVE_DETAILS_FORMAT, _activeContractModel.Reward, _activeContractModel.RegularPoiCount),
                true,
                decline == ContractRequestStatus.Allowed,
                ReadReason(decline));
        }

        private static string ReadReason(ContractRequestStatus status) =>
            status switch {
                ContractRequestStatus.NotBuildPhase => LOCKED_REASON,
                ContractRequestStatus.AlreadyActive => ALREADY_ACTIVE_REASON,
                _ => string.Empty
            };

        private void OnStateChanged() {
            ContractRequestContext context = new(
                _shipRunModel.Phase == ShipRunPhase.Build,
                string.IsNullOrEmpty(_activeContractModel.ContractId) == false,
                HAS_BOARD_ACCESS);
            View.SetOffers(CreateOfferDisplays(context));
            View.SetActiveContract(CreateActiveDisplay(context));
        }

        private void OnTakeClicked(int index) =>
            _contractBoardRequests.RequestTake(index);

        private void OnDeclineClicked() =>
            _contractBoardRequests.RequestDecline();

        private void OnCloseClicked() =>
            _contractBoardWindowModel.Close();
    }
}
