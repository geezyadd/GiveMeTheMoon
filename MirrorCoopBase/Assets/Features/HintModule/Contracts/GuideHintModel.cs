using System;
using System.Collections.Generic;

namespace Features.HintModule.Contracts {
    // Hints shown whatever the crosshair is on, above the others: the step of a tutorial. Empty = none.
    public sealed class GuideHintModel {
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
