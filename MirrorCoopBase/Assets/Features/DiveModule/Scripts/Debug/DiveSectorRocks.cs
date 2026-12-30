#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System.Collections.Generic;
using Features.DiveModule.FarRocks;
using Features.DiveModule.Pooling;
using Features.DiveModule.Sectors;
using UnityEngine;

namespace Features.DiveModule.Debugging {
    // Debug only, the server's: the crystal rocks by the sector they lie in now, to count what they still pay and to take
    // whole sectors away. The grey rocks and the props stay out of it: they are there to fly along.
    public sealed class DiveSectorRocks {
        private readonly DiveFarRockModel _farRocks;
        private readonly DiveFarRockWaker _waker;
        private readonly DiveRockRegistry _rocks;
        private readonly DiveSectorsConfiguration _sectors;
        private readonly DiveAsteroidFieldConfiguration _configuration;
        private readonly DiveFieldPlaceModel _place;
        private readonly DiveRockPool _pool;

        public DiveSectorRocks(DiveFarRockModel farRocks, DiveFarRockWaker waker, DiveRockRegistry rocks,
            DiveSectorsConfiguration sectors, DiveAsteroidFieldConfiguration configuration, DiveFieldPlaceModel place,
            DiveRockPool pool) {
            _pool = pool;
            _farRocks = farRocks;
            _waker = waker;
            _rocks = rocks;
            _sectors = sectors;
            _configuration = configuration;
            _place = place;
        }

        public bool IsReady => _waker.IsReady && _farRocks.RockCount > 0;

        // What every sector's rocks pay with all the pieces they fall apart into.
        public int[] CountMoney() {
            var worth = new int[_configuration.SizeClasses.Length];
            for (int i = 0; i < worth.Length; i++)
                worth[i] = DiveRockWorth.Of(_configuration, i).Money;

            var money = new int[_sectors.Sectors.Count];
            for (int slot = 0; slot < _farRocks.SlotCount; slot++)
                if (_farRocks.TryGet(slot, out DiveFarRock rock))
                    money[SectorOf(rock.Position)] += worth[rock.SizeClassIndex];

            foreach (DiveAsteroidHealth rock in _rocks.Rocks)
                if (IsOfField(rock))
                    money[SectorOf(rock.transform.position)] += worth[rock.Asteroid.SizeClassIndex];

            return money;
        }

        // Takes every crystal rock of the first so many sectors away; nobody gets anything for them.
        public int ServerSweep(int sectorCount) {
            int swept = 0;
            for (int slot = 0; slot < _farRocks.SlotCount; slot++) {
                if (_farRocks.TryGet(slot, out DiveFarRock rock) == false || SectorOf(rock.Position) >= sectorCount
                    || IsCrystal(rock.SizeClassIndex) == false)
                    continue;

                _waker.ServerRemove(slot);
                swept++;
            }

            foreach (DiveAsteroidHealth rock in new List<DiveAsteroidHealth>(_rocks.Rocks)) {
                if (IsOfField(rock) == false || SectorOf(rock.transform.position) >= sectorCount
                    || IsCrystal(rock.Asteroid.SizeClassIndex) == false)
                    continue;

                _pool.ServerRemove(rock);
                swept++;
            }

            return swept;
        }

        // The path out of the planet is no sector's.
        private static bool IsOfField(DiveAsteroidHealth rock) =>
            rock != null && rock.IsAlive && rock.Rest.IsKeptAsObject == false;

        private bool IsCrystal(int classIndex) =>
            DiveRockWorth.Of(_configuration, classIndex).Money > 0;

        private int SectorOf(Vector3 position) =>
            _sectors.SectorAt(Vector3.Distance(position, _place.Centre));
    }
}
#endif
