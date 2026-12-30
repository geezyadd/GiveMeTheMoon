using System;
using System.Collections.Generic;

namespace Features.HintModule.Contracts {
    // Hints that depend on live state: the module that owns the state picks them for an object it knows.
    // OnStateChanged asks the shown hints to refresh.
    public interface IHintStateProvider {
        public event Action OnStateChanged;

        // True = the added hints are shown instead of the object's own ones.
        public bool TrySelect(InteractionHint hint, List<HintType> selected);
    }
}
