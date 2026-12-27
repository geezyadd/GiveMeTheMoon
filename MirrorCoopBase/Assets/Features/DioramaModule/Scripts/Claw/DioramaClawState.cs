using UnityEngine;

namespace Features.DioramaModule.Claw {
    public enum DioramaClawPhase : byte { Free, Lowering, Gripping, Raising }

    // Where the claw is meant to be and what is in it, in the level's axes. Every peer moves its own copy there.
    public struct DioramaClawState {
        public const int EMPTY = -1;
        public const int RUNNER = -2;

        public DioramaClawPhase Phase;
        // Along the machine (x) and into its depth (y).
        public Vector2 Spot;
        // Of the grip: what is held stands or hangs there.
        public float Height;
        // A toy's index, or one of the two above.
        public int Load;
        public bool IsClosed;
        // On its way to a runner: the fingers stay near together, the pit is not wide.
        public bool IsNarrow;

        public bool HasToy => Load >= 0;
        public bool HasRunner => Load == RUNNER;
    }
}
