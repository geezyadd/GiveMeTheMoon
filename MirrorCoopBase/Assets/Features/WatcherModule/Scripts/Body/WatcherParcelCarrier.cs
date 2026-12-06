using Features.GrabModule.Scripts;
using Mirror;
using UnityEngine;

namespace Features.WatcherModule.Body {
    // The parcel in a watcher's claws, on every peer. The server names the item (a synced net id); each peer pins it to
    // the carry point with Grabbable's public hold (no player can take it meanwhile, the deck lets go of it) and lets
    // it go loose when the id is cleared (dropped by a slap or a death, let go far out by a thief), also when the
    // watcher is removed.
    public sealed class WatcherParcelCarrier : NetworkBehaviour {
        private const uint NONE = 0;

        [Tooltip("The point the carried item follows (under the body).")]
        [SerializeField] private Transform _carryPoint;

        [SyncVar] private uint _parcelNetId;

        private Grabbable _held;
        private uint _heldNetId;

        public bool IsCarrying => _parcelNetId != NONE;

        [Server]
        public void ServerTake(Grabbable parcel) =>
            _parcelNetId = parcel.netId;

        [Server]
        public void ServerDrop() =>
            _parcelNetId = NONE;

        public override void OnStopServer() =>
            EndHolding();

        public override void OnStopClient() =>
            EndHolding();

        private void Update() {
            if (_held == null && _heldNetId != NONE)
                ForgetGone();

            if (_heldNetId == _parcelNetId)
                return;

            EndHolding();
            if (_parcelNetId != NONE && TryFindItem(_parcelNetId, out Grabbable item))
                BeginHolding(item);
        }

        // After the ship (and this watcher under it) moved this frame: the item sits at the claws.
        private void LateUpdate() {
            if (_held != null)
                _held.FollowHolder();
        }

        private void BeginHolding(Grabbable item) {
            _held = item;
            _heldNetId = item.netId;
            item.ApplyHold(_carryPoint);
        }

        private void EndHolding() {
            if (_held != null)
                _held.ApplyRelease();

            _held = null;
            _heldNetId = NONE;
        }

        // The item was destroyed in the claws (the contract ended): nothing to let go; the server clears the id.
        private void ForgetGone() {
            _held = null;
            _heldNetId = NONE;
            if (isServer)
                _parcelNetId = NONE;
        }

        private bool TryFindItem(uint netId, out Grabbable item) {
            item = null;
            NetworkIdentity identity = FindSpawned(netId);
            return identity != null && identity.TryGetComponent(out item);
        }

        private NetworkIdentity FindSpawned(uint netId) {
            if (isServer)
                return NetworkServer.spawned.TryGetValue(netId, out NetworkIdentity serverIdentity) ? serverIdentity : null;

            return NetworkClient.spawned.TryGetValue(netId, out NetworkIdentity clientIdentity) ? clientIdentity : null;
        }
    }
}
