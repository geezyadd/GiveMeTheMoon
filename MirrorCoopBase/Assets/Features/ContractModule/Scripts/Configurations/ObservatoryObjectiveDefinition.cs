using UnityEngine;

namespace Features.ContractModule.Scripts.Configurations {
    // An observatory is done once the crew has loaded every card of the contract and found their constellations.
    [CreateAssetMenu(fileName = "PoiObjective_Observatory", menuName = "Configurations/ContractModule/" + nameof(ObservatoryObjectiveDefinition))]
    public sealed class ObservatoryObjectiveDefinition : PoiObjectiveDefinition {
    }
}
