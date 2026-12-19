using UnityEngine;

namespace Features.ShopModule.Scripts.Data {
    // The kiosk a player opened the shop at, as the server saw it.
    public readonly struct ShopKioskVisit {
        public ShopKioskVisit(Transform kiosk, Transform deliveryPoint, Transform throwWindow, bool worksInFlight) {
            Kiosk = kiosk;
            DeliveryPoint = deliveryPoint;
            ThrowWindow = throwWindow;
            WorksInFlight = worksInFlight;
        }

        // Null once the pad of the kiosk is destroyed.
        public Transform Kiosk { get; }
        public Transform DeliveryPoint { get; }
        // Null when the kiosk lays bought items at its delivery point.
        public Transform ThrowWindow { get; }
        public bool WorksInFlight { get; }
    }
}
