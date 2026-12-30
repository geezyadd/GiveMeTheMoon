using Features.CharacterMovableModule.Scripts.Models;
using Features.GameCoreModule.Contracts;
using Features.GrabModule.Scripts;
using Features.NetworkModelModule.Scripts;
using Features.PlayerBodyModule;
using Features.PlayerLifeModule.Scripts.Generated;
using Features.ShipModule.Scripts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PlayerLifeModule.Scripts {
    // Shows the synced life state on every peer and carries out the server side of a death.
    // Must sit after PlayerDamageable on the prefab: it reads the model that bridge binds in OnStartServer / OnStartClient.
    public sealed class PlayerLifeBody : NetworkBehaviour, IPlayerLifeActor {
        [SerializeField] private PlayerDamageable _damageable;
        [SerializeField] private Rigidbody _body;
        [SerializeField] private Transform _followTarget;
        [SerializeField] private Renderer[] _renderers;
        [SerializeField] private Collider[] _colliders;

        private PlayerRagdollBody _ragdollBody;

        private IPlayerBodyRegistry _registry;
        private PlayerControlBlockModel _controlBlock;
        private IShipRiderRelease _shipRiderRelease;
        private IHeldItemRelease _heldItemRelease;
        private IPlayerBodyPlacement _placement;
        private PlayerRespawnModel _respawnModel;
        private IReadOnlyPlayerLifeModel _clientLife;
        private RigidbodyConstraints _aliveConstraints;
        private bool _deadShown;
        // The dead body lies limp in sight (the player comes back by itself) instead of being frozen and hidden.
        private bool _isLimp;
        private bool _faintedShown;
        private bool _controlBlocked;

        public bool IsFainted =>
            _damageable.IsFainted;

        public IDamageable Damageable =>
            _damageable;

        public IReadOnlyPlayerLifeModel Life =>
            _damageable.Life;

        public PlayerKey Key =>
            _damageable.Key;

        public Transform FollowTarget =>
            _followTarget;

        public PlayerLifeState LifeState =>
            _damageable.Life.LifeState;

        [Inject]
        private void InjectDependencies(
            IPlayerBodyRegistry registry,
            PlayerControlBlockModel controlBlock,
            IShipRiderRelease shipRiderRelease,
            PlayerRespawnModel respawnModel) {
            _registry = registry;
            _controlBlock = controlBlock;
            _shipRiderRelease = shipRiderRelease;
            _respawnModel = respawnModel;
        }

        private void Awake() {
            _ragdollBody = GetComponent<PlayerRagdollBody>();
            _aliveConstraints = _body.constraints;
            _heldItemRelease = GetComponent<IHeldItemRelease>();
            _placement = GetComponent<IPlayerBodyPlacement>();
        }

        public override void OnStartServer() =>
            _registry.AddServer(this);

        public override void OnStopServer() =>
            _registry.RemoveServer(this);

        public override void OnStartClient() {
            _clientLife = _damageable.Life;
            _clientLife.OnLifeStateChanged += OnLifeStateChanged;
            _clientLife.OnIsFaintedChanged += ApplyFaint;
            ApplyLifeState();
            ApplyFaint();
            _registry.AddClient(this, isLocalPlayer);
        }

        public override void OnStartLocalPlayer() {
            ApplyLifeState();
            _registry.AddClient(this, true);
        }

        public override void OnStopClient() {
            _clientLife.OnLifeStateChanged -= OnLifeStateChanged;
            _clientLife.OnIsFaintedChanged -= ApplyFaint;
            _clientLife = null;
            SetControlBlocked(false);
            _registry.RemoveClient(this);
        }

        [Server]
        public void ServerSetLifeState(PlayerLifeState state) {
            bool isRevived = LifeState == PlayerLifeState.Dead && state == PlayerLifeState.Alive;
            _damageable.ServerSetLifeState(state);
            if (isRevived)
                _heldItemRelease.ServerTakeOut();
        }

        // Out of air: limp and helpless until they are restored or die.
        [Server]
        public void ServerFaint() =>
            _damageable.ServerSetIsFainted(true);

        // Every peer, the owner whose client moves the body included, jumps straight to the pose instead of
        // interpolating there from where the player died; the copies wait there for the owner's packets.
        [Server]
        public void ServerTeleport(Pose pose) =>
            _placement.ServerPlace(pose);

        [Server]
        public void ServerApplyDeath() {
            _damageable.ServerSetIsFainted(false);
            _heldItemRelease.ServerPutAway();
            _shipRiderRelease.ServerReleaseRider(netIdentity);
        }

        private void OnLifeStateChanged() =>
            ApplyLifeState();

        private void ApplyLifeState() {
            bool dead = _clientLife.LifeState == PlayerLifeState.Dead;
            SetControlBlocked((dead || _clientLife.IsFainted) && isLocalPlayer);
            if (dead == _deadShown)
                return;

            _deadShown = dead;
            // Temporary [BodySplit] diagnostics: deaths and revivals around a body that split from its capsule.
            Debug.Log($"[BodySplit] {name} net {netId} {(isLocalPlayer ? "owner" : "copy")} f{Time.frameCount}"
                      + $" t{Time.unscaledTime:F2}: life {(dead ? "dead" : "alive")} capsule {_body.position}", this);
            if (dead && _respawnModel.IsOn && _ragdollBody != null && _ragdollBody.TryGoLimp()) {
                _isLimp = true;
                return;
            }

            if (_isLimp) {
                _isLimp = false;
                _ragdollBody.GetUpAnew();
                StopBody();
                return;
            }

            // The ragdoll sleeps (and hides) first, so the capsule set up below for the dead stays that way.
            if (_ragdollBody != null)
                _ragdollBody.SetSuspended(dead);
            for (int i = 0; i < _renderers.Length; i++)
                _renderers[i].enabled = dead == false;

            for (int i = 0; i < _colliders.Length; i++)
                _colliders[i].enabled = dead == false;

            // Collisions are off while dead, so the body is pinned in place instead of falling forever.
            StopBody();
            if (dead) {
                _body.constraints = RigidbodyConstraints.FreezeAll;
                return;
            }

            // A revived body was already moved to its spawn while frozen and starts from rest. An interpolated body
            // keeps blending from the pose of the last physics step (where it died) until the next one, even after
            // the transform is set: switching interpolation off and back drops that old pose.
            RigidbodyInterpolation interpolation = _body.interpolation;
            _body.interpolation = RigidbodyInterpolation.None;
            transform.SetPositionAndRotation(_body.position, _body.rotation);
            _body.interpolation = interpolation;
            _body.constraints = _aliveConstraints;
        }

        // Fainted, the body goes limp and flies on by itself; it comes to on the same spot. One that dies of it stays
        // limp: the death goes on from here.
        private void ApplyFaint() {
            bool isFainted = _clientLife.IsFainted;
            bool isDead = _clientLife.LifeState == PlayerLifeState.Dead;
            SetControlBlocked((isDead || isFainted) && isLocalPlayer);
            if (isFainted == _faintedShown)
                return;

            _faintedShown = isFainted;
            if (_ragdollBody == null || isDead)
                return;

            if (isFainted)
                _ragdollBody.TryGoLimp();
            else
                _ragdollBody.GetUp();
        }

        private void StopBody() {
            if (_body.isKinematic)
                return;

            _body.linearVelocity = Vector3.zero;
            _body.angularVelocity = Vector3.zero;
        }

        private void SetControlBlocked(bool blocked) {
            if (_controlBlocked == blocked)
                return;

            _controlBlocked = blocked;
            if (blocked)
                _controlBlock.Request(this);
            else
                _controlBlock.Release(this);
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        [Command]
        public void CmdDebugKill() =>
            _damageable.ServerKill(DamageType.Generic);
#endif
    }
}
