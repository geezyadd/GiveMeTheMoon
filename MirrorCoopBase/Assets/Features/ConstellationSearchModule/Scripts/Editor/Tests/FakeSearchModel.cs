using System;
using Features.ConstellationSearchModule.Data;
using Features.ConstellationSearchModule.Data.Generated;

namespace Features.ConstellationSearchModule.Editor.Tests {
    public sealed class FakeSearchModel : IReadOnlyConstellationSearchModel {
        public string ConstellationId { get; private set; }
        public ConstellationSearchPhase Phase { get; private set; }
        public bool IsAvailable { get; private set; } = true;

        public event Action OnConstellationIdChanged;
        public event Action OnPhaseChanged;
        public event Action OnChanged;
        public event Action OnAvailableChanged;

        public void Set(string constellationId, ConstellationSearchPhase phase) {
            ConstellationId = constellationId;
            Phase = phase;
            OnConstellationIdChanged?.Invoke();
            OnPhaseChanged?.Invoke();
            OnChanged?.Invoke();
        }

        public void SetAvailable(bool isAvailable) {
            IsAvailable = isAvailable;
            OnAvailableChanged?.Invoke();
            OnChanged?.Invoke();
        }
    }
}
