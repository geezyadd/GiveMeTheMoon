using UnityEngine;

namespace Features.WatcherModule.Server {
    public interface IWatcherBiteService {
        public void ServerBite(Vector3 hullPoint, long sourceId);
    }
}
