using UnityEngine;

namespace Features.WatcherModule.Core {
    // The ship's solid part in ship space: the box around the hull volume, its top cut at the deck's surface (what
    // stands on the deck is flown over, see the over-top clearance).
    public readonly struct WatcherHullObstacle {
        public Vector3 Center { get; }
        public Vector3 HalfExtents { get; }

        public float Top => Center.y + HalfExtents.y;
        public float Bottom => Center.y - HalfExtents.y;

        public WatcherHullObstacle(Vector3 center, Vector3 halfExtents) {
            Center = center;
            HalfExtents = halfExtents;
        }

        // The hull's box (ship space) with its top lowered or raised to the deck's surface.
        public static WatcherHullObstacle FromHullBox(Vector3 boxCenter, Vector3 boxHalfExtents, float deckTop) {
            float bottom = boxCenter.y - boxHalfExtents.y;
            float top = Mathf.Max(deckTop, bottom);
            Vector3 center = new(boxCenter.x, (bottom + top) * 0.5f, boxCenter.z);
            Vector3 halfExtents = new(boxHalfExtents.x, (top - bottom) * 0.5f, boxHalfExtents.z);
            return new WatcherHullObstacle(center, halfExtents);
        }
    }
}
