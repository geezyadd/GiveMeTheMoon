using Features.ShipModule.Scripts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.WatcherModule.Body {
    // A watcher is a child of the ship on every peer: the server spawns it under the ship, a remote client puts its copy
    // under its own ship when it appears. Its synced pose is in ship space (the NetworkTransform's local space), so it
    // stays with the ship however fast it flies, with no lag of its own.
    public sealed class WatcherShipMount : NetworkBehaviour {
        private const string NO_SHIP = "[Watcher] A watcher appeared on a client with no ship bound: it cannot be shown in ship space.";

        private IShipClientBindingModel _shipClientBindingModel;

        [Inject]
        private void InjectDependencies(IShipClientBindingModel shipClientBindingModel) =>
            _shipClientBindingModel = shipClientBindingModel;

        public override void OnStartClient() {
            if (isServer)
                return;

            ShipBase ship = _shipClientBindingModel.Ship;
            if (ship == null) {
                Debug.LogError(NO_SHIP, this);
                return;
            }

            transform.SetParent(ship.transform, false);
        }
    }
}
