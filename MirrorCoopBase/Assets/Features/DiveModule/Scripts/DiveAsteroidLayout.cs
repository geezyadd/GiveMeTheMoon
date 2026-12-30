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

        public List<DiveAsteroidPlacement> Build(DiveAsteroidFieldConfiguration configuration, Vector3 centre,
            int shapeCount, Func<Vector3, float, bool> isFree = null) {
            var random = new System.Random(configuration.Seed);
            float turn = DiveFieldRandom.Range(random, 0f, Mathf.PI * 2f);
            var field = new DiveFieldRocks(random, configuration, centre, shapeCount, isFree);
            if (configuration.IsEvenFill) {
                PlaceEvenly(field);
                return field.Placements;
            }

            PlaceChains(field, turn);
            PlaceScattered(field);
            return field.Placements;
        }

        private static void PlaceChains(DiveFieldRocks field, float turn) {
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
                        EvenShare(field.Random, sizeClass.DistanceShare, i, inChains), DiveFieldRandom.Size(field.Random, sizeClass)));
            }

            for (int chain = 0; chain < rows.Length; chain++) {
                rows[chain].Sort((a, b) => a.Share.CompareTo(b.Share));
                PlaceChain(field, new DiveAsteroidSpiral(configuration, chain, turn), rows[chain]);
            }
        }

        private static void PlaceChain(DiveFieldRocks field, DiveAsteroidSpiral spiral, List<ChainRock> row) {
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

        private static bool TryPlaceNear(DiveFieldRocks field, Vector3 place, ChainRock rock) {
            DiveAsteroidFieldConfiguration configuration = field.Configuration;
            float spread = Mathf.Lerp(configuration.ChainSpread.x, configuration.ChainSpread.y, rock.Share);
            for (int attempt = 0; attempt < TRIES_PER_ASTEROID; attempt++) {
                Vector3 point = place + DiveFieldRandom.Direction(field.Random) * (spread * (float)field.Random.NextDouble());
                float distance = Mathf.Clamp(point.magnitude, configuration.InnerRadius + rock.Size * 0.5f,
                    configuration.OuterRadius);
                if (field.TryAdd(point.normalized * distance, rock.Size, rock.ClassIndex))
                    return true;
            }

            return false;
        }

        private static void PlaceScattered(DiveFieldRocks field) {
            DiveAsteroidFieldConfiguration configuration = field.Configuration;
            DiveAsteroidSizeClass[] classes = configuration.SizeClasses;
            foreach (int classIndex in LargestFirst(classes))
                for (int i = 0; i < Strays(configuration, classes[classIndex]); i++)
                    DiveFieldScatter.PlaceBetween(field, classes[classIndex], classIndex);
        }

        private static void PlaceEvenly(DiveFieldRocks field) {
            DiveAsteroidSizeClass[] classes = field.Configuration.SizeClasses;
            foreach (int classIndex in LargestFirst(classes))
                for (int i = 0; i < classes[classIndex].Count; i++)
                    PlaceAnywhere(field, classes[classIndex], classIndex);
        }

        // Every cubic metre of the kind's range is as likely, so the far space holds as many rocks as the near one.
        private static void PlaceAnywhere(DiveFieldRocks field, DiveAsteroidSizeClass sizeClass, int classIndex) {
            DiveAsteroidFieldConfiguration configuration = field.Configuration;
            float size = DiveFieldRandom.Size(field.Random, sizeClass);
            float inner = configuration.InnerRadius + size * 0.5f;
            float nearest = Mathf.Lerp(inner, configuration.OuterRadius, sizeClass.DistanceShare.x);
            float farthest = Mathf.Lerp(inner, configuration.OuterRadius, sizeClass.DistanceShare.y);
            for (int attempt = 0; attempt < TRIES_PER_ASTEROID; attempt++) {
                float distance = Mathf.Pow(DiveFieldRandom.Range(field.Random, Mathf.Pow(nearest, 3f), Mathf.Pow(farthest, 3f)), 1f / 3f);
                if (field.TryAdd(DiveFieldRandom.Direction(field.Random) * distance, size, classIndex))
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

        // One random place in each of the equal parts the range is cut into: no bare stretch and no crowd.
        private static float EvenShare(System.Random random, Vector2 range, int index, int count) =>
            Mathf.Lerp(range.x, range.y, (index + (float)random.NextDouble()) / count);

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
    }
}
