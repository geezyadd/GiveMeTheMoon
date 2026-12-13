using Features.GrabModule.Scripts;
using Features.ShipModule.Scripts;
using Features.WatcherModule.Core;
using UnityEngine;

namespace Features.WatcherModule.Server {
    public interface IWatcherShipSenses {
        public bool IsCruising { get; }
        public bool TryGetShip(out ShipBase ship);
        public bool TryGetObstacle(out WatcherHullObstacle hull);
        public bool TryGetParcel(out Grabbable parcel, out Vector3 shipLocalPosition, out bool isOnBoard);
    }
}
