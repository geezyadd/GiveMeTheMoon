using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Features.ContractModule.Scripts.UI {
    public sealed class ContractBoardView : ContractBoardViewBase {
        [SerializeField] private ContractOfferRow _rowTemplate;
        [SerializeField] private RectTransform _content;
        [SerializeField] private Text _activeTitleLabel;
        [SerializeField] private Text _activeDetailsLabel;
        [SerializeField] private Text _declineReasonLabel;
        [SerializeField] private Button _declineButton;
        [SerializeField] private Button _closeButton;

        private readonly List<ContractOfferRow> _rows = new();

        protected override void OnEnable() {
            base.OnEnable();
            _declineButton.onClick.AddListener(OnDeclineButtonClicked);
            _closeButton.onClick.AddListener(OnCloseButtonClicked);
        }

        protected override void OnDisable() {
            _declineButton.onClick.RemoveListener(OnDeclineButtonClicked);
            _closeButton.onClick.RemoveListener(OnCloseButtonClicked);
            base.OnDisable();
        }

        public override void DisposeView() {
            ClearRows();
            base.DisposeView();
        }

        public override void SetOffers(IReadOnlyList<ContractOfferDisplay> offers) {
            _rowTemplate.gameObject.SetActive(false);
            ClearRows();
            for (int i = 0; i < offers.Count; i++) {
                ContractOfferRow row = Instantiate(_rowTemplate, _content);
                row.gameObject.SetActive(true);
                row.Bind(i, offers[i]);
                row.OnTakeClicked += OnRowTakeClicked;
                _rows.Add(row);
            }
        }

        public override void SetActiveContract(ContractActiveDisplay active) {
            _activeTitleLabel.text = active.Title;
            _activeDetailsLabel.text = active.Details;
            _declineButton.gameObject.SetActive(active.HasContract);
            _declineButton.interactable = active.IsDeclineEnabled;
            _declineReasonLabel.text = active.DeclineBlockedReason;
        }

        private void ClearRows() {
            foreach (ContractOfferRow row in _rows) {
                row.OnTakeClicked -= OnRowTakeClicked;
                Destroy(row.gameObject);
            }

            _rows.Clear();
        }

        private void OnRowTakeClicked(int index) =>
            InvokeTakeClicked(index);

        private void OnDeclineButtonClicked() =>
            InvokeDeclineClicked();

        private void OnCloseButtonClicked() =>
            InvokeCloseClicked();
    }
}
