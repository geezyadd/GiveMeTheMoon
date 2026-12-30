using Features.DiveModule.FarRocks;
using Mirror;
using UnityEngine;

namespace Features.DroneModule.Flight {
    // What stands in a drone's way on the server: what has a collider, and the far rocks, which are only data there. A way
    // is looked for as if the players were not there (they move on, and hang about the crystals they left), but a drone's
    // body does not go through them.
    public sealed class DroneObstacles {
        private readonly RaycastHit[] _hits = new RaycastHit[32];
        private readonly Collider[] _touched = new Collider[8];
        private readonly DiveFarRockModel _farRocks;
        private readonly LayerMask _solid;

        public DroneObstacles(DiveFarRockModel farRocks, LayerMask solid) {
            _farRocks = farRocks;
            _solid = solid;
        }

        // A ball of this radius gets from one point to the other. ignored: the target's own body.
        public bool IsClear(Vector3 from, Vector3 to, float radius, Transform ignored) {
            Vector3 way = to - from;
            float length = way.magnitude;
            return length < 0.001f || TryHit(from, way / length, length, radius, ignored, false, out _, out _) == false;
        }

        // The first thing a moving body touches.
        public bool TryTouch(Vector3 from, Vector3 direction, float length, float radius, out float distance, out Vector3 normal) =>
            TryHit(from, direction, length, radius, null, true, out distance, out normal);

        // How far and where a ball has to go to be clear of what has come into it (a piece of a broken rock); zero when
        // nothing has.
        public Vector3 WayOut(Vector3 position, float radius) {
            Vector3 wayOut = Vector3.zero;
            int count = Physics.OverlapSphereNonAlloc(position, radius, _touched, _solid, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++) {
                Collider touched = _touched[i];
                // Unity tells the closest point only of a convex one; the others are the station and do not move.
                if (touched is MeshCollider { convex: false })
                    continue;

                Vector3 away = position - touched.ClosestPoint(position);
                float gap = away.magnitude;
                wayOut += gap > 0.001f
                    ? away / gap * (radius - gap)
                    : (position - touched.bounds.center).normalized * radius;
            }

            return wayOut;
        }

        // What the ball touches from the start (a rock has drifted against a drone) is in the way only of its middle: it may
        // leave it or go along it, not through it.
        private bool TryHit(Vector3 from, Vector3 direction, float length, float radius, Transform ignored,
            bool isBody, out float distance, out Vector3 normal) {
            distance = float.MaxValue;
            normal = -direction;
            int count = Physics.SphereCastNonAlloc(from, radius, direction, _hits, length, _solid, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++) {
                RaycastHit hit = _hits[i];
                // Distance 0 with no point: the ball is in it from the start.
                bool isInside = hit.distance <= 0f && hit.point == Vector3.zero;
                if ((isBody == false && IsPlayer(hit)) || (ignored != null && hit.transform.IsChildOf(ignored))
                    || (isInside && hit.collider.Raycast(new Ray(from, direction), out hit, length) == false)
                    || hit.distance >= distance)
                    continue;

                distance = hit.distance;
                normal = hit.normal;
            }

            for (int slot = 0; slot < _farRocks.SlotCount; slot++) {
                if (_farRocks.TryGet(slot, out DiveFarRock rock) == false)
                    continue;

                float room = rock.Size * 0.5f;
                if ((rock.Position - from).sqrMagnitude > (room + radius) * (room + radius))
                    room += radius;
                if (TryHitBall(from, direction, length, rock.Position, room, out float ballDistance) == false
                    || ballDistance >= distance)
                    continue;

                distance = ballDistance;
                normal = (from + direction * ballDistance - rock.Position).normalized;
            }

            return distance < float.MaxValue;
        }

        private static bool IsPlayer(in RaycastHit hit) =>
            hit.transform.TryGetComponent(out NetworkIdentity identity) && identity.connectionToClient != null;

        private static bool TryHitBall(Vector3 from, Vector3 direction, float length, Vector3 center, float room,
            out float distance) {
            distance = 0f;
            Vector3 toCenter = center - from;
            float outside = toCenter.sqrMagnitude - room * room;
            if (outside <= 0f)
                return false;

            float along = Vector3.Dot(toCenter, direction);
            if (along <= 0f)
                return false;

            float inside = along * along - outside;
            if (inside < 0f)
                return false;

            distance = along - Mathf.Sqrt(inside);
            return distance <= length;
        }
    }
}
