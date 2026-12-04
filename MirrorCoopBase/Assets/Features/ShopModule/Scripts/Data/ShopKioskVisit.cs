using UnityEngine;

namespace Features.ShopModule.Scripts.Data {
    // The kiosk a player opened the shop at, as the server saw it.
    public readonly struct ShopKioskVisit {
        public ShopKioskVisit(Transform kiosk, Transform deliveryPoint, bool worksInFlight) {
            Kiosk = kiosk;
            DeliveryPoint = deliveryPoint;
            WorksInFlight = worksInFlight;
        }

        // Null once the pad of the kiosk is destroyed.
        public Transform Kiosk { get; }
        public Transform DeliveryPoint { get; }
        public bool WorksInFlight { get; }
    }
}
