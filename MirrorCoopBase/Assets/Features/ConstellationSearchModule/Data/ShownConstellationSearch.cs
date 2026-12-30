using System;
using Features.ConstellationSearchModule.Data.Generated;

namespace Features.ConstellationSearchModule.Data {
    // Local: the crew's shared search (the synced model), or the local player's own one while somebody gives them one.
    // The chart, the aim, the telescope and the music follow this, so they do not care which of the two it is.
    public sealed class ShownConstellationSearch : IShownConstellationSearch {
        private readonly IReadOnlyConstellationSearchModel _shared;

        private bool _isOwn;
        private string _ownId;
        private ConstellationSearchPhase _ownPhase;

        public string ConstellationId => _isOwn ? _ownId : _shared.ConstellationId;
        public ConstellationSearchPhase Phase => _isOwn ? _ownPhase : _shared.Phase;
        public bool IsAvailable => _isOwn || _shared.IsAvailable;

        public event Action OnConstellationIdChanged;
        public event Action OnPhaseChanged;
        public event Action OnChanged;
        public event Action OnAvailableChanged;

        public ShownConstellationSearch(IReadOnlyConstellationSearchModel shared) {
            _shared = shared;
            _shared.OnConstellationIdChanged += () => RaiseShared(OnConstellationIdChanged);
            _shared.OnPhaseChanged += () => RaiseShared(OnPhaseChanged);
            _shared.OnChanged += () => RaiseShared(OnChanged);
            _shared.OnAvailableChanged += () => RaiseShared(OnAvailableChanged);
        }

        public void SetOwn(string constellationId, ConstellationSearchPhase phase) {
            if (_isOwn && _ownId == constellationId && _ownPhase == phase)
                return;

            _isOwn = true;
            _ownId = constellationId;
            _ownPhase = phase;
            RaiseAll();
        }

        public void ClearOwn() {
            if (_isOwn == false)
                return;

            _isOwn = false;
            RaiseAll();
        }

        private void RaiseShared(Action changed) {
            if (_isOwn == false)
                changed?.Invoke();
        }

        private void RaiseAll() {
            OnAvailableChanged?.Invoke();
            OnConstellationIdChanged?.Invoke();
            OnPhaseChanged?.Invoke();
            OnChanged?.Invoke();
        }
    }
}
