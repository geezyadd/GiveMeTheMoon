using System;

namespace Features.ShipModule.Scripts {
    public interface IShipClientBindingModel {
        public ShipBase Ship { get; }
        // Told when the ship is bound or cleared.
        public event Action OnChanged;
        public void Bind(ShipBase ship);
        public void Clear();
    }
}
