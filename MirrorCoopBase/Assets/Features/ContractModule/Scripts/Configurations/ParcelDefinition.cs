using UnityEngine;

namespace Features.ContractModule.Scripts.Configurations {
    // The parcel crate of a contract; its prefab is filled in with the parcel stage.
    [CreateAssetMenu(fileName = "Parcel_", menuName = "Configurations/ContractModule/" + nameof(ParcelDefinition))]
    public sealed class ParcelDefinition : ScriptableObject {
        [SerializeField] private string _id;
        [SerializeField] private GameObject _prefab;

        public string Id =>
            _id;

        public GameObject Prefab =>
            _prefab;
    }
}
