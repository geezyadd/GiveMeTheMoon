using System.Collections.Generic;
using Features.DioramaModule.Cube;
using UnityEngine;

namespace Features.DioramaModule.Editor.Cube {
    // Six small mazes on a cube. The runner starts at a side of the upper face; a roll takes them over an edge, from a gate
    // of one face to the gate of the next one. The prize is on a face and in a part of it that takes several rolls to get
    // to.
    public sealed class DioramaCubeMaze {
        public const int FACES = 6;
        public const int UPPER_FACE = 0;
        public const DioramaCubeSide START_SIDE = DioramaCubeSide.West;

        private static readonly Quaternion[] FACE_TURNS = {
            Quaternion.identity, Quaternion.Euler(0f, 0f, -90f), Quaternion.Euler(90f, 0f, 0f),
            Quaternion.Euler(0f, 0f, 90f), Quaternion.Euler(-90f, 0f, 0f), Quaternion.Euler(180f, 0f, 0f)
        };

        public readonly DioramaFaceMaze[] Faces;
        public readonly int GoalFace;
        public readonly Vector2Int GoalCell;
        public readonly int Rolls;

        private DioramaCubeMaze(DioramaFaceMaze[] faces, int goalFace, Vector2Int goalCell, int rolls) {
            Faces = faces;
            GoalFace = goalFace;
            GoalCell = goalCell;
            Rolls = rolls;
        }

        // The same seed gives the same cube.
        public static DioramaCubeMaze Create(int seed, int rolls) {
            var random = new System.Random(seed);
            while (true) {
                DioramaFaceMaze[] faces = CreateFaces(random);
                Dictionary<(int, int), int> reached = FindRolls(faces);
                foreach (((int face, int side), int count) in reached)
                    if (count == rolls && faces[face].Walk(side).Count > 1 && IsOnlyWayIn(reached, faces, face, side, rolls))
                        return new DioramaCubeMaze(faces, face, FindFarthest(faces[face], side), rolls);
            }
        }

        // Its up is the face's normal.
        public static Quaternion GetFaceTurn(int face) =>
            FACE_TURNS[face];

        // How many rolls to stand at each gate that can be got to, by the face and the side.
        public static Dictionary<(int, int), int> FindRolls(DioramaFaceMaze[] faces) {
            var start = (UPPER_FACE, (int)START_SIDE);
            var rolls = new Dictionary<(int, int), int> { [start] = 0 };
            var queue = new Queue<(int, int)>();
            queue.Enqueue(start);
            while (queue.Count > 0) {
                (int face, int side) = queue.Dequeue();
                Dictionary<Vector2Int, int> walk = faces[face].Walk(side);
                for (int exit = 0; exit < DioramaCubeSides.COUNT; exit++) {
                    if (walk.ContainsKey(DioramaFaceMaze.GetGate(exit)) == false)
                        continue;

                    (int, int) next = GetAcross(face, exit);
                    if (rolls.ContainsKey(next))
                        continue;

                    rolls[next] = rolls[(face, side)] + 1;
                    queue.Enqueue(next);
                }
            }

            return rolls;
        }

        // The gate at the other side of the cube's edge.
        public static (int face, int side) GetAcross(int face, int side) {
            Vector3 up = FACE_TURNS[face] * Vector3.up;
            Vector3 away = FACE_TURNS[face] * ((DioramaCubeSide)side).Out();
            int next = FindDirection(FACES, i => FACE_TURNS[i] * Vector3.up, away);
            int nextSide = FindDirection(DioramaCubeSides.COUNT, i => FACE_TURNS[next] * ((DioramaCubeSide)i).Out(), up);
            return (next, nextSide);
        }

        private static int FindDirection(int count, System.Func<int, Vector3> get, Vector3 direction) {
            for (int i = 0; i < count; i++)
                if (Vector3.Dot(get(i), direction) > 0.9f)
                    return i;

            throw new System.InvalidOperationException($"No {direction} among {count}.");
        }

        private static DioramaFaceMaze[] CreateFaces(System.Random random) {
            const int fewestRocks = 3;
            const int mostRocks = 4;
            var faces = new DioramaFaceMaze[FACES];
            for (int face = 0; face < FACES; face++)
                faces[face] = new DioramaFaceMaze(random.Next(fewestRocks, mostRocks + 1), random);

            return faces;
        }

        // No other gate leads to the same corridors sooner.
        private static bool IsOnlyWayIn(Dictionary<(int, int), int> reached, DioramaFaceMaze[] faces, int face, int side,
                                        int rolls) {
            Dictionary<Vector2Int, int> walk = faces[face].Walk(side);
            for (int other = 0; other < DioramaCubeSides.COUNT; other++)
                if (walk.ContainsKey(DioramaFaceMaze.GetGate(other)) && reached.TryGetValue((face, other), out int count)
                    && count < rolls)
                    return false;

            return true;
        }

        private static Vector2Int FindFarthest(DioramaFaceMaze face, int side) {
            Vector2Int farthest = DioramaFaceMaze.GetGate(side);
            int most = 0;
            foreach ((Vector2Int cell, int steps) in face.Walk(side)) {
                if (steps <= most)
                    continue;

                most = steps;
                farthest = cell;
            }

            return farthest;
        }
    }
}
