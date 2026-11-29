using UnityEngine;

namespace Features.ContractModule.Scripts.Configurations {
    // The parcel goes onto the receiver stand of the destination station.
    [CreateAssetMenu(fileName = "DeliveryTarget_StationReceiver", menuName = "Configurations/ContractModule/" + nameof(StationReceiverDeliveryTargetDefinition))]
    public sealed class StationReceiverDeliveryTargetDefinition : DeliveryTargetDefinition {
    }
}
