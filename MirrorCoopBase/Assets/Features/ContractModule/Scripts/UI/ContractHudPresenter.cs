using System.Collections.Generic;
using Features.ContractModule.Data;
using Features.ContractModule.Data.Generated;
using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Core;
using Features.MvpModule;

namespace Features.ContractModule.Scripts.UI {
    // The active contract's progress while its points stand in the field (the constellation to fly toward, points done
    // of all, or the parcel point open) and the messages the server tells everyone (a hint found).
    public sealed class ContractHudPresenter : PresenterBehaviour<ContractHudViewBase> {
        private const string POINTS_FORMAT = "{0}: points {1}/{2}";
        private const string PARCEL_OPEN_FORMAT = "{0}: the parcel point is open";
        private const string FOLLOW_FORMAT = "{0}: fly toward {1}";
        private const string PARCEL_ON_BOARD_FORMAT = "{0}: bring the parcel to the next station's receiver";
        private const string UNKNOWN_CONTRACT_NAME = "Contract";

        private readonly IReadOnlyActiveContractModel _activeContractModel;
        private readonly IContractDefinitionLookup _contractDefinitionLookup;
        private readonly ContractAnnouncementModel _contractAnnouncementModel;
        private readonly IContractConstellations _contractConstellations;

        public ContractHudPresenter(IReadOnlyActiveContractModel activeContractModel, IContractDefinitionLookup contractDefinitionLookup,
                                    ContractAnnouncementModel contractAnnouncementModel, IContractConstellations contractConstellations) {
            _activeContractModel = activeContractModel;
            _contractDefinitionLookup = contractDefinitionLookup;
            _contractAnnouncementModel = contractAnnouncementModel;
            _contractConstellations = contractConstellations;
        }

        protected override void OnViewSet() {
            _activeContractModel.OnChanged += OnContractChanged;
            _contractAnnouncementModel.OnAnnounced += OnAnnounced;
            OnContractChanged();
        }

        protected override void OnDisposed() {
            _activeContractModel.OnChanged -= OnContractChanged;
            _contractAnnouncementModel.OnAnnounced -= OnAnnounced;
        }

        private void OnContractChanged() =>
            View.SetProgress(_activeContractModel.IsAvailable ? DescribeProgress() : string.Empty);

        private void OnAnnounced(string message) =>
            View.ShowAnnouncement(message);

        private string DescribeProgress() {
            IReadOnlyList<ContractPoiState> states = _activeContractModel.PoiStates;
            int regular = 0;
            int done = 0;
            bool isPlaced = false;
            bool isParcelOpen = false;
            string hintedConstellation = null;
            foreach (ContractPoiState state in states) {
                isPlaced |= state.Status != ContractPoiStatus.Closed;
                if (state.Status == ContractPoiStatus.Hinted)
                    hintedConstellation = state.ConstellationId;
                if (state.Role == ContractPoiRole.Parcel) {
                    isParcelOpen |= state.Status == ContractPoiStatus.Open;
                    continue;
                }

                regular++;
                done += state.Status == ContractPoiStatus.Done ? 1 : 0;
            }

            bool isParcelOnBoard = _activeContractModel.ParcelState == ContractParcelState.OnBoard;
            if (isPlaced == false && isParcelOnBoard == false)
                return string.Empty;

            string name = _contractDefinitionLookup.TryGetContract(_activeContractModel.ContractId, out ContractDefinition contract)
                ? contract.DisplayName
                : UNKNOWN_CONTRACT_NAME;
            if (isParcelOnBoard)
                return string.Format(PARCEL_ON_BOARD_FORMAT, name);
            if (string.IsNullOrEmpty(hintedConstellation) == false)
                return string.Format(FOLLOW_FORMAT, name, _contractConstellations.GetDisplayName(hintedConstellation));

            return isParcelOpen ? string.Format(PARCEL_OPEN_FORMAT, name) : string.Format(POINTS_FORMAT, name, done, regular);
        }
    }
}
