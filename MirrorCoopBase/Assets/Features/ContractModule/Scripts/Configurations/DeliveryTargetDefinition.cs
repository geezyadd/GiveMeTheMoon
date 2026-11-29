using UnityEngine;

namespace Features.ContractModule.Scripts.Configurations {
    // Where a contract's parcel must be brought. Each target type is its own asset class with its own server side
    // (added in a later stage); the contract and its reward only hear "the parcel was delivered".
    public abstract class DeliveryTargetDefinition : ScriptableObject {
        [SerializeField] private string _id;

        public string Id =>
            _id;
    }
}
