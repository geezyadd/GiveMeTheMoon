using System.Collections.Generic;
using Features.ContractModule.Data;
using Features.ContractModule.Scripts.Configurations;
using Features.FlightFieldModule.Contracts;
using UnityEngine;

namespace Features.ContractModule.Scripts.Core {
    // Mixes a contract's regular POI variants from its seed and the mixing conditions (the same offer for the same live
    // players and flight plans the same points), adds its observatories (then every regular point gets its own
    // constellation, from the seed too) and puts the parcel point last. A pool with no available variant gives no
    // regular points.
    public sealed class ContractPoiPlanner : IContractPoiPlanner {
        private const int CONSTELLATION_SEED_SALT = 0x2C6B1D;

        private readonly IPoiVariantMixer _poiVariantMixer;
        private readonly IContractConstellations _contractConstellations;

        public ContractPoiPlanner(IPoiVariantMixer poiVariantMixer, IContractConstellations contractConstellations) {
            _poiVariantMixer = poiVariantMixer;
            _contractConstellations = contractConstellations;
        }

        public List<ContractPoiState> Plan(ContractDefinition contract, int seed, int regularCount, PoiMixingConditions conditions) {
            List<PoiVariantDefinition> regular = _poiVariantMixer.Mix(contract.PoiVariants, contract.MixingRules, regularCount, conditions, new System.Random(seed));
            List<ContractPoiState> points = new(regular.Count + contract.ObservatoryCount + 1);
            foreach (PoiVariantDefinition variant in regular)
                points.Add(Closed(variant, ContractPoiRole.Regular));

            if (contract.HasObservatories) {
                AssignConstellations(points, seed);
                for (int i = 0; i < contract.ObservatoryCount; i++)
                    points.Add(Closed(contract.ObservatoryVariant, ContractPoiRole.Observatory));
            }

            points.Add(Closed(contract.ParcelPointVariant, ContractPoiRole.Parcel));
            return points;
        }

        // Different constellations while there are enough of them.
        private void AssignConstellations(List<ContractPoiState> points, int seed) {
            System.Random random = new(unchecked(seed ^ CONSTELLATION_SEED_SALT));
            List<string> left = new();
            for (int i = 0; i < points.Count; i++) {
                if (left.Count == 0) {
                    foreach (FieldPoiDirection constellation in _contractConstellations.Directions)
                        left.Add(constellation.Id);
                }

                int pick = random.Next(left.Count);
                ContractPoiState point = points[i];
                point.ConstellationId = left[pick];
                points[i] = point;
                left.RemoveAt(pick);
            }
        }

        private static ContractPoiState Closed(PoiVariantDefinition variant, ContractPoiRole role) =>
            new(variant.Id, Vector3.zero, role, ContractPoiStatus.Closed);
    }
}
