using Features.ContractModule.Data;
using Features.ContractModule.Scripts.Configurations;

namespace Features.ContractModule.Scripts.Core {
    // Whether a parcel put on a delivery target settles its contract: the contract is the active one and not settled,
    // the target is the contract's, and the crew has flown on (the run's loop is past the contract's) and stands at a
    // station (Build).
    public static class ContractDeliveryRule {
        public static bool CanDeliver(bool hasContract, ContractParcelState parcelState, DeliveryTargetDefinition contractTarget,
                                      DeliveryTargetDefinition receiverTarget, bool isAtStation, int runLoopIndex, int contractLoopIndex) =>
            hasContract
            && parcelState != ContractParcelState.Delivered
            && parcelState != ContractParcelState.Lost
            && contractTarget != null
            && contractTarget == receiverTarget
            && isAtStation
            && runLoopIndex > contractLoopIndex;
    }
}
