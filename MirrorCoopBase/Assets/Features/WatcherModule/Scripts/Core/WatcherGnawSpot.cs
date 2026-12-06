using UnityEngine;

namespace Features.WatcherModule.Core {
    // A place at the hull's rim a watcher gnaws (ship space) and the way it faces there (toward the hull).
    public readonly struct WatcherGnawSpot {
        public Vector3 Position { get; }
        public Vector3 Facing { get; }

        public WatcherGnawSpot(Vector3 position, Vector3 facing) {
            Position = position;
            Facing = facing;
        }
    }
}
