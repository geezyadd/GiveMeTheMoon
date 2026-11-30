using System;

namespace Features.ConstellationSearchModule.Data {
    // Local: whether the local player observes the sky (looks through a telescope). Only then a search shows them its
    // chart and they can find its constellation. Set by whatever they observe with.
    public sealed class ConstellationObservationModel {
        public bool IsObserving { get; private set; }

        public event Action OnChanged;

        public void SetObserving(bool isObserving) {
            if (IsObserving == isObserving)
                return;

            IsObserving = isObserving;
            OnChanged?.Invoke();
        }
    }
}
