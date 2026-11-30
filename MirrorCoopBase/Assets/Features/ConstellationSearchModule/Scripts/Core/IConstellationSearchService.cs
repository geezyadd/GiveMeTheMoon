using System;

namespace Features.ConstellationSearchModule.Scripts.Core {
    // Server: one search for a constellation by the whole crew, started by anything (the lobby's training stand now, a
    // hint later). While it runs every player has the chart, and the first to line it up with the sky finds it.
    public interface IConstellationSearchService {
        // This peer is the server and the map has both the search's and the sky's bridge.
        public bool IsReady { get; }

        // The crew found this constellation; its lines are about to light up on every sky.
        public event Action<string> OnServerFound;

        // Everyone looks for this constellation from now on; a constellation shown on the sky fades out.
        public void ServerBegin(string constellationId);
        // A player lined its view up with this constellation; ignored unless it is the one sought now.
        public void ServerReportFound(string constellationId);
        // No search any more; the constellation on the sky fades out. Does nothing once the map's bridges are gone.
        public void ServerEnd();
    }
}
