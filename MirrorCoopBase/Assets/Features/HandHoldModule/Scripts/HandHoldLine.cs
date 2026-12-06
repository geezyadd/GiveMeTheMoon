using UnityEngine;

namespace Features.HandHoldModule {
    // On every peer: a line between the two chests while this player leads a grip; hidden otherwise.
    public sealed class HandHoldLine : MonoBehaviour {
        private const int POINT_COUNT = 2;

        [SerializeField] private PlayerHandHold _handHold;
        [SerializeField] private LineRenderer _line;

        private void Awake() {
            _line.useWorldSpace = true;
            _line.positionCount = POINT_COUNT;
            _line.enabled = false;
        }

        private void LateUpdate() {
            bool isShown = TryGetPartnerChest(out Transform partnerChest);
            _line.enabled = isShown;
            if (isShown == false)
                return;

            _line.SetPosition(0, _handHold.Chest.transform.position);
            _line.SetPosition(1, partnerChest.position);
        }

        private bool TryGetPartnerChest(out Transform partnerChest) {
            partnerChest = null;
            if (_handHold.IsPairLead == false || _handHold.TryGetPartner(out PlayerHandHold partner) == false)
                return false;

            if (partner.Chest == null || _handHold.Chest == null)
                return false;

            partnerChest = partner.Chest.transform;
            return true;
        }
    }
}
