using System;
using System.Collections.Generic;
using Features.DiveModule.Sectors;
using UnityEngine;

namespace Features.DiveModule.Places {
    // Lays the field out as separate places: groups of rocks of mixed sizes, with empty space between them. The places
    // go in from the nearest to the farthest, each a flight away from one that is already there, so from every place
    // the next one is in sight, and on the side where the fewest are. A few islands with air stand among them; single
    // crystal rocks and grey ones for the rope hang in the space between. How many rocks there are, and how far out, is up
    // to the sectors (DiveSectorFill).
    public sealed class DivePlacesLayout {
        private const int SPOTS_TO_COMPARE = 60;
        // Where the huge remains leave no other room, this share of a place's rocks may be left out.
        private const float MOST_ROCKS_LEFT_OUT = 0.25f;
        // How far a single rock keeps from an island, metres.
        private const float ISLAND_GAP = 7f;
        private const int SPOTS_FOR_SINGLE = 15;
        private const int NO_CLASS = -1;
        private const int NO_SECTOR = -1;
        // Rocks of two places never come nearer than this, metres.
        private const float LEAST_ROCK_GAP = 2f;
        // In a sector too full for the empty space the places stand this near, metres, and reach this much farther out.
        private const float CROWDED_SPACE = 5f;
        private const float CROWDED_REACH = 1.3f;
        private static readonly Vector2 AllRound = new(-90f, 90f);

        public DivePlacesResult Build(DiveAsteroidFieldConfiguration configuration, DiveSectorsConfiguration sectors,
            Vector3 centre, int shapeCount, int seed, int players, Func<Vector3, float, bool> isFree = null) {
            var random = new System.Random(seed);
            var field = new DiveFieldRocks(random, configuration, centre, shapeCount, isFree);
            var result = new DivePlacesResult(field.Placements, sectors.Sectors.Count);
            var taken = new List<DivePlaceGroup>();
            var singles = new List<int>[sectors.Sectors.Count];
            foreach (Plan plan in Plans(configuration, sectors, random, players, singles)) {
                if (TryFindSpot(field, taken, plan) == false) {
                    result.PlacesWithNoRoom++;
                    continue;
                }

                taken.Add(plan.Group);
                if (plan.IsIsland) {
                    result.Islands.Add(centre + plan.Group.Position);
                    continue;
                }

                result.PlaceCount++;
                foreach (DivePlaceRock rock in plan.Group.Rocks)
                    if (field.TryAdd(plan.Group.Position + rock.Offset, rock.Size, rock.ClassIndex, LEAST_ROCK_GAP))
                        Count(configuration, result, plan.Sector, rock.ClassIndex);
            }

            List<DivePlaceGroup> islands = taken.FindAll(group => group.Rocks[0].ClassIndex == NO_CLASS);
            for (int sector = 0; sector < singles.Length; sector++)
                foreach (int classIndex in singles[sector])
                    if (TryPlaceSingle(field, islands, classIndex, sectors.Sectors[sector].StrewnDistance, sectors.Sectors[sector].Elevation))
                        Count(configuration, result, sector, classIndex);
            Strew(field, islands, configuration.Places.NearRocks, configuration.Places.NearDistance);
            ScatterGreys(field, islands);
            return result;
        }

        private static void Count(DiveAsteroidFieldConfiguration configuration, DivePlacesResult result, int sector, int classIndex) {
            DiveRockWorth worth = DiveRockWorth.Of(configuration, classIndex);
            result.SectorMoney[sector] += worth.Money;
            result.SectorExperience[sector] += worth.Experience;
            result.SectorRocks[sector]++;
        }

        private static List<Plan> Plans(DiveAsteroidFieldConfiguration configuration, DiveSectorsConfiguration sectors,
            System.Random random, int players, List<int>[] singles) {
            DivePlacesSettings settings = configuration.Places;
            var fill = new DiveSectorFill(configuration, random);
            float crewFactor = sectors.CrewFactor(players);
            var plans = new List<Plan>();
            for (int sector = 0; sector < sectors.Sectors.Count; sector++) {
                Vector2 range = sectors.Sectors[sector].Distance;
                singles[sector] = fill.Singles(sectors.Sectors[sector], crewFactor);
                List<DivePlaceGroup> places = fill.Places(sectors.Sectors[sector], crewFactor, singles[sector]);
                for (int i = 0; i < places.Count; i++)
                    plans.Add(new Plan(places[i], Even(random, range, i, places.Count), range, sectors.Sectors[sector].Elevation, sector));
            }

            var island = new[] { new DivePlaceRock(Vector3.zero, settings.IslandRadius * 2f, NO_CLASS) };
            for (int i = 0; i < settings.IslandCount; i++)
                plans.Add(new Plan(new DivePlaceGroup(island),
                    Even(random, settings.IslandDistance, i, settings.IslandCount), settings.IslandDistance, AllRound, NO_SECTOR));
            plans.Sort((a, b) => a.Distance.CompareTo(b.Distance));
            return plans;
        }

