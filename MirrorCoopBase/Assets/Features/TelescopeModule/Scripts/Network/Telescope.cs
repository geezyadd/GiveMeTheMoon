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
    // and its observer as they are.
    public sealed class Telescope : InteractableBase {
        private const uint NOBODY = 0;
        private const float START_PITCH_DEGREES = 20f;

        [SerializeField] private TelescopeMount _mount;
        [Tooltip("Not solid while someone observes: they are swung round the telescope and must not bump into it.")]
        [SerializeField] private Collider _collider;

        private LocalTelescopeModel _localTelescopeModel;
        private TelescopeObserversModel _telescopeObserversModel;
        private TelescopeConfiguration _telescopeConfiguration;
        private TelescopeAimSmoothing _remoteAim;
        private TelescopeSeat _seat;
        private uint _serverObserverNetId;
        private double _nextAimSendTime;
        private bool _isLeaving;
        // Between its start and its stop on this peer: after the stop it must not seat anyone again before it is destroyed.
        private bool _isRunning;

        [SyncVar] private NetworkIdentity _observer;
        // Yaw and pitch, degrees, in the mount's frame.
        [SyncVar] private Vector2 _aim = new(0f, START_PITCH_DEGREES);

        public TelescopeMount Mount => _mount;
        public Vector2 ShownAim => new(_remoteAim.Yaw, _remoteAim.Pitch);
        public Vector3 ObserverPosition => _observer != null ? _observer.transform.position : transform.position;

        [Inject]
        private void InjectDependencies(LocalTelescopeModel localTelescopeModel, TelescopeObserversModel telescopeObserversModel,
                                        TelescopeConfiguration telescopeConfiguration) {
            _localTelescopeModel = localTelescopeModel;
            _telescopeObserversModel = telescopeObserversModel;
            _telescopeConfiguration = telescopeConfiguration;
            _remoteAim = new TelescopeAimSmoothing(telescopeConfiguration.RemoteAimSmoothingSeconds);
        }

        private void Awake() =>
            _seat = new TelescopeSeat(_mount.SeatPoint);

        public override void OnStartServer() =>
            _isRunning = true;

        public override void OnStartClient() =>
            _isRunning = true;

        public override void OnStopServer() {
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
            _observer == null;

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

        private void Update() {
            if (_isRunning == false)
                return;

            if (isServer)
                ServerCheckObserver();
            if (isClient)
                RefreshLocalObserver();

            if (ReferenceEquals(_localTelescopeModel.Current, this) == false)
                _remoteAim.Advance(_aim, Time.deltaTime);

            _mount.Show(_remoteAim.Yaw, _remoteAim.Pitch);
            _seat.Refresh(_observer);
            _collider.isTrigger = _seat.IsTaken;
        }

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
            if (IsFromObserver(sender))
                _aim = aim;
        }

        [Command(requiresAuthority = false)]
        private void CmdLeave(NetworkConnectionToClient sender = null) {
            if (IsFromObserver(sender))
                ServerFree();
        }
    }
}
