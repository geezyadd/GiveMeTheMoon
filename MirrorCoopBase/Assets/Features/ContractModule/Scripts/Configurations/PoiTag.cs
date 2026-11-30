using UnityEngine;

namespace Features.ContractModule.Scripts.Configurations {
    // A tag of POI slots and entities (Trap, Hint, Decor...): a new tag is a new asset, not a code change.
    [CreateAssetMenu(fileName = "PoiTag_", menuName = "Configurations/ContractModule/" + nameof(PoiTag))]
    public sealed class PoiTag : ScriptableObject {
        [SerializeField] private string _id;

        public string Id =>
            _id;
    }
}
