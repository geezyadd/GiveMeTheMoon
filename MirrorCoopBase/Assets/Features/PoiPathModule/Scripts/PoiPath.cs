using System;
using System.Collections.Generic;
using Features.NetworkModelModule.Scripts;
using Features.PlayerLifeModule.Scripts;
using Features.PoiPathModule.Core;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PoiPathModule {
    // A path of strips a player must walk from its start (spec 04 part A): the server follows every player's body each
    // physics step through the walk rule, keeps each player's state by PlayerKey (a player who comes back starts
    // without a mark) and tells when a marked player stands on the finish. Who holds the mark is synced, so every peer
    // shows the mark's light over them. Positions are read in the axes of the path's origin, so a world shift moves
    // nothing on it.
    public sealed class PoiPath : NetworkBehaviour {
        [Tooltip("The path's axes: on the floor at the middle of the start pad's near edge, z along the path.")]
        [SerializeField] private Transform _origin;
        [Tooltip("Every floor of the start pad, the strips and the finish pad: only feet on these count.")]
        [SerializeField] private Collider[] _floors = new Collider[0];
        [SerializeField, Min(0.1f)] private float _startLength = 8f;
        [Tooltip("Longer than the farthest running jump, m.")]
        [SerializeField, Min(0.1f)] private float _stripLength = 10f;
        [SerializeField, Min(1)] private int _stripCount = 4;
        [SerializeField, Min(0.1f)] private float _finishLength = 8f;
        [SerializeField, Min(0.1f)] private float _width = 15f;
        [Tooltip("The zone's top over the floor, m: above a normal jump of the scaled-up player.")]
        [SerializeField, Min(0.1f)] private float _zoneHeight = 7f;
        [Tooltip("How far under the floor the zone goes, m.")]
        [SerializeField, Min(0f)] private float _zoneDepth = 1f;

        private readonly SyncList<string> _markedPlayers = new();
        private readonly Dictionary<string, PoiPathWalkerState> _walkers = new();
        private readonly Dictionary<string, PoiPathObservation> _observations = new();
        private readonly Dictionary<PlayerLifeBody, string> _seenBodies = new();
        private readonly List<PlayerLifeBody> _goneBodies = new();

        private IPlayerBodyRegistry _playerBodyRegistry;
        private IPoiPathRule _poiPathRule;
        private IPoiPathBodyProbe _poiPathBodyProbe;
        private PoiPathConfiguration _poiPathConfiguration;
        private IPoiPathShape _shape;

        public IPoiPathShape Shape =>
            _shape;

        public PoiPathFrame Frame =>
            new(_origin.position, _origin.rotation);

        public IReadOnlyList<string> MarkedPlayers =>
            _markedPlayers;

        // The server only: a marked player's feet are on the finish (every step they stand there).
        public event Action<PlayerKey> OnServerFinished;

        // Every peer: who holds the mark changed.
        public event Action OnMarksChanged;

        [Inject]
        private void InjectDependencies(IPlayerBodyRegistry playerBodyRegistry, IPoiPathRule poiPathRule, IPoiPathBodyProbe poiPathBodyProbe,
                                        PoiPathConfiguration poiPathConfiguration) {
            _playerBodyRegistry = playerBodyRegistry;
            _poiPathRule = poiPathRule;
            _poiPathBodyProbe = poiPathBodyProbe;
            _poiPathConfiguration = poiPathConfiguration;
        }

        private void Awake() =>
            _shape = new PoiStripPathShape(_startLength, _stripLength, _stripCount, _finishLength, _width, _zoneHeight, _zoneDepth);

        public override void OnStartClient() =>
            _markedPlayers.OnChange += OnMarkedPlayersChanged;

        public override void OnStopClient() =>
            _markedPlayers.OnChange -= OnMarkedPlayersChanged;

        public override void OnStopServer() {
            _walkers.Clear();
            _observations.Clear();
            _seenBodies.Clear();
        }

        // The server only; a player the path has not seen yet has no mark.
        public bool TryGetWalker(PlayerKey key, out PoiPathWalkerState state) =>
            _walkers.TryGetValue(key.Id ?? string.Empty, out state);

        // The server only: what the path saw of the player's body on its last physics step.
        public bool TryGetObservation(PlayerKey key, out PoiPathObservation observation) =>
            _observations.TryGetValue(key.Id ?? string.Empty, out observation);

        private void FixedUpdate() {
            if (isServer == false)
                return;

            StepWalkers(_shape, Frame);
        }

        private void StepWalkers(IPoiPathShape shape, PoiPathFrame frame) {
            IReadOnlyList<PlayerLifeBody> bodies = _playerBodyRegistry.ServerBodies;
            ForgetGoneBodies(bodies);
            for (int i = 0; i < bodies.Count; i++) {
                PlayerLifeBody body = bodies[i];
                if (body == null)
                    continue;

                StepWalker(shape, frame, body);
            }
        }

        private void StepWalker(IPoiPathShape shape, PoiPathFrame frame, PlayerLifeBody body) {
            string id = body.Key.Id ?? string.Empty;
            _seenBodies[body] = id;
            if (_walkers.TryGetValue(id, out PoiPathWalkerState state) == false)
                state = PoiPathWalkerState.Unmarked;

            PoiPathObservation observation = _poiPathBodyProbe.Observe(body, frame, _floors);
            _observations[id] = observation;
            PoiPathWalkerState next = _poiPathRule.Step(shape, state, observation, Time.fixedDeltaTime, _poiPathConfiguration.RuleSettings);
            _walkers[id] = next;
            ShowMark(id, next.HasMark);
            if (_poiPathRule.HasFinished(shape, next))
                OnServerFinished?.Invoke(body.Key);
        }

        // A body gone (left, a new player object on rejoin) starts over without a mark.
        private void ForgetGoneBodies(IReadOnlyList<PlayerLifeBody> bodies) {
            _goneBodies.Clear();
            foreach (PlayerLifeBody seen in _seenBodies.Keys) {
                if (seen == null || Contains(bodies, seen) == false)
                    _goneBodies.Add(seen);
            }

            foreach (PlayerLifeBody gone in _goneBodies) {
                string id = _seenBodies[gone];
                _seenBodies.Remove(gone);
                _poiPathBodyProbe.Forget(gone);
                _walkers.Remove(id);
                _observations.Remove(id);
                ShowMark(id, false);
            }
        }

        private void ShowMark(string id, bool hasMark) {
            bool isShown = _markedPlayers.Contains(id);
            if (hasMark && isShown == false)
                _markedPlayers.Add(id);
            else if (hasMark == false && isShown)
                _markedPlayers.Remove(id);
        }

        private static bool Contains(IReadOnlyList<PlayerLifeBody> bodies, PlayerLifeBody body) {
            for (int i = 0; i < bodies.Count; i++) {
                if (bodies[i] == body)
                    return true;
            }

            return false;
        }

        private void OnMarkedPlayersChanged(SyncList<string>.Operation operation, int index, string value) =>
            OnMarksChanged?.Invoke();
    }
}
