using System;
using System.Collections.Generic;
using Features.HintModule.Contracts;
using Features.ShopModule.Scripts.Network;
using Mirror;

namespace Features.ShopModule.Scripts.UI {
    // The kiosk's hint while another player has the shop open: it is busy. Otherwise the kiosk's own hints.
    public sealed class ShopKioskHintProvider : IHintStateProvider {
        // Nothing to announce: the kiosk becomes unusable or usable at the same moment, which refreshes the hints.
        public event Action OnStateChanged {
            add { }
            remove { }
        }

        public bool TrySelect(InteractionHint hint, List<HintType> selected) {
            if (hint.TryGetComponent(out ShopKioskInteractable kiosk) == false || NetworkClient.localPlayer == null
                || NetworkClient.localPlayer.TryGetComponent(out ShopCustomer customer) == false
                || customer.IsWaitingAt(kiosk) == false)
                return false;

            selected.Add(HintType.ShopBusy);
            return true;
        }
    }
}
