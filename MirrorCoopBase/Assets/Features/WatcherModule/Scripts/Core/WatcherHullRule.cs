using System.Collections.Generic;
using UnityEngine;

namespace Features.WatcherModule.Core {
    // Places around the hull in ship space (+z is the bow): the rim spots to gnaw (the four corners and the middle of
    // every side, just out of the hull at the given height over the deck), whether a point lies on the deck, where a thief flies off to, which way a slap
    // throws a watcher and where a swarm appears.
    public sealed class WatcherHullRule : IWatcherHullRule {
        // A point this far below the deck's surface still counts as on it (a parcel half sunk into a plank).
        private const float DECK_BELOW_TOLERANCE = 0.5f;
        // A slap's throw: how much of the hand's swing direction it keeps next to "away from the hull" and "up".
        private const float THROW_HAND_SHARE = 0.6f;
        private const float THROW_UP_SHARE = 0.35f;
        // A throw that would go back toward the hull more than this (dot with "away") is turned away instead.
        private const float THROW_MIN_AWAY = 0.2f;
        private const float EPSILON = 0.0001f;

        private static readonly Vector2[] _cornerSigns = { new(1f, 1f), new(1f, -1f), new(-1f, 1f), new(-1f, -1f) };

        public void FillGnawSpots(in WatcherHullObstacle hull, float standOff, float heightAboveDeck, List<WatcherGnawSpot> spots) {
            spots.Clear();
            Vector3 center = hull.Center;
            Vector3 half = hull.HalfExtents;
            float height = hull.Top + heightAboveDeck;
            float diagonal = standOff * Mathf.Sqrt(0.5f);
            for (int i = 0; i < _cornerSigns.Length; i++) {
                Vector2 sign = _cornerSigns[i];
                Vector3 position = new(center.x + sign.x * (half.x + diagonal), height, center.z + sign.y * (half.z + diagonal));
                spots.Add(new WatcherGnawSpot(position, new Vector3(-sign.x, 0f, -sign.y).normalized));
            }

            spots.Add(new WatcherGnawSpot(new Vector3(center.x + half.x + standOff, height, center.z), Vector3.left));
            spots.Add(new WatcherGnawSpot(new Vector3(center.x - half.x - standOff, height, center.z), Vector3.right));
            spots.Add(new WatcherGnawSpot(new Vector3(center.x, height, center.z + half.z + standOff), Vector3.back));
            spots.Add(new WatcherGnawSpot(new Vector3(center.x, height, center.z - half.z - standOff), Vector3.forward));
        }

        public bool IsOnDeck(Vector3 point, in WatcherHullObstacle hull, float maxHeightAboveDeck) =>
            Mathf.Abs(point.x - hull.Center.x) <= hull.HalfExtents.x
            && Mathf.Abs(point.z - hull.Center.z) <= hull.HalfExtents.z
            && point.y >= hull.Top - DECK_BELOW_TOLERANCE
            && point.y <= hull.Top + maxHeightAboveDeck;

        public Vector3 EscapePoint(Vector3 position, in WatcherHullObstacle hull, float distance, float climb) {
            Vector3 away = Flat(position - hull.Center, Vector3.back);
            Vector3 point = hull.Center + away * distance;
            point.y = hull.Top + climb;
            return point;
        }

        public Vector3 ThrowVelocity(Vector3 limbVelocity, Vector3 position, in WatcherHullObstacle hull, float speed) {
            Vector3 away = Flat(position - hull.Center, Vector3.back);
            Vector3 hand = limbVelocity.sqrMagnitude > EPSILON ? limbVelocity.normalized : away;
            Vector3 direction = (away + hand * THROW_HAND_SHARE + Vector3.up * THROW_UP_SHARE).normalized;
            if (Vector3.Dot(direction, away) < THROW_MIN_AWAY)
                direction = (away + Vector3.up * THROW_UP_SHARE).normalized;

            return direction * speed;
        }

        // Spread over an arc around the bow, the same height above the deck.
        public Vector3 SpawnPoint(int index, int count, in WatcherHullObstacle hull, float distance, float height, float arcDegrees) {
            float share = count > 1 ? (index + 0.5f) / count : 0.5f;
            float angle = (share - 0.5f) * arcDegrees * Mathf.Deg2Rad;
            Vector3 direction = new(Mathf.Sin(angle), 0f, Mathf.Cos(angle));
            Vector3 point = hull.Center + direction * distance;
            point.y = hull.Top + height;
            return point;
        }

        private static Vector3 Flat(Vector3 vector, Vector3 fallback) {
            vector.y = 0f;
            return vector.sqrMagnitude > EPSILON ? vector.normalized : fallback;
        }
    }
}
