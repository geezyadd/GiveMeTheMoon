using System;
using System.Linq;
using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Models;
using Features.DiveModule;
using Features.PlayerBodyModule;
using Features.PlayerLifeModule.Scripts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DioramaModule.Cartridge {
    // The game cartridge: it waits at its place, flies onto the back of the player who comes near (the hand is the drill's),
    // and a console swallows it. A carrier who dies or leaves loses it: it waits at the shop then, nobody has to fly for it again.
    // It is not there until it is offered, and gone for good once its game is over. Only its look moves with the carrier; the object itself stands where it waits, so a rope hooked to it stays where it was.
    [DefaultExecutionOrder(200)]
    public sealed class DioramaCartridge : NetworkBehaviour {
        [Tooltip("What is seen of it; moved onto the carrier's back and into the console.")]
        [SerializeField] private Transform _look;
        [SerializeField] private Collider _collider;
        [Tooltip("Where it waits once somebody has taken it and lost it: by the shop.")]
        [SerializeField] private Transform _shopPlace;
        [Tooltip("Turns it while it waits.")]
        [SerializeField] private DioramaTurntable _turntable;
        [Tooltip("On the island it is locked away, not seen and not taken, until somebody lets it out (the television there).")]
        [SerializeField] private bool _isLockedAtFirst;
        [Tooltip("The green ring marks it on the screen for a player this near while it waits, metres.")]
        [SerializeField, Min(0f)] private float _markedWithin = 250f;
        [Tooltip("It flies to a living player who comes this near, metres.")]
        [SerializeField, Min(0f)] private float _pullDistance = 8f;
        [Tooltip("Its flight onto the back.")]
        [SerializeField, Min(0.01f)] private float _pullSeconds = 0.5f;
        [Tooltip("Where it hangs on the carrier: from the chest bone, along that bone's own right, up and forward, metres.")]
        [SerializeField] private Vector3 _backOffset = new(0f, 0.1f, -0.35f);
        [SerializeField, Min(0.01f)] private float _carriedScale = 0.5f;

        [SyncVar] private NetworkIdentity _carrier;
        [SyncVar] private NetworkIdentity _console;
        [SyncVar] private bool _wasTaken;
        [SyncVar] private bool _isOffered;
        [SyncVar] private bool _isSpent;
        [SyncVar] private bool _isLocked;

        // Server: its game is won, the console has yet to throw it out.
        private bool _isWon;
        private DiveWantedItemModel _wantedItem;
        private PlayerControlBlockModel _controlBlock;
        private Pose _firstHome;
        private Vector3 _homeScale;
        private NetworkIdentity _shownCarrier;
        private Transform _chest;
        private Pose _pulledFrom;
        private float _pulledScale;
        private float _pulledSeconds;

        [Inject]
        private void InjectDependencies(DiveWantedItemModel wantedItem, PlayerControlBlockModel controlBlock) {
            _wantedItem = wantedItem;
            _controlBlock = controlBlock;
        }

        private void Awake() {
            _firstHome = new Pose(_look.position, _look.rotation);
            _homeScale = _look.localScale;
        }

        private void OnDisable() =>
            _wantedItem?.Set(this, null);

        // Nobody has it: it is at its place.
        private bool IsWaiting => IsThere && _isLocked == false && _carrier == null && _console == null;

        private bool IsThere => _isOffered && _isSpent == false;

        // Nobody has ever taken it: it is where the yellow plane takes the crew.
        public bool IsOnIsland => IsThere && _wasTaken == false;

        // On the island, but nobody has let it out yet.
        public bool IsLocked => IsOnIsland && _isLocked;

        private Pose Home => _wasTaken ? new Pose(_shopPlace.position, _shopPlace.rotation) : _firstHome;

        public bool IsCarriedBy(NetworkIdentity player) =>
            player != null && _carrier == player;

        // It appears on the island.
        [Server]
        public void ServerOffer() {
            _isOffered = true;
            _isLocked = _isLockedAtFirst;
        }

        // It lies on the island for whoever comes near.
        [Server]
        public void ServerUnlock() =>
            _isLocked = false;

        [Server]
        public void ServerMarkWon() =>
            _isWon = true;

        [Server]
        public DioramaCartridgeState ServerGetState() {
            if (_isSpent || _isWon)
                return DioramaCartridgeState.Spent;
            if (_isOffered == false)
                return DioramaCartridgeState.NotOffered;

            return _wasTaken ? DioramaCartridgeState.Taken : DioramaCartridgeState.OnIsland;
        }

        // A saved run goes on.
        [Server]
        public void ServerRestore(DioramaCartridgeState state) {
            _isOffered = state != DioramaCartridgeState.NotOffered;
            _wasTaken = state is DioramaCartridgeState.Taken or DioramaCartridgeState.Spent;
            _isSpent = state == DioramaCartridgeState.Spent;
            _isLocked = _isLockedAtFirst && state == DioramaCartridgeState.OnIsland;
        }

        // Its game is over: the console is free for the next one.
        [Server]
        public void ServerSpend() {
            _isSpent = true;
            _console = null;
        }

        [Server]
        public void ServerPutInto(NetworkIdentity console) {
            _carrier = null;
            _console = console;
        }

        private void Update() {
            if (isServer && _carrier != null && IsDead(_carrier))
                _carrier = null;
            if (isServer == false || IsWaiting == false)
                return;

            _carrier = FindNearPlayer();
            _wasTaken |= _carrier != null;
        }

        private NetworkIdentity FindNearPlayer() {
            NetworkIdentity nearest = null;
            float nearestDistance = _pullDistance;
            Vector3 home = Home.position;
            foreach (NetworkConnectionToClient connection in NetworkServer.connections.Values) {
                NetworkIdentity player = connection.identity;
                if (player == null || IsDead(player) || player.TryGetComponent(out CharacterMovableBase movable) == false)
                    continue;

                float distance = Vector3.Distance(movable.DrivenBody.Position, home);
                if (distance > nearestDistance)
                    continue;

                nearest = player;
                nearestDistance = distance;
            }

            return nearest;
        }

        private void LateUpdate() {
            bool isWaiting = IsWaiting;
            _look.gameObject.SetActive(IsThere && _isLocked == false);
            _collider.enabled = isWaiting;
            // Let out, it lies where it fell.
            _turntable.enabled = isWaiting && (_wasTaken || _isLockedAtFirst == false);
            _wantedItem.Set(this, isWaiting && IsLocalPlayerNear() ? Home.position : null);
            if (_carrier != null)
                ShowOnBack(_carrier);
            else if (_console != null)
                ShowIn(_console);
            else
                ShowAtHome();
        }

        // Not while a window has the controls.
        private bool IsLocalPlayerNear() {
            NetworkIdentity player = NetworkClient.localPlayer;
            return player != null && _controlBlock.IsBlocked == false && IsDead(player) == false
                && Vector3.Distance(player.transform.position, Home.position) <= _markedWithin;
        }

        private static bool IsDead(NetworkIdentity player) =>
            player.TryGetComponent(out PlayerLifeBody life) && life.LifeState == PlayerLifeState.Dead;

        private void ShowAtHome() {
            _shownCarrier = null;
            Pose home = Home;
            if (_look.position == home.position && _look.localScale == _homeScale)
                return;

            transform.position = home.position;
            _look.SetPositionAndRotation(home.position, home.rotation);
            _look.localScale = _homeScale;
        }

        private void ShowOnBack(NetworkIdentity carrier) {
            if (_shownCarrier != carrier || _chest == null)
                FindBack(carrier);

            // Only the bone turns with the ragdoll (the model's root does not); the Hero's chest bone faces as the body does.
            // The cover looks away from the back.
            Vector3 place = _chest.position + _chest.rotation * _backOffset;
            Quaternion turn = _chest.rotation * Quaternion.Euler(0f, 180f, 0f);
            _pulledSeconds += Time.deltaTime;
            float way = Mathf.Clamp01(_pulledSeconds / _pullSeconds);
            // Slow at first, then faster and faster into the back.
            way *= way;
            _look.SetPositionAndRotation(Vector3.Lerp(_pulledFrom.position, place, way), Quaternion.Slerp(_pulledFrom.rotation, turn, way));
            _look.localScale = _homeScale * Mathf.Lerp(_pulledScale, _carriedScale, way);
        }

        private void FindBack(NetworkIdentity carrier) {
            Animator animator = carrier.GetComponent<PlayerRagdollBody>().Model.GetComponentsInChildren<Animator>(true).FirstOrDefault(found => found.isHuman);
            if (animator == null)
                throw new InvalidOperationException($"{carrier.name} has no humanoid body to carry the cartridge on.");

            _chest = animator.GetBoneTransform(HumanBodyBones.UpperChest) ?? animator.GetBoneTransform(HumanBodyBones.Chest);
            // The same carrier with a new body keeps it on the back.
            if (_shownCarrier == carrier)
                return;

            _shownCarrier = carrier;
            _pulledFrom = new Pose(_look.position, _look.rotation);
            _pulledScale = _look.localScale.x / _homeScale.x;
            _pulledSeconds = 0f;
        }

        private void ShowIn(NetworkIdentity console) {
            Transform slot = console.GetComponentInChildren<DioramaConsole>().Slot;
            _look.SetPositionAndRotation(slot.position, slot.rotation);
            _look.localScale = _homeScale * _carriedScale;
        }
    }
}
