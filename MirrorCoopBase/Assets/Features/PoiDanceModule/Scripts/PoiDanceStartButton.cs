using Features.GrabModule.Scripts;
using Mirror;
using UnityEngine;

namespace Features.PoiDanceModule {
    // The button at the floor's edge: E starts the dance when every live player stands on the floor (the server checks
    // it again).
    public sealed class PoiDanceStartButton : InteractableBase {
        [SerializeField] private PoiDanceFloor _floor;

        public override bool CanUse(NetworkIdentity user, GrabController grab) =>
            _floor.CanStart;

        public override void ServerUse(NetworkIdentity user, GrabController grab) =>
            _floor.ServerTryStart();
    }
}
