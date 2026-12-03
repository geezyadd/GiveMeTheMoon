using System;
using System.Collections.Generic;
using Features.ExplosionModule;
using Features.PoiChallengeModule;
using Features.PoiDanceModule.Core;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PoiDanceModule {
    // The dance point (spec 03): the server runs the dance (PoiDanceGame) from the server time and syncs what every peer
    // shows: the phase, the dance and the round's times (a late joiner sees the right dance at once), and how many live
    // players stand on the floor. Passed rounds light the challenge's bulbs; a failure blows every dancer on the floor
    // away; after the chorus the challenge is completed and the dome opens.
    public sealed class PoiDanceFloor : NetworkBehaviour {
        private const int NO_DANCE = -1;

        [SerializeField] private PoiChallenge _challenge;
        [Tooltip("The middle of the floor's surface; its axes are the floor's.")]
        [SerializeField] private Transform _floorCenter;
        [Tooltip("Half the floor's size along its x and z, m.")]
        [SerializeField] private Vector2 _floorHalfSize = new(8f, 8f);
        [Tooltip("How high over the floor a body still counts as on it, m.")]
        [SerializeField, Min(0.1f)] private float _floorHeight = 6f;

        [SyncVar(hook = nameof(OnPhaseSynced))] private PoiDancePhase _phase = PoiDancePhase.Waiting;
        [SyncVar(hook = nameof(OnDanceSynced))] private int _danceIndex = NO_DANCE;
        [SyncVar] private double _roundStartsAt;
        [SyncVar] private double _roundEndsAt;
        [SyncVar(hook = nameof(OnCrewSynced))] private int _aliveOnFloor;
        [SyncVar(hook = nameof(OnCrewSynced))] private int _alive;

        private readonly List<PoiDancer> _dancers = new();
        private readonly List<Vector3> _positions = new();

        private PoiDanceConfiguration _poiDanceConfiguration;
        private IPoiDanceCatalog _poiDanceCatalog;
        private IPoiDancerProbe _poiDancerProbe;
        private IExplosionService _explosionService;
        private PoiDanceGame _game;

        public PoiDancePhase Phase =>
            _phase;

        // The EmoteCatalog place of the dance the dummy shows; -1: none.
        public int DanceIndex =>
            _danceIndex;

        public double RoundStartsAt =>
            _roundStartsAt;

        public double RoundEndsAt =>
            _roundEndsAt;

        public int AliveOnFloor =>
            _aliveOnFloor;

        public int Alive =>
            _alive;

        public bool CanStart =>
            _phase == PoiDancePhase.Waiting && _alive > 0 && _aliveOnFloor == _alive;

        public PoiDanceFloorArea Area =>
            new(_floorCenter.position, _floorCenter.rotation, _floorHalfSize, _floorHeight);

        // Every peer: anything shown changed (phase, dance, the crew on the floor).
        public event Action OnShownChanged;

        [Inject]
        private void InjectDependencies(PoiDanceConfiguration poiDanceConfiguration, IPoiDanceCatalog poiDanceCatalog, IPoiDancerProbe poiDancerProbe,
                                        IExplosionService explosionService) {
            _poiDanceConfiguration = poiDanceConfiguration;
            _poiDanceCatalog = poiDanceCatalog;
            _poiDancerProbe = poiDancerProbe;
            _explosionService = explosionService;
        }

        public override void OnStartServer() =>
            _game = new PoiDanceGame(_poiDanceConfiguration.Settings, _poiDanceCatalog.ResolveDances(), new System.Random(Environment.TickCount));

        public override void OnStopServer() =>
            _game = null;

        // The button: a round starts only when every live player is on the floor and nothing runs.
        [Server]
        public void ServerTryStart() {
            if (_challenge.State.IsCompleted)
                return;

            _poiDancerProbe.Observe(Area, _dancers, _positions);
            if (_game.TryStart(NetworkTime.time, _dancers))
                ShowRound();
        }

        private void FixedUpdate() {
            if (isServer == false || _game == null)
                return;

            _poiDancerProbe.Observe(Area, _dancers, _positions);
            ShowCrew();
            Apply(_game.Tick(NetworkTime.time, _dancers));
        }

        private void Apply(PoiDanceTickResult result) {
            switch (result) {
                case PoiDanceTickResult.None:
                    return;
                case PoiDanceTickResult.RoundStarted:
                    ShowRound();
                    return;
                case PoiDanceTickResult.RoundPassed:
                    _challenge.ServerSetDone(_game.RoundsPassed);
                    _phase = _game.Phase;
                    return;
                case PoiDanceTickResult.RoundFailed:
                    ThrowDancersOff();
                    _phase = _game.Phase;
                    return;
                case PoiDanceTickResult.Stopped:
                    _challenge.ServerSetRunning(false);
                    _phase = _game.Phase;
                    _danceIndex = NO_DANCE;
                    return;
                case PoiDanceTickResult.Completed:
                    _phase = _game.Phase;
                    _danceIndex = NO_DANCE;
                    _challenge.ServerComplete(default);
                    return;
                default:
                    throw new ArgumentOutOfRangeException(nameof(result), result, "Unknown dance tick result.");
            }
        }

        private void ShowRound() {
            _challenge.ServerSetRunning(true);
            _roundStartsAt = _game.RoundStartsAt;
            _roundEndsAt = _game.RoundEndsAt;
            _danceIndex = _game.DanceIndex;
            _phase = _game.Phase;
        }

        private void ShowCrew() {
            int alive = 0;
            int onFloor = 0;
            foreach (PoiDancer dancer in _dancers) {
                if (dancer.IsAlive == false)
                    continue;

                alive++;
                if (dancer.IsOnFloor)
                    onFloor++;
            }

            if (_alive != alive)
                _alive = alive;

            if (_aliveOnFloor != onFloor)
                _aliveOnFloor = onFloor;
        }

        // Each dancer on the floor gets a blast of their own (the floor is too big for one); neighbours feel it too.
        private void ThrowDancersOff() {
            for (int i = 0; i < _dancers.Count; i++) {
                if (_dancers[i].IsAlive && _dancers[i].IsOnFloor)
                    _explosionService.ServerExplode(_positions[i] + _poiDanceConfiguration.FailExplosionOffset, _poiDanceConfiguration.FailExplosion);
            }
        }

        private void OnPhaseSynced(PoiDancePhase previous, PoiDancePhase next) =>
            OnShownChanged?.Invoke();

        private void OnDanceSynced(int previous, int next) =>
            OnShownChanged?.Invoke();

        private void OnCrewSynced(int previous, int next) =>
            OnShownChanged?.Invoke();
    }
}
