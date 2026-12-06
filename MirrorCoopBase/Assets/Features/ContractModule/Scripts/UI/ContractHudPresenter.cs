using Features.ContractModule.Data;
using Features.ContractModule.Data.Generated;
using Features.MvpModule;

namespace Features.ContractModule.Scripts.UI {
    // The active contract's progress while its points stand in the field and the messages the server tells everyone
    // (a hint found).
    public sealed class ContractHudPresenter : PresenterBehaviour<ContractHudViewBase> {
        private readonly IReadOnlyActiveContractModel _activeContractModel;
        private readonly IContractProgressText _contractProgressText;
        private readonly ContractAnnouncementModel _contractAnnouncementModel;

        public ContractHudPresenter(IReadOnlyActiveContractModel activeContractModel, IContractProgressText contractProgressText,
                                    ContractAnnouncementModel contractAnnouncementModel) {
            _activeContractModel = activeContractModel;
            _contractProgressText = contractProgressText;
            _contractAnnouncementModel = contractAnnouncementModel;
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
            View.SetProgress(_contractProgressText.Describe());

        private void OnAnnounced(string message) =>
            View.ShowAnnouncement(message);
    }
}
