using System.Collections.Generic;
using Features.ContractModule.Data;
using Features.ContractModule.Scripts.Configurations;
using UnityEngine;

namespace Features.ContractModule.Scripts.Core {
    // Mixes a contract's regular POI variants from its seed (the same contract offer plans the same points) and puts
    // the parcel point last. A pool the rules run out of gives fewer regular points.
    public sealed class ContractPoiPlanner : IContractPoiPlanner {
        private readonly IPoiVariantMixer _poiVariantMixer;

        public ContractPoiPlanner(IPoiVariantMixer poiVariantMixer) =>
            _poiVariantMixer = poiVariantMixer;

        public List<ContractPoiState> Plan(ContractDefinition contract, int seed, int regularCount) {
            List<PoiVariantDefinition> regular = _poiVariantMixer.Mix(contract.PoiVariants, contract.MixingRules, regularCount, new System.Random(seed));
            List<ContractPoiState> points = new(regular.Count + 1);
            foreach (PoiVariantDefinition variant in regular)
                points.Add(Closed(variant, ContractPoiRole.Regular));

            points.Add(Closed(contract.ParcelPointVariant, ContractPoiRole.Parcel));
            return points;
        }

        private static ContractPoiState Closed(PoiVariantDefinition variant, ContractPoiRole role) =>
            new(variant.Id, Vector3.zero, role, ContractPoiStatus.Closed);
    }
}
