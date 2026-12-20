using System;
using System.Collections.Generic;

namespace Features.HintModule.Contracts {
    // What the local player can do while flying in open space, whatever the crosshair is on. Empty = none.
    public sealed class FlightHintModel {
        public IReadOnlyList<HintType> Hints { get; private set; } = Array.Empty<HintType>();

        public event Action OnHintsChanged;

        public void SetHints(IReadOnlyList<HintType> hints) {
            if (ReferenceEquals(Hints, hints))
                return;

            Hints = hints;
            OnHintsChanged?.Invoke();
        }
    }
}
