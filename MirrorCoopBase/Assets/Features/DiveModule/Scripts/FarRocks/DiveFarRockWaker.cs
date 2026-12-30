using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule.FarRocks {
    // The server's way to have far rocks as objects at once: whatever acts on rocks away from the players (a bomb, the
    // laser's hops, a drone) calls it before it looks for them in DiveRockRegistry.
    public sealed class DiveFarRockWaker {
        private readonly DiveFarRockModel _model;
        private readonly DiveRockRegistry _rocks;
        private readonly DiveAsteroidFieldConfiguration _configuration;
        private DiveFarRocks _farRocks;

        public DiveFarRockWaker(DiveFarRockModel model, DiveRockRegistry rocks, DiveAsteroidFieldConfiguration configuration) {
            _model = model;
            _rocks = rocks;
            _configuration = configuration;
        }

        public bool IsReady => _farRocks != null;

        public void Attach(DiveFarRocks farRocks) =>
            _farRocks = farRocks;

        // False: another one is attached by now.
        public bool Detach(DiveFarRocks farRocks) {
            if (_farRocks != farRocks)
                return false;

            _farRocks = null;
            return true;
        }

        public void ServerWake(int slot) =>
            _farRocks.ServerWake(slot);

        // The rock is gone for good.
        public void ServerRemove(int slot) =>
            _farRocks.ServerRemove(slot);

        // Many at once: a peer gets the whole list anew in parts, not a message for each.
        public void ServerAdd(IReadOnlyList<DiveAsteroidPlacement> placements) =>
            _farRocks.ServerFill(placements);

        public void ServerRemove(IReadOnlyList<int> slots) =>
            _farRocks.ServerRemove(slots);

        public void ServerStore(DiveAsteroidHealth rock) =>
            _farRocks.ServerStore(rock);

        // Every rock whose centre is this close is an object now and stays one for this long.
        public void ServerKeepAwake(Vector3 center, float radius, float seconds) {
            if (IsReady == false)
                return;

            for (int slot = 0; slot < _model.SlotCount; slot++)
                if (_model.TryGet(slot, out DiveFarRock rock) && IsWithin(rock.Position, center, radius))
                    _farRocks.ServerWake(slot);

            for (int i = 0; i < _rocks.Rocks.Count; i++)
                if (IsWithin(_rocks.Rocks[i].transform.position, center, radius))
                    _rocks.Rocks[i].Rest.ServerKeepAwake(seconds);
        }

        // Makes an object of the breakable far rock nearest to the point, no farther than this from home and with no more
        // health than this; null when there is none.
        public DiveAsteroidHealth ServerWakeNearest(Vector3 from, Vector3 home, float reach, float maxHealth) {
            if (IsReady == false)
                return null;

            int nearest = -1;
            float nearestSquared = float.MaxValue;
            for (int slot = 0; slot < _model.SlotCount; slot++) {
                if (_model.TryGet(slot, out DiveFarRock rock) == false || IsWithin(rock.Position, home, reach) == false)
                    continue;

                float squared = (rock.Position - from).sqrMagnitude;
                if (squared >= nearestSquared || CanBreak(rock, maxHealth) == false)
                    continue;

                nearest = slot;
                nearestSquared = squared;
            }

            return nearest >= 0 ? _farRocks.ServerWake(nearest) : null;
        }

        private bool CanBreak(in DiveFarRock rock, float maxHealth) {
            DiveAsteroidSizeClass sizeClass = _configuration.SizeClasses[rock.SizeClassIndex];
            return sizeClass.IsUnbreakable == false
                && DiveAsteroidHealthRule.MaxHealth(sizeClass, rock.Size, _configuration.HealthPerMeter,
                    rock.VeinVariant == DiveAsteroidPlacement.NO_VEINS) <= maxHealth;
        }

        private static bool IsWithin(Vector3 point, Vector3 center, float radius) =>
            (point - center).sqrMagnitude <= radius * radius;
    }
}
