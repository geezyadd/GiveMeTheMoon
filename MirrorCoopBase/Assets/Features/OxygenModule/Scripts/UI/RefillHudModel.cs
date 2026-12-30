using System;

namespace Features.OxygenModule.Scripts.UI {
    // The local player's refills near the shop, so that the air and the jetpack's fuel leave the HUD together: a full
    // one stays on it while the other still fills.
    public sealed class RefillHudModel {
        public event Action OnChanged;

        public bool IsAirRefilling { get; private set; }
        public bool IsFuelRefilling { get; private set; }

        public void SetAirRefilling(bool isRefilling) {
            if (IsAirRefilling == isRefilling)
                return;

            IsAirRefilling = isRefilling;
            OnChanged?.Invoke();
        }

        public void SetFuelRefilling(bool isRefilling) {
            if (IsFuelRefilling == isRefilling)
                return;

            IsFuelRefilling = isRefilling;
            OnChanged?.Invoke();
        }
    }
}
