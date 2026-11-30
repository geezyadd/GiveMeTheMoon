using System;

namespace Features.ConstellationSearchModule.Data {
    // Local: the constellation whose chart lies over this player's screen (null: none). Whoever wants a chart shown (a
    // running search, a hint in the hand, the debug window) writes it when its own wish changes; the last one wins.
    public sealed class ConstellationChartModel {
        public string ConstellationId { get; private set; }

        public event Action OnChanged;

        public void Set(string constellationId) {
            if (ConstellationId == constellationId)
                return;

            ConstellationId = constellationId;
            OnChanged?.Invoke();
        }
    }
}
