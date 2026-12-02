using System;
using System.Collections.Generic;
using Features.CharacterMovableModule.Scripts;
using Features.ExplosionModule;
using Features.NetworkModelModule.Scripts;
using Features.PlayerLifeModule.Scripts;
using Features.PoiChallengeModule;
using Features.PoiEyeModule.Core;
using Features.PoiPathModule;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PoiEyeModule {
    // The eye point (spec 05): the server runs the eye's rules (PoiEyeGame) from the server time over what its path
    // sees of every player, and syncs what every peer shows: the signal, red's circles, whom it aims at and looks at (a
    // late joiner sees them at once; the views read them every frame). Whether a player left their circle is judged by
    // their own peer, from the moment their circle shows there (fair whatever the ping), and reported to the server,
    // which shoots only if they still hold a circle. A shot and its arrival are one-off: every peer is told when it
    // leaves and where it lands, the server sets off the blast. The point's completed challenge (the first honest finisher) puts the eye
    // to sleep for good.
    public sealed class PoiEye : NetworkBehaviour {
        [SerializeField] private PoiPath _path;
        [SerializeField] private PoiChallenge _challenge;
        [Tooltip("The middle of the eye: the shots leave from here.")]
        [SerializeField] private Transform _eye;

        [SyncVar] private PoiEyeSignal _signal = PoiEyeSignal.Asleep;
        [SyncVar] private string _aimTargetId = string.Empty;
        [SyncVar] private string _lookTargetId = string.Empty;

        private readonly SyncList<PoiEyeCircle> _circles = new();
        private readonly List<PoiEyeWalker> _walkers = new();
        private readonly PoiEyeOwnCircle _ownCircle = new();

        private PoiEyeConfiguration _poiEyeConfiguration;
        private IPoiEyeWalkerReader _poiEyeWalkerReader;
        private IExplosionService _explosionService;
        private IPlayerBodyRegistry _playerBodyRegistry;
        private PlayerLifeBody _localBody;
        private CharacterMovableBase _localMovable;
        private PoiEyeGame _game;

        public PoiEyeSignal Signal =>
            _signal;

        public IReadOnlyList<PoiEyeCircle> Circles =>
            _circles;

        public string AimTargetId =>
            _aimTargetId;

        public string LookTargetId =>
            _lookTargetId;

        public PoiPath Path =>
            _path;

        public Transform Eye =>
            _eye;

        // Every peer: a shot for the player (PlayerKey id) leaves the eye at the server time.
        public event Action<string, double> OnShotShown;
        // A shot arrived at the place in the path's axes.
        public event Action<Vector3> OnHitShown;

        [Inject]
        private void InjectDependencies(PoiEyeConfiguration poiEyeConfiguration, IPoiEyeWalkerReader poiEyeWalkerReader, IExplosionService explosionService,
                                        IPlayerBodyRegistry playerBodyRegistry) {
            _poiEyeConfiguration = poiEyeConfiguration;
            _poiEyeWalkerReader = poiEyeWalkerReader;
            _explosionService = explosionService;
            _playerBodyRegistry = playerBodyRegistry;
        }

        public override void OnStartServer() {
            _game = new PoiEyeGame(_poiEyeConfiguration.Settings, _poiEyeConfiguration.SignalTimes, new System.Random(Environment.TickCount));
            _challenge.OnServerCompleted += OnChallengeCompleted;
            if (_challenge.State.IsCompleted)
                FinishGame();
        }

        public override void OnStopServer() {
            _challenge.OnServerCompleted -= OnChallengeCompleted;
            _game = null;
        }

        // Every peer: checks its own player against their circle.
        private void Update() {
            if (isClient == false || _playerBodyRegistry == null)
                return;

            PlayerLifeBody local = _playerBodyRegistry.LocalBody;
            bool hasCircle = local != null && HasCircle(local.Key.Id);
            Vector2 floor = hasCircle ? OwnFloor(local) : Vector2.zero;
            if (_ownCircle.Step(hasCircle, floor, _poiEyeConfiguration.CircleRadius))
                CmdReportMoved();
        }

        private void FixedUpdate() {
            if (isServer == false || _game == null)
                return;

            _poiEyeWalkerReader.Read(_path, _walkers);
            _game.Tick(NetworkTime.time, Time.fixedDeltaTime, _path.Frame.ToLocal(_eye.position), _walkers);
            ShowState();
            ShowShots();
        }

        private void ShowState() {
            if (_game.HasSignalChanged)
                _signal = _game.Signal;

            if (_aimTargetId != _game.AimTargetId)
                _aimTargetId = _game.AimTargetId;

            if (_lookTargetId != _game.LookTargetId)
                _lookTargetId = _game.LookTargetId;

            if (_game.HaveCirclesChanged)
                ShowCircles();
        }

        private void ShowCircles() {
            _circles.Clear();
            IReadOnlyList<PoiEyeCircle> circles = _game.Circles;
            for (int i = 0; i < circles.Count; i++)
                _circles.Add(circles[i]);
        }

        private void ShowShots() {
            IReadOnlyList<PoiEyeShot> shots = _game.NewShots;
            for (int i = 0; i < shots.Count; i++)
                RpcShowShot(shots[i].TargetId, shots[i].FiresAt);

            IReadOnlyList<PoiEyeHit> hits = _game.Hits;
            for (int i = 0; i < hits.Count; i++) {
                _explosionService.ServerExplode(_path.Frame.ToWorld(hits[i].Center), _poiEyeConfiguration.Explosion);
                RpcShowHit(hits[i].Center);
            }
        }

        private void FinishGame() {
            _game.Finish();
            ShowState();
        }

        private bool HasCircle(string playerId) {
            for (int i = 0; i < _circles.Count; i++) {
                if (_circles[i].PlayerId == playerId)
                    return true;
            }

            return false;
        }

        // Where the local player's body is on the bridge's floor, the same point the server's path reads.
        private Vector2 OwnFloor(PlayerLifeBody local) {
            if (_localBody != local) {
                _localBody = local;
                _localMovable = local.GetComponent<CharacterMovableBase>();
            }

            Vector3 position = _localMovable != null ? _localMovable.DrivenBody.Position : local.transform.position;
            Vector3 onPath = _path.Frame.ToLocal(position);
            return new Vector2(onPath.x, onPath.z);
        }

        [Command(requiresAuthority = false)]
        private void CmdReportMoved(NetworkConnectionToClient sender = null) {
            if (_game == null || sender == null)
                return;

            IReadOnlyList<PlayerLifeBody> bodies = _playerBodyRegistry.ServerBodies;
            for (int i = 0; i < bodies.Count; i++) {
                if (bodies[i] == null || bodies[i].connectionToClient != sender)
                    continue;

                _game.ReportMoved(bodies[i].Key.Id ?? string.Empty);
                return;
            }
        }

        [ClientRpc]
        private void RpcShowShot(string targetId, double firesAt) =>
            OnShotShown?.Invoke(targetId, firesAt);

        [ClientRpc]
        private void RpcShowHit(Vector3 center) =>
            OnHitShown?.Invoke(center);

        private void OnChallengeCompleted(PlayerKey completedBy) =>
            FinishGame();
    }
}
