using System;
using System.Collections.Generic;

namespace Features.ShopModule.Scripts.Data {
    // What the local player could sell now: the removable modules installed on the ship, in socket order.
    public sealed class ShopSaleOfferModel {
        private readonly List<ShopSaleOffer> _offers = new List<ShopSaleOffer>();

        public IReadOnlyList<ShopSaleOffer> Offers => _offers;

        public event Action OnChanged;

        // Told only when something in the list differs, so the window does not rebuild its rows every frame.
        public void Set(IReadOnlyList<ShopSaleOffer> offers) {
            if (IsSame(offers))
                return;

            _offers.Clear();
            for (int i = 0; i < offers.Count; i++)
                _offers.Add(offers[i]);
            OnChanged?.Invoke();
        }

        private bool IsSame(IReadOnlyList<ShopSaleOffer> offers) {
            if (offers.Count != _offers.Count)
                return false;

            for (int i = 0; i < offers.Count; i++) {
                if (offers[i].Equals(_offers[i]) == false)
                    return false;
            }

            return true;
        }
    }
}
