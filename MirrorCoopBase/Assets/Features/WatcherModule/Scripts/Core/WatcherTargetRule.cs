using System.Collections.Generic;
using UnityEngine;

namespace Features.WatcherModule.Core {
    // What a watcher goes for. The parcel first: once the swarm has been around a little, one watcher at a time goes
    // for a parcel that lies free on the deck. Otherwise the nearest rim spot no other watcher gnaws (all taken: the
    // nearest one, they share it).
    public sealed class WatcherTargetRule : IWatcherTargetRule {
        public int PickGnawSpot(Vector3 position, IReadOnlyList<WatcherGnawSpot> spots, IReadOnlyList<bool> isTaken) {
            int nearestFree = -1;
            int nearestAny = -1;
            float nearestFreeDistance = float.MaxValue;
            float nearestAnyDistance = float.MaxValue;
            for (int i = 0; i < spots.Count; i++) {
                float distance = (spots[i].Position - position).sqrMagnitude;
                if (distance < nearestAnyDistance) {
                    nearestAnyDistance = distance;
                    nearestAny = i;
                }

                if (IsTaken(isTaken, i) || distance >= nearestFreeDistance)
                    continue;

                nearestFreeDistance = distance;
                nearestFree = i;
            }

            return nearestFree >= 0 ? nearestFree : nearestAny;
        }

        public bool CanSteal(in WatcherStealSituation situation) =>
            situation.IsParcelOnBoard
            && situation.IsParcelFree
            && situation.IsParcelOnDeck
            && situation.IsClaimedByOther == false
            && situation.SecondsSinceSwarm >= situation.StealDelaySeconds;

        private static bool IsTaken(IReadOnlyList<bool> isTaken, int index) =>
            index < isTaken.Count && isTaken[index];
    }
}
