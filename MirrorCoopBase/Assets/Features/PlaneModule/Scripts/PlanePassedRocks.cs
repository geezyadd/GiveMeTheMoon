using System.Collections.Generic;
using Features.DiveModule;
using Features.DiveModule.Pooling;
using UnityEngine;

namespace Features.PlaneModule {
    // The rocks a plane went through and no longer touches. A broken rock's colliders come back with another rock (DiveRockPool),
    // and Unity keeps two colliders apart even after one was switched off: once the rock is gone, the plane touches them again.
    public sealed class PlanePassedRocks {
        private readonly List<(DiveRockTicket Rock, Collider[] Colliders)> _rocks = new();
        private readonly PlaneVehicle _vehicle;

        public PlanePassedRocks(PlaneVehicle vehicle) =>
            _vehicle = vehicle;

        public void Add(DiveAsteroidHealth rock, Collider[] colliders) =>
            _rocks.Add((new DiveRockTicket(rock), colliders));

        // Every physics step.
        public void DropGone() {
            for (int i = _rocks.Count - 1; i >= 0; i--) {
                if (_rocks[i].Rock.IsThere)
                    continue;

                _vehicle.SetTouches(_rocks[i].Colliders, true);
                _rocks.RemoveAt(i);
            }
        }
    }
}
