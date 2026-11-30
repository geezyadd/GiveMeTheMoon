using UnityEngine;

namespace Features.ContractModule.Scripts.Configurations {
    // The POI is done once the crew picks up the hint lying on it; the hint comes from the pool.
    [CreateAssetMenu(fileName = "PoiObjective_HintPickup", menuName = "Configurations/ContractModule/" + nameof(HintPickupObjectiveDefinition))]
    public sealed class HintPickupObjectiveDefinition : PoiObjectiveDefinition, IHintPoolSource {
        [SerializeField] private HintPoolDefinition _hintPool;

        public HintPoolDefinition HintPool =>
            _hintPool;
    }
}
