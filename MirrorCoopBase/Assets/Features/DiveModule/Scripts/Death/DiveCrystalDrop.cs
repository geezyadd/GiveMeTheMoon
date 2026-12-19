using UnityEngine;

namespace Features.DiveModule.Death {
    // Crystals that hang in space: what a player left where they died, or what of a broken rock nobody had room for.
    public struct DiveCrystalDrop {
        public int Id;
        public Vector3 Point;
        // The broken rock's diameter, metres; 0 for a player.
        public float RockSize;
        // How long a crystal is, metres: a random length in this range; zero for a player, the view's own.
        public Vector2 Length;
        public int Count;
        public long Worth;

        // Crystals start this far from the point, metres: at the edge of the rock they came out of.
        public readonly float StartMeters => RockSize * 0.4f;
    }
}
