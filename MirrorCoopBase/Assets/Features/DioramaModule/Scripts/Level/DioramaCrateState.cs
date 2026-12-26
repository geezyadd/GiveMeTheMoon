using UnityEngine;

namespace Features.DioramaModule.Level {
    // Where the crate is meant to be, in the level's axes. Every peer moves its own copy there.
    public struct DioramaCrateState {
        // Along the level (x) and across it (y).
        public Vector2 Spot;
        public bool IsHeld;
    }
}
