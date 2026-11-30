using System.Collections.Generic;
using Features.ConstellationModule.Scripts.Configurations;
using Features.ConstellationModule.Scripts.Definitions;
using Features.FlightFieldModule.Contracts;
using UnityEngine;

namespace Features.ContractModule.Scripts.Core {
    // Every catalog constellation as a direction in the world: the middle of its stars turned by the sky frame, the
    // same from anywhere in the field (the sky is infinitely far and a world shift does not move it). Worked out once:
    // the catalog and the sky do not change in a session.
    public sealed class ContractConstellations : IContractConstellations {
        private readonly ConstellationCatalog _constellationCatalog;
        private readonly CelestialSkyFrameConfiguration _celestialSkyFrameConfiguration;
        private readonly List<FieldPoiDirection> _directions = new();

        public IReadOnlyList<FieldPoiDirection> Directions {
            get {
                if (_directions.Count == 0)
                    Collect();

                return _directions;
            }
        }

        public ContractConstellations(ConstellationCatalog constellationCatalog, CelestialSkyFrameConfiguration celestialSkyFrameConfiguration) {
            _constellationCatalog = constellationCatalog;
            _celestialSkyFrameConfiguration = celestialSkyFrameConfiguration;
        }

        public bool TryGetDirection(string constellationId, out Vector3 direction) {
            foreach (FieldPoiDirection candidate in Directions) {
                if (candidate.Id != constellationId)
                    continue;

                direction = candidate.WorldDirection;
                return true;
            }

            direction = default;
            return false;
        }

        public string GetDisplayName(string constellationId) {
            foreach (ConstellationDefinition constellation in _constellationCatalog.Constellations) {
                if (constellation != null && constellation.Id == constellationId)
                    return constellation.DisplayName;
            }

            return constellationId;
        }

        private void Collect() {
            Quaternion toWorld = _celestialSkyFrameConfiguration.CelestialToWorld;
            foreach (ConstellationDefinition constellation in _constellationCatalog.Constellations) {
                if (constellation == null || constellation.Stars.Count == 0)
                    continue;

                _directions.Add(new FieldPoiDirection(constellation.Id, toWorld * constellation.CelestialMiddle));
            }
        }
    }
}
