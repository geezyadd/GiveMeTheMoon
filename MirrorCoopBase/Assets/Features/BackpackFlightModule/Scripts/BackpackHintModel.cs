using System;
using Features.HintModule.Contracts;

namespace Features.BackpackFlightModule {
    // Tells the hints in the corner whether the local player can burst now.
    public sealed class BackpackHintModel {
        private static readonly HintType[] BURST = { HintType.BackpackBurst };

        private readonly FlightHintModel _hints;

        public BackpackHintModel(FlightHintModel hints) =>
            _hints = hints;

        public void Set(bool canBurst) =>
            _hints.SetHints(canBurst ? BURST : Array.Empty<HintType>());
    }
}
