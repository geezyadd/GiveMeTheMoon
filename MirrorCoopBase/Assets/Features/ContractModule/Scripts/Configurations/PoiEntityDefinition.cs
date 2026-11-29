using System.Collections.Generic;
using UnityEngine;

namespace Features.ContractModule.Scripts.Configurations {
    // Something a POI slot can hold (a trap, a hint, decor): its prefab, the slot tags it fits, how often it is
    // picked and from which run on it may appear.
    [CreateAssetMenu(fileName = "PoiEntity_", menuName = "Configurations/ContractModule/" + nameof(PoiEntityDefinition))]
    public sealed class PoiEntityDefinition : ScriptableObject, IContractWeighted {
        [SerializeField] private string _id;
        [SerializeField] private GameObject _prefab;
        [SerializeField] private List<PoiTag> _tags = new();
        [SerializeField, Min(0f)] private float _weight = 1f;
        [SerializeField, Min(0)] private int _minLoopIndex;

        public string Id =>
            _id;

        public GameObject Prefab =>
            _prefab;

        public IReadOnlyList<PoiTag> Tags =>
            _tags;

        public float Weight =>
            _weight;

        public int MinLoopIndex =>
            _minLoopIndex;
    }
}
