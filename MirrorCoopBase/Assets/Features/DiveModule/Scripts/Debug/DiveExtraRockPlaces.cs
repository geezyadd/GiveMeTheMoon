#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule.Debugging {
    // Debug only: free places between rocks. It keeps the rocks in cells as wide as the widest pair of them needs, so a
    // place is only compared with the rocks around it.
    public sealed class DiveExtraRockPlaces {
        private readonly Dictionary<Vector3Int, List<Vector4>> _cells = new();
        private readonly float _cellSize;
        private readonly float _gap;

        public DiveExtraRockPlaces(float widestRock, float gap) {
            _cellSize = widestRock + gap;
            _gap = gap;
        }

        public void Take(Vector3 position, float size) {
            Vector3Int cell = CellOf(position);
            if (_cells.TryGetValue(cell, out List<Vector4> rocks) == false)
                _cells[cell] = rocks = new List<Vector4>();

            rocks.Add(new Vector4(position.x, position.y, position.z, size));
        }

        public bool IsFree(Vector3 position, float size) {
            Vector3Int cell = CellOf(position);
            for (int x = -1; x <= 1; x++)
                for (int y = -1; y <= 1; y++)
                    for (int z = -1; z <= 1; z++)
                        if (_cells.TryGetValue(cell + new Vector3Int(x, y, z), out List<Vector4> rocks)
                            && IsOff(rocks, position, size) == false)
                            return false;

            return true;
        }

        private bool IsOff(List<Vector4> rocks, Vector3 position, float size) {
            foreach (Vector4 rock in rocks) {
                float least = (rock.w + size) * 0.5f + _gap;
                if (((Vector3)rock - position).sqrMagnitude < least * least)
                    return false;
            }

            return true;
        }

        private Vector3Int CellOf(Vector3 position) =>
            Vector3Int.FloorToInt(position / _cellSize);
    }
}
#endif
