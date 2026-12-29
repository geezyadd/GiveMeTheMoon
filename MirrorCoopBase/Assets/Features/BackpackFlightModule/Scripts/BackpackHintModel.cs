using System;
using Features.HintModule.Contracts;

namespace Features.BackpackFlightModule {
    // Tells the hints in the corner how the local player can move in open space now: the weak push of the move keys and,
    // with fuel in the jetpack, its burst.
    public sealed class BackpackHintModel {
        private static readonly HintType[] DRIFT = { HintType.DriftWithKeys };
        private static readonly HintType[] DRIFT_AND_BURST = { HintType.DriftWithKeys, HintType.BackpackBurst };

        private readonly FlightHintModel _hints;

        public BackpackHintModel(FlightHintModel hints) =>
            _hints = hints;

        public void Set(bool canDrift, bool canBurst) =>
            _hints.SetHints(canBurst ? DRIFT_AND_BURST : canDrift ? DRIFT : Array.Empty<HintType>());
    }
}
