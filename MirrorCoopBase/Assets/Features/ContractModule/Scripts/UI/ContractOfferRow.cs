using System;
using UnityEngine;
using UnityEngine.UI;

namespace Features.ContractModule.Scripts.UI {
    public sealed class ContractOfferRow : MonoBehaviour {
        [SerializeField] private Text _nameLabel;
        [SerializeField] private Text _descriptionLabel;
        [SerializeField] private Text _rewardLabel;
        [SerializeField] private Text _poiCountLabel;
        [SerializeField] private Text _reasonLabel;
        [SerializeField] private Button _takeButton;

        private int _index;

        public event Action<int> OnTakeClicked;

        private void Awake() =>
            _takeButton.onClick.AddListener(OnTakeButtonClicked);

        private void OnDestroy() =>
            _takeButton.onClick.RemoveListener(OnTakeButtonClicked);

        public void Bind(int index, ContractOfferDisplay display) {
            _index = index;
            _nameLabel.text = display.Name;
            _descriptionLabel.text = display.Description;
            _rewardLabel.text = display.Reward;
            _poiCountLabel.text = display.PoiCount;
            _reasonLabel.text = display.TakeBlockedReason;
            _takeButton.interactable = display.IsTakeEnabled;
        }

        private void OnTakeButtonClicked() =>
            OnTakeClicked?.Invoke(_index);
    }
}
