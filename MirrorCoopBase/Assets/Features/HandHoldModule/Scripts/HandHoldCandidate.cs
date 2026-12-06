using UnityEngine;

namespace Features.HandHoldModule {
    // One player as the server's pairing sees it. CanHold: wants to grip, alive and not seated. PartnerId 0: unpaired.
    public readonly struct HandHoldCandidate {
        public readonly uint Id;
        public readonly Vector3 Position;
        public readonly bool CanHold;
        public readonly uint PartnerId;

        public HandHoldCandidate(uint id, Vector3 position, bool canHold, uint partnerId) {
            Id = id;
            Position = position;
            CanHold = canHold;
            PartnerId = partnerId;
        }

        public bool IsPaired =>
            PartnerId != HandHoldPairing.NO_PARTNER;
    }
}
