using System.Collections.Generic;
using UnityEngine;

namespace Features.OxygenModule.Scripts {
    // The balls of air in the scene and whether there is air at a point. Away from all of them (a platform without a
    // bubble, the lobby) standing on a platform gives air.
    public sealed class AirZones {
        private readonly List<AirZone> _zones = new();

        public void Add(AirZone zone) =>
            _zones.Add(zone);

        public void Remove(AirZone zone) =>
            _zones.Remove(zone);

        public bool IsNearShop(Vector3 point) {
            foreach (AirZone zone in _zones) {
                if (zone.IsShop && Vector3.Distance(point, zone.transform.position) <= zone.Radius)
                    return true;
            }

            return false;
        }

        // The middle of the shop's air; false where there is no shop.
        public bool TryFindShop(out Vector3 place) {
            foreach (AirZone zone in _zones) {
                if (zone.IsShop == false)
                    continue;

                place = zone.transform.position;
                return true;
            }

            place = default;
            return false;
        }

        public bool HasAir(Vector3 point, bool isOnPlatform) {
            bool isOwned = false;
            foreach (AirZone zone in _zones) {
                float distance = Vector3.Distance(point, zone.transform.position);
                if (distance <= zone.Radius)
                    return true;

                isOwned |= distance <= zone.OwnedRadius;
            }

            return isOwned == false && isOnPlatform;
        }
    }
}
