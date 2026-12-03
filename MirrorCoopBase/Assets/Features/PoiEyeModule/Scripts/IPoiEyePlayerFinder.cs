using UnityEngine;

namespace Features.PoiEyeModule {
    public interface IPoiEyePlayerFinder {
        // Every peer: the shown body of the player with this PlayerKey id (its follow target, about the chest).
        public bool TryFind(string playerId, out Transform followTarget);
    }
}
