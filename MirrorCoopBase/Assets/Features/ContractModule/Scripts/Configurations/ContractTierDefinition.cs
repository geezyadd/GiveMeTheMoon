using System;
using System.Collections.Generic;
using UnityEngine;

namespace Features.ContractModule.Scripts.Configurations {
    // A difficulty tier of the board: from which run on it applies, how many offers the board shows, which contracts
    // it offers by weight and how their rewards scale.
    [Serializable]
    public sealed class ContractTierDefinition {
        [SerializeField, Min(0)] private int _minLoopIndex;
        [SerializeField] private ContractCountRange _offerCount = new(2, 3);
        [SerializeField] private List<ContractWeightedEntry<ContractDefinition>> _contracts = new();
        [SerializeField, Min(0f)] private float _rewardMultiplier = 1f;

        public int MinLoopIndex =>
            _minLoopIndex;

        public ContractCountRange OfferCount =>
            _offerCount;

        public IReadOnlyList<ContractWeightedEntry<ContractDefinition>> Contracts =>
            _contracts;

        public float RewardMultiplier =>
            _rewardMultiplier;
    }
}
