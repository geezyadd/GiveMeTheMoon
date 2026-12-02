using System;

namespace Features.ShipModule.Scripts {
    // A seat station that hides its seat's sit-down and stand-up on the user's own peer: it covers the screen and sends
    // the request in the dark, so the jump to the seat and any view change happen unseen.
    public interface ISeatStationCoveredUse {
        void OwnerUseCovered(Action send);
    }
}
