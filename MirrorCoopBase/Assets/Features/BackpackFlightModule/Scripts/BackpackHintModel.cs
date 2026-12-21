using System;
using Features.HintModule.Contracts;

namespace Features.BackpackFlightModule {
    // Tells the hints in the corner how the local player can move in open space now: the weak push of the move keys, or
    // hauling what the taut rope holds, and, with a backpack, its burst.
    public sealed class BackpackHintModel {
        private static readonly HintType[] DRIFT = { HintType.DriftWithKeys };
        private static readonly HintType[] DRIFT_AND_BURST = { HintType.DriftWithKeys, HintType.BackpackBurst };

        private static readonly HintType[] HAUL = { HintType.HaulLoad };
        private static readonly HintType[] HAUL_AND_BURST = { HintType.HaulLoad, HintType.BackpackBurst };

        private readonly FlightHintModel _hints;

        public BackpackHintModel(FlightHintModel hints) =>
            _hints = hints;

        public void Set(bool canDrift, bool canHaul, bool canBurst) {
            if (canHaul)
                _hints.SetHints(canBurst ? HAUL_AND_BURST : HAUL);
            else
                SetDrift(canDrift, canBurst);
        }

        private void SetDrift(bool canDrift, bool canBurst) =>
            _hints.SetHints(canBurst ? DRIFT_AND_BURST : canDrift ? DRIFT : Array.Empty<HintType>());
    }
}
