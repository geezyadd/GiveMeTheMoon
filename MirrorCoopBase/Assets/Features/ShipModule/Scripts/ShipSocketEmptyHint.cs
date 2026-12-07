using Features.GrabModule.Scripts;
using Mirror;
using UnityEngine;

namespace Features.ShipModule.Scripts {
    // An empty socket's hint: its volume is aimed at only while the socket is empty, and its tooltip says what the
    // socket takes (a bought module is installed by the shop). A socket with a module shows no hint: only the module's
    // own targets (a seat, a console) are aimed at there. Nothing is used here.
    public sealed class ShipSocketEmptyHint : InteractableBase {
        [SerializeField] private ShipSocket _socket;
        [SerializeField] private Collider _volume;

        public override bool CanUse(NetworkIdentity user, GrabController grab) => false;

        private void OnEnable() {
            _socket.OnInstallChanged += Refresh;
            Refresh();
        }

        private void OnDisable() =>
            _socket.OnInstallChanged -= Refresh;

        private void Refresh() =>
            _volume.enabled = _socket.IsOccupied == false;
    }
}