        // First a spot where nothing else is in the way, then one where some of its rocks may be left out; a big crew's full
        // sector then takes the places closer together, and at last a little farther out, on any side.
        private static bool TryFindSpot(DiveFieldRocks field, List<DivePlaceGroup> taken, Plan plan) {
            Vector2 empty = field.Configuration.Places.EmptySpace;
            var crowded = new Vector2(Mathf.Min(CROWDED_SPACE, empty.x), empty.y);
            return TryFindSpot(field, taken, plan, plan.Range, plan.Elevation, empty, 0f)
                || TryFindSpot(field, taken, plan, plan.Range, plan.Elevation, empty, MOST_ROCKS_LEFT_OUT)
                || TryFindSpot(field, taken, plan, plan.Range, plan.Elevation, crowded, MOST_ROCKS_LEFT_OUT)
                || TryFindSpot(field, taken, plan, new Vector2(plan.Range.x, plan.Range.y * CROWDED_REACH), AllRound,
                    crowded, MOST_ROCKS_LEFT_OUT);
        }

        private static bool TryFindSpot(DiveFieldRocks field, List<DivePlaceGroup> taken, Plan plan, Vector2 range, Vector2 elevation,
            Vector2 empty, float mostBlocked) {
            DiveAsteroidFieldConfiguration configuration = field.Configuration;
            DivePlaceGroup group = plan.Group;
            Vector3 best = default;
            float bestCost = float.PositiveInfinity;
            for (int i = 0; i < SPOTS_TO_COMPARE; i++) {
                // The planned distance first, then anywhere in the kind's range.
                float distance = i < SPOTS_TO_COMPARE / 2
                    ? plan.Distance
                    : DiveFieldRandom.Range(field.Random, range.x, range.y);
                Vector3 spot = DiveFieldRandom.Direction(field.Random, elevation) * distance;
                float space = group.SpaceToMiddle(spot, configuration.InnerRadius);
                if (space < 0f || group.IsWithin(spot, configuration.OuterRadius) == false)
                    continue;

                float crowd = 0f;
                bool isClear = true;
                foreach (DivePlaceGroup other in taken) {
                    float between = group.SpaceTo(other, spot, empty.y);
                    isClear = between >= empty.x;
                    if (isClear == false)
                        break;

                    space = Mathf.Min(space, between);
                    crowd += 1f / (other.Position - spot).sqrMagnitude;
                }

                // Out of sight of every other place costs more than any crowd.
                float cost = crowd + Mathf.Max(space - empty.y, 0f);
                if (isClear == false || cost >= bestCost || group.HasRoom(field, spot, mostBlocked) == false)
                    continue;

                bestCost = cost;
                best = spot;
            }

            group.Position = best;
            return float.IsPositiveInfinity(bestCost) == false;
        }

        private static void ScatterGreys(DiveFieldRocks field, List<DivePlaceGroup> islands) {
            DiveAsteroidSizeClass[] classes = field.Configuration.SizeClasses;
            for (int classIndex = 0; classIndex < classes.Length; classIndex++) {
                if (classes[classIndex].IsUnbreakable == false)
                    continue;

                Vector2 share = classes[classIndex].DistanceShare;
                float nearest = field.Configuration.InnerRadius + classes[classIndex].MaxSize * 0.5f;
                var range = new Vector2(Mathf.Lerp(nearest, field.Configuration.OuterRadius, share.x),
                    Mathf.Lerp(nearest, field.Configuration.OuterRadius, share.y));
                int count = Mathf.RoundToInt(classes[classIndex].Count * field.Configuration.Places.GreyShare);
                for (int i = 0; i < count; i++)
                    TryPlaceSingle(field, islands, classIndex, range, AllRound);
            }
        }

        private static void Strew(DiveFieldRocks field, List<DivePlaceGroup> islands, IReadOnlyList<DivePlaceRocks> rocks,
            Vector2 distance) {
            foreach (DivePlaceRocks some in rocks) {
                int classIndex = field.Configuration.FindSizeClass(some.ClassName);
                int count = field.Random.Next(some.Count.x, some.Count.y + 1);
                for (int i = 0; i < count; i++)
                    TryPlaceSingle(field, islands, classIndex, distance, AllRound);
            }
        }

        // Anywhere in the range where it keeps the field's gap to every rock.
        private static bool TryPlaceSingle(DiveFieldRocks field, List<DivePlaceGroup> islands, int classIndex, Vector2 range,
            Vector2 elevation) {
            float size = DiveFieldRandom.Size(field.Random, field.Configuration.SizeClasses[classIndex]);
            var single = new DivePlaceGroup(new[] { new DivePlaceRock(Vector3.zero, size, classIndex) });
            for (int i = 0; i < SPOTS_FOR_SINGLE; i++) {
                // Between even by volume and even by distance: some are near the platform too.
                float distance = Mathf.Sqrt(DiveFieldRandom.Range(field.Random, range.x * range.x, range.y * range.y));
                Vector3 spot = DiveFieldRandom.Direction(field.Random, elevation) * distance;
                if (islands.TrueForAll(island => single.SpaceTo(island, spot, ISLAND_GAP) >= ISLAND_GAP)
                    && field.TryAdd(spot, size, classIndex))
                    return true;
            }

            return false;
        }

        // One random spot in each of the equal parts the range is cut into.
        private static float Even(System.Random random, Vector2 range, int index, int count) =>
            Mathf.Lerp(range.x, range.y, (index + (float)random.NextDouble()) / count);

        // A place or an island before it has its spot.
        private readonly struct Plan {
            public readonly DivePlaceGroup Group;
            public readonly float Distance;
            public readonly Vector2 Range;
            public readonly Vector2 Elevation;
            public readonly int Sector;

            public bool IsIsland => Sector == NO_SECTOR;

            public Plan(DivePlaceGroup group, float distance, Vector2 range, Vector2 elevation, int sector) {
                Group = group;
                Distance = distance;
                Range = range;
                Elevation = elevation;
                Sector = sector;
            }
        }
    }
}
