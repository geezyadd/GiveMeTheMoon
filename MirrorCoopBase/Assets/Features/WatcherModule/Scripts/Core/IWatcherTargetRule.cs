using System.Collections.Generic;
using UnityEngine;

namespace Features.WatcherModule.Core {
    public interface IWatcherTargetRule {
        public int PickGnawSpot(Vector3 position, IReadOnlyList<WatcherGnawSpot> spots, IReadOnlyList<bool> isTaken);
        public bool CanSteal(in WatcherStealSituation situation);
    }
}
