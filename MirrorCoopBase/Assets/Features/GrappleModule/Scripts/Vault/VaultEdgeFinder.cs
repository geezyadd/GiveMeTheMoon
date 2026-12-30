using System.Collections.Generic;
using Features.CharacterMovableModule.Scripts.Landing;
using UnityEngine;

namespace Features.GrappleModule {
    // Looks round a platform for the edge a player under it gets over soonest: every direction's outermost floor, those
    // with something standing right behind the edge (the shop) left out, and the way to it from where the player is.
    public sealed class VaultEdgeFinder {
        private const int Directions = 24;
        private const float SearchStep = 1f;
        private const int RefineSteps = 3;
        // How far over the floors the search starts: over whatever stands on them.
        private const float SearchHeight = 12f;
        private const float MaxFloorStep = 1f;
        private const float BodyRadius = 0.7f;
        // The way round to an edge that is not free costs this much more, metres.
        private const float BlockedCost = 40f;
        // A free floor behind the edge up to this length is better, each metre short of it costs this many metres of way.
        private const float WantedRun = 9f;
        private const float MinRun = 3f;
        private const float ShortRunCost = 3f;

        private readonly GrappleConfiguration _configuration;
        private readonly FloorLandingConfiguration _landing;

        public VaultEdgeFinder(GrappleConfiguration configuration, FloorLandingConfiguration landing) {
            _configuration = configuration;
            _landing = landing;
        }

        // The corners of the way from the position over the best edge onto the floor, and which of them is the crest.
        public bool TryFindWay(Bounds floors, Vector3 position, List<Vector3> corners, out int crestCorner,
            out VaultEdge edge) {
            edge = default;
            float bestCost = float.PositiveInfinity;
            bool isBestStraight = false;
            for (int i = 0; i < Directions; i++) {
                Vector3 outward = Quaternion.AngleAxis(360f * i / Directions, Vector3.up) * Vector3.forward;
                if (TryFindEdge(floors, outward, out VaultEdge candidate) == false
                    || TryMeasureRun(candidate, out float run) == false)
                    continue;

                Vector3 outside = Outside(candidate, position);
                bool isStraight = IsFree(position, outside);
                float cost = (WantedRun - run) * ShortRunCost
                             + (isStraight ? Vector3.Distance(position, outside) : WayRound(position, outside));
                if (cost >= bestCost)
                    continue;

                bestCost = cost;
                edge = candidate;
                isBestStraight = isStraight;
            }

            corners.Clear();
            crestCorner = 0;
            if (float.IsPositiveInfinity(bestCost))
                return false;

            Vector3 way = Outside(edge, position);
            corners.Add(position);
            if (isBestStraight == false)
                corners.Add(Beside(position, way));
            corners.Add(way);
            crestCorner = corners.Count;
            corners.Add(Crest(edge));
            corners.Add(edge.At(_configuration.VaultLandingInset, _landing.StandHeight));
            return true;
        }

        // Outside the edge at the floor's height, or at the player's own when they are higher: no dip on the way.
        private Vector3 Outside(VaultEdge edge, Vector3 position) =>
            edge.At(-_configuration.VaultEdgeClearance, Mathf.Clamp(position.y - edge.FloorHeight, 0f,
                _landing.StandHeight + _configuration.VaultCrestHeight));

        private Vector3 Crest(VaultEdge edge) =>
            edge.At(0f, _landing.StandHeight + _configuration.VaultCrestHeight);

        // Straight out from under the platform first, then up.
        private static Vector3 Beside(Vector3 position, Vector3 outside) =>
            new(outside.x, position.y, outside.z);

        private float WayRound(Vector3 position, Vector3 outside) {
            Vector3 beside = Beside(position, outside);
            return Vector3.Distance(position, beside) + Vector3.Distance(beside, outside)
                   + (IsFree(position, beside) ? 0f : BlockedCost);
        }

        private bool TryFindEdge(Bounds floors, Vector3 outward, out VaultEdge edge) {
            edge = default;
            float reach = new Vector2(floors.extents.x, floors.extents.z).magnitude;
            for (float distance = reach; distance > _configuration.VaultLandingInset; distance -= SearchStep) {
                if (TryFindFloor(floors, floors.center + outward * distance, out _) == false)
                    continue;

                Vector3 point = Refine(floors, outward, distance);
                Vector3 landing = point - outward * _configuration.VaultLandingInset;
                if (TryFindFloor(floors, landing, out Vector3 floor) == false
                    || TryFindFloor(floors, point, out Vector3 rim) == false)
                    return false;

                // A rock hanging low outside is not the edge yet.
                if (floor.y - rim.y > MaxFloorStep)
                    continue;

                edge = new VaultEdge(point, -outward, Mathf.Max(floor.y, rim.y));
                return true;
            }

            return false;
        }

        private Vector3 Refine(Bounds floors, Vector3 outward, float distance) {
            float inside = distance;
            float outside = distance + SearchStep;
            for (int i = 0; i < RefineSteps; i++) {
                float middle = (inside + outside) * 0.5f;
                if (TryFindFloor(floors, floors.center + outward * middle, out _))
                    inside = middle;
                else
                    outside = middle;
            }

            return floors.center + outward * inside;
        }

        // The highest thing at this place, when it is floor to stand on and not something standing on the floor.
        private bool TryFindFloor(Bounds floors, Vector3 place, out Vector3 floor) {
            place.y = floors.max.y + SearchHeight;
            bool isHit = Physics.Raycast(place, Vector3.down, out RaycastHit hit, SearchHeight + floors.size.y,
                _landing.FloorMask, QueryTriggerInteraction.Ignore);
            floor = hit.point;
            return isHit && hit.rigidbody == null && hit.point.y <= floors.max.y + 0.05f
                   && Vector3.Angle(hit.normal, Vector3.up) <= _landing.MaxSlopeDegrees;
        }

        // How far a landing body can go on over the floor; false when something stands in the way right behind the edge.
        private bool TryMeasureRun(VaultEdge edge, out float run) {
            Vector3 crest = Crest(edge);
            run = Physics.SphereCast(crest, BodyRadius, edge.Inward, out RaycastHit hit, WantedRun, _landing.FloorMask,
                QueryTriggerInteraction.Ignore)
                ? hit.distance
                : WantedRun;
            return run >= MinRun
                   && Physics.CheckSphere(crest, BodyRadius, _landing.FloorMask, QueryTriggerInteraction.Ignore) == false;
        }

        private bool IsFree(Vector3 from, Vector3 to) {
            Vector3 way = to - from;
            return Physics.SphereCast(from, BodyRadius, way.normalized, out _, way.magnitude, _landing.FloorMask,
                QueryTriggerInteraction.Ignore) == false;
        }
    }
}
