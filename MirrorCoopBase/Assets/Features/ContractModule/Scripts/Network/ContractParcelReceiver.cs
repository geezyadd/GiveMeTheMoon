using Features.ContractModule.Scripts.Configurations;
using UnityEngine;

namespace Features.ContractModule.Scripts.Network {
    // A place a parcel is delivered to (the station's receiver stand on every landing pad): its trigger collider is the
    // drop zone, its target says which contracts' parcels it takes. The parcel checks for it (the pads are not
    // injected, the parcel is).
    public sealed class ContractParcelReceiver : MonoBehaviour {
        [SerializeField] private DeliveryTargetDefinition _target;

        public DeliveryTargetDefinition Target => _target;
    }
}
