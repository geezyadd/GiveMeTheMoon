using System;

namespace Features.ContractModule.Data {
    // Local, every peer: a contract message the server told everyone (a hint found, the parcel point open), for the HUD
    // to show for a moment. Not kept: a peer that joins later does not get earlier messages.
    public sealed class ContractAnnouncementModel {
        public event Action<string> OnAnnounced;

        public void Announce(string message) =>
            OnAnnounced?.Invoke(message);
    }
}
