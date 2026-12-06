using System;

namespace Features.ShipModule.Scripts {
    // The run's ship as this client sees it; bound on every client, the host included, while the director's client
    // is started.
    public sealed class ShipClientBindingModel : IShipClientBindingModel {
        public ShipBase Ship { get; private set; }

        public event Action OnChanged;

        public void Bind(ShipBase ship) {
            Ship = ship;
            OnChanged?.Invoke();
        }

        public void Clear() {
            Ship = null;
            OnChanged?.Invoke();
        }
    }
}
