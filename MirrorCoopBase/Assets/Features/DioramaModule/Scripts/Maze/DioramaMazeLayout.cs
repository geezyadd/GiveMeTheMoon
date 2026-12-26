using System;
using System.Collections.Generic;
using UnityEngine;

namespace Features.DioramaModule.Maze {
    // Which walls of the square maze stand, the same on every peer for the same seed: every cell can be reached, the way to
    // the prize is long, and a few walls more are gone than that needs, so that keeping to one wall does not lead there.
    public sealed class DioramaMazeLayout {
        public const int SIZE = 15;
        // Walls inside the outer ones: first those east of a cell, then those north of one.
        public const int WALLS = 2 * SIZE * (SIZE - 1);
        public const float CELL_METERS = 3.2f;

        private const int EXTRA_GAPS = 8;
        private const int SHORTEST_WAY = 55;

        public static readonly Vector2Int START = Vector2Int.zero;
        public static readonly Vector2Int GOAL = new(SIZE - 1, SIZE - 1);

        private static readonly Vector2Int[] STEPS = { Vector2Int.right, Vector2Int.up, Vector2Int.left, Vector2Int.down };

        private readonly bool[] _isGone = new bool[WALLS];

        private DioramaMazeLayout(System.Random random) {
            Carve(random);
            for (int left = EXTRA_GAPS; left > 0;) {
                int wall = random.Next(WALLS);
                if (_isGone[wall])
                    continue;

                _isGone[wall] = true;
                left--;
            }
        }

        public static DioramaMazeLayout Create(int seed) {
            var random = new System.Random(seed);
            DioramaMazeLayout layout;
            do
                layout = new DioramaMazeLayout(random);
            while (layout.FindWay(START, GOAL).Count < SHORTEST_WAY);

            return layout;
        }

        // On the floor, in the level's axes; between two cells too.
        public static Vector3 GetSpot(Vector2 cell) =>
            new((cell.x - (SIZE - 1) * 0.5f) * CELL_METERS, 0f, (cell.y - (SIZE - 1) * 0.5f) * CELL_METERS);

        // The cell a wall belongs to and the one behind it.
        public static (Vector2Int cell, Vector2Int next) GetCells(int wall) {
            bool isEast = wall < WALLS / 2;
            int index = isEast ? wall : wall - WALLS / 2;
            var cell = isEast
                ? new Vector2Int(index % (SIZE - 1), index / (SIZE - 1))
                : new Vector2Int(index % SIZE, index / SIZE);
            return (cell, cell + (isEast ? Vector2Int.right : Vector2Int.up));
        }

        public bool IsStanding(int wall) =>
            _isGone[wall] == false;

        public IEnumerable<Vector2Int> GetOpen(Vector2Int cell) {
            foreach (Vector2Int step in STEPS)
                if (IsInside(cell + step) && _isGone[GetWall(cell, cell + step)])
                    yield return cell + step;
        }

        // The shortest, both ends included.
        public List<Vector2Int> FindWay(Vector2Int from, Vector2Int to) {
            var cameFrom = new Dictionary<Vector2Int, Vector2Int> { [to] = to };
            var queue = new Queue<Vector2Int>();
            queue.Enqueue(to);
            while (queue.Count > 0) {
                Vector2Int cell = queue.Dequeue();
                foreach (Vector2Int next in GetOpen(cell))
                    if (cameFrom.TryAdd(next, cell))
                        queue.Enqueue(next);
            }

            var way = new List<Vector2Int> { from };
            while (way[^1] != to)
                way.Add(cameFrom[way[^1]]);
            return way;
        }

        private void Carve(System.Random random) {
            var seen = new HashSet<Vector2Int> { START };
            var trail = new Stack<Vector2Int>();
            var fresh = new List<Vector2Int>();
            trail.Push(START);
            while (trail.Count > 0) {
                Vector2Int cell = trail.Peek();
                fresh.Clear();
                foreach (Vector2Int step in STEPS)
                    if (IsInside(cell + step) && seen.Contains(cell + step) == false)
                        fresh.Add(cell + step);

                if (fresh.Count == 0) {
                    trail.Pop();
                    continue;
                }

                Vector2Int next = fresh[random.Next(fresh.Count)];
                _isGone[GetWall(cell, next)] = true;
                seen.Add(next);
                trail.Push(next);
            }
        }

        private static int GetWall(Vector2Int a, Vector2Int b) {
            Vector2Int cell = Vector2Int.Min(a, b);
            return a.y == b.y ? cell.y * (SIZE - 1) + cell.x : WALLS / 2 + cell.y * SIZE + cell.x;
        }

        private static bool IsInside(Vector2Int cell) =>
            cell.x >= 0 && cell.y >= 0 && cell.x < SIZE && cell.y < SIZE;
    }
}
