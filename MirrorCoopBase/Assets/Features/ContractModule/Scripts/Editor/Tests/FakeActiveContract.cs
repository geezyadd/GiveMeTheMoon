using System;
using System.Collections.Generic;
using Features.ContractModule.Data;
using Features.ContractModule.Data.Generated;

namespace Features.ContractModule.Editor.Tests {
    // The active contract's synced model and its server writer in one, as the host sees them.
    public sealed class FakeActiveContract : IReadOnlyActiveContractModel, IActiveContractWriter {
        private readonly List<ContractPoiState> _poiStates = new();
        private ActiveContractState _state;

        public List<string> Announcements { get; } = new();

        public string ContractId => _state.ContractId;
        public long Reward => _state.Reward;
        public int Seed => _state.Seed;
        public int LoopIndex => _state.LoopIndex;
        public int RegularPoiCount => _state.RegularPoiCount;
        public ContractParcelState ParcelState => _state.ParcelState;
        public int HintsFound => _state.HintsFound;
        public IReadOnlyList<ContractPoiState> PoiStates => _poiStates;
        public bool IsAvailable => true;
        public bool HasContract => string.IsNullOrEmpty(_state.ContractId) == false;

        public event Action OnChanged;
        public event Action OnContractIdChanged { add { } remove { } }
        public event Action OnRewardChanged { add { } remove { } }
        public event Action OnSeedChanged { add { } remove { } }
        public event Action OnLoopIndexChanged { add { } remove { } }
        public event Action OnRegularPoiCountChanged { add { } remove { } }
        public event Action OnParcelStateChanged { add { } remove { } }
        public event Action OnHintsFoundChanged { add { } remove { } }
        public event Action<int, ContractPoiState> OnPoiStatesAdded { add { } remove { } }
        public event Action<int, ContractPoiState> OnPoiStatesRemoved { add { } remove { } }
        public event Action<int, ContractPoiState> OnPoiStatesSet { add { } remove { } }
        public event Action OnPoiStatesCleared { add { } remove { } }
        public event Action OnPoiStatesChanged { add { } remove { } }
        public event Action OnAvailableChanged { add { } remove { } }

        public void ServerSetState(ActiveContractState value) {
            _state = value;
            OnChanged?.Invoke();
        }

        public void ServerClearPoiStates() =>
            _poiStates.Clear();

        public void ServerAddPoiStates(ContractPoiState value) =>
            _poiStates.Add(value);

        public void ServerSetPoiStates(int index, ContractPoiState value) =>
            _poiStates[index] = value;

        public void ServerSetHintsFound(int value) =>
            _state.HintsFound = value;

        public void ServerSetParcelState(ContractParcelState value) =>
            _state.ParcelState = value;

        public void ServerAnnounce(string message) =>
            Announcements.Add(message);
    }
}
