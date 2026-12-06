using Features.ActiveRagdollModule;
using Features.CharacterMovableModule.Scripts;
using Features.PlayerBodyModule;
using Features.PlayerLifeModule.Scripts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.HandHoldModule {
    // A player's grip state. The owner tells the server whether it wants to grip (the button held and allowed); the
    // server pairs players (HandHoldPairingSystem) and syncs each one's partner. Every peer reads the partner and the
    // chest limb the joint and the line connect. Of a pair, the player with the lower net id owns the joint and the
    // line on each peer, so a pair gets one of each.
    public sealed class PlayerHandHold : NetworkBehaviour {
        [SerializeField] private CharacterMovableBase _movable;
        [SerializeField] private PlayerLifeBody _life;
        [SerializeField] private PlayerRagdollBody _ragdollBody;
        [SerializeField] private RagdollLimb _chest;

        [SyncVar] private uint _partnerId;

        private HandHoldRegistry _handHoldRegistry;
        private bool _ownerWish;
        private bool _serverWish;
        private PlayerHandHold _partner;

        public uint PartnerId => _partnerId;
        public RagdollLimb Chest => _chest;
        public bool IsBodyAwake => _ragdollBody.IsAwake;
        public bool IsPairLead => _partnerId != HandHoldPairing.NO_PARTNER && netId < _partnerId;
        public Vector3 ServerPosition => _movable.transform.position;
        // Only the button keeps a grip: death or a seat refuse a new grip but never break one.
        public bool ServerCanHold =>
            _serverWish && (IsPaired || (_life.LifeState == PlayerLifeState.Alive && _movable.IsHeld == false));
        public bool IsPaired => _partnerId != HandHoldPairing.NO_PARTNER;

        [Inject]
        private void InjectDependencies(HandHoldRegistry handHoldRegistry) =>
            _handHoldRegistry = handHoldRegistry;

        public override void OnStartServer() =>
            _handHoldRegistry.Add(this);

        public override void OnStopServer() {
            _handHoldRegistry.Remove(this);
            _serverWish = false;
            _partnerId = HandHoldPairing.NO_PARTNER;
        }

        public void SetOwnerWish(bool wish) {
            if (wish == _ownerWish)
                return;

            _ownerWish = wish;
            CmdSetWish(wish);
        }

        [Server]
        public void ServerSetPartner(uint partnerId) =>
            _partnerId = partnerId;

        public bool TryGetPartner(out PlayerHandHold partner) {
            partner = null;
            if (_partnerId == HandHoldPairing.NO_PARTNER)
                return false;

            if (_partner == null || _partner.netId != _partnerId)
                _partner = FindSpawned(_partnerId);
            partner = _partner;
            return partner != null;
        }

        private PlayerHandHold FindSpawned(uint id) {
            bool isFound = isClient
                ? NetworkClient.spawned.TryGetValue(id, out NetworkIdentity identity)
                : NetworkServer.spawned.TryGetValue(id, out identity);
            return isFound && identity != null && identity.TryGetComponent(out PlayerHandHold found) ? found : null;
        }

        [Command]
        private void CmdSetWish(bool wish) =>
            _serverWish = wish;
    }
}
