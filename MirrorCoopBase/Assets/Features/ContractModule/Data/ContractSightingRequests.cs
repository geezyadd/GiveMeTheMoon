using System;

namespace Features.ContractModule.Data {
    // Local: the local player looked at the named constellation long enough; its player's network side sends it to the
    // server.
    public sealed class ContractSightingRequests {
        public event Action<string> OnSighted;

        public void RequestSighted(string constellationId) =>
            OnSighted?.Invoke(constellationId);
    }
}
