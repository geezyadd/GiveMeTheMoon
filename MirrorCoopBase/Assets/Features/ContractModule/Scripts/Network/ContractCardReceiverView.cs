using Features.ContractModule.Data.Generated;
using Features.ContractModule.Scripts.Core;
using UnityEngine;
using Zenject;

namespace Features.ContractModule.Scripts.Network {
    // Shows as many cards in the receiver as the crew has loaded (at any observatory), on every peer from the synced
    // contract.
    public sealed class ContractCardReceiverView : MonoBehaviour {
        [SerializeField] private GameObject[] _cards = new GameObject[0];

        private IReadOnlyActiveContractModel _activeContractModel;

        [Inject]
        private void InjectDependencies(IReadOnlyActiveContractModel activeContractModel) {
            _activeContractModel = activeContractModel;
            _activeContractModel.OnChanged += Refresh;
            Refresh();
        }

        private void OnDestroy() {
            if (_activeContractModel != null)
                _activeContractModel.OnChanged -= Refresh;
        }

        private void Refresh() {
            int loaded = _activeContractModel.IsAvailable ? ContractCardCount.Of(_activeContractModel.PoiStates).Loaded : 0;
            for (int i = 0; i < _cards.Length; i++)
                _cards[i].SetActive(i < loaded);
        }
    }
}
