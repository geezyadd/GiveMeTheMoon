using System.Collections.Generic;
using UnityEngine;

namespace Features.ContractModule.Scripts.Configurations {
    // Every difficulty tier of the contract board; a run uses the tier with the largest MinLoopIndex not above its
    // loop index.
    [CreateAssetMenu(fileName = nameof(ContractTierCatalog) + "_Default", menuName = "Configurations/ContractModule/" + nameof(ContractTierCatalog))]
    public sealed class ContractTierCatalog : ScriptableObject {
        [SerializeField] private List<ContractTierDefinition> _tiers = new();

        public IReadOnlyList<ContractTierDefinition> Tiers =>
            _tiers;
    }
}
