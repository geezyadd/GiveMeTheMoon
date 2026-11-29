using UnityEngine;

namespace Features.ContractModule.Scripts.Configurations {
    // The parcel crate of a contract: a Mirror prefab with a Grabbable and a ContractParcel at its root, carried in the
    // hands (not stored in the inventory), and the slot tag of the parcel point's platform it is laid out on.
    [CreateAssetMenu(fileName = "Parcel_", menuName = "Configurations/ContractModule/" + nameof(ParcelDefinition))]
    public sealed class ParcelDefinition : ScriptableObject {
        [SerializeField] private string _id;
        [SerializeField] private GameObject _prefab;
        [Tooltip("The parcel lies in the first slot with this tag on the parcel point's platform (none: on the platform's root).")]
        [SerializeField] private PoiTag _slotTag;
        [Tooltip("How far above the slot the crate's middle is laid out, m (the slot is on the ground).")]
        [SerializeField, Min(0f)] private float _layOutHeight = 0.6f;

        public string Id =>
            _id;

        public GameObject Prefab =>
            _prefab;

        public PoiTag SlotTag =>
            _slotTag;

        public float LayOutHeight =>
            _layOutHeight;
    }
}
