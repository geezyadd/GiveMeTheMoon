using System.Collections.Generic;
using Features.DiveModule.Places;

namespace Features.DiveModule.Sectors {
    // Picks what a sector holds for a crew (pure): its strewn rocks, then its kinds of places in turn until the rocks are
    // worth the sector's money. A place that would overshoot by more than half of itself is left out.
    public sealed class DiveSectorFill {
        private readonly DiveAsteroidFieldConfiguration _configuration;
        private readonly System.Random _random;
        private readonly DivePlaceBuilder _builder;

        public DiveSectorFill(DiveAsteroidFieldConfiguration configuration, System.Random random) {
            _configuration = configuration;
            _random = random;
            _builder = new DivePlaceBuilder(configuration, random);
        }

        // The size classes of the single rocks.
        public List<int> Singles(DiveSector sector, float crewFactor) {
            var singles = new List<int>();
            foreach (DivePlaceRocks some in sector.StrewnRocks) {
                int classIndex = _configuration.FindSizeClass(some.ClassName);
                int count = UnityEngine.Mathf.RoundToInt(_random.Next(some.Count.x, some.Count.y + 1) * crewFactor);
                for (int i = 0; i < count; i++)
                    singles.Add(classIndex);
            }

            return singles;
        }

        public List<DivePlaceGroup> Places(DiveSector sector, float crewFactor, IReadOnlyList<int> singles) {
            float missing = sector.MoneyPerPlayer * crewFactor;
            foreach (int single in singles)
                missing -= DiveRockWorth.Of(_configuration, single).Money;

            var places = new List<DivePlaceGroup>();
            int leftOutInARow = 0;
            for (int i = 0; leftOutInARow < sector.Places.Count; i++) {
                var place = new DivePlaceGroup(_builder.Build(sector.Places[i % sector.Places.Count]));
                float money = MoneyOf(place);
                if (money <= 0f || money * 0.5f > missing) {
                    leftOutInARow++;
                    continue;
                }

                leftOutInARow = 0;
                missing -= money;
                places.Add(place);
            }

            return places;
        }

        private float MoneyOf(DivePlaceGroup place) {
            float money = 0f;
            foreach (DivePlaceRock rock in place.Rocks)
                money += DiveRockWorth.Of(_configuration, rock.ClassIndex).Money;
            return money;
        }
    }
}
