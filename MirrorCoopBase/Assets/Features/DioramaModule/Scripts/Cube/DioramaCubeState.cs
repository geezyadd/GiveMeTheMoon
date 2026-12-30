using UnityEngine;

namespace Features.DioramaModule.Cube {
    // How the cube lies and at which side the raft stands once the last move is over. Every peer plays the move itself.
    public struct DioramaCubeState {
        public Quaternion Turn;
        public DioramaCubeSide Side;
        // Where the last roll put its rider down: who falls begins there again.
        public DioramaCubeSide LandingSide;

        // The raft is carried over the cube while the cube rolls under it.
        public DioramaCubeState Rolled() =>
            new() { Turn = Snap(Side.Roll() * Turn), Side = Side.Opposite(), LandingSide = Side.Opposite() };

        public DioramaCubeState Moved(DioramaCubeSide side) =>
            new() { Turn = Turn, Side = side, LandingSide = LandingSide };

        public bool HasTurnOf(DioramaCubeState other) =>
            Quaternion.Angle(Turn, other.Turn) < 1f;

        // Many rolls must not add up their errors: the axes lie exactly along the level's.
        private static Quaternion Snap(Quaternion turn) =>
            Quaternion.LookRotation(Round(turn * Vector3.forward), Round(turn * Vector3.up));

        private static Vector3 Round(Vector3 axis) =>
            new(Mathf.Round(axis.x), Mathf.Round(axis.y), Mathf.Round(axis.z));
    }
}
