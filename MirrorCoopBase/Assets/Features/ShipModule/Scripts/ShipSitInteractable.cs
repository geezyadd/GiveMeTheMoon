using System;
using Features.GrabModule.Scripts;
using Mirror;
using UnityEngine;

namespace Features.ShipModule.Scripts {
    public sealed class ShipSitInteractable : InteractableBase {
        [SerializeField] private ShipSocket _socket;
        [SerializeField] private ShipBase _ship;
        [Tooltip("The aim volume of this seat: on only while a module stands in the socket, so an empty socket shows no seat.")]
        [SerializeField] private Collider _volume;

        private void OnEnable() {
            if (_socket == null || _volume == null)
                return;

            _socket.OnInstallChanged += RefreshVolume;
            RefreshVolume();
        }

        private void OnDisable() {
            if (_socket != null)
                _socket.OnInstallChanged -= RefreshVolume;
        }

        private void RefreshVolume() =>
            _volume.enabled = _socket.IsOccupied;

        public override bool CanUse(NetworkIdentity user, GrabController grab) {
            if (_socket == null || _socket.IsSittable == false)
                return false;

            if (grab != null && grab.IsHolding)
                return false;

            // Standing up is the leave button (Q, ShipRider), at every seat alike; the seat only sits a player down.
            return _socket.HasOccupant == false;
        }

        // A station that hides sitting down and standing up (the helm) sends the request itself.
        public override void OwnerUse(Action send) {
            if (_socket != null && _socket.Station is ISeatStationCoveredUse coveredUse)
                coveredUse.OwnerUseCovered(send);
            else
                send();
        }

        public override void ServerUse(NetworkIdentity user, GrabController grab) {
            if (_socket == null || _ship == null || user == null)
                return;

            ShipRider rider = user.GetComponent<ShipRider>();
            if (rider == null)
                return;

            if (_socket.IsHeldBy(rider.Key) == false)
                _ship.Seats.ServerTrySit(rider, _socket);
        }
    }
}
