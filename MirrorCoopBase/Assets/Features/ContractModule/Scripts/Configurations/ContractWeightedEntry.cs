using System;
using UnityEngine;

namespace Features.ContractModule.Scripts.Configurations {
    // One entry of a weighted pool: the asset and how often it is picked against the other entries.
    [Serializable]
    public sealed class ContractWeightedEntry<T> : IContractWeighted where T : ScriptableObject {
        [SerializeField] private T _item;
        [SerializeField, Min(0f)] private float _weight = 1f;

        public T Item =>
            _item;

        public float Weight =>
            _weight;

        public ContractWeightedEntry(T item, float weight) {
            _item = item;
            _weight = weight;
        }
    }
}
