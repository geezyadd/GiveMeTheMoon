using System;
using Features.ShipModule.Scripts;
using Features.ShipModule.Scripts.Generated;
using UnityEngine;

namespace Features.ContractModule.Editor.Tests {
    // The synced run as a test drives it: a phase and a loop, changed together like one atomic state.
    public sealed class FakeShipRunModel : IReadOnlyShipRunModel {
        public ShipRunPhase Phase { get; private set; }
        public int LoopIndex { get; private set; }
        public bool IsAvailable => true;
        public double CruiseEndNetworkTime => 0d;
        public bool LaunchLocked => false;
        public ShipRunAbortReason LastAbortReason => ShipRunAbortReason.None;
        public float TransitWorkRemaining => 0f;
        public float TransitSpeed => 0f;
        public float TransitAlignment => 0f;
        public Vector3 TransitDestination => Vector3.zero;
        public float TransitSecondsRemaining => 0f;

        public event Action OnChanged;
        public event Action OnPhaseChanged;
        public event Action OnLoopIndexChanged { add { } remove { } }
        public event Action OnCruiseEndNetworkTimeChanged { add { } remove { } }
        public event Action OnLaunchLockedChanged { add { } remove { } }
        public event Action OnLastAbortReasonChanged { add { } remove { } }
        public event Action OnTransitWorkRemainingChanged { add { } remove { } }
        public event Action OnTransitSpeedChanged { add { } remove { } }
        public event Action OnTransitAlignmentChanged { add { } remove { } }
        public event Action OnTransitDestinationChanged { add { } remove { } }
        public event Action OnTransitSecondsRemainingChanged { add { } remove { } }
        public event Action OnAvailableChanged { add { } remove { } }

        public void Set(ShipRunPhase phase, int loopIndex) {
            Phase = phase;
            LoopIndex = loopIndex;
            OnPhaseChanged?.Invoke();
            OnChanged?.Invoke();
        }
    }
}
