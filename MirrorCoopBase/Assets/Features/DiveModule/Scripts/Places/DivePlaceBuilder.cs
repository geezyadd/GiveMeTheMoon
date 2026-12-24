using System;
using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule.Places {
    // Puts the rocks of one place together: draws how many of each size it has, mixes them and stands them in the
    // place's shape, turned at random.
    public sealed class DivePlaceBuilder {
        // Off the clean line two rocks may come nearer than the gap, down to this share of it.
        private const float LEAST_GAP_SHARE = 0.5f;

        private readonly DiveAsteroidFieldConfiguration _configuration;
        private readonly System.Random _random;

        public DivePlaceBuilder(DiveAsteroidFieldConfiguration configuration, System.Random random) {
            _configuration = configuration;
            _random = random;
        }

        public List<DivePlaceRock> Build(DivePlaceKind kind) {
            List<DivePlaceRock> others = Mixed(kind);
            DivePlaceRock? big = string.IsNullOrEmpty(kind.BigRock) ? null : Draw(kind.BigRock);
            List<DivePlaceRock> rocks = kind.Shape switch {
                DivePlaceShape.Heap => DivePlaceShapes.Heap(big, others, kind.Gap, _random),
                DivePlaceShape.Bow => DivePlaceShapes.Bow(big, others, kind.Gap),
                DivePlaceShape.Ring => DivePlaceShapes.Ring(big, others, kind.Gap),
                DivePlaceShape.Spiral => DivePlaceShapes.Spiral(big, others, kind.Gap),
                _ => throw new ArgumentOutOfRangeException(nameof(kind), kind.Shape, "Unknown shape of a place.")
            };
            if (kind.Spread > 0f)
                rocks = DivePlaceSpread.Apply(rocks, IndexOfBig(kind, rocks.Count), kind.Spread,
                    kind.Gap * LEAST_GAP_SHARE, _random);
            return Turned(rocks);
        }

        // A bow ends at its big rock, every other shape begins with it.
        private static int IndexOfBig(DivePlaceKind kind, int count) {
            if (string.IsNullOrEmpty(kind.BigRock))
                return -1;

            return kind.Shape == DivePlaceShape.Bow ? count - 1 : 0;
        }

        // From the middle to the outer edge of the farthest rock.
        public static float RadiusOf(IReadOnlyList<DivePlaceRock> rocks) {
            float radius = 0f;
            foreach (DivePlaceRock rock in rocks)
                radius = Mathf.Max(radius, rock.Offset.magnitude + rock.Size * 0.5f);
            return radius;
        }

        private List<DivePlaceRock> Mixed(DivePlaceKind kind) {
            var rocks = new List<DivePlaceRock>();
            foreach (DivePlaceRocks some in kind.Rocks) {
                int count = _random.Next(some.Count.x, some.Count.y + 1);
                for (int i = 0; i < count; i++)
                    rocks.Insert(_random.Next(rocks.Count + 1), Draw(some.ClassName));
            }

            return rocks;
        }

        private DivePlaceRock Draw(string className) {
            int classIndex = _configuration.FindSizeClass(className);
            if (classIndex < 0)
                throw new ArgumentException($"No rock size class named '{className}'.");

            return new DivePlaceRock(Vector3.zero, DiveFieldRandom.Size(_random, _configuration.SizeClasses[classIndex]),
                classIndex);
        }

        // Round the middle of the space the rocks take, so the place's radius is as small as it can be.
        private List<DivePlaceRock> Turned(List<DivePlaceRock> rocks) {
            if (rocks.Count == 0)
                return rocks;

            var bounds = new Bounds(rocks[0].Offset, Vector3.one * rocks[0].Size);
            foreach (DivePlaceRock rock in rocks)
                bounds.Encapsulate(new Bounds(rock.Offset, Vector3.one * rock.Size));
            Quaternion turn = Quaternion.LookRotation(DiveFieldRandom.Direction(_random), DiveFieldRandom.Direction(_random));
            for (int i = 0; i < rocks.Count; i++)
                rocks[i] = rocks[i].At(turn * (rocks[i].Offset - bounds.center));
            return rocks;
        }
    }
}
