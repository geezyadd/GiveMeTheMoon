using System;
using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule {
    // Where an asteroid goes, how wide it is, how it is turned, its shape and its size class (an index into the
    // configuration's size classes).
    public readonly struct DiveAsteroidPlacement {
        public readonly Vector3 Position;
        public readonly float Size;
        public readonly Quaternion Rotation;
        public readonly int ShapeIndex;
        public readonly int SizeClassIndex;

        public DiveAsteroidPlacement(Vector3 position, float size, Quaternion rotation, int shapeIndex,
            int sizeClassIndex) {
            Position = position;
            Size = size;
            Rotation = rotation;
            ShapeIndex = shapeIndex;
            SizeClassIndex = sizeClassIndex;
        }
    }

    // Lays the field out from its configuration: every size class's count in a ball around the centre (above and
    // below it as well as beside it), but not in its middle, each class in its own
    // range of distances, largest first, each kept apart from the others by the gap. A spot that does not fit after a
    // number of tries is skipped (it can also ask the caller whether a spot is free: its middle and radius), so a crowded configuration gets fewer asteroids rather than overlapping ones.
    public sealed class DiveAsteroidLayout {
        private const int TRIES_PER_ASTEROID = 30;

        public List<DiveAsteroidPlacement> Build(DiveAsteroidFieldConfiguration configuration, Vector3 centre,
            int shapeCount, Func<Vector3, float, bool> isFree = null) {
            var random = new System.Random(configuration.Seed);
            var placements = new List<DiveAsteroidPlacement>();
            DiveAsteroidSizeClass[] classes = configuration.SizeClasses;
            var order = new List<int>(classes.Length);
            for (int i = 0; i < classes.Length; i++)
                order.Add(i);
            order.Sort((a, b) => classes[b].MaxSize.CompareTo(classes[a].MaxSize));
            foreach (int classIndex in order) {
                DiveAsteroidSizeClass sizeClass = classes[classIndex];
                for (int i = 0; i < sizeClass.Count; i++) {
                    float size = Range(random, sizeClass.MinSize, sizeClass.MaxSize);
                    if (TryFindSpot(random, configuration, centre, size, sizeClass.DistanceShare, placements, isFree,
                            out Vector3 position))
                        placements.Add(new DiveAsteroidPlacement(position, size, RandomRotation(random),
                            random.Next(Mathf.Max(shapeCount, 1)), classIndex));
                }
            }

            return placements;
        }

        private static bool TryFindSpot(System.Random random, DiveAsteroidFieldConfiguration configuration,
            Vector3 centre, float size, Vector2 distanceShare, List<DiveAsteroidPlacement> placed,
            Func<Vector3, float, bool> isFree, out Vector3 position) {
            for (int attempt = 0; attempt < TRIES_PER_ASTEROID; attempt++) {
                float distance = Mathf.Lerp(configuration.InnerRadius + size * 0.5f, configuration.OuterRadius,
                    RandomShare(random, distanceShare));
                position = centre + RandomDirection(random) * distance;
                if (IsClear(position, size, configuration.MinGap, placed)
                    && (isFree == null || isFree(position, size * 0.5f + configuration.MinGap)))
                    return true;
            }

            position = default;
            return false;
        }

        // Every direction is as likely: the height is even over the sphere, not the angle up from its equator.
        private static Vector3 RandomDirection(System.Random random) {
            float height = Range(random, -1f, 1f);
            float flat = Mathf.Sqrt(1f - height * height);
            float angle = Range(random, 0f, Mathf.PI * 2f);
            return new Vector3(Mathf.Cos(angle) * flat, height, Mathf.Sin(angle) * flat);
        }

        // The mean of two even draws: most often in the middle of the range, seldom at its ends.
        private static float RandomShare(System.Random random, Vector2 range) =>
            (Range(random, range.x, range.y) + Range(random, range.x, range.y)) * 0.5f;

        private static bool IsClear(Vector3 position, float size, float gap, List<DiveAsteroidPlacement> placed) {
            foreach (DiveAsteroidPlacement other in placed) {
                float minDistance = (size + other.Size) * 0.5f + gap;
                if ((other.Position - position).sqrMagnitude < minDistance * minDistance)
                    return false;
            }

            return true;
        }

        private static Quaternion RandomRotation(System.Random random) =>
            Quaternion.Euler(Range(random, 0f, 360f), Range(random, 0f, 360f), Range(random, 0f, 360f));

        private static float Range(System.Random random, float min, float max) =>
            min + (float)random.NextDouble() * (max - min);
    }
}
