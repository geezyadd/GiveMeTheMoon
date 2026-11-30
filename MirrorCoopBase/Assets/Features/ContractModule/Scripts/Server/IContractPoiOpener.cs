using Features.ContractModule.Data;

namespace Features.ContractModule.Scripts.Server {
    public interface IContractPoiOpener {
        // Puts the active contract's point at this index into the field where it stands with this status (Open: on the
        // sonar; Hinted: found by its constellation): its platform and what fills it.
        public void ServerOpen(int pointIndex, ContractPoiStatus status);
        // The contract's parcel point opens (on the sonar, with its parcel); nothing while it is not closed.
        public void ServerOpenParcelPoint();
        // Forgets the hints laid out for the contract (a new field or contract starts over).
        public void ServerReset();
    }
}
