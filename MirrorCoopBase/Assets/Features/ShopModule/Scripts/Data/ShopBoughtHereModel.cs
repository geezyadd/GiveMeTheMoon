using System;
using System.Collections.Generic;

namespace Features.ShopModule.Scripts.Data {
    // This peer's copy of the modules bought at the current station (the crew wallet syncs them), so the shop window
    // shows the same sale price the server pays.
    public sealed class ShopBoughtHereModel {
        private readonly List<string> _moduleIds = new List<string>();

        public int StationIndex { get; private set; } = -1;

        public event Action OnChanged;

        public bool IsBoughtHere(string moduleId, int stationIndex) =>
            stationIndex == StationIndex && _moduleIds.Contains(moduleId);

        public void Set(int stationIndex, IEnumerable<string> moduleIds) {
            StationIndex = stationIndex;
            _moduleIds.Clear();
            _moduleIds.AddRange(moduleIds);
            OnChanged?.Invoke();
        }
    }
}
