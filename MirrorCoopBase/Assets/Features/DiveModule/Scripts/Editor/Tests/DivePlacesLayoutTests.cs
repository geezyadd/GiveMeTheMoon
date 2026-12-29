using System.Collections.Generic;
using System.Linq;
using Features.DiveModule.Places;
using Features.DiveModule.Sectors;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Features.DiveModule.Editor.Tests {
    // The game's own field configuration, laid out as places in an empty space.
    public sealed class DivePlacesLayoutTests {
        private const string PATH =
            "Assets/Features/DiveModule/GameResources/Configurations/DiveAsteroidFieldConfiguration_Default.asset";
        private const string SECTORS_PATH =
            "Assets/Features/DiveModule/GameResources/Configurations/DiveSectorsConfiguration_Default.asset";
        private const float ZONE = 0.05f;
        // How far a sector's rocks may be off the money it is meant to hold.
        private const float MONEY_ZONE = 0.15f;

        private DiveAsteroidFieldConfiguration _configuration;
        private DiveSectorsConfiguration _sectors;

        [SetUp]
        public void SetUp() {
            _configuration = AssetDatabase.LoadAssetAtPath<DiveAsteroidFieldConfiguration>(PATH);
            _sectors = AssetDatabase.LoadAssetAtPath<DiveSectorsConfiguration>(SECTORS_PATH);
        }

        [Test]
        public void EveryPlaceNamesKindsOfRocksThereAre() {
            foreach (DivePlaceKind kind in _sectors.Sectors.SelectMany(sector => sector.Places)) {
                foreach (DivePlaceRocks rocks in kind.Rocks)
                    Assert.GreaterOrEqual(_configuration.FindSizeClass(rocks.ClassName), 0, kind.Name);
                if (string.IsNullOrEmpty(kind.BigRock) == false)
                    Assert.GreaterOrEqual(_configuration.FindSizeClass(kind.BigRock), 0, kind.Name);
            }
        }

        [Test]
        public void NearRocksAreUnbreakableOnesThereAre() {
            foreach (DivePlaceRocks rocks in _configuration.Places.NearRocks) {
                int index = _configuration.FindSizeClass(rocks.ClassName);
                Assert.GreaterOrEqual(index, 0, rocks.ClassName);
                Assert.IsTrue(_configuration.SizeClasses[index].IsUnbreakable, rocks.ClassName + " would not stay as an anchor");
            }
        }

        [Test]
        public void EveryPlaceMixesSizes() {
            foreach (DivePlaceKind kind in _sectors.Sectors.SelectMany(sector => sector.Places))
                Assert.GreaterOrEqual(kind.Rocks.Select(rocks => rocks.ClassName).Append(kind.BigRock).Distinct().Count(), 3, kind.Name);
        }

        [Test]
        public void ShapesKeepTheGap([Values] DivePlaceShape shape, [Values(1, 2, 3)] int seed, [Values(0f, 10f)] float spread) {
            float gap = spread > 0f ? 3f : 6f;
            var kind = new DivePlaceKind("Test", shape, "Crystal T3", new[] {
                new DivePlaceRocks("Crystal T0", new Vector2Int(9, 9)),
                new DivePlaceRocks("Crystal T1", new Vector2Int(5, 5)),
                new DivePlaceRocks("Crystal T2", new Vector2Int(3, 3))
            }, 6f, spread);
            List<DivePlaceRock> rocks = new DivePlaceBuilder(_configuration, new System.Random(seed)).Build(kind);

            Assert.AreEqual(18, rocks.Count);
            for (int i = 0; i < rocks.Count; i++)
                for (int j = 0; j < i; j++)
                    Assert.GreaterOrEqual(Vector3.Distance(rocks[i].Offset, rocks[j].Offset)
                        - (rocks[i].Size + rocks[j].Size) * 0.5f, gap - ZONE, $"rocks {i} and {j}");
        }

        [Test]
        public void EveryPlaceAndIslandFindsRoom([Values(1, 2, 3, 4)] int players, [Values(1, 2, 3)] int seed) {
            DivePlacesResult result = Build(seed, players);

            Assert.AreEqual(0, result.PlacesWithNoRoom);
            Assert.AreEqual(_configuration.Places.IslandCount, result.Islands.Count);
        }

        [Test]
        public void RocksStayInTheField([Values(1, 2, 3)] int seed) {
            foreach (DiveAsteroidPlacement rock in Build(seed, 4).Rocks) {
                Assert.GreaterOrEqual(rock.Position.magnitude - rock.Size * 0.5f, _configuration.InnerRadius - ZONE);
                Assert.LessOrEqual(rock.Position.magnitude, _configuration.OuterRadius + ZONE);
            }
        }

        [Test]
        public void NoRockLiesOnAnIsland([Values(1, 2, 3)] int seed) {
            DivePlacesResult result = Build(seed, 4);
            foreach (Vector3 island in result.Islands)
                foreach (DiveAsteroidPlacement rock in result.Rocks)
                    Assert.Greater(Vector3.Distance(island, rock.Position), _configuration.Places.IslandRadius);
        }

        [Test]
        public void EverySectorHoldsItsMoneyForTheCrew([Values(1, 2, 3, 4)] int players, [Values(1, 2, 3)] int seed) {
            DivePlacesResult result = Build(seed, players);
            for (int i = 0; i < _sectors.Sectors.Count; i++) {
                float meant = _sectors.Sectors[i].MoneyPerPlayer * _sectors.CrewFactor(players);
                Assert.AreEqual(meant, result.SectorMoney[i], meant * MONEY_ZONE, _sectors.Sectors[i].Name);
            }
        }

        // A calm start: rocks to break right by the platform, in sight from its deck, for everybody.
        [Test]
        public void EveryPlayerHasRocksRightByThePlatform([Values(1, 2, 3, 4)] int players, [Values(1, 2, 3)] int seed) {
            const float NEAR = 36f;
            const int PER_PLAYER = 20;
            int near = Build(seed, players).Rocks.Count(rock => _configuration.SizeClasses[rock.SizeClassIndex].CrystalCount > 0
                && rock.Position.magnitude < NEAR && rock.Position.y > -NEAR * 0.5f);

            Assert.GreaterOrEqual(near, PER_PLAYER * players);
        }

        [Test]
        public void SectorsFollowOneAnotherOutwardInsideTheField() {
            for (int i = 0; i < _sectors.Sectors.Count; i++) {
                Vector2 distance = _sectors.Sectors[i].Distance;
                Assert.Less(distance.x, distance.y);
                Assert.LessOrEqual(distance.y, _configuration.OuterRadius);
                if (i > 0)
                    Assert.GreaterOrEqual(distance.x, _sectors.Sectors[i - 1].Distance.y);
            }
        }

        [Test]
        public void ARocksWorthCountsThePiecesItFallsApartInto() {
            int small = _configuration.FindSizeClass("Crystal T0");
            int big = _configuration.FindSizeClass("Crystal T1");
            DiveAsteroidSizeClass rock = _configuration.SizeClasses[big];

            Assert.AreEqual(rock.CrystalCount * rock.CrystalPrice + rock.ShardCount * DiveRockWorth.Of(_configuration, small).Money,
                DiveRockWorth.Of(_configuration, big).Money);
            Assert.AreEqual(rock.Experience + rock.ShardCount * DiveRockWorth.Of(_configuration, small).Experience,
                DiveRockWorth.Of(_configuration, big).Experience);
        }

        [Test]
        public void ABiggerCrewNeedsMoreExperience() {
            int[] one = _sectors.TierExperience(1);
            int[] four = _sectors.TierExperience(4);
            for (int i = 0; i < one.Length; i++)
                Assert.AreEqual(one[i] * _sectors.CrewFactor(4), four[i], 1f);
        }

        [Test]
        public void SameSeedSameField() {
            List<DiveAsteroidPlacement> first = Build(5, 2).Rocks;
            CollectionAssert.AreEqual(first.Select(rock => rock.Position), Build(5, 2).Rocks.Select(rock => rock.Position));
            CollectionAssert.AreNotEqual(first.Select(rock => rock.Position), Build(6, 2).Rocks.Select(rock => rock.Position));
        }

        private DivePlacesResult Build(int seed, int players) =>
            new DivePlacesLayout().Build(_configuration, _sectors, Vector3.zero, 3, seed, players);
    }
}
