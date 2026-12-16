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

    // Lays the field out from its configuration: every size class's count in a ring around the centre, largest
    // first, each kept apart from the others by the gap. A spot that does not fit after a number of tries is
    // skipped, so a crowded configuration gets fewer asteroids rather than overlapping ones.
    public sealed class DiveAsteroidLayout {
        private const int TRIES_PER_ASTEROID = 30;

        public List<DiveAsteroidPlacement> Build(DiveAsteroidFieldConfiguration configuration, Vector3 centre,
            int shapeCount) {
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
                    if (TryFindSpot(random, configuration, centre, size, placements, out Vector3 position))
                        placements.Add(new DiveAsteroidPlacement(position, size, RandomRotation(random),
                            random.Next(Mathf.Max(shapeCount, 1)), classIndex));
                }
            }

            return placements;
        }

        private static bool TryFindSpot(System.Random random, DiveAsteroidFieldConfiguration configuration,
            Vector3 centre, float size, List<DiveAsteroidPlacement> placed, out Vector3 position) {
            for (int attempt = 0; attempt < TRIES_PER_ASTEROID; attempt++) {
                float angle = Range(random, 0f, Mathf.PI * 2f);
                float radius = Mathf.Sqrt(Range(random,
                    configuration.InnerRadius * configuration.InnerRadius,
                    configuration.OuterRadius * configuration.OuterRadius));
                float height = Range(random, -configuration.HeightSpread, configuration.HeightSpread);
                position = centre + new Vector3(Mathf.Cos(angle) * radius, height, Mathf.Sin(angle) * radius);
                if (IsClear(position, size, configuration.MinGap, placed))
                    return true;
            }

            position = default;
            return false;
        }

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
