using UnityEngine;

namespace Features.PirateModule.Island {
    // One island of the pirates' patrol, on the server: its rocks' bounds (what a flight goes around and lands on) and
    // random spots on its top to walk to, found by rays down onto its own rocks, so an island needs no hand-placed points.
    public sealed class PiratePatrolIsland {
        // Spots are looked for this far inside the bounds' edge, as a share of the size, so a pirate does not walk to
        // the very rim.
        private const float EDGE_SHARE = 0.15f;
        private const float RAY_START_ABOVE = 5f;
        private const float MIN_FLOOR_NORMAL_Y = 0.7f;
        private const int SPOT_TRIES = 12;
        private const int MAX_RAY_HITS = 8;

        private static readonly RaycastHit[] _rayHits = new RaycastHit[MAX_RAY_HITS];

        private readonly Transform _root;

        public PiratePatrolIsland(Transform root) {
            _root = root;
            Bounds = RockBounds(root);
        }

        public string Name => _root != null ? _root.name : string.Empty;
        public Bounds Bounds { get; }

        // Whether the point is over this island (inside its bounds, flat), widened by the margin.
        public bool IsOver(Vector3 point, float margin) =>
            point.x >= Bounds.min.x - margin && point.x <= Bounds.max.x + margin
            && point.z >= Bounds.min.z - margin && point.z <= Bounds.max.z + margin;

        // Whether one of the island's rocks is right above the point (a ray up): the pirate is under the island.
        public bool HasRockAbove(Vector3 point) =>
            HitsOwnRock(point, Vector3.up, Bounds.max.y + RAY_START_ABOVE - point.y);

        // Whether one of the island's rocks is right below the point (a ray down): the pirate is over the island.
        public bool HasRockBelow(Vector3 point) =>
            HitsOwnRock(point, Vector3.down, point.y - Bounds.min.y + RAY_START_ABOVE);

        private bool HitsOwnRock(Vector3 from, Vector3 direction, float length) {
            if (length <= 0f)
                return false;

            int count = Physics.RaycastNonAlloc(from, direction, _rayHits, length, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
                if (_rayHits[i].collider.transform.IsChildOf(_root))
                    return true;

            return false;
        }

        // A random spot on the island's top: a ray down that lands on one of its rocks' upward faces.
        public bool TryPickSpot(System.Random random, out Vector3 spot) {
            Vector3 min = Bounds.min;
            Vector3 size = Bounds.size;
            for (int i = 0; i < SPOT_TRIES; i++) {
                float x = min.x + size.x * Mathf.Lerp(EDGE_SHARE, 1f - EDGE_SHARE, (float)random.NextDouble());
                float z = min.z + size.z * Mathf.Lerp(EDGE_SHARE, 1f - EDGE_SHARE, (float)random.NextDouble());
                Vector3 from = new(x, Bounds.max.y + RAY_START_ABOVE, z);
                float length = size.y + RAY_START_ABOVE * 2f;
                if (Physics.Raycast(from, Vector3.down, out RaycastHit hit, length, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                    && hit.normal.y >= MIN_FLOOR_NORMAL_Y && hit.collider.transform.IsChildOf(_root)) {
                    spot = hit.point;
                    return true;
                }
            }

            spot = default;
            return false;
        }

        // The world bounds of the island's solid colliders.
        public static Bounds RockBounds(Transform root) {
            Bounds bounds = new(root.position, Vector3.zero);
            bool hasAny = false;
            foreach (Collider rock in root.GetComponentsInChildren<Collider>()) {
                if (rock.isTrigger || rock.enabled == false)
                    continue;

                if (hasAny)
                    bounds.Encapsulate(rock.bounds);
                else
                    bounds = rock.bounds;
                hasAny = true;
            }

            return bounds;
        }
    }
}
