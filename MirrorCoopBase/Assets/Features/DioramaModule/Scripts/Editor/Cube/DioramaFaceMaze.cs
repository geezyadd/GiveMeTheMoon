using System.Collections.Generic;
using UnityEngine;

namespace Features.DioramaModule.Editor.Cube {
    // One face: three by three cells, each free or taken by a rock. The middle cell of each side is a gate to the edge,
    // when it is free.
    public sealed class DioramaFaceMaze {
        public const int SIZE = 3;
        public const int MIDDLE = SIZE / 2;

        private static readonly Vector2Int[] STEPS = { Vector2Int.right, Vector2Int.up, Vector2Int.left, Vector2Int.down };

        private readonly bool[,] _isFree = new bool[SIZE, SIZE];

        public DioramaFaceMaze(int rocks, System.Random random) {
            var cells = new List<Vector2Int>();
            for (int y = 0; y < SIZE; y++)
                for (int x = 0; x < SIZE; x++) {
                    _isFree[x, y] = true;
                    cells.Add(new Vector2Int(x, y));
                }

            for (int i = 0; i < rocks; i++) {
                int taken = random.Next(cells.Count);
                _isFree[cells[taken].x, cells[taken].y] = false;
                cells.RemoveAt(taken);
            }
        }

        public bool IsFree(Vector2Int cell) =>
            cell.x >= 0 && cell.y >= 0 && cell.x < SIZE && cell.y < SIZE && _isFree[cell.x, cell.y];

        // In the sides' order: east, north, west, south.
        public static Vector2Int GetGate(int side) =>
            new Vector2Int(MIDDLE, MIDDLE) + STEPS[side] * MIDDLE;

        // How many steps from the gate, for every cell that can be walked to from it. Nothing when a rock is on the gate.
        public Dictionary<Vector2Int, int> Walk(int side) {
            Vector2Int gate = GetGate(side);
            var steps = new Dictionary<Vector2Int, int>();
            if (IsFree(gate) == false)
                return steps;

            steps[gate] = 0;
            var queue = new Queue<Vector2Int>();
            queue.Enqueue(gate);
            while (queue.Count > 0) {
                Vector2Int cell = queue.Dequeue();
                foreach (Vector2Int step in STEPS) {
                    Vector2Int next = cell + step;
                    if (IsFree(next) == false || steps.ContainsKey(next))
                        continue;

                    steps[next] = steps[cell] + 1;
                    queue.Enqueue(next);
                }
            }

            return steps;
        }
    }
}
