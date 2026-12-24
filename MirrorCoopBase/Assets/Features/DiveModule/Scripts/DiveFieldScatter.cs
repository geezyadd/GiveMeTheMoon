using UnityEngine;

namespace Features.DiveModule {
    // Puts single rocks into the emptiest parts of the field, each in its kind's range of distances.
    public static class DiveFieldScatter {
        private const int TRIES_PER_ASTEROID = 30;
        // A rock takes the emptiest of this many places.
        private const int PLACES_TO_COMPARE = 24;

        public static void PlaceBetween(DiveFieldRocks field, DiveAsteroidSizeClass sizeClass, int classIndex) {
            DiveAsteroidFieldConfiguration configuration = field.Configuration;
            float size = DiveFieldRandom.Size(field.Random, sizeClass);
            for (int attempt = 0; attempt < TRIES_PER_ASTEROID; attempt++) {
                float distance = Mathf.Lerp(configuration.InnerRadius + size * 0.5f, configuration.OuterRadius,
                    DiveFieldRandom.MiddleOf(field.Random, sizeClass.DistanceShare));
                if (field.TryAdd(EmptiestDirection(field, distance) * distance, size, classIndex))
                    return;
            }
        }

        private static Vector3 EmptiestDirection(DiveFieldRocks field, float distance) {
            Vector3 best = Vector3.zero;
            float bestRoom = -1f;
            for (int i = 0; i < PLACES_TO_COMPARE; i++) {
                Vector3 direction = DiveFieldRandom.Direction(field.Random);
                float room = field.RoomAt(direction * distance);
                if (room <= bestRoom)
                    continue;

                bestRoom = room;
                best = direction;
            }

            return best;
        }
    }
}
