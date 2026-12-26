using UnityEngine;

namespace Features.DioramaModule.Cube {
    // The four sides of the level the raft can stand at; they do not turn with the cube.
    public enum DioramaCubeSide : byte { East, North, West, South }

    public static class DioramaCubeSides {
        public const int COUNT = 4;

        public static Vector3 Out(this DioramaCubeSide side) =>
            side switch {
                DioramaCubeSide.East => Vector3.right,
                DioramaCubeSide.North => Vector3.forward,
                DioramaCubeSide.West => Vector3.left,
                _ => Vector3.back
            };

        public static DioramaCubeSide Opposite(this DioramaCubeSide side) =>
            (DioramaCubeSide)(((int)side + 2) % COUNT);

        // Turns the cube so that the face on that side comes up.
        public static Quaternion Roll(this DioramaCubeSide side, float degrees = 90f) =>
            Quaternion.AngleAxis(degrees, Vector3.Cross(side.Out(), Vector3.up));
    }
}
