using System.Collections.Generic;
using Features.ShipModule.Scripts.Hull;
using UnityEngine;

namespace Features.MeteorModule.Scripts.Core {
    // Whether a meteor's path over one physics step touched a hull box. Both move: the meteor's last and current
    // positions are taken into the ship's space at the ship's last and current poses, so the path is the meteor's
    // motion relative to the hull; that segment is tested against each box grown by the meteor's radius.
    public static class MeteorHullHitRule {
        public static bool TryHit(IReadOnlyList<ShipHullBox> boxes, Pose shipFrom, Pose shipTo, Vector3 meteorFrom, Vector3 meteorTo,
                                  float meteorRadius, out Vector3 hullPoint) {
            Vector3 localFrom = Quaternion.Inverse(shipFrom.rotation) * (meteorFrom - shipFrom.position);
            Vector3 localTo = Quaternion.Inverse(shipTo.rotation) * (meteorTo - shipTo.position);
            float bestT = float.MaxValue;
            Vector3 bestLocal = default;
            for (int i = 0; i < boxes.Count; i++) {
                ShipHullBox box = boxes[i];
                Vector3 grown = box.HalfExtents + Vector3.one * meteorRadius;
                if (!TryEnter(localFrom - box.Center, localTo - box.Center, grown, out float t) || t >= bestT)
                    continue;

                bestT = t;
                Vector3 touch = Vector3.Lerp(localFrom, localTo, t) - box.Center;
                bestLocal = box.Center + Clamp(touch, box.HalfExtents);
            }

            hullPoint = shipTo.position + shipTo.rotation * bestLocal;
            return bestT <= 1f;
        }

        // The slab test: the first share t (0..1) of the segment inside the box around the origin.
        private static bool TryEnter(Vector3 from, Vector3 to, Vector3 halfExtents, out float enter) {
            enter = 0f;
            float exit = 1f;
            Vector3 delta = to - from;
            for (int axis = 0; axis < 3; axis++) {
                float start = from[axis];
                float move = delta[axis];
                float half = halfExtents[axis];
                if (Mathf.Abs(move) < 1e-6f) {
                    if (start < -half || start > half)
                        return false;

                    continue;
                }

                float t1 = (-half - start) / move;
                float t2 = (half - start) / move;
                if (t1 > t2)
                    (t1, t2) = (t2, t1);

                enter = Mathf.Max(enter, t1);
                exit = Mathf.Min(exit, t2);
                if (enter > exit)
                    return false;
            }

            return true;
        }

        private static Vector3 Clamp(Vector3 point, Vector3 halfExtents) =>
            new(Mathf.Clamp(point.x, -halfExtents.x, halfExtents.x), Mathf.Clamp(point.y, -halfExtents.y, halfExtents.y),
                Mathf.Clamp(point.z, -halfExtents.z, halfExtents.z));
    }
}
