using System;
using Features.GrabModule.Scripts;
using Features.TelescopeModule.Core;
using Features.TelescopeModule.Models;
using Features.TelescopeModule.Views;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.TelescopeModule.Network {
    // A telescope one player at a time looks through (E), at a seat that goes round with the tube. The server seats the
    // player and frees the telescope when they leave it, are thrown off, are moved away or are gone. The observer's own
    // peer turns the tube at once and sends the aim; the others follow it smoothly, and a late joiner sees the telescope
    // and its observer as they are. A fixed telescope (a point's riddle) is pointed by the server instead: its observer
    // cannot turn it, and every peer turns it to a new aim over the same time. The server may lock a fixed telescope's
    // observer in: then a plain leave and an explosion do not free it, and the observer may only ask to give up.
    public sealed class Telescope : InteractableBase {
        private const uint NOBODY = 0;
        private const float START_PITCH_DEGREES = 20f;

        [SerializeField] private TelescopeMount _mount;
        [Tooltip("Not solid while someone observes: they are swung round the telescope and must not bump into it.")]
        [SerializeField] private Collider _collider;
        [Tooltip("Pointed by the server only (a point's riddle): the observer's mouse does not turn it and it takes no part in the shared search.")]
        [SerializeField] private bool _isFixed;

        private LocalTelescopeModel _localTelescopeModel;
        private TelescopeObserversModel _telescopeObserversModel;
        private TelescopeConfiguration _telescopeConfiguration;
        private TelescopeAimSmoothing _remoteAim;
        private TelescopeSeat _seat;
        private TelescopeAim _fixedAim;
        private TelescopeSteering _fixedTurn;
        private Vector2 _fixedTarget = new(0f, START_PITCH_DEGREES);
        private uint _serverObserverNetId;
        private double _nextAimSendTime;
        private bool _isLeaving;
        // Between its start and its stop on this peer: after the stop it must not seat anyone again before it is destroyed.
        private bool _isRunning;

        [SyncVar] private NetworkIdentity _observer;
        // Yaw and pitch, degrees, in the mount's frame.
        [SyncVar] private Vector2 _aim = new(0f, START_PITCH_DEGREES);
        // Only a fixed telescope is ever locked.
        [SyncVar] private bool _isLocked;
        // Nobody may sit down at it now; whoever sits there already stays.
        [SyncVar] private bool _isClosed;

        public TelescopeMount Mount => _mount;
        public Vector2 ShownAim => new(_remoteAim.Yaw, _remoteAim.Pitch);
        public Vector3 ObserverPosition => _observer != null ? _observer.transform.position : transform.position;
        public bool IsFixed => _isFixed;
        // Who looks through it now (null: nobody), as this peer knows it.
        public NetworkIdentity Observer => _observer;
        // The observer may not get up with a plain leave, only give up (a point's riddle), as this peer knows it.
        public bool IsLocked => _isLocked;

        // The server only: the observer of a locked telescope asks to give up; whoever locked it decides.
        public event Action OnServerGiveUpRequested;

        [Inject]
        private void InjectDependencies(LocalTelescopeModel localTelescopeModel, TelescopeObserversModel telescopeObserversModel,
                                        TelescopeConfiguration telescopeConfiguration) {
            _localTelescopeModel = localTelescopeModel;
            _telescopeObserversModel = telescopeObserversModel;
            _telescopeConfiguration = telescopeConfiguration;
            _remoteAim = new TelescopeAimSmoothing(telescopeConfiguration.RemoteAimSmoothingSeconds);
            _fixedAim = new TelescopeAim(telescopeConfiguration.MinPitchDegrees, telescopeConfiguration.MaxPitchDegrees);
            _fixedAim.Set(_fixedTarget.x, _fixedTarget.y);
            _fixedTurn = new TelescopeSteering(_fixedAim);
        }

        private void Awake() =>
            _seat = new TelescopeSeat(_mount.SeatPoint);

        public override void OnStartServer() =>
            _isRunning = true;

        public override void OnStartClient() {
            _isRunning = true;
            if (_isFixed)
                SnapFixedAim();
        }

        public override void OnStopServer() {
            _isLocked = false;
            ServerFree();
            StopSeating();
        }

        public override void OnStopClient() {
            _localTelescopeModel.Leave(this);
            StopSeating();
        }

        private void OnDestroy() =>
            StopSeating();

        public override bool CanUse(NetworkIdentity user, GrabController grab) =>
            _observer == null && _isClosed == false;

        public override void ServerUse(NetworkIdentity user, GrabController grab) {
            if (_telescopeObserversModel.TryAdd(user.netId) == false)
                return;

            _serverObserverNetId = user.netId;
            _observer = user;
        }

        // The local observer's aim this frame: shown at once, sent at most once per interval.
        public void OwnerSetAim(float yaw, float pitch) {
            Vector2 aim = new(yaw, pitch);
            _remoteAim.SnapTo(aim);
            double now = Time.unscaledTimeAsDouble;
            if (now < _nextAimSendTime || aim == _aim)
                return;

            _nextAimSendTime = now + _telescopeConfiguration.AimSendIntervalSeconds;
            CmdSetAim(aim);
        }

        // The local observer gets up at once; the server frees the telescope when the request arrives.
        public void OwnerLeave() {
            _isLeaving = true;
            CmdSetAim(ShownAim);
            CmdLeave();
            _localTelescopeModel.Leave(this);
        }

        // The local observer of a locked telescope gives up and gets up at once; the server frees it if it agrees.
        public void OwnerGiveUp() {
            _isLeaving = true;
            CmdGiveUp();
            _localTelescopeModel.Leave(this);
        }

        private void Update() {
            if (_isRunning == false)
                return;

            if (isServer)
                ServerCheckObserver();
            if (isClient)
                RefreshLocalObserver();

            if (_isFixed)
                AdvanceFixedTurn(Time.deltaTime);
            else if (ReferenceEquals(_localTelescopeModel.Current, this) == false)
                _remoteAim.Advance(_aim, Time.deltaTime);

            _mount.Show(_remoteAim.Yaw, _remoteAim.Pitch);
            _seat.Refresh(_observer);
            _collider.isTrigger = _seat.IsTaken;
        }

        // A fixed telescope: every peer turns it to this yaw (x) and pitch (y), in the mount's frame, over the found turn's time.
        [Server]
        public void ServerPointAt(Vector2 aim) =>
            _aim = aim;

        [Server]
        public void ServerSetLocked(bool isLocked) {
            if (_isFixed)
                _isLocked = isLocked;
        }

        [Server]
        public void ServerSetClosed(bool isClosed) =>
            _isClosed = isClosed;

        [Server]
        public void ServerFree() {
            if (_serverObserverNetId == NOBODY)
                return;

            _telescopeObserversModel.Remove(_serverObserverNetId);
            _serverObserverNetId = NOBODY;
            _observer = null;
        }

        private void StopSeating() {
            _isRunning = false;
            _seat.Refresh(null);
        }

        private void SnapFixedAim() {
            _fixedTarget = _aim;
            _fixedAim.Set(_aim.x, _aim.y);
            _remoteAim.SnapTo(_aim);
        }

        private void AdvanceFixedTurn(float deltaTime) {
            if (_fixedTarget != _aim) {
                _fixedTarget = _aim;
                _fixedTurn.Guide(_aim, _telescopeConfiguration.FoundTurnSeconds);
            }

            _fixedTurn.Advance(Vector2.zero, deltaTime);
            _remoteAim.SnapTo(new Vector2(_fixedAim.Yaw, _fixedAim.Pitch));
        }

        // Looked at every frame: the observer's player object may spawn here after this telescope (a late join).
        private void RefreshLocalObserver() {
            bool isMine = _observer != null && _observer.isLocalPlayer;
            if (isMine == false)
                _isLeaving = false;

            if (isMine && _isLeaving == false)
                _localTelescopeModel.Take(this);
            else
                _localTelescopeModel.Leave(this);
        }

        private void ServerCheckObserver() {
            if (_serverObserverNetId != NOBODY && IsObserverNear() == false)
                ServerFree();
        }

        // A disconnected player's object is gone.
        private bool IsObserverNear() {
            if (_observer == null)
                return false;

            float distance = _telescopeConfiguration.LeaveDistance;
            return (_observer.transform.position - transform.position).sqrMagnitude <= distance * distance;
        }

        private bool IsFromObserver(NetworkConnectionToClient sender) =>
            sender != null && sender.identity != null && sender.identity.netId == _serverObserverNetId;

        [Command(requiresAuthority = false)]
        private void CmdSetAim(Vector2 aim, NetworkConnectionToClient sender = null) {
            if (_isFixed == false && IsFromObserver(sender))
                _aim = aim;
        }

        [Command(requiresAuthority = false)]
        private void CmdLeave(NetworkConnectionToClient sender = null) {
            if (_isLocked == false && IsFromObserver(sender))
                ServerFree();
        }

        // A request that comes after the lock is gone (the riddle solved meanwhile) is a plain leave.
        [Command(requiresAuthority = false)]
        private void CmdGiveUp(NetworkConnectionToClient sender = null) {
            if (IsFromObserver(sender) == false)
                return;

            if (_isLocked)
                OnServerGiveUpRequested?.Invoke();
            else
                ServerFree();
        }
    }
}
