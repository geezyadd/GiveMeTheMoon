using System;
using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule {
    // Lays the field out from its configuration. The kinds that lie in chains are dealt out to the chains in turn and
    // stand one after another along each chain's spiral (DiveAsteroidSpiral), every kind spread evenly over its own range of distances, so a
    // chain leads from small rocks by the platform to huge ones at its far end, the next one always near, and each belt holds the rocks meant for it. The other kinds and a share of the chains' ones
    // (the strays) fill the space between: a ball round the centre, but not its middle, each rock in its kind's range of
    // distances and on the side where it is emptiest, largest first.
    // With Is Even Fill there are no chains: every kind is scattered evenly through the space of its range of distances.
    // All are kept apart by the gap. A spot that does not fit after a number of tries is skipped (it can also ask the
    // caller whether a spot is free: its middle and radius), so a crowded configuration gets fewer asteroids rather
    // than overlapping ones.
    public sealed class DiveAsteroidLayout {
        private const int TRIES_PER_ASTEROID = 30;
        // A chain's rock with no room by its place moves on along the spiral, up to this many steps.
        private const int STEPS_TO_SEARCH = 40;
        // A rock between the chains takes the emptiest of this many places.
        private const int PLACES_TO_COMPARE = 24;

        public List<DiveAsteroidPlacement> Build(DiveAsteroidFieldConfiguration configuration, Vector3 centre,
            int shapeCount, Func<Vector3, float, bool> isFree = null) {
            var random = new System.Random(configuration.Seed);
            float turn = Range(random, 0f, Mathf.PI * 2f);
            var field = new Field(random, configuration, centre, shapeCount, isFree);
            if (configuration.IsEvenFill) {
                PlaceEvenly(field);
                return field.Placements;
            }

            PlaceChains(field, turn);
            PlaceScattered(field);
            return field.Placements;
        }

        private static void PlaceChains(Field field, float turn) {
            DiveAsteroidFieldConfiguration configuration = field.Configuration;
            var rows = new List<ChainRock>[configuration.ChainCount];
            for (int i = 0; i < rows.Length; i++)
                rows[i] = new List<ChainRock>();
            int dealt = 0;
            for (int classIndex = 0; classIndex < configuration.SizeClasses.Length; classIndex++) {
                DiveAsteroidSizeClass sizeClass = configuration.SizeClasses[classIndex];
                int inChains = sizeClass.Count - Strays(configuration, sizeClass);
                for (int i = 0; i < inChains; i++)
                    rows[dealt++ % rows.Length].Add(new ChainRock(classIndex,
                        EvenShare(field.Random, sizeClass.DistanceShare, i, inChains), RandomSize(field.Random, sizeClass)));
            }

            for (int chain = 0; chain < rows.Length; chain++) {
                rows[chain].Sort((a, b) => a.Share.CompareTo(b.Share));
                PlaceChain(field, new DiveAsteroidSpiral(configuration, chain, turn), rows[chain]);
            }
        }

        private static void PlaceChain(Field field, DiveAsteroidSpiral spiral, List<ChainRock> row) {
            Vector2 gap = field.Configuration.ChainGap;
            float turn = spiral.StartTurn;
            for (int i = 0; i < row.Count; i++) {
                ChainRock rock = row[i];
                ChainRock last = row[Mathf.Max(i - 1, 0)];
                float width = (last.Size + rock.Size) * 0.5f;
                float step = width + gap.x + gap.y * width;
                if (i > 0)
                    turn = spiral.NextTurn(last.Share, turn, rock.Share, step);
                for (int attempt = 0; attempt < STEPS_TO_SEARCH; attempt++) {
                    if (TryPlaceNear(field, spiral.Point(rock.Share, turn), rock))
                        break;
                    turn = spiral.NextTurn(rock.Share, turn, rock.Share, step);
                }
            }
        }

        private static bool TryPlaceNear(Field field, Vector3 place, ChainRock rock) {
            DiveAsteroidFieldConfiguration configuration = field.Configuration;
            float spread = Mathf.Lerp(configuration.ChainSpread.x, configuration.ChainSpread.y, rock.Share);
            for (int attempt = 0; attempt < TRIES_PER_ASTEROID; attempt++) {
                Vector3 point = place + RandomDirection(field.Random) * (spread * (float)field.Random.NextDouble());
                float distance = Mathf.Clamp(point.magnitude, configuration.InnerRadius + rock.Size * 0.5f,
                    configuration.OuterRadius);
                if (field.TryAdd(point.normalized * distance, rock.Size, rock.ClassIndex))
                    return true;
            }

            return false;
        }

        private static void PlaceScattered(Field field) {
            DiveAsteroidFieldConfiguration configuration = field.Configuration;
            DiveAsteroidSizeClass[] classes = configuration.SizeClasses;
            foreach (int classIndex in LargestFirst(classes))
                for (int i = 0; i < Strays(configuration, classes[classIndex]); i++)
                    PlaceBetween(field, classes[classIndex], classIndex);
        }

        private static void PlaceEvenly(Field field) {
            DiveAsteroidSizeClass[] classes = field.Configuration.SizeClasses;
            foreach (int classIndex in LargestFirst(classes))
                for (int i = 0; i < classes[classIndex].Count; i++)
                    PlaceAnywhere(field, classes[classIndex], classIndex);
        }

        // Every cubic metre of the kind's range is as likely, so the far space holds as many rocks as the near one.
        private static void PlaceAnywhere(Field field, DiveAsteroidSizeClass sizeClass, int classIndex) {
            DiveAsteroidFieldConfiguration configuration = field.Configuration;
            float size = RandomSize(field.Random, sizeClass);
            float inner = configuration.InnerRadius + size * 0.5f;
            float nearest = Mathf.Lerp(inner, configuration.OuterRadius, sizeClass.DistanceShare.x);
            float farthest = Mathf.Lerp(inner, configuration.OuterRadius, sizeClass.DistanceShare.y);
            for (int attempt = 0; attempt < TRIES_PER_ASTEROID; attempt++) {
                float distance = Mathf.Pow(Range(field.Random, Mathf.Pow(nearest, 3f), Mathf.Pow(farthest, 3f)), 1f / 3f);
                if (field.TryAdd(RandomDirection(field.Random) * distance, size, classIndex))
                    return;
            }
        }

        private static List<int> LargestFirst(DiveAsteroidSizeClass[] classes) {
            var order = new List<int>(classes.Length);
            for (int i = 0; i < classes.Length; i++)
                order.Add(i);
            order.Sort((a, b) => classes[b].MaxSize.CompareTo(classes[a].MaxSize));
            return order;
        }

        // How many of the kind's rocks lie between the chains.
        private static int Strays(DiveAsteroidFieldConfiguration configuration, DiveAsteroidSizeClass sizeClass) =>
            sizeClass.IsInChains ? Mathf.RoundToInt(sizeClass.Count * configuration.ChainStrayShare) : sizeClass.Count;

        private static void PlaceBetween(Field field, DiveAsteroidSizeClass sizeClass, int classIndex) {
            DiveAsteroidFieldConfiguration configuration = field.Configuration;
            float size = RandomSize(field.Random, sizeClass);
            for (int attempt = 0; attempt < TRIES_PER_ASTEROID; attempt++) {
                float distance = Mathf.Lerp(configuration.InnerRadius + size * 0.5f, configuration.OuterRadius,
                    RandomShare(field.Random, sizeClass.DistanceShare));
                if (field.TryAdd(EmptiestDirection(field, distance) * distance, size, classIndex))
                    return;
            }
        }

        private static Vector3 EmptiestDirection(Field field, float distance) {
            Vector3 best = Vector3.zero;
            float bestRoom = -1f;
            for (int i = 0; i < PLACES_TO_COMPARE; i++) {
                Vector3 direction = RandomDirection(field.Random);
                float room = field.RoomAt(direction * distance);
                if (room <= bestRoom)
                    continue;

                bestRoom = room;
                best = direction;
            }

            return best;
        }

        // Every direction is as likely: the height is even over the sphere, not the angle up from its equator.
        private static Vector3 RandomDirection(System.Random random) {
            float height = Range(random, -1f, 1f);
            float flat = Mathf.Sqrt(1f - height * height);
            float angle = Range(random, 0f, Mathf.PI * 2f);
            return new Vector3(Mathf.Cos(angle) * flat, height, Mathf.Sin(angle) * flat);
        }

        // One random place in each of the equal parts the range is cut into: no bare stretch and no crowd.
        private static float EvenShare(System.Random random, Vector2 range, int index, int count) =>
            Mathf.Lerp(range.x, range.y, (index + (float)random.NextDouble()) / count);

        // The mean of two even draws: most often in the middle of the range, seldom at its ends.
        private static float RandomShare(System.Random random, Vector2 range) =>
            (Range(random, range.x, range.y) + Range(random, range.x, range.y)) * 0.5f;

        private static float RandomSize(System.Random random, DiveAsteroidSizeClass sizeClass) =>
            Range(random, sizeClass.MinSize, sizeClass.MaxSize);

        private static float Range(System.Random random, float min, float max) =>
            min + (float)random.NextDouble() * (max - min);

        // A rock of a chain before it has its place. Share: how far along the chain it stands, 0 by the platform.
        private readonly struct ChainRock {
            public readonly int ClassIndex;
            public readonly float Share;
            public readonly float Size;

            public ChainRock(int classIndex, float share, float size) {
                ClassIndex = classIndex;
                Share = share;
                Size = size;
            }
        }

        // The field while it is laid out: the rocks placed so far and whether one more fits.
        private sealed class Field {
            public readonly System.Random Random;
            public readonly DiveAsteroidFieldConfiguration Configuration;
            public readonly List<DiveAsteroidPlacement> Placements = new();
            private readonly Vector3 _centre;
            private readonly int _shapeCount;
            private readonly Func<Vector3, float, bool> _isFree;

            public Field(System.Random random, DiveAsteroidFieldConfiguration configuration, Vector3 centre,
                int shapeCount, Func<Vector3, float, bool> isFree) {
                Random = random;
                Configuration = configuration;
                _centre = centre;
                _shapeCount = shapeCount;
                _isFree = isFree;
            }

            public bool TryAdd(Vector3 fromCentre, float size, int classIndex) {
                Vector3 position = _centre + fromCentre;
                if (IsClear(position, size) == false
                    || (_isFree != null && _isFree(position, size * 0.5f + Configuration.MinGap) == false))
                    return false;

                Quaternion rotation = Quaternion.Euler(Range(Random, 0f, 360f), Range(Random, 0f, 360f),
                    Range(Random, 0f, 360f));
                Placements.Add(new DiveAsteroidPlacement(position, size, rotation,
                    Random.Next(Mathf.Max(_shapeCount, 1)), classIndex));
                return true;
            }

            // How far the nearest rock's edge is.
            public float RoomAt(Vector3 fromCentre) {
                float room = float.PositiveInfinity;
                foreach (DiveAsteroidPlacement other in Placements)
                    room = Mathf.Min(room, Vector3.Distance(_centre + fromCentre, other.Position) - other.Size * 0.5f);
                return room;
            }

            private bool IsClear(Vector3 position, float size) {
                foreach (DiveAsteroidPlacement other in Placements) {
                    float minDistance = (size + other.Size) * 0.5f + Configuration.MinGap;
                    if ((other.Position - position).sqrMagnitude < minDistance * minDistance)
                        return false;
                }

                return true;
            }
        }
    }
}
