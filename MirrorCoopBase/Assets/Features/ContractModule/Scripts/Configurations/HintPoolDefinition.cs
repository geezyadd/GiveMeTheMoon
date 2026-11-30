using System.Collections.Generic;
using UnityEngine;

namespace Features.ContractModule.Scripts.Configurations {
    // The hints a hint objective draws from, by weight.
    [CreateAssetMenu(fileName = "HintPool_", menuName = "Configurations/ContractModule/" + nameof(HintPoolDefinition))]
    public sealed class HintPoolDefinition : ScriptableObject {
        [SerializeField] private string _id;
        [SerializeField] private List<ContractWeightedEntry<HintDefinition>> _hints = new();

        public string Id =>
            _id;

        public IReadOnlyList<ContractWeightedEntry<HintDefinition>> Hints =>
            _hints;
    }
}
