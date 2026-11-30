using System;
using Features.TelescopeModule.Network;

namespace Features.TelescopeModule.Models {
    // Local: the telescope the local player looks through now (null: none).
    public sealed class LocalTelescopeModel {
        public Telescope Current { get; private set; }

        public event Action OnChanged;

        public void Take(Telescope telescope) {
            if (ReferenceEquals(Current, telescope))
                return;

            Current = telescope;
            OnChanged?.Invoke();
        }

        // Another telescope taken in the meantime stays.
        public void Leave(Telescope telescope) {
            if (ReferenceEquals(Current, telescope) == false || ReferenceEquals(telescope, null))
                return;

            Current = null;
            OnChanged?.Invoke();
        }
    }
}
