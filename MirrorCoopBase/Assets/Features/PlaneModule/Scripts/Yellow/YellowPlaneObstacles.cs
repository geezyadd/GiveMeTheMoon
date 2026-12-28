using System.Collections.Generic;
using Features.DiveModule.FarRocks;
using UnityEngine;

namespace Features.PlaneModule.Yellow {
    // What stands in the plane's way on the server: what has a collider, and the far rocks, which are only data there.
    public sealed class YellowPlaneObstacles {
        private const float CellSize = 24f;

        private readonly Dictionary<Vector3Int, List<Vector4>> _farRocks = new();
        private readonly LayerMask _solid;
        private readonly float _widest;
        private readonly Transform _plane;
        private readonly Collider[] _touched = new Collider[32];

        // Asked for no more than the widest room. The plane itself, circling while its way is looked for, is not in its own way.
        public YellowPlaneObstacles(DiveFarRockModel farRocks, LayerMask solid, float widest, Transform plane) {
            _plane = plane;
            _solid = solid;
            _widest = widest;
            for (int slot = 0; slot < farRocks.SlotCount; slot++)
                if (farRocks.TryGet(slot, out DiveFarRock rock))
                    Add(rock.Position, rock.Size * 0.5f);
        }

        public bool IsBlocked(Vector3 point, float room) {
            if (_farRocks.TryGetValue(CellOf(point), out List<Vector4> rocks))
                foreach (Vector4 rock in rocks) {
                    float near = rock.w + room;
                    if (((Vector3)rock - point).sqrMagnitude < near * near)
                        return true;
                }

            int count = Physics.OverlapSphereNonAlloc(point, room, _touched, _solid, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
                if (_touched[i].transform.IsChildOf(_plane) == false)
                    return true;

            return false;
        }

        // Into every cell it can block a point of.
        private void Add(Vector3 center, float radius) {
            Vector3 reach = Vector3.one * (radius + _widest);
            Vector3Int from = CellOf(center - reach);
            Vector3Int to = CellOf(center + reach);
            Vector4 rock = center;
            rock.w = radius;
            for (int x = from.x; x <= to.x; x++)
                for (int y = from.y; y <= to.y; y++)
                    for (int z = from.z; z <= to.z; z++) {
                        Vector3Int cell = new(x, y, z);
                        if (_farRocks.TryGetValue(cell, out List<Vector4> rocks) == false)
                            _farRocks.Add(cell, rocks = new List<Vector4>());
                        rocks.Add(rock);
                    }
        }

        private static Vector3Int CellOf(Vector3 point) =>
            Vector3Int.FloorToInt(point / CellSize);
    }
}
