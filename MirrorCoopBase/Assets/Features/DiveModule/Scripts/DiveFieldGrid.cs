using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule {
    // The rocks laid out so far by the cube of space they lie in, so only the near ones are asked about.
    public sealed class DiveFieldGrid {
        private const float CELL_METERS = 24f;

        private readonly Dictionary<Vector3Int, List<DiveAsteroidPlacement>> _cells = new();
        private float _largestSize;

        public void Add(DiveAsteroidPlacement rock) {
            Vector3Int cell = CellOf(rock.Position);
            if (_cells.TryGetValue(cell, out List<DiveAsteroidPlacement> rocks) == false)
                _cells[cell] = rocks = new List<DiveAsteroidPlacement>();
            rocks.Add(rock);
            _largestSize = Mathf.Max(_largestSize, rock.Size);
        }

        // Whether a rock here keeps the gap to every other one, edge to edge.
        public bool IsClear(Vector3 position, float size, float gap) {
            Vector3 reach = Vector3.one * ((size + _largestSize) * 0.5f + gap);
            Vector3Int from = CellOf(position - reach);
            Vector3Int to = CellOf(position + reach);
            for (int x = from.x; x <= to.x; x++)
                for (int y = from.y; y <= to.y; y++)
                    for (int z = from.z; z <= to.z; z++)
                        if (_cells.TryGetValue(new Vector3Int(x, y, z), out List<DiveAsteroidPlacement> rocks)
                            && IsClear(rocks, position, size, gap) == false)
                            return false;

            return true;
        }

        private static bool IsClear(List<DiveAsteroidPlacement> rocks, Vector3 position, float size, float gap) {
            foreach (DiveAsteroidPlacement other in rocks) {
                float leastDistance = (size + other.Size) * 0.5f + gap;
                if ((other.Position - position).sqrMagnitude < leastDistance * leastDistance)
                    return false;
            }

            return true;
        }

        private static Vector3Int CellOf(Vector3 position) =>
            Vector3Int.FloorToInt(position / CELL_METERS);
    }
}
