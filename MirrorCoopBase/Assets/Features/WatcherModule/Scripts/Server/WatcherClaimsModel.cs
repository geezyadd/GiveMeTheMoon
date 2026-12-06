using System.Collections.Generic;

namespace Features.WatcherModule.Server {
    // Server: which rim spot each watcher gnaws or flies to, and which one goes for the parcel, so the swarm spreads
    // over the hull and only one of them steals. A watcher is known by its net id.
    public sealed class WatcherClaimsModel {
        private const uint NOBODY = 0;

        private readonly Dictionary<uint, int> _spots = new();
        private uint _parcelThief;

        public void ClaimSpot(uint watcher, int spot) =>
            _spots[watcher] = spot;

        public void ReleaseSpot(uint watcher) =>
            _spots.Remove(watcher);

        // isTaken[i]: another watcher holds spot i.
        public void FillTakenByOthers(uint watcher, int spotCount, List<bool> isTaken) {
            isTaken.Clear();
            for (int i = 0; i < spotCount; i++)
                isTaken.Add(false);

            foreach (KeyValuePair<uint, int> claim in _spots) {
                if (claim.Key != watcher && claim.Value >= 0 && claim.Value < spotCount)
                    isTaken[claim.Value] = true;
            }
        }

        public bool IsParcelClaimedByOther(uint watcher) =>
            _parcelThief != NOBODY && _parcelThief != watcher;

        public void ClaimParcel(uint watcher) {
            if (_parcelThief == NOBODY)
                _parcelThief = watcher;
        }

        public void ReleaseParcel(uint watcher) {
            if (_parcelThief == watcher)
                _parcelThief = NOBODY;
        }

        public void ReleaseAll(uint watcher) {
            ReleaseSpot(watcher);
            ReleaseParcel(watcher);
        }
    }
}
