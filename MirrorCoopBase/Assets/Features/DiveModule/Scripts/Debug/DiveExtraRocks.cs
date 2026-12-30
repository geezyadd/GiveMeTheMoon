#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System.Collections.Generic;
using Features.DiveModule.FarRocks;
using Features.DiveModule.Pooling;
using UnityEngine;

namespace Features.DiveModule.Debugging {
    // Debug only, the server's: puts a lot of rocks more into the field, scattered evenly, of the kinds and sizes it has,
    // and takes them out again.
    public sealed class DiveExtraRocks {
        private const int TRIES_PER_ROCK = 10;
        private const float LEAST_SIZE_SHARE = 0.95f;

        private readonly DiveFarRockModel _farRocks;
        private readonly DiveExtraRocksModel _extraRocks;
        private readonly DiveFarRockWaker _waker;
        private readonly DiveRockRegistry _rocks;
        private readonly DiveRockPool _pool;
        private readonly DiveAsteroidFieldConfiguration _configuration;
        private readonly DiveFieldPlaceModel _place;

        public DiveExtraRocks(DiveFarRockModel farRocks, DiveExtraRocksModel extraRocks, DiveFarRockWaker waker,
            DiveRockRegistry rocks, DiveRockPool pool, DiveAsteroidFieldConfiguration configuration, DiveFieldPlaceModel place) {
            _farRocks = farRocks;
            _extraRocks = extraRocks;
            _waker = waker;
            _rocks = rocks;
            _pool = pool;
            _configuration = configuration;
            _place = place;
        }

        public bool IsReady => _waker.IsReady && _farRocks.RockCount > 0;

        public void ServerAdd() {
            List<DiveFarRock> patterns = CollectFarRocks();
            DiveExtraRockPlaces places = CreatePlaces(patterns);
            var added = new List<DiveAsteroidPlacement>(_configuration.ExtraRocks);
            for (int tries = _configuration.ExtraRocks * TRIES_PER_ROCK; tries > 0 && added.Count < _configuration.ExtraRocks; tries--) {
                DiveFarRock pattern = patterns[Random.Range(0, patterns.Count)];
                float size = pattern.Size * Random.Range(LEAST_SIZE_SHARE, 1f);
                Vector3 position = PickPlace();
                if (places.IsFree(position, size) == false || IsOffOtherThings(position, size) == false
                    || _extraRocks.Add(size) == false)
                    continue;

                places.Take(position, size);
                added.Add(new DiveAsteroidPlacement(position, size, Random.rotationUniform, pattern.ShapeIndex, pattern.SizeClassIndex));
            }

            _waker.ServerAdd(added);
        }

        // Broken ones are gone already, their pieces stay.
        public void ServerRemove() {
            var slots = new List<int>();
            for (int slot = 0; slot < _farRocks.SlotCount; slot++)
                if (_farRocks.TryGet(slot, out DiveFarRock rock) && _extraRocks.Contains(rock.Size))
                    slots.Add(slot);

            _waker.ServerRemove(slots);
            foreach (DiveAsteroidHealth rock in new List<DiveAsteroidHealth>(_rocks.Rocks))
                if (rock != null && rock.IsAlive && _extraRocks.Contains(rock.transform.localScale.x))
                    _pool.ServerRemove(rock);

            _extraRocks.Clear();
        }

        private List<DiveFarRock> CollectFarRocks() {
            var rocks = new List<DiveFarRock>(_farRocks.RockCount);
            for (int slot = 0; slot < _farRocks.SlotCount; slot++)
                if (_farRocks.TryGet(slot, out DiveFarRock rock))
                    rocks.Add(rock);

            return rocks;
        }

        private DiveExtraRockPlaces CreatePlaces(List<DiveFarRock> farRocks) {
            float widest = 0f;
            foreach (DiveFarRock rock in farRocks)
                widest = Mathf.Max(widest, rock.Size);
            foreach (DiveAsteroidHealth rock in _rocks.Rocks)
                widest = Mathf.Max(widest, rock.transform.localScale.x);

            var places = new DiveExtraRockPlaces(widest, _configuration.MinGap);
            foreach (DiveFarRock rock in farRocks)
                places.Take(rock.Position, rock.Size);
            foreach (DiveAsteroidHealth rock in _rocks.Rocks)
                places.Take(rock.transform.position, rock.transform.localScale.x);

            return places;
        }

        // Evenly through the field's ball.
        private Vector3 PickPlace() =>
            _place.Centre + Random.insideUnitSphere * _configuration.OuterRadius;

        // The shop, the islands, the planet's remains, the players.
        private bool IsOffOtherThings(Vector3 position, float size) =>
            (position - _place.Centre).magnitude - size * 0.5f > _configuration.InnerRadius
            && Physics.CheckSphere(position, size * 0.5f + _configuration.MinGap, Physics.AllLayers, QueryTriggerInteraction.Ignore) == false;
    }
}
#endif
