using System.Collections.Generic;
using Features.PirateModule.Body;
using UnityEngine;

namespace Features.PirateModule.Brain {
    // What one pirate's brain works with: its body (controls, position, look), its drift and the walk points of its
    // island. Made by the tree runner on the server and handed to the tree's constructor.
    public sealed class PirateBrainBody {
        private readonly Vector3[] _walkPoints;

        public PirateBrainBody(PirateBodyDriver driver, PirateDrift drift, PirateHealth health, IReadOnlyList<Vector3> walkPoints,
            Bounds islandBounds) {
            Health = health;
            IslandBounds = islandBounds;
            Driver = driver;
            Drift = drift;
            _walkPoints = new Vector3[walkPoints.Count];
            for (int i = 0; i < walkPoints.Count; i++)
                _walkPoints[i] = walkPoints[i];
        }

        public PirateBodyDriver Driver { get; }
        public PirateDrift Drift { get; }
        public PirateHealth Health { get; }
        public IReadOnlyList<Vector3> WalkPoints => _walkPoints;
        // The island's rocks, world bounds: what the way back goes around.
        public Bounds IslandBounds { get; }
        public PirateMovementControls Controls => Driver.Controls;
        public Vector3 Position => Driver.Position;

        // The walk point the pirate stands at or last reached (-1 before the first).
        public int CurrentPoint { get; set; } = -1;
    }
}
