using System;

namespace Features.ConstellationSearchModule.Data {
    // Local: the local player lined its view up with the sought constellation; the search's bridge tells the server.
    public sealed class ConstellationSearchRequests {
        public event Action<string> OnFound;

        public void RequestFound(string constellationId) =>
            OnFound?.Invoke(constellationId);
    }
}
