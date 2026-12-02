using System;
using System.Collections.Generic;
using Features.ExplosionModule;
using Features.NetworkModelModule.Scripts;
using Features.PoiChallengeModule;
using Features.PoiEyeModule.Core;
using Features.PoiPathModule;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PoiEyeModule {
    // The eye point (spec 05): the server runs the eye's rules (PoiEyeGame) from the server time over what its path
    // sees of every player, and syncs what every peer shows: the signal, red's circles, whom it aims at and looks at (a
    // late joiner sees them at once; the views read them every frame). A shot and its arrival are one-off: every peer is told when it leaves and where
    // it lands, the server sets off the blast. The point's completed challenge (the first honest finisher) puts the eye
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

        private PoiEyeConfiguration _poiEyeConfiguration;
        private IPoiEyeWalkerReader _poiEyeWalkerReader;
        private IExplosionService _explosionService;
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
        private void InjectDependencies(PoiEyeConfiguration poiEyeConfiguration, IPoiEyeWalkerReader poiEyeWalkerReader, IExplosionService explosionService) {
            _poiEyeConfiguration = poiEyeConfiguration;
            _poiEyeWalkerReader = poiEyeWalkerReader;
            _explosionService = explosionService;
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
