using System;
using System.Collections.Generic;

namespace Features.HintModule.Contracts {
    // What the local player can do while flying in open space, whatever the crosshair is on: by themselves or, instead of
    // that, in a vehicle or, before both, while aiming an ability. Empty = none.
    public sealed class FlightHintModel {
        private IReadOnlyList<HintType> _own = Array.Empty<HintType>();
        private IReadOnlyList<HintType> _vehicle = Array.Empty<HintType>();
        private IReadOnlyList<HintType> _aiming = Array.Empty<HintType>();

        public IReadOnlyList<HintType> Hints => _aiming.Count > 0 ? _aiming : _vehicle.Count > 0 ? _vehicle : _own;

        public event Action OnHintsChanged;

        public void SetHints(IReadOnlyList<HintType> hints) {
            if (ReferenceEquals(_own, hints))
                return;

            _own = hints;
            OnHintsChanged?.Invoke();
        }

        public void SetAimingHints(IReadOnlyList<HintType> hints) {
            if (ReferenceEquals(_aiming, hints))
                return;

            _aiming = hints;
            OnHintsChanged?.Invoke();
        }

        public void SetVehicleHints(IReadOnlyList<HintType> hints) {
            if (ReferenceEquals(_vehicle, hints))
                return;

            _vehicle = hints;
            OnHintsChanged?.Invoke();
        }
    }
}
