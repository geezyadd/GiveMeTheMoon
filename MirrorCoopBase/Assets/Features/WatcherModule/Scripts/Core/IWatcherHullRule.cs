using System.Collections.Generic;
using UnityEngine;

namespace Features.WatcherModule.Core {
    public interface IWatcherHullRule {
        public void FillGnawSpots(in WatcherHullObstacle hull, float standOff, float heightAboveDeck, List<WatcherGnawSpot> spots);
        public bool IsOnDeck(Vector3 point, in WatcherHullObstacle hull, float maxHeightAboveDeck);
        public Vector3 EscapePoint(Vector3 position, in WatcherHullObstacle hull, float distance, float climb);
        public Vector3 ThrowVelocity(Vector3 limbVelocity, Vector3 position, in WatcherHullObstacle hull, float speed);
        public Vector3 SpawnPoint(int index, int count, in WatcherHullObstacle hull, float distance, float height, float arcDegrees);
    }
}
