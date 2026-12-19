using System;
using UnityEngine;

namespace Features.DiveTutorialModule.Gathering {
    // Local: what calls this peer's player to the platform the crew gathers on.
    public sealed class DiveGatheringMarkModel {
        // The place the marker points at, null while the player is not called.
        public Transform Target { get; private set; }
        // The player is still on the way there for the first time, on the air it left with.
        public bool IsFirstFlight { get; private set; }

        public event Action OnFirstFlightChanged;

        public void SetTarget(Transform target) =>
            Target = target;

        public void SetFirstFlight(bool isFirstFlight) {
            if (IsFirstFlight == isFirstFlight)
                return;

            IsFirstFlight = isFirstFlight;
            OnFirstFlightChanged?.Invoke();
        }
    }
}
